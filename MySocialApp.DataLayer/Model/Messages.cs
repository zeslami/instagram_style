using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer.Model
{
    public class Message
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

       

        [Column("SenderID")]
        public int SenderId { get; set; }

        [Column("ReceiverID")]
        public int ReceiverId { get; set; }

        public string TextMessage { get; set; } = null!;

        public string? MediaUrl { get; set; }

        public bool IsSeen { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime SentAt { get; set; }

        

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; } = null!;

        [ForeignKey(nameof(ReceiverId))]
        public User Receiver { get; set; } = null!;
    }

}
