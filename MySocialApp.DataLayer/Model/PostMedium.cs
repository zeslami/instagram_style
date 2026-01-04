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

    // ذخیره آدرس مدیا
    [StringLength(500)]
    public string? MediaUrl { get; set; }

    // در صورت نیاز، باینری رو نگه دار ولی Nullable کن
    public byte[]? MediaData { get; set; }

    [StringLength(10)]
    public string MediaType { get; set; } = null!;

    [ForeignKey("PostId")]
    [InverseProperty("PostMedia")]
    public virtual Post Post { get; set; } = null!;
}

