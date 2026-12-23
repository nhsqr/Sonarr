using System;
using System.Data;
using System.Linq;
using Dapper;
using FluentMigrator;
using NzbDrone.Core.Datastore.Migration.Framework;
using NzbDrone.Core.Organizer;
using NzbDrone.Core.Profiles.Naming;

namespace NzbDrone.Core.Datastore.Migration
{
    [Migration(242)]
    public class add_naming_profiles : NzbDroneMigrationBase
    {
        protected override void MainDbUpgrade()
        {
            Create.TableForModel("NamingProfiles")
                  .WithColumn("Name").AsString().Unique()
                  .WithColumn("IsDefault").AsBoolean().WithDefaultValue(false)
                  .WithColumn("RenameEpisodes").AsBoolean().WithDefaultValue(false)
                  .WithColumn("ReplaceIllegalCharacters").AsBoolean().WithDefaultValue(true)
                  .WithColumn("ColonReplacementFormat").AsInt32().WithDefaultValue((int)ColonReplacementFormat.Smart)
                  .WithColumn("CustomColonReplacementFormat").AsString().WithDefaultValue(string.Empty)
                  .WithColumn("MultiEpisodeStyle").AsInt32().WithDefaultValue((int)MultiEpisodeStyle.PrefixedRange)
                  .WithColumn("StandardEpisodeFormat").AsString().Nullable()
                  .WithColumn("DailyEpisodeFormat").AsString().Nullable()
                  .WithColumn("AnimeEpisodeFormat").AsString().Nullable()
                  .WithColumn("SeriesFolderFormat").AsString().Nullable()
                  .WithColumn("SeasonFolderFormat").AsString().Nullable()
                  .WithColumn("SpecialsFolderFormat").AsString().Nullable();

            Execute.WithConnection(MigrateNamingConfig);

            Alter.Table("Series").AddColumn("NamingProfileId").AsInt32().WithDefaultValue(1);
            Alter.Table("ImportLists").AddColumn("NamingProfileId").AsInt32().WithDefaultValue(1);

            Delete.Table("NamingConfig");
        }

        private void MigrateNamingConfig(IDbConnection conn, IDbTransaction tran)
        {
            var existing = conn.Query("SELECT * FROM \"NamingConfig\" LIMIT 1", transaction: tran).FirstOrDefault();
            var defaults = NamingProfile.DefaultProfile;

            if (existing != null)
            {
                conn.Execute(@"INSERT INTO ""NamingProfiles"" (
                                    ""Id"", ""Name"", ""IsDefault"", ""RenameEpisodes"", ""ReplaceIllegalCharacters"",
                                    ""ColonReplacementFormat"", ""CustomColonReplacementFormat"", ""MultiEpisodeStyle"",
                                    ""StandardEpisodeFormat"", ""DailyEpisodeFormat"", ""AnimeEpisodeFormat"",
                                    ""SeriesFolderFormat"", ""SeasonFolderFormat"", ""SpecialsFolderFormat"")
                               VALUES (
                                    1, @Name, @IsDefault, @RenameEpisodes, @ReplaceIllegalCharacters,
                                    @ColonReplacementFormat, @CustomColonReplacementFormat, @MultiEpisodeStyle,
                                    @StandardEpisodeFormat, @DailyEpisodeFormat, @AnimeEpisodeFormat,
                                    @SeriesFolderFormat, @SeasonFolderFormat, @SpecialsFolderFormat)",
                    new
                    {
                        Name = "Default",
                        IsDefault = true,
                        RenameEpisodes = Convert.ToBoolean(existing.RenameEpisodes),
                        ReplaceIllegalCharacters = Convert.ToBoolean(existing.ReplaceIllegalCharacters),
                        ColonReplacementFormat = Convert.ToInt32(existing.ColonReplacementFormat),
                        CustomColonReplacementFormat = (string)existing.CustomColonReplacementFormat ?? string.Empty,
                        MultiEpisodeStyle = Convert.ToInt32(existing.MultiEpisodeStyle),
                        StandardEpisodeFormat = (string)existing.StandardEpisodeFormat ?? defaults.StandardEpisodeFormat,
                        DailyEpisodeFormat = (string)existing.DailyEpisodeFormat ?? defaults.DailyEpisodeFormat,
                        AnimeEpisodeFormat = (string)existing.AnimeEpisodeFormat ?? defaults.AnimeEpisodeFormat,
                        SeriesFolderFormat = (string)existing.SeriesFolderFormat ?? defaults.SeriesFolderFormat,
                        SeasonFolderFormat = (string)existing.SeasonFolderFormat ?? defaults.SeasonFolderFormat,
                        SpecialsFolderFormat = (string)existing.SpecialsFolderFormat ?? defaults.SpecialsFolderFormat
                    },
                    transaction: tran);
            }
            else
            {
                conn.Execute(@"INSERT INTO ""NamingProfiles"" (
                                    ""Id"", ""Name"", ""IsDefault"", ""RenameEpisodes"", ""ReplaceIllegalCharacters"",
                                    ""ColonReplacementFormat"", ""CustomColonReplacementFormat"", ""MultiEpisodeStyle"",
                                    ""StandardEpisodeFormat"", ""DailyEpisodeFormat"", ""AnimeEpisodeFormat"",
                                    ""SeriesFolderFormat"", ""SeasonFolderFormat"", ""SpecialsFolderFormat"")
                               VALUES (
                                    1, @Name, @IsDefault, @RenameEpisodes, @ReplaceIllegalCharacters,
                                    @ColonReplacementFormat, @CustomColonReplacementFormat, @MultiEpisodeStyle,
                                    @StandardEpisodeFormat, @DailyEpisodeFormat, @AnimeEpisodeFormat,
                                    @SeriesFolderFormat, @SeasonFolderFormat, @SpecialsFolderFormat)",
                    new
                    {
                        defaults.Name,
                        defaults.IsDefault,
                        defaults.RenameEpisodes,
                        defaults.ReplaceIllegalCharacters,
                        ColonReplacementFormat = (int)defaults.ColonReplacementFormat,
                        defaults.CustomColonReplacementFormat,
                        MultiEpisodeStyle = (int)defaults.MultiEpisodeStyle,
                        defaults.StandardEpisodeFormat,
                        defaults.DailyEpisodeFormat,
                        defaults.AnimeEpisodeFormat,
                        defaults.SeriesFolderFormat,
                        defaults.SeasonFolderFormat,
                        defaults.SpecialsFolderFormat
                    },
                    transaction: tran);
            }
        }
    }
}
