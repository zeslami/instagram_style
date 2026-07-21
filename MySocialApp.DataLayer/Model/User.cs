using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MySocialApp.DataLayer.Model;

[Index("Username", Name = "UQ__Users__536C85E40759B70B", IsUnique = true)]
[Index("Email", Name = "UQ__Users__A9D1053466F3B338", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(50)]
    public string Username { get; set; } = null!;

    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

<<<<<<< HEAD
    // تغییر داده شد تا مطابق دیتابیس شود
    public bool IsPublic { get; set; }

=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    public byte[]? ProfileImage { get; set; }

    [StringLength(500)]
    public string? Bio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

<<<<<<< HEAD
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public string? PasswordResetToken { get; set; }

    public DateTime? ResetTokenExpiresAt { get; set; }

    // Navigation Properties
    [InverseProperty("User")]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<FollowRequest> FollowRequestSenders { get; set; }
        = new List<FollowRequest>();

    public virtual ICollection<FollowRequest> FollowRequestReceivers { get; set; }
        = new List<FollowRequest>();
=======
    [InverseProperty("User")]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    [InverseProperty("Receiver")]
    public virtual ICollection<FollowRequest> FollowRequestReceivers { get; set; } = new List<FollowRequest>();

    [InverseProperty("Sender")]
    public virtual ICollection<FollowRequest> FollowRequestSenders { get; set; } = new List<FollowRequest>();
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

    [InverseProperty("User")]
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    [InverseProperty("User")]
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    [InverseProperty("TaggedUser")]
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
<<<<<<< HEAD

    public ICollection<SavedPost> SavedPosts { get; set; }
        = new List<SavedPost>();
=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
}
