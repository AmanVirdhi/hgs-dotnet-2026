
using Microsoft.AspNetCore.Mvc;
using HgsApi.Models.DTOs;
using HgsApi.Services;

namespace HgsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiAnalysisController : ControllerBase
    {
        private readonly IAiService _aiService;
        private readonly ILogger<AiAnalysisController> _logger;

        public AiAnalysisController(
            IAiService aiService,
            ILogger<AiAnalysisController> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeGrievance(
            [FromBody] AiRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _aiService.AnalyzeGrievanceAsync(
                    request,
                    cancellationToken);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI grievance analysis failed.");

                return StatusCode(502, new
                {
                    message = "AI analysis failed. Please try again."
                });
            }
        }
    }
}
