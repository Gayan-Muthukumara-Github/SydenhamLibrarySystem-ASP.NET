using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Admin
    {
        public int AdminID { get; set; }
        public string AdminUserName { get; set; }
        public string Password { get; set; }
    }
}
