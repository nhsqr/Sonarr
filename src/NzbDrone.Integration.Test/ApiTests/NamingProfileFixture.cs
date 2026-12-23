using System.Linq;
using System.Net;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Test.Common;
using Sonarr.Api.V3.Profiles.Naming;

namespace NzbDrone.Integration.Test.ApiTests
{
    [TestFixture]
    public class NamingProfileFixture : IntegrationTest
    {
        private NamingProfileResource GetSchema()
        {
            var request = NamingProfiles.BuildRequest("schema");
            return NamingProfiles.Get<NamingProfileResource>(request);
        }

        private void DeleteExpecting(int id, HttpStatusCode statusCode)
        {
            var request = NamingProfiles.BuildRequest(id.ToString());
            NamingProfiles.Delete(request, statusCode);
        }

        [Test]
        public void should_have_default_naming_profile()
        {
            var profiles = NamingProfiles.All();

            profiles.Should().NotBeEmpty();
            profiles.Should().Contain(p => p.IsDefault);
        }

        [Test]
        public void should_be_able_to_add_and_delete_unused_profile()
        {
            var schema = GetSchema();
            schema.Name = "Anime Alt";
            schema.AnimeEpisodeFormat = "{Series Title} - {absolute:00} - {Episode Title}";

            var created = NamingProfiles.Post(schema);
            created.Id.Should().NotBe(0);
            created.Name.Should().Be("Anime Alt");

            NamingProfiles.Delete(created.Id);
            NamingProfiles.All().Should().NotContain(p => p.Id == created.Id);
        }

        [Test]
        public void should_return_bad_request_when_deleting_default_profile()
        {
            var defaultProfile = NamingProfiles.All().Single(p => p.IsDefault);

            DeleteExpecting(defaultProfile.Id, HttpStatusCode.BadRequest);
        }

        [Test]
        public void naming_config_endpoint_should_read_and_update_default_profile()
        {
            var config = NamingConfig.GetSingle();
            var defaultProfile = NamingProfiles.All().Single(p => p.IsDefault);

            config.StandardEpisodeFormat.Should().Be(defaultProfile.StandardEpisodeFormat);

            config.RenameEpisodes = true;
            config.StandardEpisodeFormat = "{Series Title} - {season}x{episode:00} - {Episode Title}";
            NamingConfig.Put(config);

            NamingProfiles.Get(defaultProfile.Id).StandardEpisodeFormat.Should().Be(config.StandardEpisodeFormat);
        }

        [Test]
        public void should_assign_naming_profile_when_adding_series()
        {
            WaitForCompletion(() => QualityProfiles.All().Count > 0);

            var schema = GetSchema();
            schema.Name = "Series Profile";
            var profile = NamingProfiles.Post(schema);

            var newSeries = Series.Lookup("90210").First();
            newSeries.QualityProfileId = 1;
            newSeries.NamingProfileId = profile.Id;
            newSeries.Path = @"C:\Test\90210".AsOsAgnostic();

            var added = Series.Post(newSeries);
            added.NamingProfileId.Should().Be(profile.Id);

            DeleteExpecting(profile.Id, HttpStatusCode.BadRequest);
        }
    }
}
