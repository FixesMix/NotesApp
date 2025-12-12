using Microsoft.AspNetCore.Http;
using NotesApp.Provider;
using Microsoft.AspNetCore.Mvc;
using NotesApp.Provider.Interfaces;
using NotesApp.DTO.Notes;
using Microsoft.AspNetCore.Authorization;

namespace NotesApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly ILogger<NoteController> _logger;
        private readonly INoteTakerService _noteTaker;

        public NoteController(ILogger<NoteController> logger, INoteTakerService noteTaker)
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

        [HttpPut("{key}")]
        public async Task<IActionResult> editEntry(int key, [FromBody] EditNoteDTO dto)
        {
           var result = await _noteTaker.editEntry(key, dto);
           return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> deleteEntry(int key) => Ok(await _noteTaker.deleteEntry(key));


    }
}
