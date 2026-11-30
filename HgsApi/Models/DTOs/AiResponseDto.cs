
namespace HgsApi.Models.DTOs
{
    public class AiResponseDto
    {
        public string Category { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string RecommendedSolution { get; set; } = string.Empty;

        public string RecommendedDepartment { get; set; } = string.Empty;
    }
}
