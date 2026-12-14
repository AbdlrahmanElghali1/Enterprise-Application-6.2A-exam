using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Collections.Specialized.BitVector32;

namespace Domain; 

public class Event
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Event title is required.")]
    [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Venue is required.")]
    [StringLength(150)]
    public string Venue { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Organiser is required.")]
    [StringLength(100)]
    public string Organiser { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 100000.00, ErrorMessage = "Ticket price must be 0 or higher.")]
    public decimal TicketPrice { get; set; }

    [Required]
    [Range(1, 100000, ErrorMessage = "Capacity must be at least 1.")]
    public int Capacity { get; set; }

    [StringLength(500)]
    public string? ImagePath { get; set; }

    




    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}