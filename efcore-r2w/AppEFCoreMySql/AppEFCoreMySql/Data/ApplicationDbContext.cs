using Microsoft.EntityFrameworkCore;

namespace AppEFCoreMySql.Data;

public class ApplicationDbContext : DbContext
{
    private readonly DbContextOptions<ApplicationDbContext> options;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
        
    


}
