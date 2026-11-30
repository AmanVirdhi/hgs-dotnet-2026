namespace HgsApi.Models
{
    public class HgsInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Grievancetypes { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        // AI Analysis Properties
        public string? AiCategory { get; set; }
        public string? AiPriority { get; set; }
        public string? AiSummary { get; set; }
        public string? AiRecommendation { get; set; }
        public string? AiDepartment { get; set; }
        public string AiAnalysisStatus { get; set; } = "NotStarted";
        public DateTime? AiAnalyzedAt { get; set; }
    }
}
