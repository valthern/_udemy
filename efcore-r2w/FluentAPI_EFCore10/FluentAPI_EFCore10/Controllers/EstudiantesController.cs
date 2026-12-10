using FluentAPI_EFCore10.Data;
using FluentAPI_EFCore10.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FluentAPI_EFCore10.Controllers;

public class EstudiantesController : Controller
{
    private readonly ApplicationDbContext context;

    public EstudiantesController(ApplicationDbContext context) => this.context = context;

    public async Task<IActionResult> Index(string busqueda)
    {
        var estudiantes = context.Estudiantes.AsQueryable();

        if (!string.IsNullOrEmpty(busqueda))
            estudiantes = estudiantes.Where(e => e.Nombre.Contains(busqueda) || e.Email.Contains(busqueda));

        return View(await estudiantes
            .OrderBy(e => e.Nombre)
            .AsNoTracking()
            .ToListAsync());
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Estudiante estudiante)
    {
        if (ModelState.IsValid)
        {
            context.Add(estudiante);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(estudiante);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var estudiante = await context.Estudiantes.FindAsync(id);
        if (estudiante is null) return NotFound();

        return View(estudiante);
    }

    public async Task<IActionResult> Edit(int id, Estudiante estudiante)
    {
        if(id !=estudiante.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(estudiante);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.Estudiantes.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(estudiante);
    }
}