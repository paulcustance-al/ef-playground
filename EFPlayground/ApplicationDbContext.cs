using EFPlayground.Models;
using Microsoft.EntityFrameworkCore;
using Task = EFPlayground.Models.Task;

namespace EFPlayground;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Task> Tasks { get; set; }
    public DbSet<Service> Teams { get; set; }
    public DbSet<DelegatedContact> DelegatedContacts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<DelegatedContact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Delegate__3214EC0788305558");
            entity.ToTable("DelegatedContact", "dbo");

            entity.Property(e => e.ContactEmail).HasMaxLength(1500);
            entity.Property(e => e.ContactName).HasMaxLength(250);
            entity.Property(e => e.ServiceId);

            entity.HasOne(d => d.Service).WithMany(p => p.DelegatedContacts)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DelegatedContact.TeamId");
        });
        
        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("Services", "dbo");

            entity.HasIndex(e => e.ServiceReferenceNo, "UQ_Teams_TeamReferenceNo").IsUnique();

            entity.Property(e => e.Acronym).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(250);
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.DeputyDirector).HasMaxLength(250);
            entity.Property(e => e.DigitalServiceLink).HasMaxLength(1000);
            entity.Property(e => e.ServiceDescription).HasMaxLength(1500);
            entity.Property(e => e.ServiceName).HasMaxLength(250);
            entity.Property(e => e.ServiceOwnerNames).HasMaxLength(250);
            entity.Property(e => e.ServiceReferenceNo)
                .HasMaxLength(250)
                .HasDefaultValueSql("('SI'+format(NEXT VALUE FOR [Team_RefNo_Sq],'000000'))");
            entity.Property(e => e.TeamInboxEmail).HasMaxLength(250);
            entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            entity.Property(e => e.SupportLevelId);
        });
        
        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Task__3214EC0741303A7D");

            entity.ToTable("Task", "dbo");

            entity.HasIndex(e => e.TaskReferenceNo, "UQ_Task_TaskReferenceNo").IsUnique();

            entity.Property(e => e.ArchiveComment).HasMaxLength(2500);
            entity.Property(e => e.CreatedBy).HasMaxLength(250);
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.PublishComment).HasMaxLength(2500);
            entity.Property(e => e.TaskDescription).HasMaxLength(1500);
            entity.Property(e => e.TaskName).HasMaxLength(250);
            entity.Property(e => e.TaskReferenceNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValueSql("('PI'+format(NEXT VALUE FOR [Task_RefNo_Sq],'000000'))");
            entity.Property(e => e.UpdatedBy).HasMaxLength(250);
        });
    }
}