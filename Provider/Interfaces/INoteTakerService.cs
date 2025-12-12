using NotesApp.DTO.Notes;

namespace NotesApp.Provider.Interfaces
{
    public interface INoteTakerService
    {
        public Task<IEnumerable<NoteDTO>> getEntries();
        public Task <Note> makeEntry(CreateNoteDTO dto); 
        public Task<Note> editEntry(int key, EditNoteDTO dto);
        public Task<Note> deleteEntry(int key);

    }
}
