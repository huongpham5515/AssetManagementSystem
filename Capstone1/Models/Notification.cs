using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Capstone1.Models;

namespace Capstone.Models
{
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }
        public int UserID { get; set; }

        [ForeignKey("UserID")]
        public User User { get; set; }

        public int? ActorUserId { get; set; }
        [ForeignKey("ActorUserId")]
        public User ActorUser { get; set; }
        public NotificationType Type { get; set; }

        [MaxLength(50)]
        public string EntityType { get; set; }
        public int EntityID { get; set; }

        [MaxLength(255)]
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; }
    }
}
