namespace MyChatApp.API.DTO
{
    public class UpdateProfileDto
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public DateTime? BirthDate { get; set; }
      
        public string? PhotoUrl { get; set; }
    }
}
