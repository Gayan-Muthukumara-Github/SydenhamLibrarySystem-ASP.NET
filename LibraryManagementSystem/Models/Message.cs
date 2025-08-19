using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Message
    {
        public int MessageID { get; set; }

        public int GuestID { get; set; }

        public string MessageText { get; set; }

        public DateTime DateTime { get; set; }

        [ForeignKey("GuestID")]
        public virtual Guest Guest { get; set; }
    }
}
