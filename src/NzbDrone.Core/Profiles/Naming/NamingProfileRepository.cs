using System.Linq;
using NzbDrone.Core.Datastore;
using NzbDrone.Core.Messaging.Events;

namespace NzbDrone.Core.Profiles.Naming
{
    public interface INamingProfileRepository : IBasicRepository<NamingProfile>
    {
        bool Exists(int id);
        NamingProfile GetDefault();
    }

    public class NamingProfileRepository : BasicRepository<NamingProfile>, INamingProfileRepository
    {
        public NamingProfileRepository(IMainDatabase database, IEventAggregator eventAggregator)
            : base(database, eventAggregator)
        {
        }

        public bool Exists(int id)
        {
            return Query(p => p.Id == id).Count == 1;
        }

        public NamingProfile GetDefault()
        {
            return Query(p => p.IsDefault == true).FirstOrDefault();
        }
    }
}
