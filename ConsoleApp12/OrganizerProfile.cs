using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class OrganizerProfile
    {
        public int Id { get; set; }
        public string Bio { get; set; }
        public string Website { get; set; }
        public string logoUrl { get; set; }
        public int OrganizerId { get; set; }
        public oraganizer Organizer { get; set; }
    }
}
