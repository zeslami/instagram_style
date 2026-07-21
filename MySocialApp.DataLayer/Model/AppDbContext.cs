using Microsoft.EntityFrameworkCore;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // =========================
        // DbSets
        // =========================

        public DbSet<User> Users { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<PostMedium> PostMedia { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Like> Likes { get; set; }

        public DbSet<FollowRequest> FollowRequests { get; set; }

        public DbSet<Tag> Tags { get; set; }

        public DbSet<Message> Messages { get; set; }   // ✅ تغییر نام

        public DbSet<SavedPost> SavedPosts { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // User
            // =========================

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.ProfileImage)
                    .HasColumnType("varbinary(max)");
            });

            // =========================
            // Post
            // =========================

            modelBuilder.Entity<Post>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.HasIndex(p => p.UserId);

                entity.HasOne(p => p.User)
                    .WithMany(u => u.Posts)
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================
            // FollowRequest
            // =========================

            modelBuilder.Entity<FollowRequest>(entity =>
            {
                entity.HasKey(fr => fr.Id);

                entity.HasIndex(fr => new { fr.SenderId, fr.ReceiverId });

                entity.HasOne(fr => fr.Sender)
                    .WithMany(u => u.FollowRequestSenders)
                    .HasForeignKey(fr => fr.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(fr => fr.Receiver)
                    .WithMany(u => u.FollowRequestReceivers)
                    .HasForeignKey(fr => fr.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // Like
            // =========================

            modelBuilder.Entity<Like>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.HasIndex(l => new { l.UserId, l.PostId }).IsUnique();

                entity.HasOne(l => l.User)
                    .WithMany(u => u.Likes)
                    .HasForeignKey(l => l.UserId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(l => l.Post)
                    .WithMany(p => p.Likes)
                    .HasForeignKey(l => l.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================
            // Message (Chat)
            // =========================

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.HasIndex(m => new { m.SenderId, m.ReceiverId });

                entity.HasIndex(m => m.SentAt); // ✅ برای سرعت چت

                entity.HasOne(m => m.Sender)
                    .WithMany()
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Receiver)
                    .WithMany()
                    .HasForeignKey(m => m.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // Comment
            // =========================

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.HasIndex(c => c.PostId);

                entity.HasOne(c => c.User)
                    .WithMany(u => u.Comments)
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(c => c.Post)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(c => c.PostId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.ParentComment)
                    .WithMany()
                    .HasForeignKey(c => c.ParentCommentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // SavedPost
            // =========================

            modelBuilder.Entity<SavedPost>(entity =>
            {
                entity.HasKey(sp => sp.Id);

                entity.HasIndex(sp => new { sp.UserId, sp.PostId })
                    .IsUnique();

                entity.HasOne(sp => sp.User)
                    .WithMany(u => u.SavedPosts)
                    .HasForeignKey(sp => sp.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(sp => sp.Post)
                    .WithMany(p => p.SavedPosts)
                    .HasForeignKey(sp => sp.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });



            
        }
    }
}
