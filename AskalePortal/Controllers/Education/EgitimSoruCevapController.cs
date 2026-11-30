using AskalePortal.BLL.Education;
using AskalePortal.Data.Models;
using Microsoft.AspNetCore.Mvc;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers.Education;

[Route("api/egitimsorucevap")]
public sealed class EgitimSoruCevapController(
    IEgitimSoruCevapService service)
    : EducationCrudController<EgitimSoruCevap>(service)
{
    [HttpPost("listByVideoId")]
    public async Task<IActionResult> ListByVideoId(
        [FromForm] int videoId,
        CancellationToken cancellationToken)
    {
        return Ok(await service.ListAsync(
            videoId,
            null,
            cancellationToken));
    }

    [HttpPost("listByVideoIdAndUserId")]
    public async Task<IActionResult> ListByVideoIdAndUserId(
        [FromForm] int videoId,
        CancellationToken cancellationToken)
    {
        int userId = User.GetUserId(); // istemciden değil, token'dan
        return Ok(await service.ListAsync(
            videoId,
            userId,
            cancellationToken));
    }
}
