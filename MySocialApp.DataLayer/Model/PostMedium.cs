using MySocialApp.DataLayer.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public partial class PostMedium
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("PostID")]
    public int PostId { get; set; }

    public byte[]? MediaData { get; set; }

    [StringLength(10)]
    public string MediaType { get; set; } = null!;

    [StringLength(500)]
    public string? MediaUrl { get; set; }

    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = null!;
}
