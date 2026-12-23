using System.Collections.Generic;
using System.Linq;
using NzbDrone.Common.Cache;
using NzbDrone.Common.Extensions;
using NzbDrone.Core.ImportLists;
using NzbDrone.Core.Lifecycle;
using NzbDrone.Core.Messaging.Events;
using NzbDrone.Core.Tv;

namespace NzbDrone.Core.Profiles.Naming
{
    public interface INamingProfileService
    {
        NamingProfile Add(NamingProfile profile);
        void Update(NamingProfile profile);
        void Delete(int id);
        List<NamingProfile> All();
        NamingProfile Get(int id);
        NamingProfile GetDefault();
        NamingProfile Find(int id);
        bool Exists(int id);
    }

    public class NamingProfileService : INamingProfileService, IHandle<ApplicationStartedEvent>
    {
        private readonly INamingProfileRepository _repository;
        private readonly ISeriesRepository _seriesRepository;
        private readonly IImportListRepository _importListRepository;
        private readonly ICached<NamingProfile> _cache;

        public NamingProfileService(INamingProfileRepository repository,
                                    ISeriesRepository seriesRepository,
                                    IImportListRepository importListRepository,
                                    ICacheManager cacheManager)
        {
            _repository = repository;
            _seriesRepository = seriesRepository;
            _importListRepository = importListRepository;
            _cache = cacheManager.GetCache<NamingProfile>(GetType());
        }

        public NamingProfile Add(NamingProfile profile)
        {
            EnsureUniqueName(profile);

            if (!_repository.All().Any())
            {
                profile.IsDefault = true;
            }
            else if (profile.IsDefault)
            {
                ClearDefault();
            }
            else
            {
                profile.IsDefault = false;
            }

            var saved = _repository.Insert(profile);
            _cache.Clear();
            return saved;
        }

        public void Update(NamingProfile profile)
        {
            EnsureUniqueName(profile);

            var existing = _repository.Get(profile.Id);

            if (existing.IsDefault && !profile.IsDefault)
            {
                throw new NamingProfileInUseException(existing.Name, "is the default profile");
            }

            if (profile.IsDefault && !existing.IsDefault)
            {
                ClearDefault(profile.Id);
            }

            _repository.Update(profile);
            _cache.Clear();
        }

        public void Delete(int id)
        {
            var profile = _repository.Get(id);

            if (profile.IsDefault)
            {
                throw new NamingProfileInUseException(profile.Name, "is the default profile");
            }

            if (_seriesRepository.All().Any(s => s.NamingProfileId == id) ||
                _importListRepository.All().Any(l => l.NamingProfileId == id))
            {
                throw new NamingProfileInUseException(profile.Name);
            }

            _repository.Delete(id);
            _cache.Clear();
        }

        public List<NamingProfile> All()
        {
            return _repository.All().ToList();
        }

        public NamingProfile Get(int id)
        {
            return _cache.Get(id.ToString(), () => _repository.Get(id));
        }

        public NamingProfile Find(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return _cache.Find(id.ToString()) ?? (_repository.Exists(id) ? Get(id) : null);
        }

        public NamingProfile GetDefault()
        {
            var cached = _cache.Find("default");

            if (cached != null)
            {
                return cached;
            }

            var profile = _repository.GetDefault();

            if (profile == null)
            {
                lock (_repository)
                {
                    profile = _repository.GetDefault();

                    if (profile == null)
                    {
                        var existing = _repository.All().FirstOrDefault();

                        if (existing != null)
                        {
                            existing.IsDefault = true;
                            _repository.Update(existing);
                            profile = existing;
                        }
                        else
                        {
                            profile = _repository.Insert(NamingProfile.DefaultProfile);
                        }
                    }
                }
            }

            _cache.Set("default", profile);
            _cache.Set(profile.Id.ToString(), profile);
            return profile;
        }

        public bool Exists(int id)
        {
            return _repository.Exists(id);
        }

        public void Handle(ApplicationStartedEvent message)
        {
            GetDefault();
        }

        private void ClearDefault(int exceptId = 0)
        {
            var current = _repository.All().Where(p => p.IsDefault && p.Id != exceptId).ToList();

            foreach (var profile in current)
            {
                profile.IsDefault = false;
            }

            if (current.Any())
            {
                _repository.UpdateMany(current);
            }
        }

        private void EnsureUniqueName(NamingProfile profile)
        {
            if (profile.Name.IsNullOrWhiteSpace())
            {
                throw new NamingProfileInUseException(profile.Name ?? string.Empty, "must have a name");
            }

            if (_repository.All().Any(p => p.Id != profile.Id && p.Name.EqualsIgnoreCase(profile.Name)))
            {
                throw new NamingProfileInUseException(profile.Name, "already exists");
            }
        }
    }
}
