using Microsoft.AspNetCore.Mvc;
using NzbDrone.Core.Profiles.Naming;
using Sonarr.Http;

namespace Sonarr.Api.V3.Profiles.Naming
{
    [V3ApiController("namingprofile/schema")]
    public class NamingProfileSchemaController : Controller
    {
        [HttpGet]
        public NamingProfileResource GetSchema()
        {
            var profile = NamingProfile.DefaultProfile;
            profile.Name = string.Empty;
            profile.IsDefault = false;

            return profile.ToResource();
        }
    }
}
