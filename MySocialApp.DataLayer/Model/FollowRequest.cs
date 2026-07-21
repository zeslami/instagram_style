using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySocialApp.DataLayer.Model;

public class FollowRequest
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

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
}
