using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Development.Models
{
    
    public class BookRental
    {

        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int IsReturned { get; set; }
    }
}
