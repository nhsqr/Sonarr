using NzbDrone.Core.Organizer;

namespace NzbDrone.Core.Profiles.Naming
{
    public class NamingProfile : NamingConfig
    {
        public static NamingProfile DefaultProfile
        {
            get
            {
                var defaults = NamingConfig.Default;

                return new NamingProfile
                {
                    Name = "Default",
                    IsDefault = true,
                    RenameEpisodes = defaults.RenameEpisodes,
                    ReplaceIllegalCharacters = defaults.ReplaceIllegalCharacters,
                    ColonReplacementFormat = defaults.ColonReplacementFormat,
                    CustomColonReplacementFormat = defaults.CustomColonReplacementFormat,
                    MultiEpisodeStyle = defaults.MultiEpisodeStyle,
                    StandardEpisodeFormat = defaults.StandardEpisodeFormat,
                    DailyEpisodeFormat = defaults.DailyEpisodeFormat,
                    AnimeEpisodeFormat = defaults.AnimeEpisodeFormat,
                    SeriesFolderFormat = defaults.SeriesFolderFormat,
                    SeasonFolderFormat = defaults.SeasonFolderFormat,
                    SpecialsFolderFormat = defaults.SpecialsFolderFormat
                };
            }
        }

        public string Name { get; set; }
        public bool IsDefault { get; set; }
    }
}
