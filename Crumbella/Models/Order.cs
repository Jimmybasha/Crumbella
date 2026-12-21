using System.ComponentModel.DataAnnotations;

namespace Crumbella.Models
{
    public class Order
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string UserId { get; set; }
        
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Address { get; set; }
        
        [Phone]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// When the order was placed, stored in UTC. PostgreSQL's timestamp with
        /// time zone column only accepts UTC values, and UTC keeps the stored
        /// value independent of the server's own time zone.
        /// </summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        private static readonly TimeZoneInfo EgyptZone = ResolveEgyptZone();

        private static TimeZoneInfo ResolveEgyptZone()
        {
            foreach (var id in new[] { "Africa/Cairo", "Egypt Standard Time" })
            {
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(id);
                }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }

            return TimeZoneInfo.Utc;
        }

        /// <summary>
        /// The order date as people see it, in Egypt time.
        /// </summary>
        public DateTime OrderDateLocal =>
            TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(OrderDate, DateTimeKind.Utc),
                EgyptZone
            );

        public List<OrderItem> OrderItems { get; set; }

    }
}
