using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MySocialApp.DataLayer.Model;

public partial class Tag
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("PostID")]
    public int PostId { get; set; }

    [Column("TaggedUserID")]
    public int TaggedUserId { get; set; }

    [ForeignKey("PostId")]
    [InverseProperty("Tags")]
    public virtual Post Post { get; set; } = null!;

    [ForeignKey("TaggedUserId")]
    [InverseProperty("Tags")]
    public virtual User TaggedUser { get; set; } = null!;
}
