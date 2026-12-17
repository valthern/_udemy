using FluentAPI_EFCore10.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FluentAPI_EFCore10.Controllers;

public class ReportesController : Controller
{
    private readonly ApplicationDbContext context;

    public ReportesController(ApplicationDbContext context)
    {
        this.context = context;
    }

    // Stored Procedure: sp_ReporteInscripciones
    [ActionName("Inscripciones")]
    public IActionResult Index() => View(context.ReporteInscripciones.ToList());

    // Stored Procedure con parámetros: sp_ObtenerCursosPorDuracion
    [ActionName("CursosPorDuracion")]
    public IActionResult CursosPorDuracion(int? horas)
    {
        // Se predeterminaron 30 horas.
        int minimo = horas ?? 30;

        var resultados = context.CursosPorDuracion
            
            .FromSqlInterpolated($"EXEC sp_ObtenerCursosPorDuracion @MinimoHoras = {minimo}")
            .ToList();

        ViewBag.HorasMinimas = minimo;

        return View(resultados);
    }
}
