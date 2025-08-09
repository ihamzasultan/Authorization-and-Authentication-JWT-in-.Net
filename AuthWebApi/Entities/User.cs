using System.ComponentModel.DataAnnotations;

namespace AuthWebApi.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public  string UserName { get; set; }

        [Required]
        public  string PasswordHash { get; set; }

        public string Roles {  get; set; }
    }
}
