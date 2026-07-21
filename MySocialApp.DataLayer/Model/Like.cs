<<<<<<< HEAD
﻿using MySocialApp.DataLayer.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

=======
﻿using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MySocialApp.DataLayer.Model;

[Index("PostId", "UserId", Name = "UQ__Likes__7B6AECF3CBCDDC2B", IsUnique = true)]
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
public partial class Like
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("PostID")]
    public int PostId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

<<<<<<< HEAD
    public DateTime? LikedAt { get; set; }

    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
=======
    [Column(TypeName = "datetime")]
    public DateTime? LikedAt { get; set; }

    [ForeignKey("PostId")]
    [InverseProperty("Likes")]
    public virtual Post Post { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Likes")]
    public virtual User User { get; set; } = null!;
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
}
