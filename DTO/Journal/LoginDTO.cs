using System.ComponentModel.DataAnnotations;

namespace NotesApp.DTO.Journal
{
    public class LoginDTO
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
