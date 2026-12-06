
namespace BYUNotes.Web.Models;

public class FlashcardNote : Note
{
    public List<FlashcardDetail> Flashcards { get; set; } = [];

}
