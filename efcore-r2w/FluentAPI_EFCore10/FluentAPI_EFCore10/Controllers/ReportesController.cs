using FluentAPI_EFCore10.Data;
using Microsoft.AspNetCore.Mvc;

namespace FluentAPI_EFCore10.Controllers;

public class ReportesController : Controller
{
    private readonly ApplicationDbContext context;

    public ReportesController(ApplicationDbContext context)
    {
        this.context = context;
    }

    [ActionName("Inscripciones")]
    public IActionResult Index() => View(context.ReporteInscripciones.ToList());
}
