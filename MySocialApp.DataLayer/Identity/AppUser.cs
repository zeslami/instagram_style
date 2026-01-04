using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer.Identity
{
    

    public class AppUser 
        {
            public string FullName { get; set; }
            public byte[]? ProfileImage { get; set; }
            public string? Bio { get; set; }
            public DateTime? CreatedAt { get; set; }
        }
    

}
