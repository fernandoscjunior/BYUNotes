using Microsoft.AspNetCore.Identity;
using BYUNotes.Web.Models;

namespace BYUNotes.Web.Data;

public class ApplicationUser : IdentityUser
{
    public List<Note> Notes { get; set; } = [];
    public List<Label> Labels { get; set; } = [];
}