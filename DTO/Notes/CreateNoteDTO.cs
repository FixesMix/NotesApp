namespace NotesApp.DTO.Notes
{
    public class CreateNoteDTO //A DTO protects data from being messed with. Sometimes users shouldn't touch certain values, like an ID that autoincrements. 
    {//DTOs omits sensitive information in outputs, and only allows certain information to be altered in inputs.
     //DTOs avoid tightly coupling my API to the DB
     //DTO keeps request formats stable even through model changes
     //DTO prevents over posting and under posting
     //Best practice to use DTO instead of models in Controllers. Models are used internally in Services and EF Core
        public bool isPinned { get; set; }
        public string noteTitle { get; set; }
        public string noteText { get; set; }
        public bool hasStickers { get; set; }

    }
}
