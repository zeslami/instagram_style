using System;
<<<<<<< HEAD
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySocialApp.DataLayer.Model;

public class FollowRequest
=======
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MySocialApp.DataLayer.Model;

public partial class FollowRequest
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

<<<<<<< HEAD
    // فرستنده
    [Column("SenderID")]
    public int SenderId { get; set; }

    [ForeignKey(nameof(SenderId))]
    public User Sender { get; set; } = null!;

    // گیرنده
    [Column("ReceiverID")]
    public int ReceiverId { get; set; }

    [ForeignKey(nameof(ReceiverId))]
    public User Receiver { get; set; } = null!;

    [StringLength(50)]
    public string Status { get; set; } = "Pending";

    [Column(TypeName = "datetime")]
    public DateTime RequestedAt { get; set; } = DateTime.Now;
=======
    [Column("SenderID")]
    public int SenderId { get; set; }

    [Column("ReceiverID")]
    public int ReceiverId { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RequestedAt { get; set; }

    [ForeignKey("ReceiverId")]
    [InverseProperty("FollowRequestReceivers")]
    public virtual User Receiver { get; set; } = null!;

    [ForeignKey("SenderId")]
    [InverseProperty("FollowRequestSenders")]
    public virtual User Sender { get; set; } = null!;
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
}
