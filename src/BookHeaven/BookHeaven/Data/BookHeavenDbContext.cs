using System;
using System.Collections.Generic;
using BookHeaven.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHeaven.Data;

public partial class BookHeavenDbContext : DbContext
{
    public BookHeavenDbContext(DbContextOptions<BookHeavenDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcquireRequest> AcquireRequests { get; set; }

    public virtual DbSet<AcquireRequestItem> AcquireRequestItems { get; set; }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<ExchangeLog> ExchangeLogs { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<SubmitRequest> SubmitRequests { get; set; }

    public virtual DbSet<SubmitRequestBook> SubmitRequestBooks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // typed enums instead of the string-based scaffolded version
        modelBuilder
            .HasPostgresEnum<BookCondition>()
            .HasPostgresEnum<CoverType>()
            .HasPostgresEnum<LogType>()
            .HasPostgresEnum<RequestStatus>()
            .HasPostgresEnum<UserRole>();

        modelBuilder.Entity<AcquireRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("acquire_requests_pkey");

            entity.ToTable("acquire_requests");

            entity.HasIndex(e => e.UserId, "idx_acquire_requests_user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Status)
                .HasColumnType("request_status")
                .HasConversion<string>()
                .ValueGeneratedNever()
                .HasColumnName("status");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.TotalPoints)
                .HasPrecision(10, 2)
                .HasColumnName("total_points");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AcquireRequests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("acquire_requests_user_id_fkey");
        });

        modelBuilder.Entity<AcquireRequestItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("acquire_request_items_pkey");

            entity.ToTable("acquire_request_items");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AcquireRequestId).HasColumnName("acquire_request_id");
            entity.Property(e => e.BookId).HasColumnName("book_id");

            entity.HasOne(d => d.AcquireRequest).WithMany(p => p.AcquireRequestItems)
                .HasForeignKey(d => d.AcquireRequestId)
                .HasConstraintName("acquire_request_items_acquire_request_id_fkey");

            entity.HasOne(d => d.Book).WithMany(p => p.AcquireRequestItems)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("acquire_request_items_book_id_fkey");
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("authors_pkey");

            entity.ToTable("authors");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("books_pkey");

            entity.ToTable("books");

            entity.HasIndex(e => e.IsAvailable, "idx_books_is_available");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Cover).HasColumnType("cover_type").HasConversion<string>().HasColumnName("cover");
            entity.Property(e => e.Condition).HasColumnType("book_condition").HasConversion<string>().HasColumnName("condition");
            entity.Property(e => e.IsAvailable)
                .HasDefaultValue(true)
                .HasColumnName("is_available");
            entity.Property(e => e.PageCount).HasColumnName("page_count");
            entity.Property(e => e.PointsPrice)
                .HasPrecision(10, 2)
                .HasComputedColumnSql("calculate_points(page_count, condition, cover)", true)
                .HasColumnName("points_price");
            entity.Property(e => e.Title)
                .HasMaxLength(300)
                .HasColumnName("title");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasMany(d => d.Authors).WithMany(p => p.Books)
                .UsingEntity<Dictionary<string, object>>(
                    "BookAuthor",
                    r => r.HasOne<Author>().WithMany()
                        .HasForeignKey("AuthorId")
                        .HasConstraintName("book_authors_author_id_fkey"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("BookId")
                        .HasConstraintName("book_authors_book_id_fkey"),
                    j =>
                    {
                        j.HasKey("BookId", "AuthorId").HasName("book_authors_pkey");
                        j.ToTable("book_authors");
                        j.IndexerProperty<Guid>("BookId").HasColumnName("book_id");
                        j.IndexerProperty<Guid>("AuthorId").HasColumnName("author_id");
                    });

            entity.HasMany(d => d.Genres).WithMany(p => p.Books)
                .UsingEntity<Dictionary<string, object>>(
                    "BookGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .HasConstraintName("book_genres_genre_id_fkey"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("BookId")
                        .HasConstraintName("book_genres_book_id_fkey"),
                    j =>
                    {
                        j.HasKey("BookId", "GenreId").HasName("book_genres_pkey");
                        j.ToTable("book_genres");
                        j.IndexerProperty<Guid>("BookId").HasColumnName("book_id");
                        j.IndexerProperty<Guid>("GenreId").HasColumnName("genre_id");
                    });
        });

        modelBuilder.Entity<ExchangeLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exchange_logs_pkey");

            entity.ToTable("exchange_logs");

            entity.HasIndex(e => e.BookId, "idx_exchange_logs_book");

            entity.HasIndex(e => e.LoggedAt, "idx_exchange_logs_logged_at").IsDescending();

            entity.HasIndex(e => e.UserId, "idx_exchange_logs_user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Type).HasColumnType("log_type").HasConversion<string>().HasColumnName("type");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.BookId).HasColumnName("book_id");
            entity.Property(e => e.LoggedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("logged_at");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Admin).WithMany(p => p.ExchangeLogAdmins)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exchange_logs_admin_id_fkey");

            entity.HasOne(d => d.Book).WithMany(p => p.ExchangeLogs)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exchange_logs_book_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.ExchangeLogUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exchange_logs_user_id_fkey");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("genres_pkey");

            entity.ToTable("genres");

            entity.HasIndex(e => e.Name, "genres_name_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SubmitRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("submit_requests_pkey");

            entity.ToTable("submit_requests");

            entity.HasIndex(e => e.UserId, "idx_submit_requests_user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Status)
                .HasColumnType("request_status")
                .HasConversion<string>()
                .ValueGeneratedNever()
                .HasColumnName("status");
            entity.Property(e => e.AdminComment).HasColumnName("admin_comment");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.SubmitRequests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("submit_requests_user_id_fkey");
        });

        modelBuilder.Entity<SubmitRequestBook>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("submit_request_books_pkey");

            entity.ToTable("submit_request_books");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Authors)
                .HasMaxLength(500)
                .HasColumnName("authors");
            entity.Property(e => e.Cover).HasColumnType("cover_type").HasConversion<string>().HasColumnName("cover");
            entity.Property(e => e.Condition).HasColumnType("book_condition").HasConversion<string>().HasColumnName("condition");
            entity.Property(e => e.CatalogBookId).HasColumnName("catalog_book_id");
            entity.Property(e => e.EstimatedPoints)
                .HasPrecision(10, 2)
                .HasComputedColumnSql("calculate_points(page_count, condition, cover)", true)
                .HasColumnName("estimated_points");
            entity.Property(e => e.Genres)
                .HasMaxLength(500)
                .HasColumnName("genres");
            entity.Property(e => e.PageCount).HasColumnName("page_count");
            entity.Property(e => e.SubmitRequestId).HasColumnName("submit_request_id");
            entity.Property(e => e.Title)
                .HasMaxLength(300)
                .HasColumnName("title");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.CatalogBook).WithMany(p => p.SubmitRequestBooks)
                .HasForeignKey(d => d.CatalogBookId)
                .HasConstraintName("submit_request_books_catalog_book_id_fkey");

            entity.HasOne(d => d.SubmitRequest).WithMany(p => p.SubmitRequestBooks)
                .HasForeignKey(d => d.SubmitRequestId)
                .HasConstraintName("submit_request_books_submit_request_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "idx_users_email");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Role)
                .HasColumnType("user_role")
                .HasConversion<string>()
                .ValueGeneratedNever()
                .HasColumnName("role");
            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500)
                .HasColumnName("password_hash");
            entity.Property(e => e.PointsBalance)
                .HasPrecision(10, 2)
                .HasColumnName("points_balance");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
