using NotesApp.DTO.Journal;
using NotesApp.Model;

namespace NotesApp.Provider.Interfaces
{
    public interface IJournalService
    {
        public Task<IEnumerable<JournalDTO>> getEntries();
        public Task<Journal> makeEntry(CreateJournalDTO dto);
        public Task<Journal> editEntry(int key, EditJournalDTO dto);
        public Task<Journal> deleteEntry(int key);

    }
}
