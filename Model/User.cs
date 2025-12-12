namespace NotesApp.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Auth0Sub { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public string? Role {  get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
     
    }
}
