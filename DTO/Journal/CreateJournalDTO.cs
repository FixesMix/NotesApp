namespace NotesApp.DTO.Journal
{
    public class CreateJournalDTO
    {
        public string journalTitle { get; set; }
        public string mood { get; set; }
        public string formattedContent { get; set; }
        public bool hasEmbeds { get; set; }
        public bool hasStickers { get; set; }

    }
}
