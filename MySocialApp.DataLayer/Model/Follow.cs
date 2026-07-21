using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer.Model
{
    public class Follow
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("FollowerID")]
        public int FollowerId { get; set; }

        [Column("FollowingID")]
        public int FollowingId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime FollowedAt { get; set; }

        [ForeignKey(nameof(FollowerId))]
        public User Follower { get; set; } = null!;

        [ForeignKey(nameof(FollowingId))]
        public User Following { get; set; } = null!;
    }

}
