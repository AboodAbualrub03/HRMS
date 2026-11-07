using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    public class User
    {
        public long Id { get; set; }

        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        public string HashedPassword { get; set; } = string.Empty;

        public bool IsAdmin { get; set; }


    }
}
