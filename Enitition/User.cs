using System.ComponentModel.DataAnnotations;


namespace Entities
{
    //Why is User declared twice? Models/User.cs already has a User class in the Entities namespace: which one should stay?
    public class User
    {
        [EmailAddress]
        public string email { get; set; }
        [Required]
        public string firstname { get; set; }
        [Required]
        public string lastname { get; set; }
        [Required]
        public string password { get; set; }
        public int id { get; set; }
    }
}
