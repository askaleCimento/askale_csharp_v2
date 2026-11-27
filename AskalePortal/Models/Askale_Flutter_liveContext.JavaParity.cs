using Microsoft.EntityFrameworkCore;

namespace AskalePortal.API.Models;

public partial class Askale_Flutter_liveContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActiveProcess>()
            .Property(entity => entity.GuncelSnlmt)
            .HasDefaultValue(0d)
            .HasColumnName("guncelSnlmt");
    }
}
