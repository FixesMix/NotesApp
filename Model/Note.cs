namespace NotesApp
{
    public class Note
    {
        public int Id { get; set; }
        public string noteTitle {  get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string noteText { get; set; }
        public bool isPinned { get; set; }

    }
    public class User
    {
        public string BadgeNumber { get; set; }
        public string Name { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string Role { get; set; }
        public bool isAdmin { get; set; }
    }
}
