
namespace BYUNotes.Web.Models;

//Keep Id to distinguish the note
//Add SEQ to allow it to be ordered differently
public class FlashcardDetail
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public int FlashcardSequence { get; set; } = 1;

    public string Front { get; set; } = "";

    public string Back { get; set; } = "";

}
