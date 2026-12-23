using NzbDrone.Core.Profiles.Naming;

namespace NzbDrone.Core.Organizer
{
    public interface INamingConfigService
    {
        NamingConfig GetConfig();
        void Save(NamingConfig namingConfig);
    }

    public class NamingConfigService : INamingConfigService
    {
        private readonly INamingProfileService _namingProfileService;

        public NamingConfigService(INamingProfileService namingProfileService)
        {
            _namingProfileService = namingProfileService;
        }

        public NamingConfig GetConfig()
        {
            return _namingProfileService.GetDefault();
        }

        public void Save(NamingConfig namingConfig)
        {
            var profile = _namingProfileService.GetDefault();

            profile.RenameEpisodes = namingConfig.RenameEpisodes;
            profile.ReplaceIllegalCharacters = namingConfig.ReplaceIllegalCharacters;
            profile.ColonReplacementFormat = namingConfig.ColonReplacementFormat;
            profile.CustomColonReplacementFormat = namingConfig.CustomColonReplacementFormat;
            profile.MultiEpisodeStyle = namingConfig.MultiEpisodeStyle;
            profile.StandardEpisodeFormat = namingConfig.StandardEpisodeFormat;
            profile.DailyEpisodeFormat = namingConfig.DailyEpisodeFormat;
            profile.AnimeEpisodeFormat = namingConfig.AnimeEpisodeFormat;
            profile.SeriesFolderFormat = namingConfig.SeriesFolderFormat;
            profile.SeasonFolderFormat = namingConfig.SeasonFolderFormat;
            profile.SpecialsFolderFormat = namingConfig.SpecialsFolderFormat;

            _namingProfileService.Update(profile);
        }
    }
}
