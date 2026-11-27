using Microsoft.EntityFrameworkCore;

namespace AskalePortal.Data.Models;

public partial class DBDataContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActiveProcess>()
            .Property(entity => entity.guncelSnlmt)
            .HasDefaultValue(0d);
    }
}
