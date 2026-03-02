using GuialetoAgent.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GuialetoAgent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeadsController : ControllerBase
{
    // Placeholder controller for React Dashboard
    [HttpGet]
    public IActionResult GetLeads()
    {
        return Ok(new List<Lead>());
    }
}
