using System.Linq;
using Dapper;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.Datastore.Migration;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.Datastore.Migration
{
    [TestFixture]
    public class add_naming_profilesFixture : MigrationTest<add_naming_profiles>
    {
        [Test]
        public void should_migrate_existing_naming_config_to_default_profile()
        {
            var db = WithDapperMigrationTestDb(c =>
            {
                c.Insert.IntoTable("NamingConfig").Row(new
                {
                    RenameEpisodes = true,
                    ReplaceIllegalCharacters = true,
                    ColonReplacementFormat = 4,
                    CustomColonReplacementFormat = "",
                    MultiEpisodeStyle = 5,
                    StandardEpisodeFormat = "{Series Title} - S{season:00}E{episode:00} - {Episode Title}",
                    DailyEpisodeFormat = "{Series Title} - {Air-Date} - {Episode Title}",
                    AnimeEpisodeFormat = "{Series Title} - {absolute:00} - {Episode Title}",
                    SeriesFolderFormat = "{Series Title}",
                    SeasonFolderFormat = "Season {season}",
                    SpecialsFolderFormat = "Specials"
                });

                c.Insert.IntoTable("Series").Row(new
                {
                    TvdbId = 1,
                    TmdbId = 0,
                    Title = "Title",
                    CleanTitle = "title",
                    TitleSlug = "title",
                    Status = 1,
                    Images = "[]",
                    Path = "/series/1",
                    Monitored = true,
                    SeasonFolder = true,
                    Runtime = 0,
                    SeriesType = 1,
                    UseSceneNumbering = false,
                    TvRageId = 0,
                    TvMazeId = 0,
                    OriginalLanguage = 1,
                    MonitorNewItems = 0,
                    MalIds = "[]",
                    AniListIds = "[]"
                });

                c.Insert.IntoTable("ImportLists").Row(new
                {
                    Name = "List",
                    Implementation = "PlexImport",
                    Settings = "{}",
                    ConfigContract = "PlexListSettings",
                    EnableAutomaticAdd = true,
                    RootFolderPath = "/tv",
                    ShouldMonitor = 0,
                    QualityProfileId = 1,
                    Tags = "[]",
                    SeriesType = 0,
                    SeasonFolder = true,
                    MonitorNewItems = 0,
                    SearchForMissingEpisodes = true,
                    TagExisting = 0
                });
            });

            var profile = db.Query<NamingProfile242>("SELECT \"Id\", \"Name\", \"IsDefault\", \"RenameEpisodes\", \"AnimeEpisodeFormat\" FROM \"NamingProfiles\"").Single();
            profile.Id.Should().Be(1);
            profile.Name.Should().Be("Default");
            profile.IsDefault.Should().BeTrue();
            profile.RenameEpisodes.Should().BeTrue();
            profile.AnimeEpisodeFormat.Should().Be("{Series Title} - {absolute:00} - {Episode Title}");

            db.QuerySingle<int>("SELECT \"NamingProfileId\" FROM \"Series\"").Should().Be(1);
            db.QuerySingle<int>("SELECT \"NamingProfileId\" FROM \"ImportLists\"").Should().Be(1);
            CountTables(db, "NamingConfig").Should().Be(0);
        }

        [Test]
        public void should_seed_default_profile_when_naming_config_is_empty()
        {
            var db = WithDapperMigrationTestDb();

            var profile = db.Query<NamingProfile242>("SELECT \"Id\", \"Name\", \"IsDefault\", \"RenameEpisodes\", \"AnimeEpisodeFormat\" FROM \"NamingProfiles\"").Single();
            profile.Name.Should().Be("Default");
            profile.IsDefault.Should().BeTrue();
            profile.Id.Should().Be(1);
        }

        private static int CountTables(System.Data.IDbConnection db, string tableName)
        {
            if (db is Npgsql.NpgsqlConnection)
            {
                return db.QuerySingle<int>(
                    "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = @tableName",
                    new { tableName });
            }

            return db.QuerySingle<int>(
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @tableName",
                new { tableName });
        }
    }

    internal class NamingProfile242
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public bool RenameEpisodes { get; set; }
        public string AnimeEpisodeFormat { get; set; }
    }
}
