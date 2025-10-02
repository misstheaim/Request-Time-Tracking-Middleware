using Microsoft.AspNetCore.Mvc;
using Request_Time_Tracking_Middleware.Filters.ExceptionFilters;
using Request_Time_Tracking_Middleware.Models;

namespace Request_Time_Tracking_Middleware.Controllers;

[ApiController]
[TypeFilter<SimpleExceptionFilter>]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    [HttpGet]
    [Route("[action]/{id:int}")]
    public ActionResult<Profile> GetProfileById(int id)
    {
        Profile? profile = DataBase.GetProfile(id);

        if (profile == null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    [HttpGet]
    [Route("[action]")]
    public ActionResult<List<Profile>> GetProfileCollection()
    {
        return Ok(DataBase.GetProfileCollection());
    }

    [HttpPost]
    [Route("[action]")]
    public ActionResult<bool> AddProfile(Profile profile)
    {
        return DataBase.AddProfile(profile) ? Created() : BadRequest();
    }

    [HttpPut]
    [Route("[action]/{id:int}")]
    public ActionResult<bool> UpdateProfile(Profile profile, int id)
    {
        return DataBase.UpdateProfile(profile, id) ? NoContent() : NotFound();
    }

    [HttpDelete]
    [Route("[action]/{id:int}")]
    public ActionResult<bool> DeleteProfile(int id)
    {   
        return DataBase.RemoveProfile(id) ? NoContent() : NotFound();
    }
}
