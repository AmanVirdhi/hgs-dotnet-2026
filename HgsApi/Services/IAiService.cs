
using HgsApi.Models.DTOs;

namespace HgsApi.Services
{
    public interface IAiService
    {
        Task<AiResponseDto> AnalyzeGrievanceAsync(
            AiRequestDto request,
            CancellationToken cancellationToken = default
        );
    }
}
