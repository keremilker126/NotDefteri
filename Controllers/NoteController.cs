using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using NotDefteri.Data;
using NotDefteri.Models;

namespace NotDefteri.Controllers;


public class NoteController : Controller
{

    private readonly ILogger<NoteController> _logger;

    private readonly ApplicationDbContext _context;

    public NoteController(ILogger<NoteController> logger, ApplicationDbContext context)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<IActionResult> Index()
    {
        var notes = await _context.Notes.ToListAsync();
        return View(notes);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(Note note)
    {
        if (note == null)
        {
            return NotFound();
        }

        await _context.Notes.AddAsync(note);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Sil(int id)
    {
        var silinecek = await _context.Notes.FindAsync(id);
        if (silinecek == null)
        {
            return NotFound();
        }
        _context.Notes.Remove(silinecek);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");

    }
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var duzenlenecek = await _context.Notes.FindAsync(id);
        if (duzenlenecek == null)
        {
            return NotFound();
        }
        
        
        return View(duzenlenecek);

    }

    [HttpPost]

    public async Task<IActionResult> Duzenle(Note gelenNote)
    {
        if (gelenNote == null)
        {
            return NotFound();
        }
        _context.Notes.Update(gelenNote);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");

    }



}
