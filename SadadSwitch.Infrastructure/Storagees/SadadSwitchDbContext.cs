using Microsoft.EntityFrameworkCore;

namespace SadadSwitch.Infrastructure.Storagees;

public class SadadSwitchDbContext : DbContext
{
    public SadadSwitchDbContext(DbContextOptions<SadadSwitchDbContext> options) : base(options)
    {

    }
}
