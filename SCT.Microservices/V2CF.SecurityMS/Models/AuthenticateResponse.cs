using SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SecurityMS.Models
{
    public class AuthenticateResponse
    {
        public int User_Id { get; set; }
        public string Email { get; set; }
        public byte Status { get; set; }
        public DateTime Create_On { get; set; }
        public DateTime? Suspended_On { get; set; }
        public DateTime? Last_Login { get; set; }
        public string Token { get; set; }

        public AuthenticateResponse(User user, string token)
        {
            User_Id = user.User_Id;
            Email = user.Email;
            Status = user.Status;
            Create_On = user.Create_On;
            Suspended_On = user.Suspended_On;
            Last_Login = user.Last_Login;
            Token = token;
        }
    }
}
