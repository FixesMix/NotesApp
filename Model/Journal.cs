namespace NotesApp.Model
{
    public class Journal
    {
        public int Id { get; set; }
        public string journalTitle { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string mood {  get; set; }
        public bool hasEmbeds { get; set; }
        public bool hasStickers { get; set; }

        public string formattedContent { get; set; }
    }
}
