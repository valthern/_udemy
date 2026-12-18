using FluentAPI_EFCore10.Data;
using FluentAPI_EFCore10.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Diagnostics;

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

    //[HttpPost]
    //public async Task<IActionResult> Edit(int id, Estudiante estudiante)
    //{
    //    if (id != estudiante.Id) return NotFound();

    //    if (ModelState.IsValid)
    //    {
    //        try
    //        {
    //            // Detached.
    //            Debug.WriteLine($"Estado antes de modificar: {context.Entry(estudiante).State}");
    //            context.Update(estudiante);
    //            // Modified.
    //            Debug.WriteLine($"Estado después de modificar: {context.Entry(estudiante).State}");
    //            await context.SaveChangesAsync();
    //            // Unchanged.
    //            Debug.WriteLine($"Estado después de salvar: {context.Entry(estudiante).State}");
    //            // Otros estados son: Added, Deleted
    //        }
    //        catch (DbUpdateConcurrencyException)
    //        {
    //            if (!context.Estudiantes.Any(e => e.Id == id))
    //                return NotFound();
    //            else
    //                throw;
    //        }

    //        return RedirectToAction(nameof(Index));
    //    }

    //    return View(estudiante);
    //}

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Estudiante estudiante)
    {
        if (id != estudiante.Id) return NotFound();

        if (ModelState.IsValid)
        {
            Debug.WriteLine($"Estado del modelo antes de marcarla como \"Attach\": {context.Entry(estudiante).State}");
            context.Attach(estudiante);
            Debug.WriteLine($"Estado del modelo después de marcarla como \"Attach\": {context.Entry(estudiante).State}");
            // Al marcar estas propiedades de forma manual como modificadas, son las únicas que serán modificadas, 
            // de otro modo, los nuevos valores serán ignorados.
            context.Entry(estudiante).Property(e => e.Nombre).IsModified =
                context.Entry(estudiante).Property(e => e.Email).IsModified =
                context.Entry(estudiante).Property(e => e.Telefono).IsModified = true;
            Debug.WriteLine($"Estado del modelo después de marcar sus propiedades como \"IsModified\" en 'true': {context.Entry(estudiante).State}");

            await context.SaveChangesAsync();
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

    // El seguimiento de cambios (Change Traker).
    public async Task<IActionResult> ChangeTrackerDemo()
    {
        // Cargamos un estudiante existente.
        var estudiante = await context.Estudiantes.FirstAsync();
        Debug.WriteLine($"Estado inicial: {context.Entry(estudiante).State}");

        // Modificamos una propiedad.
        estudiante.Nombre = "Juan Pérez (Actualizado)";
        Debug.WriteLine($"Después del cambio: {context.Entry(estudiante).State}");

        // Mostramos los valores antiguos y nuevos.
        var entry = context.Entry(estudiante);
        Debug.WriteLine($"Valor original: {entry.OriginalValues["Nombre"]}");
        Debug.WriteLine($"Valor actual: {entry.CurrentValues["Nombre"]}");

        // Guardar los cambios.
        await context.SaveChangesAsync();
        Debug.WriteLine($"Después de guardar: {context.Entry(estudiante).State}");

        return Content("Revisa la ventana de salida para ver el seguimiento de cambios.");
    }

    // El seguimiento de cambios Pt. 2 (Change Traker).
    // Ejemplo con varios estados.
    public async Task<IActionResult> EstadosVariados()
    {
        // Cargamos un estudiante existente.
        var nuevo = new Estudiante
        {
            Nombre = "Nuevo Estudiante",
            Email = "nuevo@mail.com",
            Edad = 18
        };
        var existente = await context.Estudiantes.FirstAsync();

        context.Add(nuevo);
        existente.Nombre = "Editado";
        context.Remove(existente);

        foreach (var entry in context.ChangeTracker.Entries<Estudiante>())
            Debug.WriteLine($"Entidad: {entry.Entity.Nombre}, Estado: {entry.State}");

        return Content("Ver estados en la ventana de salida.");

        //var estudiante = new Estudiante { Id = 1, Nombre = "Carlos Actualizado" };
        //context.Attach(estudiante);
        //context.Entry(estudiante).State = EntityState.Modified;

        //await context.SaveChangesAsync();
    }

    public IActionResult Crear() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Estudiante estudiante)
    {
        if (ModelState.IsValid)
        {
            // Al aprecer no se necesitan colocar las comillas simples para los parámetros de tipo string,
            // ni tampoco para los parámetros de tipo DateTime.
            FormattableString consulta = $@"
                EXECUTE [dbo].[sp_InsertarEstudiante] 
                   @Nombre = {estudiante.Nombre}
                  ,@Email = {estudiante.Email}
                  ,@Edad = {estudiante.Edad}
                  ,@Telefono = {estudiante.Telefono}
                  ,@FechaRegistro = {DateTime.Now}
                ";

            context.Database.ExecuteSqlInterpolated(consulta);

            return RedirectToAction(nameof(Index));
        }

        return View(estudiante);
    }

    public IActionResult Editar(int id)
    {
        var estudiante=context.Estudiantes.Find(id);

        if (estudiante is null) return NotFound();

        return View(estudiante);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Estudiante estudiante)
    {
        if (id != estudiante.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            // Al parecer no se necesitan colocar las comillas simples rodeando a los parámetros de tipo string,
            // ni tampoco para los parámetros de tipo DateTime.
            FormattableString consulta = $@"
                EXECUTE [dbo].[sp_ActualizarEstudiante]
                   @Id = {estudiante.Id}
                  ,@Nombre = {estudiante.Nombre}
                  ,@Email = {estudiante.Email}
                  ,@Edad = {estudiante.Edad}
                  ,@Telefono = {estudiante.Telefono}
                ";

            context.Database.ExecuteSqlInterpolated(consulta);

            return RedirectToAction(nameof(Index));
        }

        return View(estudiante);
    }
}
