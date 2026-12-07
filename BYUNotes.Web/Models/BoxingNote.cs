namespace BYUNotes.Web.Models;

public class BoxingNote : Note
{
    public string BoxesJson { get; set; } = "[]";
}

public class NoteBox
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = "";

    public string Content { get; set; } = "";

    public string Color { get; set; } = "#eaf2ff";

    public int Order { get; set; }

    // Box dimensions
    public double Width { get; set; } = 320;

    public double Height { get; set; } = 220;

    // Box positioning
    public double? X { get; set; }

    public double? Y { get; set; }
}
