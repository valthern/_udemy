using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RelacionesConEFCore.Data;
using RelacionesConEFCore.DTOs;
using RelacionesConEFCore.Models.Entities;
using System.Text;

namespace RelacionesConEFCore.Controllers;

public class ArticulosController : Controller
{
    private readonly ApplicationDbContext context;

    public ArticulosController(ApplicationDbContext context) => this.context = context;

    // Carga Diligente (Eager Loading con Include y ThenInclude). Carga datos relacionados en una sola consulta
    // desde la base de datos (o la fuente subyacente de los mismos).
    public async Task<IActionResult> Index()
    {
        var articulos = await context.Articulos
            .Include(a => a.Categoria) // Relación 1:N
            .Include(a => a.Etiquetas) // Relación N:N
            .Include(a => a.Comentarios) // Relación 1:N
            .ToListAsync();

        return View(articulos);
    }

    public async Task<IActionResult> IndexEagerLoading()
    {
        var articulos = await context.Articulos
            .Include(a => a.Categoria) // Relación 1:N
            .Include(a => a.Comentarios) // Relación 1:N
                .ThenInclude(c => c.Usuario) // Relación 1:N
            .OrderByDescending(a => a.Id)
            .ToListAsync();

        return View(articulos);
    }

    public IActionResult Crear()
    {
        ViewBag.Categorias = context.Categorias.ToList();
        ViewBag.Etiquetas = context.Etiquetas.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Articulo articulo, int[] etiquetasSeleccionadas)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = context.Categorias.ToList();
            ViewBag.Etiquetas = context.Etiquetas.ToList();
            return View(articulo);
        }

        if (etiquetasSeleccionadas is not null && etiquetasSeleccionadas.Any())
        {
            articulo.Etiquetas = new List<Etiqueta>();
            foreach (var id in etiquetasSeleccionadas)
            {
                var etiqueta = await context.Etiquetas.FindAsync(id);
                if (etiqueta is not null)
                    articulo.Etiquetas.Add(etiqueta);
            }
        }

        context.Add(articulo);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int? id)
    {
        if (id is null) return NotFound();

        var articulo = await context.Articulos
            .Include(a => a.Categoria) //1:N
            .Include(a => a.Etiquetas) //N:N
            .Include(a => a.Comentarios) //1:N
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is null) return NotFound();

        return View(articulo);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int? id)
    {
        if (id is null) return NotFound();

        var articulo = await context.Articulos
            .Include(a => a.Etiquetas) //N:N
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is null) return NotFound();

        ViewBag.Categorias = context.Categorias.ToList();
        ViewBag.Etiquetas = context.Etiquetas.ToList();

        return View(articulo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Articulo articulo, int[] etiquetasSeleccionadas)
    {
        if (id != articulo.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var articuloExistente = await context.Articulos
                    .Include(a => a.Etiquetas)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (articuloExistente is null) return NotFound();

                articuloExistente.Titulo = articulo.Titulo;
                articuloExistente.Contenido = articulo.Contenido;
                articuloExistente.CategoriaId = articulo.CategoriaId;

                if (etiquetasSeleccionadas is not null)
                {
                    articuloExistente.Etiquetas.Clear();

                    foreach (var eid in etiquetasSeleccionadas)
                    {
                        var etiqueta = await context.Etiquetas.FindAsync(eid);
                        if (etiqueta is not null)
                            articuloExistente.Etiquetas.Add(etiqueta);
                    }
                }

                context.Update(articuloExistente);
                await context.SaveChangesAsync();
            }
            catch (Exception)
            {
                if (!context.Articulos.Any(a => a.Id == articulo.Id))
                    return NotFound();
                else throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(articulo);
    }

    [HttpGet]
    public async Task<IActionResult> Borrar(int? id)
    {
        if (id is null) return NotFound();

        var articulo = await context.Articulos
            .Include(a => a.Categoria)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is null) return NotFound();

        return View(articulo);
    }

    [HttpPost, ActionName("Borrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarConfirmado(int? id)
    {
        var articulo = await context.Articulos
            .Include(a => a.Comentarios) //1:N
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is not null)
        {
            if (articulo.Comentarios is not null)
            {
                context.Comentarios.RemoveRange(articulo.Comentarios);
                context.Articulos.Remove(articulo);
                await context.SaveChangesAsync();
            }
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ArticuloPorCategoria(int? categoriaId)
    {
        var articulos = context.Articulos
            .Include(a => a.Categoria) //1:N
            .Include(a => a.Etiquetas) //N:N
            .AsQueryable();

        if (categoriaId.HasValue)
            articulos = articulos.Where(a => a.CategoriaId == categoriaId.Value);

        ViewBag.Categorias = new SelectList(context.Categorias, "Id", "Nombre", categoriaId);

        return View(await articulos.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> ArticulosOrdenamiento()
    {
        var articulos = context.Articulos
            .Include(a => a.Categoria) //1:N
            .Include(a => a.Etiquetas) //N:N
            .OrderBy(a => a.Categoria.Nombre)
            .ThenBy(a => a.Titulo)
            .ToList();

        return View(articulos);
    }

    public async Task<IActionResult> Resumen()
    {
        var resumen = await context.Articulos
            .Select(a => new ArticuloResumenDTO
            {
                Titulo = a.Titulo,
                Categoria = a.Categoria.Nombre,
                TotalComentarios = a.Comentarios.Count()
            }).ToListAsync();

        return View(resumen);
    }

    public async Task<IActionResult> Busqueda(string busqueda)
    {
        var query = context.Articulos
            .Include(a => a.Categoria)
            .Include(a => a.Etiquetas)
            .AsQueryable();

        if (!string.IsNullOrEmpty(busqueda))
            query = query.Where(a => a.Titulo.Contains(busqueda));
        //query = query.Where(a => a.Titulo.StartsWith(busqueda));
        //query = query.Where(a => a.Titulo.EndsWith(busqueda));

        var articulos = await query.ToListAsync();
        // para que recuerde el texto en la vista.
        ViewBag.Busqueda = busqueda;

        return View(articulos);
    }

    public async Task<IActionResult> RecienteSQL()
    {
        var articulos = await context.Articulos
            .FromSqlRaw(@"
                SELECT TOP 5 a.*
                FROM blog.Articulos a
                INNER JOIN blog.Categorias c
                ON a.CategoriaId = c.Id
                ORDER BY a.Id DESC
            ")
            .Include(a => a.Categoria)
            .ToListAsync();

        return View(articulos);
    }

    public async Task<IActionResult> PorCategoriaSQL(int categoriaId)
    {
        var articulos = await context.Articulos
            .FromSqlInterpolated(@$"
                SELECT *
                FROM blog.Articulos
                WHERE blog.Articulos.CategoriaId = {categoriaId}
                --ORDER BY blog.Articulos.Id DESC
            ")
            .Include(a => a.Categoria)
            .OrderByDescending(a => a.Id)
            .ToListAsync();

        return View(articulos);
    }

    public async Task<IActionResult> CantidadArticulosSQL()
    {
        int total = await context.Database
            .SqlQuery<int>($"SELECT COUNT(*) FROM blog.Articulos")
            .SingleAsync();

        ViewBag.TotalArticulos = total;
        return View(total);
    }

    public async Task<IActionResult> RankingArticulosSQL()
    {
        // Debido a que el método .SqlQuery<T>() admite sólo objetos de tipo "FormattableString" se puede resolver
        // este inconveniente de la forma en que se usen las líneas comentadas, o bien, como se deja operando
        // actualmente.
        // Además, en la consulta cruda SQL se renombraron los nombres de las columnas devueltas para que coincidan
        // con los campos del DTO de ArticuloRankingDTO.

        //FormattableString sql = $@"
        var sql = $@"
            SELECT 
                a.Id AS ArticuloId, 
                a.Titulo, 
                COUNT(c.Id) AS ComentariosCount
            FROM blog.Articulos a
            LEFT JOIN blog.Comentarios c 
            ON c.ArticuloId = a.Id
            GROUP BY a.Id, a.Titulo
            ORDER BY ComentariosCount DESC";

        var ranking = await context.Database
            //.SqlQuery<ArticuloRankingDTO>(sql)
            .SqlQuery<ArticuloRankingDTO>($"{sql}")
            .ToListAsync();

        return View(ranking);
    }

    public async Task<IActionResult> ConComentarios()
    {
        //var query = from a in context.Articulos
        //            join c in context.Comentarios
        //            on a.Id equals c.ArticuloId into grupoComentarios
        //            // Esto genera el LEFT JOIN
        //            from comentario in grupoComentarios.DefaultIfEmpty()
        //            select new
        //            {
        //                Articulo = a.Titulo,
        //                Comentario = comentario != null ? comentario.Texto : "(Sin comentarios)"
        //            };

        //var resultado = await query.ToListAsync();
        //return View(resultado);

        // LEFT JOIN equivalente a la consulta anteriormente comentada
        var articulosConComentarios = await context.Articulos
            .GroupJoin(context.Comentarios,
            a => a.Id,
            c => c.ArticuloId,
            (a, comentarios) => new { a, comentarios })
            .SelectMany(x => x.comentarios.DefaultIfEmpty(),
            (x, comentario) => new
            {
                Articulo = x.a.Titulo,
                Comentario = comentario != null ? comentario.Texto : "(Sin comentarios)"
            })
            .ToListAsync();

        return View(articulosConComentarios);
    }

    public async Task<IActionResult> UsuariosConComentarios()
    {
        var query = from u in context.Usuarios
                    join c in context.Comentarios
                    on u.Id equals c.UsuarioId into grupo
                    // Esto genera el LEFT JOIN
                    from comentario in grupo.DefaultIfEmpty()
                    select new
                    {
                        Usuario = u.Nombre,
                        Comentario = comentario != null ? comentario.Texto : "(Sin comentarios)"
                    };

        var resultado = await query.ToListAsync();
        return View(resultado);
    }

    public async Task<IActionResult> LeftJoinSQL()
    {
        var articulos = await context.Articulos
            .FromSqlRaw(@"
                SELECT
                    a.Id,
                    a.Titulo,
                    a.CategoriaId,
                    a.Contenido
                FROM blog.Articulos a
                LEFT JOIN blog.Comentarios c
                ON a.Id = c.ArticuloId
                ")
            .Include(a => a.Categoria)
            .AsNoTracking()
            .ToListAsync();

        return View(articulos);
    }

    public async Task<IActionResult> LeftJoinDTO()
    {
        FormattableString sql = @$"
            SELECT
                a.Titulo,
                c.Texto AS Comentario,
                u.Nombre AS Usuario
            FROM blog.Articulos a
            LEFT JOIN blog.Comentarios c
            ON a.Id = c.ArticuloId
            LEFT JOIN blog.Usuarios u
            ON c.UsuarioId = u.Id
            ORDER BY a.Id DESC";

        var datos = await context.Database
            .SqlQuery<ArticuloComentarioDTO>(sql)
            .ToListAsync();

        return View(datos);
    }

    public async Task<IActionResult> RightJoinSQL()
    {
        var sql = @"
            SELECT
	            c.Id,
	            c.Texto,
	            a.Titulo AS Articulo
            FROM blog.Articulos a
            RIGHT JOIN blog.Comentarios c
            ON a.Id = c.ArticuloId
            ORDER BY c.Id DESC";

        var datos = await context.Database
            .SqlQuery<ComentarioArticuloDTO>($"{sql}")
            .ToListAsync();

        return View(datos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearConTransaccion()
    {
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // Crear un nuevo artículo
            var articulo = new Articulo
            {
                Titulo = "Novedades en EF Core 10",
                Contenido = "En esta publicación analizamos las nuevas características...",
                CategoriaId = 5
            };

            context.Articulos.Add(articulo);
            await context.SaveChangesAsync();

            // Crear la etiqueta
            var etiquta = new Etiqueta { Nombre = "EF Core 10" };
            context.Etiquetas.Add(etiquta);
            await context.SaveChangesAsync();

            // Crear el comentario asociado
            var comentario = new Comentario
            {
                Texto = "Excelente artículo sobre EF Core 10!",
                ArticuloId = articulo.Id,
                UsuarioId = 8,
                Aprobado = true
            };

            context.Comentarios.Add(comentario);
            await context.SaveChangesAsync();

            // Confirmar la transacción
            await transaction.CommitAsync();

            TempData["Mensaje"] = "Artículo, etiqueta y comentario creados exitosamente.";
            //return RedirectToAction(nameof(Index));
            return RedirectToAction("Index", "Articulos");
        }
        catch (Exception ex)
        {
            // Si algo falla, revertir la transacción
            await transaction.RollbackAsync();
            TempData["Error"] = $"Error en la transacción: {ex.Message}.";
            //return RedirectToAction(nameof(Index));
            return RedirectToAction("Index", "Articulos");
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditarConcurrencia(int? id)
    {
        if (id is null) return NotFound();

        var articulo = await context.Articulos
            .Include(a => a.Etiquetas) //N:N
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is null) return NotFound();

        ViewBag.Categorias = context.Categorias.ToList();
        ViewBag.Etiquetas = context.Etiquetas.ToList();

        return View(articulo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarConcurrencia(int id, [Bind("Id,Titulo,Contenido,CategoriaId,RowVersion")] Articulo articulo, int[] etiquetasSeleccionadas)
    {
        if (id != articulo.Id) return NotFound();

        if (!ModelState.IsValid) return View(articulo);

        try
        {
            context.Update(articulo);
            await context.SaveChangesAsync(); // EF verifica la versión
            TempData["Mensaje"] = "Artículo actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var clientValues = (Articulo)entry.Entity;

            // Recuperamos los valores actuales de la BD
            var databaseEntry = await entry.GetDatabaseValuesAsync();
            if (databaseEntry == null)
            {
                ModelState.AddModelError("", "El artículo fue eliminado por otro usuario.");
            }
            else
            {
                var dbValues = (Articulo)databaseEntry.ToObject();

                ModelState.AddModelError("", "El registro fue modificado por otro usuario después de que comenzaste a editarlo.");
                ModelState.AddModelError("", $"Título actual en BD: {dbValues.Titulo}");
                ModelState.AddModelError("", $"Contenido actual en BD: {dbValues.Contenido}");

                // Actualizamos la RowVersion del cliente para permitir un reintento
                articulo.RowVersion = dbValues.RowVersion;
            }
            return View(articulo);
        }
    }

    // Carga Explícita (Explicit Loading)
    [HttpGet]
    public async Task<IActionResult> DetallesExplicit(int id)
    {
        // Primero cargamos sólo el artículo
        var articulo = await context.Articulos
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is null) return NotFound();

        // Cargamos los comentarios explícitamente, para el caso en que, sólo si son requeridos,
        // se cargan después, evitando así la carga innecesaria de datos.
        await context.Entry(articulo)
            // Para relaciones 1 a muchos, se utiliza Collection
            .Collection(a => a.Comentarios)
            .LoadAsync();

        return View(articulo);
    }

    // Carga Explícita (Explicit Loading)
    [HttpGet]
    public async Task<IActionResult> VerComentarios(int id)
    {
        // Primero cargamos sólo el artículo
        var articulo = await context.Articulos
            .FirstOrDefaultAsync(a => a.Id == id);

        if (articulo is null) return NotFound();

        // Cargamos los comentarios explícitamente, para el caso en que, sólo si son requeridos,
        // se cargan después, evitando así la carga innecesaria de datos.
        await context.Entry(articulo)
            // Para relaciones 1 a muchos, se utiliza Collection
            .Collection(a => a.Comentarios)
            .Query()
            .OrderByDescending(c => c.Id)
            .LoadAsync();

        return View(articulo);
    }

    // Carga Perezosa (Lazy Loading con Include y ThenInclude).
    public async Task<IActionResult> DetallesLazy(int id)
    {
        // Carga un sólo artículo.
        var articulo = await context.Articulos
            .FirstOrDefaultAsync(a => a.Id == id);

        if(articulo is null) return NotFound();

        // No se usa Include ni ThenInclude, ya que la carga de los datos relacionados se realiza de manera perezosa (Lazy Loading)
        return View(articulo);
    }
}
