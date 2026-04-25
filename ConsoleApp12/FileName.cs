using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class badge
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public DateTime IssuedDate { get; set; }
        public string Tier { get; set; }
        public Attendee Attendee { get; set; }  
        public int AttenId { get; set; }
    }
}
