using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ShoppingList.Data;

namespace ShoppingList.Migrations;

[DbContext(typeof(ApplicationDbContext))]
public class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        InitialCreate.BuildInitialModel(modelBuilder);
    }
}
