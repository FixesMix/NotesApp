using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApp.DTO.Journal;
using NotesApp.DTO.Notes;
using NotesApp.Provider.Interfaces;


namespace NotesApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class JournalController : ControllerBase 
    {
        private readonly IJournalService _journalService;

        public JournalController(IJournalService journalService)
        {
            _journalService = journalService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JournalDTO>>> getEntries() 
        {
            var display = await _journalService.getEntries();
            return Ok(display);
        }

        [HttpPut("{key}")]
        public async Task<IActionResult> editEntry(int key, [FromBody] EditJournalDTO dto)
        {
            var result = await _journalService.editEntry(key, dto);
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> makeEntry([FromBody] CreateJournalDTO dto)
        {
            var result = await _journalService.makeEntry(dto);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> deleteEntry(int key) => Ok(await _journalService.deleteEntry(key));
    }
}
