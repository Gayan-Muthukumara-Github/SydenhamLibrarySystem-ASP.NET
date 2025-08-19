using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace LibraryManagementSystem.Models
{
    public class Reservation
    {
        public int ReservationID { get; set; }

        public int GuestID { get; set; }
        public int BookID { get; set; }
        public DateTime ReservationDate { get; set; }

        [ForeignKey("GuestID")]
        public virtual Guest Guest { get; set; }

        [ForeignKey("BookID")]
        public virtual Book Book { get; set; }
    }
}
