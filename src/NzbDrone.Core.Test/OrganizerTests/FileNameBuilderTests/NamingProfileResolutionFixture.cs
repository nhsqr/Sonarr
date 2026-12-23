using System.Collections.Generic;
using System.Linq;
using FizzWare.NBuilder;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using NzbDrone.Core.CustomFormats;
using NzbDrone.Core.MediaFiles;
using NzbDrone.Core.Organizer;
using NzbDrone.Core.Profiles.Naming;
using NzbDrone.Core.Qualities;
using NzbDrone.Core.Test.Framework;
using NzbDrone.Core.Tv;

namespace NzbDrone.Core.Test.OrganizerTests.FileNameBuilderTests
{
    [TestFixture]
    public class NamingProfileResolutionFixture : CoreTest<FileNameBuilder>
    {
        private NamingProfile _defaultProfile;
        private NamingProfile _animeAltProfile;
        private Episode _episode;
        private EpisodeFile _episodeFile;

        [SetUp]
        public void Setup()
        {
            _defaultProfile = NamingProfile.DefaultProfile;
            _defaultProfile.Id = 1;
            _defaultProfile.RenameEpisodes = true;
            _defaultProfile.StandardEpisodeFormat = "{Series Title} - S{season:00}E{episode:00}";
            _defaultProfile.AnimeEpisodeFormat = "{Series Title} - S{season:00}E{episode:00}";

            _animeAltProfile = NamingProfile.DefaultProfile;
            _animeAltProfile.Id = 2;
            _animeAltProfile.Name = "Anime Alt";
            _animeAltProfile.IsDefault = false;
            _animeAltProfile.RenameEpisodes = true;
            _animeAltProfile.StandardEpisodeFormat = "{Series Title} - S{season:00}E{episode:00}";
            _animeAltProfile.AnimeEpisodeFormat = "{Series Title} - {absolute:00}";

            Mocker.GetMock<INamingConfigService>()
                  .Setup(c => c.GetConfig())
                  .Returns(_defaultProfile);

            Mocker.GetMock<INamingProfileService>()
                  .Setup(s => s.Find(1))
                  .Returns(_defaultProfile);

            Mocker.GetMock<INamingProfileService>()
                  .Setup(s => s.Find(2))
                  .Returns(_animeAltProfile);

            Mocker.GetMock<IQualityDefinitionService>()
                  .Setup(v => v.Get(It.IsAny<Quality>()))
                  .Returns<Quality>(v => Quality.DefaultQualityDefinitions.First(c => c.Quality == v));

            Mocker.GetMock<ICustomFormatService>()
                  .Setup(v => v.All())
                  .Returns(new List<CustomFormat>());

            _episode = Builder<Episode>.CreateNew()
                                       .With(e => e.Title = "Episode Title")
                                       .With(e => e.SeasonNumber = 1)
                                       .With(e => e.EpisodeNumber = 2)
                                       .With(e => e.AbsoluteEpisodeNumber = 12)
                                       .Build();

            _episodeFile = new EpisodeFile
            {
                Quality = new QualityModel(Quality.HDTV720p),
                ReleaseGroup = "SonarrTest"
            };
        }

        [Test]
        public void should_use_series_naming_profile_for_anime_format()
        {
            var series = Builder<Series>.CreateNew()
                                        .With(s => s.Title = "Anime Show")
                                        .With(s => s.SeriesType = SeriesTypes.Anime)
                                        .With(s => s.NamingProfileId = 2)
                                        .Build();

            Subject.BuildFileName(new List<Episode> { _episode }, series, _episodeFile)
                   .Should().Be("Anime Show - 12");
        }

        [Test]
        public void should_keep_default_profile_format_for_other_anime_series()
        {
            var series = Builder<Series>.CreateNew()
                                        .With(s => s.Title = "Anime Show")
                                        .With(s => s.SeriesType = SeriesTypes.Anime)
                                        .With(s => s.NamingProfileId = 1)
                                        .Build();

            Subject.BuildFileName(new List<Episode> { _episode }, series, _episodeFile)
                   .Should().Be("Anime Show - S01E02");
        }

        [Test]
        public void should_fall_back_to_standard_format_when_anime_episode_has_no_absolute_number()
        {
            _episode.AbsoluteEpisodeNumber = null;

            var series = Builder<Series>.CreateNew()
                                        .With(s => s.Title = "Anime Show")
                                        .With(s => s.SeriesType = SeriesTypes.Anime)
                                        .With(s => s.NamingProfileId = 2)
                                        .Build();

            Subject.BuildFileName(new List<Episode> { _episode }, series, _episodeFile)
                   .Should().Be("Anime Show - S01E02");
        }

        [Test]
        public void should_require_absolute_episode_number_from_series_profile()
        {
            var series = Builder<Series>.CreateNew()
                                        .With(s => s.SeriesType = SeriesTypes.Anime)
                                        .With(s => s.NamingProfileId = 2)
                                        .Build();

            Subject.RequiresAbsoluteEpisodeNumber(series).Should().BeTrue();
        }

        [Test]
        public void should_not_require_absolute_episode_number_when_series_profile_does_not_use_it()
        {
            var series = Builder<Series>.CreateNew()
                                        .With(s => s.SeriesType = SeriesTypes.Anime)
                                        .With(s => s.NamingProfileId = 1)
                                        .Build();

            Subject.RequiresAbsoluteEpisodeNumber(series).Should().BeFalse();
        }
    }
}
