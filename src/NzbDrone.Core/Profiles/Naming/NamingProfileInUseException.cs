using System.Net;
using NzbDrone.Core.Exceptions;

namespace NzbDrone.Core.Profiles.Naming
{
    public class NamingProfileInUseException : NzbDroneClientException
    {
        public NamingProfileInUseException(string name)
            : base(HttpStatusCode.BadRequest, "NamingProfile [{0}] is in use.", name)
        {
        }

        public NamingProfileInUseException(string name, string reason)
            : base(HttpStatusCode.BadRequest, "NamingProfile [{0}] {1}.", name, reason)
        {
        }
    }
}
