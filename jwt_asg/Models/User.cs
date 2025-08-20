using System.ComponentModel.DataAnnotations;

namespace jwt_asg.Models
{
    public class User
    {
        public int uid { get; set; }
        public string? uname { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }
        public string? role { get; set; }
    }
}
