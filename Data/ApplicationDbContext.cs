using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
    {    
    }
    //These Are the tables in our database
    public DbSet<User> Users {get;set;}
    public DbSet<Post> Posts {get;set;}


/*

The OnModelCreating block is not for creating tables — it's only for configuring extra rules like relationships, constraints, and delete behavior. EF Core automatically creates tables for every DbSet it finds.
You don't need a modelBuilder.Entity<User>() block because the User entity has no special rules that EF Core can't figure out on its own. The relationship is already fully described from the Post side — EF Core is smart enough to apply it to both tables.
In short:
DbSet = creates the table
OnModelCreating = configures special rules (relationships, constraints, etc.)

*/
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Post>()
        .HasOne(p=>p.User)
        .WithMany(u=>u.Posts)
        .HasForeignKey(p=>p.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}