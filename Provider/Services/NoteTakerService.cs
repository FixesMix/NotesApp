using NotesApp.Provider.Interfaces;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using Humanizer;
using NotesApp.DTO.Notes;


namespace NotesApp.Provider.Services
{
    public class NoteTakerService : INoteTakerService 
    {
        private readonly ILogger _logger;
        private readonly ApplicationDBContext _entries; 


        public NoteTakerService(ILogger<NoteTakerService> logger, ApplicationDBContext entries)
        {
            _logger = logger;
            _entries = entries;
        }

        public async Task<IEnumerable<NoteDTO>> getEntries()
        {
            return await _entries.Notes
                .Select(n => new NoteDTO
            {
                noteTitle = n.noteTitle,
                noteText = n.noteText,
                createdAt = n.createdAt,
                updatedAt = n.updatedAt,
                hasStickers = n.hasStickers,
                isPinned = n.isPinned
            })
            .ToListAsync();
        }

        public async Task<Note> makeEntry(CreateNoteDTO dto)
        {
            var entry = new Note
            {
                noteTitle = dto.noteTitle,
                noteText = dto.noteText,
                isPinned = dto.isPinned,
                hasStickers= dto.hasStickers,

                createdAt = DateTime.UtcNow,
                updatedAt = DateTime.UtcNow
            };

            _entries.Notes.Add(entry); //add and remove are not asynchronous methods
            await _entries.SaveChangesAsync();

            return entry;
        }

        public async Task<Note> deleteEntry(int key)
        {
            var selectedEntry = await _entries.Notes.FindAsync(key);
            _entries.Notes.Remove(selectedEntry); //add and remove are not asynchronous methods

            await _entries.SaveChangesAsync();
            return selectedEntry;
        }

        public async Task<Note> editEntry(int key, EditNoteDTO dto)
        {
           var toEdit = await _entries.Notes.FindAsync(key);

            toEdit.noteTitle = dto.noteTitle;
            toEdit.noteText = dto.noteText;
            toEdit.hasStickers = dto.hasStickers;
            toEdit.updatedAt = DateTime.UtcNow;

            await _entries.SaveChangesAsync();
            return toEdit;
        }


        
    }

   
}
