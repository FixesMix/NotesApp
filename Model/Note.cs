namespace NotesApp
{
    public class Note
    {
        public int Id { get; set; }
        public string noteTitle {  get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string noteText { get; set; }
        public bool hasStickers { get; set; }

        public bool isPinned { get; set; }

    }
    
}
