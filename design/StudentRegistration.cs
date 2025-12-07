using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace design
{
    internal class StudentRegistration
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public StudentRegistration(int id, string email, string password)
        {
            this.Id = id;
            this.Email = email;
            this.Password = password;
        }
    }
}
