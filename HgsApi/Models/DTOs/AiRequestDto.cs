
using System.ComponentModel.DataAnnotations;

namespace HgsApi.Models.DTOs
{
    public class AiRequestDto
    {
        [Required]
        public string Description { get; set; } = string.Empty;

        public string GrievanceType { get; set; } = string.Empty;
    }
}
