using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RelacionesConEFCore.Data;
using RelacionesConEFCore.Models.Entities;

namespace RelacionesConEFCore.Controllers;

public class EtiquetasController : Controller
{
    private readonly ApplicationDbContext context;

    public EtiquetasController(ApplicationDbContext context) => this.context = context;

    public string Mensaje
    {
        get => TempData["Mensaje"] as string;
        set => TempData["Mensaje"] = value;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var etiquetas = await context.Etiquetas
            .Include(e => e.Articulos)
            .ToListAsync();

        return View(etiquetas);
    }

    public async Task<IActionResult> Detalle(int? id)
    {
        if (id is null) return NotFound();

        var etiqueta = await context.Etiquetas
            .Include(e => e.Articulos)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (etiqueta is null) return NotFound();

        return View(etiqueta);
    }

    public IActionResult Crear() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear([Bind("Id, Nombre")] Etiqueta etiqueta)
    {
        if (ModelState.IsValid)
        {
            context.Add(etiqueta);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(etiqueta);
    }

    public async Task<IActionResult> Editar(int? id)
    {
        if (id is null) return NotFound();

        var etiqueta = await context.Etiquetas.FindAsync(id);
        if (etiqueta is null) return NotFound();

        return View(etiqueta);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, [Bind("Id, Nombre")] Etiqueta etiqueta)
    {
        if (id != etiqueta.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(etiqueta);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.Etiquetas.Any(e => e.Id == etiqueta.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(etiqueta);
    }

    public async Task<IActionResult> Borrar(int? id)
    {
        if (id is null) return NotFound();

        var etiqueta = await context.Etiquetas.FirstOrDefaultAsync(e => e.Id == id);
        if (etiqueta is null) return NotFound();

        return View(etiqueta);
    }

    [HttpPost, ActionName("Borrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarConfirmar(int id)
    {
        var etiqueta = await context.Etiquetas.FindAsync(id);

        if (etiqueta is not null)
        {
            context.Etiquetas.Remove(etiqueta);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    public IActionResult CrearMultiple() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearMultiple(string nombresEtiquetas)
    {
        if (nombresEtiquetas is null || !nombresEtiquetas.Any())
        {
            ModelState.AddModelError("", "Debes ingresar al menos una etiqueta.");
            return View();
        }

        var etiquetasSeparadas = nombresEtiquetas
            .Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(e => e.Trim())
            .Where(e => !string.IsNullOrWhiteSpace(e))
            // Para que no se repitan las mismas etiquetas.
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var nuevasEtiquetas = etiquetasSeparadas
            .Select(n => new Etiqueta { Nombre = n })
            .ToList();

        context.Etiquetas.AddRange(nuevasEtiquetas);
        await context.SaveChangesAsync();

        Mensaje = $"{nuevasEtiquetas.Count} etiquetas fueron agregadas correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> BorrarMultiple()
    {
        var etiquetas = await context.Etiquetas
            .Include(e => e.Articulos)
            .ToListAsync();

        return View(etiquetas);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarMultiple(int[] idsSeleccionados)
    {
        if (idsSeleccionados is null || !idsSeleccionados.Any())
        {
            ModelState.AddModelError("", "Debes seleccionar al menos una etiqueta.");
            return View();
        }

        var etiquetasAEliminar = await context.Etiquetas
            .Where(e => idsSeleccionados.Contains(e.Id))
            .ToListAsync();

        context.Etiquetas.RemoveRange(etiquetasAEliminar);
        await context.SaveChangesAsync();

        Mensaje = $"{etiquetasAEliminar.Count} etiquetas fueron eliminadas correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> BorrarEtiquetasNull()
    {
        // Eliminación directa desde SQL
        var filasEliminadas = await context.Etiquetas
            .Where(e => e.Nombre.IsNullOrEmpty())
            .ExecuteDeleteAsync();

        ViewBag.Resultado = $"{filasEliminadas} etiquetas fueron eliminadas.";
        return View();
    }
}
