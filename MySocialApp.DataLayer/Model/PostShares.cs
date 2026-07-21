using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer.Model
{
    public class PostShare
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("FromUserID")]
        public int FromUserId { get; set; }

        [Column("ToUserID")]
        public int ToUserId { get; set; }

        [Column("PostID")]
        public int PostId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

        public bool IsSeen { get; set; }

        [ForeignKey(nameof(FromUserId))]
        public User FromUser { get; set; } = null!;

        [ForeignKey(nameof(ToUserId))]
        public User ToUser { get; set; } = null!;

        [ForeignKey(nameof(PostId))]
        public Post Post { get; set; } = null!;
    }
}
