using HomeControl.Identity.Jwt;
using HomeControl.Identity.Jwt.Web;
using Microsoft.AspNetCore.Mvc;

namespace HomeControl.Finances.WebApi.v1.Infrastructure.Controllers
{
    public class BaseController : ControllerBase
    {
        public JwtUser GetUser()
        {
            if (!HttpContext.Items.ContainsKey(JwtHttpKeys.JwtUserItem))
                throw new InvalidOperationException("User token not found");

            return (JwtUser)HttpContext.Items[JwtHttpKeys.JwtUserItem];
        }
    }
}
