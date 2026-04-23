using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment01CORE
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Ispn { get; set; }
        public int yearpubliched { get; set; }
        public decimal price { get; set; }
        public int page { get; set; }
        public bool IsInStock { get; set; }

    }
}
