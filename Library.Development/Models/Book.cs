using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Development.Models
{
    
    public class Book
    {
        public int BookId { get; set; }         // Primary key
        public string Title { get; set; }
        public string Author { get; set; }
        public int Available { get; set; }      // Number of copies available
    }
}

