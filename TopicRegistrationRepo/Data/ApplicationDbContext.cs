using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TopicRegistrationRepo.Entity;

namespace TopicRegistrationRepo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<TopicPeriod> TopicPeriods { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<TopicMember> TopicMembers { get; set; }
        public DbSet<TopicGroup> TopicGroups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TopicGroup>()
                .HasOne(x => x.Topic)
                .WithMany(x => x.TopicGroups)
                .HasForeignKey(x => x.TopicID);

            modelBuilder.Entity<GroupMember>()
                .HasOne(x => x.Group)
                .WithMany(x => x.GroupMembers)
                .HasForeignKey(x => x.GroupID);

            modelBuilder.Entity<GroupMember>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserID);
        }
    }
}
