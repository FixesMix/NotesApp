using NotesApp.Provider.Interfaces;

namespace NotesApp.Provider.Services
{
    public class NoteTaker : INoteTaker
    {
        private readonly ILogger _logger;
        private readonly List<Note> _entries = new(); //will be saved to this dictionary


        public NoteTaker(ILogger<NoteTaker> logger, List<Note> entries)
        {
            _logger = logger;
            _entries = entries;
        }

        public void CreateNote(string title, string text)
        {
            var noteEntry = new Note
            {
                createdAt = DateTime.Now,
                noteTitle = title,
                noteText = text,
                isPinned = false
            };  int noteCount = _entries.Count;

            _logger.LogInformation($"Note created: {noteCount}. {title}");
            _entries.Add(noteEntry);
            return;
        }

        public void DeleteNote(int key)
        {
            //_entries.Remove();

            _logger.LogInformation($"Note deleted with ID: {key}");
            return;
        }

    }

   
}
