using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain; 

public class Session
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Session title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Speaker name is required.")]
    [StringLength(100)]
    public string Speaker { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; }

    [Required(ErrorMessage = "Room is required.")]
    [StringLength(50)]
    public string Room { get; set; } = string.Empty;

    
    [Required]
    public int EventId { get; set; }

    
    [ForeignKey(nameof(EventId))]
    public Event? Event { get; set; }
}