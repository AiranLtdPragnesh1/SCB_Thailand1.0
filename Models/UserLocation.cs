using System.ComponentModel.DataAnnotations;

namespace ICS_Thailand.Models
{
    public class UserLocation
    {
        [Key]
        public int ID { get; set; }
        public int UID { get; set; }
        public string UName { get; set; }
        public int LocationID { get; set; }
    }
}
