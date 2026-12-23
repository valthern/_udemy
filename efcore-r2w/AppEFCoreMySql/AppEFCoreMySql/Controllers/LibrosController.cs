using AppEFCoreMySql.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppEFCoreMySql.Controllers;

public class LibrosController : Controller
{
    private readonly ApplicationDbContext context;

    public LibrosController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index() => View(await context.Libros.ToListAsync());
}
