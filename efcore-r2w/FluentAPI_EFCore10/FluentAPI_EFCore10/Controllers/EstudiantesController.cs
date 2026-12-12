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

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var estudiante = await context.Estudiantes
            .Include(e => e.PerfilAcademico)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante is null) return NotFound();

        return View(estudiante);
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

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Estudiante estudiante)
    {
        if (id != estudiante.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                // Detached.
                System.Diagnostics.Debug.WriteLine($"Estado antes de modificar: {context.Entry(estudiante).State}");
                context.Update(estudiante);
                // Modified.
                System.Diagnostics.Debug.WriteLine($"Estado después de modificar: {context.Entry(estudiante).State}");
                await context.SaveChangesAsync();
                // Unchanged.
                System.Diagnostics.Debug.WriteLine($"Estado antes de modificar: {context.Entry(estudiante).State}");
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

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var estudiante = await context.Estudiantes
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante is null) return NotFound();

        return View(estudiante);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estudiante = await context.Estudiantes
            .FindAsync(id);

        if (estudiante is not null)
        {
            context.Estudiantes.Remove(estudiante);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Deferred Execution
    public async Task<IActionResult> EjecucionDiferida(string busqueda)
    {
        var consulta = context.Estudiantes
            .Where(e => e.Edad > 20)
            .OrderBy(e => e.Nombre);

        Console.WriteLine("La consulta fue construída sin ejecutar.");

        var lista = await consulta.ToListAsync();

        Console.WriteLine($"Se ejecutó la consulta y se obtuvieron {lista.Count} registros.");

        return View(lista);
    }

    // IEnumerable<T>
    public async Task<IActionResult> IEnumerableEjemplo(string busqueda)
    {
        var query = context.Estudiantes
            .Where(e => e.Edad >= 18);

        IEnumerable<Estudiante> lista = await query.ToListAsync();

        var mayoresDe30 = lista.Where(e => e.Edad > 30).ToList();

        Console.WriteLine($"Total en BD: {lista.Count()} - Mayores de 30: {mayoresDe30.Count()}");

        return View(mayoresDe30);
    }

    // IQueryable<T>
    public async Task<IActionResult> IQueryableEjemplo(string? busqueda, int? edadMinima)
    {
        IQueryable<Estudiante> consulta = context.Estudiantes;

        if (!string.IsNullOrWhiteSpace(busqueda))
            consulta = consulta.Where(e => e.Nombre.Contains(busqueda));

        if (edadMinima.HasValue)
            consulta = consulta.Where(e => e.Edad >= edadMinima.Value);

        var resultado = await consulta
            .OrderBy(e => e.Nombre)
            .ToListAsync();

        return View(resultado);
    }
}