namespace NotesApp
{
    public class Note
    {
        public string noteTitle {  get; set; }
        public DateTime createdAt { get; set; }

        public string noteText { get; set; }

        public bool isPinned { get; set; }
    }
}
