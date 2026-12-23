using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NzbDrone.Core.Profiles.Naming;
using Sonarr.Http;

namespace Sonarr.Api.V5.Profiles.Naming;

[V5ApiController("namingprofile/schema")]
public class NamingProfileSchemaController : Controller
{
    [HttpGet]
    [Produces("application/json")]
    public Ok<NamingProfileResource> GetSchema()
    {
        var profile = NamingProfile.DefaultProfile;
        profile.Name = string.Empty;
        profile.IsDefault = false;

        return TypedResults.Ok(profile.ToResource());
    }
}
