using Microsoft.EntityFrameworkCore;

namespace TrackingApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
   public DbSet<Batch> Batches { get; set; }
   public DbSet<Feedback> Feedbacks { get; set; }
   public DbSet<UserTask> UserTasks { get; set; }
   public DbSet<SubTask> SubTasks { get; set; }
   public DbSet<Rating> Ratings { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<DailyUpdate> DailyUpdates { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure one-to-many relationship between Batch and User
        modelBuilder.Entity<Batch>()
            .HasOne(b => b.Mentor)                // A batch has one Mentor (User)
            .WithMany()                             // A User can mentor many batches
            .HasForeignKey(b => b.MentorId);        // MentorId in Batch is the foreign key

        // Define many to many relatioship between batch and Employees (Users)
        modelBuilder.Entity<User>()
            .HasMany(u => u.Batches)                // A batch has one Mentor (User)
            .WithMany(b => b.Employees)                             // A User can mentor many batches
            .UsingEntity<Dictionary<string, object>>
            (
                j => j
                     .HasOne<Batch>()
                     .WithMany()
                     .HasForeignKey("BatchId")
                     .OnDelete(DeleteBehavior.Restrict),
                j => j
                     .HasOne<User>()
                     .WithMany()
                     .HasForeignKey("UserId")
                     .OnDelete(DeleteBehavior.Restrict),
                j =>
                {
                    j.HasKey("UserId", "BatchId");
                }
            );

        modelBuilder.Entity<UserTask>()
            .HasOne(t => t.AssignedByUser)                // A batch has one Mentor (User)
            .WithMany() 
            .HasForeignKey(t => t.AssignedBy)
            .OnDelete(DeleteBehavior.Restrict);  

        modelBuilder.Entity<UserTask>()
            .HasOne(t => t.AssignedToUser)                // A batch has one Mentor (User)
            .WithMany() 
            .HasForeignKey(t => t.AssignedTo)
            .OnDelete(DeleteBehavior.Restrict);  

        modelBuilder.Entity<UserTask>()
            .HasOne(t => t.Batches)                // A batch has one Mentor (User)
            .WithMany(b => b.UserTask) 
            .HasForeignKey(t => t.BatchId)
            .OnDelete(DeleteBehavior.Restrict);  

        modelBuilder.Entity<SubTask>()
            .HasOne(st => st.UserTask)                // A batch has one Mentor (User)
            .WithMany(t => t.SubTasks) 
            .HasForeignKey(st => st.TaskId)
            .OnDelete(DeleteBehavior.Cascade); 

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.RatedByUser)                // A batch has one Mentor (User)
            .WithMany() 
            .HasForeignKey(r => r.RatedBy)
            .OnDelete(DeleteBehavior.Restrict);   

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.RatedToUser)                // A batch has one Mentor (User)
            .WithMany() 
            .HasForeignKey(r => r.RatedTo)
            .OnDelete(DeleteBehavior.Restrict); 

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.SubTask)                // A batch has one Mentor (User)
            .WithMany() 
            .HasForeignKey(r => r.SubTaskId)
            .OnDelete(DeleteBehavior.Cascade);   

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.UserTask)                // A batch has one Mentor (User)
            .WithOne(t => t.Feedback) 
            .HasForeignKey<Feedback>(f => f.TaskId)
            .OnDelete(DeleteBehavior.Cascade);    

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.User)                // A batch has one Mentor (User)
            .WithMany() 
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Feedback>()
            .HasMany(f => f.Ratings)                // A batch has one Mentor (User)
            .WithOne(f => f.Feedback) 
            .HasForeignKey(f => f.FeedBackId)
            .OnDelete(DeleteBehavior.Restrict);   

        modelBuilder.Entity<DailyUpdate>()
            .HasOne(d => d.User)                // A batch has one Mentor (User)
            .WithMany(u => u.DailyUpdates) 
            .HasForeignKey(d => d.UserId);
                    

    }
}
