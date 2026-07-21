using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MySocialApp.DataLayer.Model;

public partial class Post
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(1000)]
    public string? Caption { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("Post")]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    [InverseProperty("Post")]
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    [InverseProperty("Post")]
    public virtual ICollection<PostMedium> PostMedia { get; set; } = new List<PostMedium>();

    [InverseProperty("Post")]
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();

    [ForeignKey("UserId")]
    [InverseProperty("Posts")]
    public virtual User User { get; set; } = null!;
<<<<<<< HEAD
    public ICollection<SavedPost> SavedPosts { get; set; } = new List<SavedPost>();

=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
}
