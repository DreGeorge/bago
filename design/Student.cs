using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace design
{
    internal class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Contact { get; set; }
        public string Address { get; set; }

        public Student(string firstName, string lastName, string contact, string address)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Contact = contact;
            this.Address = address;
        }
    }
}
