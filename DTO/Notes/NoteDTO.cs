namespace NotesApp.DTO.Notes
{
    public class NoteDTO
    {
        public bool isPinned { get; set; }
        public DateTime createdAt { get; set; }
        public string noteTitle { get; set; }
        public string noteText { get; set; }
        public DateTime updatedAt { get; set; }
        public bool hasStickers { get; set; }


    }
}
