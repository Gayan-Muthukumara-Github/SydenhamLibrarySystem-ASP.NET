using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class CD
    {
        public int CDID { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public bool Available { get; set; } = true;
    }
}
