using MySocialApp.DataLayer.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class SavedPost
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int PostId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime SavedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = null!;
}
