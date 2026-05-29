using Insurance_NotificationService.Application.DTO;
using Insurance_NotificationService.Application.DTO.ApiResponseDTO;
using Insurance_NotificationService.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Insurance_NotificationService.Controllers
{
  [Route("notification")]
  [ApiController]
  public class NotificationController : ControllerBase
  {
    private readonly INotificationService service;
    public NotificationController(INotificationService service)
    {
      this.service = service;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] SendNotificationDTO dto)
    {
      try
      {
        await service.SendNotificatione(dto);

        return Ok(ApiResponse<string>.SuccessResponse(
            null,
            "Notification processed successfully"
        ));
      }
      catch (Exception ex)
      {
        return StatusCode(500, ApiResponse<string>.ErrorResponse(
            ex.Message
        ));
      }
    }
  }
}
