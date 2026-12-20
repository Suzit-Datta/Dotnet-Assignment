namespace CampusCafe.DTOs.Cafe
{
    public class CafeResponseDto
    {
        public Guid Id { get; set; }
        public string CafeName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public Guid? ApprovedByAdminId { get; set; }

    }
}
