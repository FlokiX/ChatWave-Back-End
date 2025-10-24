using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MyChatApp.Domain.Entities;
using MyChatApp.Domain.ValueObjects;

namespace MyChatApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Contact> Contacts { get; set; } = null!;
        public DbSet<Chat> Chats { get; set; } = null!;
        public DbSet<ChatMessage> ChatMessages { get; set; } = null!;

        
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Метод, где конфигурируем схему базы данных и маппинг сущностей
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === Конвертеры для ValueObjects ===
            // Для преобразования Value Object в тип который EF сможет сохранить в БД 
            var usernameConverter = new ValueConverter<Username, string>(
                v => v.Value,                        // При сохранении — берем строковое значение из Username
                v => Username.Create(v).Value!);    // При чтении — создаём объект Username из строки

            var displayNameConverter = new ValueConverter<DisplayName, string>(
                v => v.Value,
                v => DisplayName.Create(v).Value!);

            var emailConverter = new ValueConverter<Email, string>(
                v => v.Value,
                v => Email.Create(v).Value!);

            var passwordHashConverter = new ValueConverter<PasswordHash, string>(
                v => v.Value,
                v => PasswordHash.FromHash(v));

            var dateOfBirthConverter = new ValueConverter<DateOfBirth, DateTime>(
                v => v.Value,
                v => DateOfBirth.Create(v).Value!);

            // === Конфигурация таблицы User ===
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Username)
                    .HasConversion(usernameConverter)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(u => u.DisplayName)
                    .HasConversion(displayNameConverter)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(u => u.Email)
                    .HasConversion(emailConverter)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(u => u.PasswordHash)
                    .HasConversion(passwordHashConverter)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(u => u.DateOfBirth)
                    .HasConversion(dateOfBirthConverter)
                    .IsRequired();

                entity.Property(u => u.LastSeen)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(u => u.LastSeen);

                entity.Property(u => u.IsOnline)
                    .IsRequired()
                    .HasColumnType("bit")
                    .HasDefaultValue(false);

                entity.HasIndex(u => u.IsOnline);

                // новое поле AvatarUrl
                entity.Property(u => u.PhotoUrl)
                    .HasMaxLength(512)
                    .IsRequired(false);
            });



            // === Конфигурация таблицы Contact ===
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.DisplayName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(c => c.PhotoUrl)
                    .HasMaxLength(512);

                // Внешний ключ на владельца контакта (с каскадным удалением)
                entity.HasOne(c => c.OwnerUser)
                    .WithMany()
                    .HasForeignKey(c => c.OwnerUserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Внешний ключ на контактируемого пользователя (ограничение удаления)
                entity.HasOne(c => c.ContactUser)
                    .WithMany()
                    .HasForeignKey(c => c.ContactUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Внешний ключ на чат, может быть null (необязательный)
                entity.HasOne(c => c.Chat)
                    .WithMany()
                    .HasForeignKey(c => c.ChatId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired(false);
            });

            // === Конфигурация таблицы Chat ===
            modelBuilder.Entity<Chat>(entity =>
            {
                entity.HasKey(c => c.Id);

                // Уникальный индекс по паре пользователей (чтобы не было дублей)
                entity.HasIndex(c => new { c.UserId1, c.UserId2 }).IsUnique();

                // Связь с первым пользователем (ограничение удаления)
                entity.HasOne(c => c.User1)
                    .WithMany()
                    .HasForeignKey(c => c.UserId1)
                    .OnDelete(DeleteBehavior.Restrict);

                // Связь со вторым пользователем (ограничение удаления)
                entity.HasOne(c => c.User2)
                    .WithMany()
                    .HasForeignKey(c => c.UserId2)
                    .OnDelete(DeleteBehavior.Restrict);

                // Связь с сообщениями, при удалении чата сообщения удаляются каскадом
                entity.HasMany(c => c.Messages)
                    .WithOne(m => m.Chat)
                    .HasForeignKey(m => m.ChatId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Конфигурация таблицы ChatMessage ===
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Content)
                    .HasMaxLength(2000)
                    .IsRequired();

                entity.Property(m => m.SentAt)
                    .IsRequired();

               
                entity.Property(m => m.IsRead)
                    .HasColumnType("bit")
                    .HasDefaultValue(false)
                    .IsRequired();

                // Связь с чатом, каскадное удаление при удалении чата
                entity.HasOne(m => m.Chat)
                    .WithMany(c => c.Messages)
                    .HasForeignKey(m => m.ChatId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Связь с отправителем, ограничение удаления
                entity.HasOne(m => m.Sender)
                    .WithMany()
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}
