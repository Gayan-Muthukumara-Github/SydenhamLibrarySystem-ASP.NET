using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int BookID { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public string ISBN { get; set; }

        public bool Available { get; set; } = true;

        public virtual ICollection<Reservation> Reservations { get; set; }
        public virtual ICollection<IssueReturn> IssueReturns { get; set; }
    }
}
