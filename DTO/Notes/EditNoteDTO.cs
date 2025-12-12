namespace NotesApp.DTO.Notes
{
    public class EditNoteDTO
    {
        public bool isPinned { get; set; }
        public string noteTitle { get; set; }
        public string noteText { get; set; }
        public bool hasStickers { get; set; }

    }
}
