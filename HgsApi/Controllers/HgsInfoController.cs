using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HgsApi.Data;
using HgsApi.Models;

namespace HgsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HgsInfoController : ControllerBase
    {
        private readonly ApiDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public HgsInfoController(
            ApiDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetHgsInfos()
        {
            var hgsInfos = await _context.HgsInfos.ToListAsync();
            return Ok(hgsInfos);
        }

        [HttpGet("user/{email}")]
        public async Task<IActionResult> GetHgsInfosByEmail(string email)
        {
            var hgsInfos = await _context.HgsInfos
                .Where(h => h.UserEmail == email)
                .ToListAsync();
            return Ok(hgsInfos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetHgsInfoById(int id)
        {
            var hgsInfo = await _context.HgsInfos.FindAsync(id);
            if (hgsInfo == null)
                return NotFound("HgsInfo not found");

            return Ok(hgsInfo);
        }


        [HttpPost]
        public async Task<IActionResult> CreateHgsInfo(HgsInfo hgsInfo)
        {
            // Step 1: Set initial AI analysis status
            hgsInfo.AiAnalysisStatus = "Pending";

            // Step 2: Clear AI fields supplied by the client
            hgsInfo.AiCategory = null;
            hgsInfo.AiPriority = null;
            hgsInfo.AiSummary = null;
            hgsInfo.AiRecommendation = null;
            hgsInfo.AiDepartment = null;
            hgsInfo.AiAnalyzedAt = null;

            // Step 3: Save original grievance first
            _context.HgsInfos.Add(hgsInfo);
            await _context.SaveChangesAsync();

            // Step 4: Return saved grievance
            return CreatedAtAction(
                nameof(GetHgsInfoById),
                new { id = hgsInfo.Id },
                hgsInfo
            );
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateHgsInfo(int id, HgsInfo updatedHgsInfo)
        {
            if (id != updatedHgsInfo.Id)
                return BadRequest();

            var existing = await _context.HgsInfos.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = updatedHgsInfo.Name;
            existing.Grievancetypes = updatedHgsInfo.Grievancetypes;
            existing.Room = updatedHgsInfo.Room;
            existing.Course = updatedHgsInfo.Course;
            existing.Mobile = updatedHgsInfo.Mobile;
            existing.Description = updatedHgsInfo.Description;
            existing.UserEmail = updatedHgsInfo.UserEmail;

            await _context.SaveChangesAsync();
            return NoContent();
        }


        [HttpPost("{id:int}/retry-ai")]
        public async Task<IActionResult> RetryAiAnalysis(int id)
        {
            // Temporary: allow this endpoint only during local development.
            // Add proper admin authentication before production deployment.
            if (!_environment.IsDevelopment())
                return NotFound();

            var grievance = await _context.HgsInfos.FindAsync(id);

            if (grievance == null)
                return NotFound(new
                {
                    message = "Grievance not found."
                });

            if (grievance.AiAnalysisStatus != "Failed")
                return BadRequest(new
                {
                    message = "Only failed grievances can be retried."
                });

            // Clear previous AI results
            grievance.AiCategory = null;
            grievance.AiPriority = null;
            grievance.AiSummary = null;
            grievance.AiRecommendation = null;
            grievance.AiDepartment = null;
            grievance.AiAnalyzedAt = null;

            // Add grievance back to background queue
            grievance.AiAnalysisStatus = "Pending";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "AI analysis queued successfully.",
                grievanceId = grievance.Id,
                aiAnalysisStatus = grievance.AiAnalysisStatus
            });
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteHgsInfo(int id)
        {
            var hgsInfo = await _context.HgsInfos.FindAsync(id);
            if (hgsInfo == null)
                return NotFound("HgsInfo not found");

            _context.HgsInfos.Remove(hgsInfo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}