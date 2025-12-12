using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using NotesApp.DTO.Journal;
using NotesApp.Model;
using NotesApp.Provider.Interfaces;

namespace NotesApp.Provider.Services
{
    public class JournalService : IJournalService
    {
        private readonly ApplicationDBContext _journalEntries;
        public JournalService(ApplicationDBContext journalEntries) 
        {
            _journalEntries = journalEntries;
        }
        public async Task<IEnumerable<JournalDTO>> getEntries()
        {
            return await _journalEntries.Journals
                .Select(n => new JournalDTO
                {
                    createdAt = n.createdAt,
                    journalTitle = n.journalTitle,
                    mood = n.mood,
                    formattedContent = n.formattedContent,
                    updatedAt = n.updatedAt,
                    hasEmbeds = n.hasEmbeds,
                    hasStickers = n.hasStickers,
                })
                .ToListAsync();
        }

        public async Task<Journal> makeEntry(CreateJournalDTO dto)
        {
            var entry = new Journal
            {
                journalTitle = dto.journalTitle,
                formattedContent = dto.formattedContent,
                mood = dto.mood,
                hasEmbeds = dto.hasEmbeds,
                hasStickers = dto.hasStickers,

                createdAt = DateTime.UtcNow,
                updatedAt = DateTime.UtcNow
            };



            _journalEntries.Journals.Add(entry); //add and remove are not asynchronous methods
            await _journalEntries.SaveChangesAsync();
            return entry;
        }
 
        public async Task<Journal> editEntry(int key, EditJournalDTO dto)
        {
            var toEdit = await _journalEntries.Journals.FindAsync(key);

            toEdit.journalTitle = dto.journalTitle;
            toEdit.mood = dto.mood;
            toEdit.formattedContent = dto.formattedContent;
            toEdit.hasEmbeds = dto.hasEmbeds;
            toEdit.hasStickers = dto.hasStickers;

            toEdit.updatedAt = DateTime.UtcNow;


            await _journalEntries.SaveChangesAsync();
            return toEdit;
        }

        public async Task<Journal> deleteEntry(int key)
        {
            var selectedEntry = await _journalEntries.Journals.FindAsync(key);
            _journalEntries.Journals.Remove(selectedEntry); //add and remove are not asynchronous methods

            await _journalEntries.SaveChangesAsync();
            return selectedEntry;
        }

    }
}
