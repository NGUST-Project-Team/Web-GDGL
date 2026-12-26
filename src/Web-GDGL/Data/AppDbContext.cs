using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Web_GDGL.Models;

namespace Web_GDGL.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskAssignment> Assignments => Set<TaskAssignment>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Avatar> Avatars => Set<Avatar>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(e =>
        {
            e.Property(u => u.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        });

        builder.Entity<TaskItem>(e =>
        {
            e.ToTable("tasks");
            e.HasKey(t => t.Id);
            e.Property(t => t.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(t => t.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            e.Property(t => t.Description).HasColumnName("description");
            e.Property(t => t.Complete).HasColumnName("complete").HasDefaultValue(false);
            e.Property(t => t.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(t => t.CreatedAt).HasDatabaseName("ix_tasks_created_at").IsDescending();
        });

        builder.Entity<TaskAssignment>(e =>
        {
            e.ToTable("assign");
            e.HasKey(a => new { a.TaskId, a.UserId });
            e.Property(a => a.TaskId).HasColumnName("task_id");
            e.Property(a => a.UserId).HasColumnName("user_id");
            e.Property(a => a.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne<TaskItem>().WithMany().HasForeignKey(a => a.TaskId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Report>(e =>
        {
            e.ToTable("reports");
            e.HasKey(r => r.Id);
            e.Property(r => r.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(r => r.TaskId).HasColumnName("task_id");
            e.Property(r => r.UserId).HasColumnName("user_id");
            e.Property(r => r.Content).HasColumnName("content").IsRequired();
            e.Property(r => r.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(r => new { r.TaskId, r.CreatedAt }).HasDatabaseName("ix_reports_task_id");
            e.HasOne<TaskItem>().WithMany().HasForeignKey(r => r.TaskId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Avatar>(e =>
        {
            e.ToTable("avatars", t => t.HasCheckConstraint(
                "ck_avatars_file_name",
                @"file_name <> '' AND file_name !~ '[/\\]'"));
            e.HasKey(a => a.UserId);
            e.Property(a => a.UserId).HasColumnName("user_id");
            e.Property(a => a.FileName).HasColumnName("file_name").IsRequired().HasDefaultValue(Avatar.DefaultFileName);
            e.Property(a => a.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne<AppUser>().WithOne().HasForeignKey<Avatar>(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CalendarEvent>(e =>
        {
            e.ToTable("calendar_events");
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(c => c.EventDate).HasColumnName("event_date").IsRequired();
            e.Property(c => c.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            e.Property(c => c.Description).HasColumnName("description");
            e.Property(c => c.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(c => new { c.EventDate, c.Id }).HasDatabaseName("ix_calendar_events_event_date");
        });
    }
}
