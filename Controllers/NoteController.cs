using Microsoft.AspNetCore.Http;
using NotesApp.Provider;
using Microsoft.AspNetCore.Mvc;
using NotesApp.Provider.Interfaces;
using NotesApp.DTO.Notes;

namespace NotesApp.Controllers
{  
    [ApiController]
    [Route("[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly ILogger<NoteController> _logger;
        private readonly INoteTaker _noteTaker;

        public NoteController(ILogger<NoteController> logger, INoteTaker noteTaker)
        {
            _logger = logger;
            _noteTaker = noteTaker;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoteDTO>>> getEntries()
        {
            var display = await _noteTaker.getEntries();
            return Ok(display);
        } 

        [HttpPost]
        public async Task<IActionResult> makeEntry([FromBody] CreateNoteDTO dto)
        {
            var result = await _noteTaker.makeEntry(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> editEntry([FromBody]int key, EditNoteDTO dto)
        {
           var result = await _noteTaker.editEntry(key, dto);
           return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> deleteEntry(int key) => Ok(await _noteTaker.deleteEntry(key));


    }
}
