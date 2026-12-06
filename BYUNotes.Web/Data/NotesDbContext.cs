
using BYUNotes.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BYUNotes.Web.Data;

public class NotesDbContext : IdentityDbContext<ApplicationUser>
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes { get; set; } = null!;

    public DbSet<Label> Labels { get; set; } = null!;

    public DbSet<NoteLabel> NoteLabels { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Note>()
            .HasOne(note => note.User)
            .WithMany(user => user.Notes)
            .HasForeignKey(note => note.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Label>()
            .HasOne(label => label.User)
            .WithMany(user => user.Labels)
            .HasForeignKey(label => label.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NoteLabel>()
            .HasKey(noteLabel => new { noteLabel.NoteId, noteLabel.LabelId });

        modelBuilder.Entity<NoteLabel>()
            .HasOne(noteLabel => noteLabel.Note)
            .WithMany(note => note.NoteLabels)
            .HasForeignKey(noteLabel => noteLabel.NoteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NoteLabel>()
            .HasOne(noteLabel => noteLabel.Label)
            .WithMany(label => label.NoteLabels)
            .HasForeignKey(noteLabel => noteLabel.LabelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CornellNote>();

        modelBuilder.Entity<TextNote>()
            .Property(n => n.Content)
            .HasColumnName("Content");

        modelBuilder.Entity<OutlineNote>()
            .Property(n => n.Content)
            .HasColumnName("Content");

        modelBuilder.Entity<MappingNote>();

        modelBuilder.Entity<ChartingNote>();
        
        modelBuilder.Entity<SentenceNote>();

        modelBuilder.Entity<FlashcardNote>();
    }
}

