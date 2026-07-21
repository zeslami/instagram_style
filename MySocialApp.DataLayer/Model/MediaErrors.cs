using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer.Model
{
    public class MediaError
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("UserID")]
        public int UserId { get; set; }

        [StringLength(500)]
        public string Url { get; set; } = null!;

        public string ErrorMessage { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }

}
