using EventEase.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Data
{
    public class EventEaseDbContext : DbContext
    {
        public EventEaseDbContext(DbContextOptions<EventEaseDbContext> options) 
            : base(options)
        {
        }
        
        public DbSet<Event> Events { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configuración de Event
            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Location).HasMaxLength(300);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                entity.Property(e => e.Category).HasMaxLength(50);
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.MaxAttendees).IsRequired();
                entity.Property(e => e.CurrentAttendees).HasDefaultValue(0);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Índices
                entity.HasIndex(e => e.Date);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.IsActive);
            });
            
            // Configuración de Registration
            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.LastName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Email).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Phone).HasMaxLength(20);
                entity.Property(r => r.Company).HasMaxLength(100);
                entity.Property(r => r.Position).HasMaxLength(100);
                entity.Property(r => r.SpecialRequirements).HasMaxLength(500);
                entity.Property(r => r.IsConfirmed).HasDefaultValue(false);
                entity.Property(r => r.RegistrationDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Relación con Event
                entity.HasOne(r => r.Event)
                      .WithMany(e => e.Registrations)
                      .HasForeignKey(r => r.EventId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // Índices
                entity.HasIndex(r => r.EventId);
                entity.HasIndex(r => r.Email);
                entity.HasIndex(r => new { r.EventId, r.Email }).IsUnique(); // Un email por evento
            });
            
            // Datos iniciales
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            var events = new[]
            {
                new Event
                {
                    Id = 1,
                    Title = "Tech Innovation Summit 2025",
                    Description = "Join industry leaders and tech innovators for a comprehensive conference covering AI, blockchain, cloud computing, and emerging technologies. Network with professionals and discover the latest trends shaping the future of technology.",
                    Date = new DateTime(2025, 8, 25, 9, 0, 0),
                    Location = "Microsoft Theater, Los Angeles",
                    MaxAttendees = 500,
                    CurrentAttendees = 127,
                    ImageUrl = "https://via.placeholder.com/400x250/0066cc/ffffff?text=Tech+Summit",
                    Category = "Technology",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 15, 10, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 2,
                    Title = "AI & Machine Learning Workshop",
                    Description = "Hands-on workshop covering practical implementation of AI and ML solutions. Learn about neural networks, deep learning frameworks, and real-world applications. Perfect for developers and data scientists.",
                    Date = new DateTime(2025, 8, 18, 14, 0, 0),
                    Location = "Google Campus, New York",
                    MaxAttendees = 50,
                    CurrentAttendees = 42,
                    ImageUrl = "https://via.placeholder.com/400x250/ff6b35/ffffff?text=AI+Workshop",
                    Category = "Education",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 21, 11, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 3,
                    Title = "Digital Marketing Masterclass",
                    Description = "Master the art of digital marketing with advanced strategies for SEO, social media marketing, content creation, and analytics. Learn from industry experts and get hands-on experience with the latest tools.",
                    Date = new DateTime(2025, 9, 1, 10, 0, 0),
                    Location = "Marketing Hub, San Francisco",
                    MaxAttendees = 100,
                    CurrentAttendees = 67,
                    ImageUrl = "https://via.placeholder.com/400x250/28a745/ffffff?text=Marketing+Class",
                    Category = "Marketing",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 16, 12, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 4,
                    Title = "Startup Networking Gala",
                    Description = "Exclusive networking event for entrepreneurs, investors, and startup enthusiasts. Connect with like-minded individuals, pitch your ideas, and discover investment opportunities in a sophisticated setting.",
                    Date = new DateTime(2025, 9, 14, 19, 0, 0),
                    Location = "Grand Ballroom, Chicago",
                    MaxAttendees = 200,
                    CurrentAttendees = 156,
                    ImageUrl = "https://via.placeholder.com/400x250/6f42c1/ffffff?text=Startup+Gala",
                    Category = "Networking",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 26, 13, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 5,
                    Title = "Web Development Bootcamp",
                    Description = "Intensive 3-day bootcamp covering modern web development technologies including React, Node.js, MongoDB, and deployment strategies. Build real-world projects and enhance your portfolio.",
                    Date = new DateTime(2025, 8, 22, 9, 0, 0),
                    Location = "Code Academy, Austin",
                    MaxAttendees = 75,
                    CurrentAttendees = 68,
                    ImageUrl = "https://via.placeholder.com/400x250/dc3545/ffffff?text=Web+Bootcamp",
                    Category = "Education",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 31, 14, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 6,
                    Title = "Cybersecurity Conference",
                    Description = "Stay ahead of cyber threats with insights from security experts. Learn about latest security frameworks, threat detection, incident response, and best practices for protecting your organization.",
                    Date = new DateTime(2025, 9, 7, 8, 30, 0),
                    Location = "Security Center, Washington DC",
                    MaxAttendees = 300,
                    CurrentAttendees = 189,
                    ImageUrl = "https://via.placeholder.com/400x250/343a40/ffffff?text=Cybersecurity",
                    Category = "Technology",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 23, 15, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 7,
                    Title = "Product Management Summit",
                    Description = "Learn product management best practices, user experience design, agile methodologies, and product strategy from seasoned product managers at top tech companies.",
                    Date = new DateTime(2025, 9, 19, 9, 30, 0),
                    Location = "Innovation Center, Seattle",
                    MaxAttendees = 150,
                    CurrentAttendees = 89,
                    ImageUrl = "https://via.placeholder.com/400x250/17a2b8/ffffff?text=Product+Summit",
                    Category = "Business",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 7, 29, 16, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 8,
                    Title = "Data Science Symposium",
                    Description = "Explore the world of data science with workshops on statistics, data visualization, predictive modeling, and big data analytics. Network with data professionals and learn industry best practices.",
                    Date = new DateTime(2025, 8, 5, 13, 0, 0),
                    Location = "Analytics Hub, Boston",
                    MaxAttendees = 120,
                    CurrentAttendees = 115,
                    ImageUrl = "https://via.placeholder.com/400x250/ffc107/000000?text=Data+Science",
                    Category = "Technology",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 6, 26, 17, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 9,
                    Title = "Mobile App Development Workshop",
                    Description = "Learn to build native mobile applications for iOS and Android. Covers Swift, Kotlin, React Native, and app store deployment strategies.",
                    Date = new DateTime(2025, 7, 29, 10, 0, 0),
                    Location = "Mobile Dev Center, Miami",
                    MaxAttendees = 60,
                    CurrentAttendees = 58,
                    ImageUrl = "https://via.placeholder.com/400x250/20c997/ffffff?text=Mobile+Dev",
                    Category = "Education",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 6, 21, 18, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 10,
                    Title = "Cloud Computing Conference",
                    Description = "Deep dive into cloud technologies including AWS, Azure, and Google Cloud. Learn about cloud architecture, microservices, containerization, and serverless computing.",
                    Date = new DateTime(2025, 7, 21, 11, 0, 0),
                    Location = "Cloud Center, Denver",
                    MaxAttendees = 400,
                    CurrentAttendees = 387,
                    ImageUrl = "https://via.placeholder.com/400x250/6610f2/ffffff?text=Cloud+Computing",
                    Category = "Technology",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 6, 11, 19, 0, 0, DateTimeKind.Utc)
                }
            };
            
            modelBuilder.Entity<Event>().HasData(events);
        }
    }
}
