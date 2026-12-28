using CyberClubMenu.Api.DTOs;
using CyberClubMenu.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CyberClubMenu.Api.Controllers;

[ApiController]
[Route("api/club-info")]
public class ClubInfoController : ControllerBase
{
    private readonly ClubInfoOptions _clubInfo;

    public ClubInfoController(IOptions<ClubInfoOptions> clubInfo)
    {
        _clubInfo = clubInfo.Value;
    }

    /// <summary>Получить данные компьютерного клуба NetLounge.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ClubInfoDto), StatusCodes.Status200OK)]
    public ActionResult<ClubInfoDto> Get()
    {
        return Ok(new ClubInfoDto
        {
            Name = _clubInfo.Name,
            Description = _clubInfo.Description,
            Address = _clubInfo.Address,
            City = _clubInfo.City,
            Schedule = _clubInfo.Schedule,
            Phone = _clubInfo.Phone,
            SocialLink = _clubInfo.SocialLink,
            PaymentMethods = _clubInfo.PaymentMethods,
            MapUrl = _clubInfo.MapUrl
        });
    }
}
