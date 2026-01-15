using System.ComponentModel.DataAnnotations;

namespace RealRealRealGuestbook.Models;

public class GuestEntry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please tell us who you are!")]
    [Display(Name = "Guest Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Leave a little note for the wall.")]
    [StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    public DateTime DatePosted { get; set; } = DateTime.Now;

    // Secret field for Admin to hide spam if needed
    public bool IsVisible { get; set; } = true;
}