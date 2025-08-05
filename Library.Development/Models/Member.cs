using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Development.Models
{
    public class Member
    {
        public int MemberId { get; set; }       // Primary key
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime MembershipDate { get; set; }
    }
}
