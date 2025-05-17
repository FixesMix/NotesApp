namespace NotesApp.Provider.Interfaces
{
    public interface INoteTaker
    {
        void CreateNote(string title, string text); //save each note entry in a list for easy location/recall
        void DeleteNote(int key); 
    }
}
