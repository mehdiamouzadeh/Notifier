using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using Notifier.Features.Email.Models;
using Notifier.Features.Sms.Models;

namespace Notifier.Features.Email;

public class EmailDbContext : DbContext
{
    public EmailDbContext(DbContextOptions<EmailDbContext> dbContextOptions) : base(dbContextOptions)
    {

    }
    public DbSet<EmailTrace> EmailTraces { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<EmailTrace>().ToCollection("email_traces");
    }
}
