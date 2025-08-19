using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class IssueReturn
    {
        public int IssueReturnID { get; set; }

        public int BookID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [ForeignKey("BookID")]
        public virtual Book Book { get; set; }
    }
}
