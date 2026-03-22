using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class LitSurfContext : DbContext
{
    public LitSurfContext()
    {
    }

    public LitSurfContext(DbContextOptions<LitSurfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Editorial> Editorials { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Shelf> Shelves { get; set; }

    public virtual DbSet<ShelfBook> ShelfBooks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserBook> UserBooks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:dbContext");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.ActivityId).HasName("PK__Activity__45F4A791FB0130DF");

            entity.ToTable("Activity");

            entity.Property(e => e.ActionDate).HasColumnType("datetime");
            entity.Property(e => e.ActionType)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Book).WithMany(p => p.Activities)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Activity_Book");

            entity.HasOne(d => d.User).WithMany(p => p.Activities)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Activity_User");
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.AuthorId).HasName("PK__Author__70DAFC34E1370FF4");

            entity.ToTable("Author");

            entity.Property(e => e.AuthorName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Bio).HasColumnType("text");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId).HasName("PK__Book__3DE0C20767B7FAE2");

            entity.ToTable("Book");

            entity.HasIndex(e => e.Isbn, "UQ__Book__447D36EA97AA6932").IsUnique();

            entity.Property(e => e.BookName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Cover)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Edition)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Isbn)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.HasOne(d => d.Author).WithMany(p => p.Books)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Book_Author");

            entity.HasOne(d => d.Editorial).WithMany(p => p.Books)
                .HasForeignKey(d => d.EditorialId)
                .HasConstraintName("FK_Book_Editorial");

            entity.HasOne(d => d.Genre).WithMany(p => p.Books)
                .HasForeignKey(d => d.GenreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Book_Genre");

            entity.HasOne(d => d.Language).WithMany(p => p.Books)
                .HasForeignKey(d => d.LanguageId)
                .HasConstraintName("FK_Book_Language");
        });

        modelBuilder.Entity<Editorial>(entity =>
        {
            entity.HasKey(e => e.EditorialId).HasName("PK__Editoria__D54C82EEBA42BB3E");

            entity.ToTable("Editorial");

            entity.HasIndex(e => e.EditorialName, "UQ__Editoria__4ABFF5E32A50986C").IsUnique();

            entity.Property(e => e.EditorialName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.GenreId).HasName("PK__Genre__0385057E0B1B0792");

            entity.ToTable("Genre");

            entity.HasIndex(e => e.GenreName, "UQ__Genre__BBE1C3396914283D").IsUnique();

            entity.Property(e => e.GenreName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.LanguageId).HasName("PK__Language__B93855ABB512A20F");

            entity.ToTable("Language");

            entity.HasIndex(e => e.LangName, "UQ__Language__8930A2D8C9F74408").IsUnique();

            entity.Property(e => e.LangName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Review__74BC79CE51BCB64A");

            entity.ToTable("Review");

            entity.HasIndex(e => new { e.UserId, e.BookId }, "UQ_Review").IsUnique();

            entity.Property(e => e.Comment).HasColumnType("text");
            entity.Property(e => e.ReviewDate).HasColumnType("datetime");
            entity.Property(e => e.ReviewTitle)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Book).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_Book");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Review_User");
        });

        modelBuilder.Entity<Shelf>(entity =>
        {
            entity.HasKey(e => e.ShelfId).HasName("PK__Shelf__DBD04F07CAF13911");

            entity.ToTable("Shelf");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ShelfName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Shelves)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Shelf_User");
        });

        modelBuilder.Entity<ShelfBook>(entity =>
        {
            entity.HasKey(e => e.ShelfBookId).HasName("PK__ShelfBoo__8339573D802D58B8");

            entity.ToTable("ShelfBook");

            entity.HasIndex(e => new { e.ShelfId, e.BookId }, "UQ_ShelfBook").IsUnique();

            entity.Property(e => e.AddedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Book).WithMany(p => p.ShelfBooks)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShelfBook_Book");

            entity.HasOne(d => d.Shelf).WithMany(p => p.ShelfBooks)
                .HasForeignKey(d => d.ShelfId)
                .HasConstraintName("FK_ShelfBook_Shelf");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C5650A5AB");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E4E9468CBC").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__User__A9D10534A1C0E4C7").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Lastname)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UserType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserBook>(entity =>
        {
            entity.HasKey(e => e.UserBookId).HasName("PK__UserBook__82C73930A01BAADF");

            entity.ToTable("UserBook");

            entity.HasIndex(e => new { e.UserId, e.BookId }, "UQ_UserBook").IsUnique();

            entity.Property(e => e.FinishDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdated).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Book).WithMany(p => p.UserBooks)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserBook_Book");

            entity.HasOne(d => d.User).WithMany(p => p.UserBooks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserBook_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
