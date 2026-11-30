
using Microsoft.EntityFrameworkCore;
using HgsApi.Data;
using HgsApi.Models.DTOs;
using HgsApi.Services;

namespace HgsApi.BackgroundServices
{
    public class GrievanceAnalysisWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GrievanceAnalysisWorker> _logger;

        public GrievanceAnalysisWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<GrievanceAnalysisWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Grievance Analysis Worker started.");

            using var timer = new PeriodicTimer(
                TimeSpan.FromSeconds(10));

            try
            {
                // Check immediately, then every 10 seconds.
                do
                {
                    await ProcessPendingGrievancesAsync(stoppingToken);

                } while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                // Application is shutting down.
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Grievance Analysis Worker stopped unexpectedly.");
                throw;
            }
        }

        private async Task ProcessPendingGrievancesAsync(
            CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApiDbContext>();

            var aiService = scope.ServiceProvider
                .GetRequiredService<IAiService>();

            var pendingGrievances = await context.HgsInfos
                .Where(g => g.AiAnalysisStatus == "Pending")
                .OrderBy(g => g.Id)
                .Take(5)
                .ToListAsync(stoppingToken);

            foreach (var grievance in pendingGrievances)
            {
                stoppingToken.ThrowIfCancellationRequested();

                try
                {
                    // Mark as processing before calling Gemini.
                    grievance.AiAnalysisStatus = "Processing";
                    await context.SaveChangesAsync(stoppingToken);

                    var request = new AiRequestDto
                    {
                        Description = grievance.Description,
                        GrievanceType = grievance.Grievancetypes
                    };

                    var result = await aiService.AnalyzeGrievanceAsync(
                        request,
                        stoppingToken);

                    // Save AI analysis in the same grievance record.
                    grievance.AiCategory = result.Category;
                    grievance.AiPriority = result.Priority;
                    grievance.AiSummary = result.Summary;
                    grievance.AiRecommendation =
                        result.RecommendedSolution;
                    grievance.AiDepartment =
                        result.RecommendedDepartment;

                    grievance.AiAnalysisStatus = "Completed";
                    grievance.AiAnalyzedAt = DateTime.UtcNow;

                    await context.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation(
                        "AI analysis completed for grievance {GrievanceId}.",
                        grievance.Id);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "AI analysis failed for grievance {GrievanceId}. Full error: {Error}",
                        grievance.Id,
                        ex.ToString()
                    );

                    grievance.AiAnalysisStatus = "Failed";

                    try
                    {
                        await context.SaveChangesAsync(stoppingToken);
                    }
                    catch (Exception dbEx)
                    {
                        _logger.LogError(
                            dbEx,
                            "Could not save Failed status for grievance {GrievanceId}.",
                            grievance.Id
                        );
                    }
                }
            }
        }
    }
}
