using BYUNotes.Web.Data;

namespace BYUNotes.Web.Models;

public class Label
{
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";

    public string Color { get; set; } = "#0d6efd";

    public List<NoteLabel> NoteLabels { get; set; } = [];
}
