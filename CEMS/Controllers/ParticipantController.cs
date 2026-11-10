using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CEMS.Controllers;

public class ParticipantController : Controller
{
    [Authorize]
    public IActionResult Index()
    {
        return View();
    }
}
