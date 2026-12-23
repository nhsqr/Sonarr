using System.Collections.Generic;
using System.Linq;
using FizzWare.NBuilder;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using NzbDrone.Core.ImportLists;
using NzbDrone.Core.Profiles.Naming;
using NzbDrone.Core.Test.Framework;
using NzbDrone.Core.Tv;

namespace NzbDrone.Core.Test.Profiles
{
    [TestFixture]
    public class NamingProfileServiceFixture : CoreTest<NamingProfileService>
    {
        [SetUp]
        public void Setup()
        {
            Mocker.GetMock<IImportListRepository>()
                  .Setup(s => s.All())
                  .Returns(new List<ImportListDefinition>());

            Mocker.GetMock<ISeriesRepository>()
                  .Setup(s => s.All())
                  .Returns(new List<Series>());
        }

        [Test]
        public void should_not_be_able_to_delete_default_profile()
        {
            var profile = Builder<NamingProfile>.CreateNew()
                                                .With(p => p.Id = 1)
                                                .With(p => p.IsDefault = true)
                                                .With(p => p.Name = "Default")
                                                .Build();

            Mocker.GetMock<INamingProfileRepository>().Setup(c => c.Get(profile.Id)).Returns(profile);

            Assert.Throws<NamingProfileInUseException>(() => Subject.Delete(profile.Id));

            Mocker.GetMock<INamingProfileRepository>().Verify(c => c.Delete(It.IsAny<int>()), Times.Never());
        }

        [Test]
        public void should_not_be_able_to_delete_profile_if_assigned_to_series()
        {
            var profile = Builder<NamingProfile>.CreateNew()
                                                .With(p => p.Id = 2)
                                                .With(p => p.IsDefault = false)
                                                .With(p => p.Name = "Anime Alt")
                                                .Build();

            var seriesList = Builder<Series>.CreateListOfSize(3)
                                            .Random(1)
                                            .With(c => c.NamingProfileId = profile.Id)
                                            .Build().ToList();

            Mocker.GetMock<ISeriesRepository>().Setup(c => c.All()).Returns(seriesList);
            Mocker.GetMock<INamingProfileRepository>().Setup(c => c.Get(profile.Id)).Returns(profile);

            Assert.Throws<NamingProfileInUseException>(() => Subject.Delete(profile.Id));

            Mocker.GetMock<INamingProfileRepository>().Verify(c => c.Delete(It.IsAny<int>()), Times.Never());
        }

        [Test]
        public void should_not_be_able_to_delete_profile_if_assigned_to_import_list()
        {
            var profile = Builder<NamingProfile>.CreateNew()
                                                .With(p => p.Id = 2)
                                                .With(p => p.IsDefault = false)
                                                .With(p => p.Name = "Anime Alt")
                                                .Build();

            var importLists = Builder<ImportListDefinition>.CreateListOfSize(2)
                                                           .All()
                                                           .With(c => c.NamingProfileId = profile.Id)
                                                           .Build().ToList();

            Mocker.GetMock<INamingProfileRepository>().Setup(c => c.Get(profile.Id)).Returns(profile);
            Mocker.GetMock<IImportListRepository>().Setup(s => s.All()).Returns(importLists);

            Assert.Throws<NamingProfileInUseException>(() => Subject.Delete(profile.Id));

            Mocker.GetMock<INamingProfileRepository>().Verify(c => c.Delete(It.IsAny<int>()), Times.Never());
        }

        [Test]
        public void should_delete_profile_if_not_default_and_not_in_use()
        {
            var profile = Builder<NamingProfile>.CreateNew()
                                                .With(p => p.Id = 2)
                                                .With(p => p.IsDefault = false)
                                                .With(p => p.Name = "Anime Alt")
                                                .Build();

            Mocker.GetMock<INamingProfileRepository>().Setup(c => c.Get(profile.Id)).Returns(profile);

            Subject.Delete(profile.Id);

            Mocker.GetMock<INamingProfileRepository>().Verify(c => c.Delete(profile.Id), Times.Once());
        }

        [Test]
        public void should_reject_duplicate_profile_name()
        {
            var existing = Builder<NamingProfile>.CreateNew()
                                                 .With(p => p.Id = 1)
                                                 .With(p => p.Name = "Default")
                                                 .Build();

            Mocker.GetMock<INamingProfileRepository>()
                  .Setup(s => s.All())
                  .Returns(new List<NamingProfile> { existing });

            var profile = NamingProfile.DefaultProfile;
            profile.Name = "default";
            profile.IsDefault = false;

            Assert.Throws<NamingProfileInUseException>(() => Subject.Add(profile));
        }

        [Test]
        public void should_clear_previous_default_when_setting_a_new_default()
        {
            var currentDefault = Builder<NamingProfile>.CreateNew()
                                                       .With(p => p.Id = 1)
                                                       .With(p => p.IsDefault = true)
                                                       .With(p => p.Name = "Default")
                                                       .Build();

            var other = Builder<NamingProfile>.CreateNew()
                                              .With(p => p.Id = 2)
                                              .With(p => p.IsDefault = false)
                                              .With(p => p.Name = "Anime Alt")
                                              .Build();

            Mocker.GetMock<INamingProfileRepository>()
                  .Setup(s => s.All())
                  .Returns(new List<NamingProfile> { currentDefault, other });

            Mocker.GetMock<INamingProfileRepository>()
                  .Setup(s => s.Get(2))
                  .Returns(new NamingProfile
                  {
                      Id = 2,
                      Name = "Anime Alt",
                      IsDefault = false
                  });

            other.IsDefault = true;
            Subject.Update(other);

            currentDefault.IsDefault.Should().BeFalse();
            Mocker.GetMock<INamingProfileRepository>().Verify(v => v.UpdateMany(It.IsAny<List<NamingProfile>>()), Times.Once());
        }
    }
}
