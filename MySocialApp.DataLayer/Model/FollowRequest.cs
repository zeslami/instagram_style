using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MySocialApp.DataLayer.Model;

public partial class FollowRequest
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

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
}
