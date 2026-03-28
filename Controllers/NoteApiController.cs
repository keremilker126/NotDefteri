using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotDefteri.Data;
using NotDefteri.Models;

[ApiController]
[Route("api/Note")]
public class NoteApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NoteApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/note
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetNotes()
    {
        var notes = await _context.Notes
            .Select(n => new NoteDto
            {
                Id = n.Id,
                Baslik = n.Baslik,
                Icerik = n.Icerik,
                Tarih = n.Tarih
            }).ToListAsync();

        return Ok(notes);
    }

    // GET: api/note/5
    [HttpGet("{id}")]
    public async Task<ActionResult<NoteDto>> GetNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        return new NoteDto
        {
            Id = note.Id,
            Baslik = note.Baslik,
            Icerik = note.Icerik,
            Tarih = note.Tarih
        };
    }

    // POST: api/note
    [HttpPost]
    public async Task<ActionResult<NoteDto>> PostNote(NoteEkleDto dto)
    {
        var note = new Note
        {
            Baslik = dto.Baslik,
            Icerik = dto.Icerik,
            Tarih = dto.Tarih
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, new NoteDto
        {
            Id = note.Id,
            Baslik = note.Baslik,
            Icerik = note.Icerik,
            Tarih = note.Tarih
        });
    }

    // PUT: api/note/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutNote(int id, NoteDuzenleDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        note.Baslik = dto.Baslik;
        note.Icerik = dto.Icerik;
        note.Tarih = dto.Tarih;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/note/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
