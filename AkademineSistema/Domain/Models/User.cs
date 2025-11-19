using System;
using System.Collections.Generic;

namespace AkademineSistema.Domain.Models
{
    public abstract class User
    {
        public int Id { get; set; }

        private string _firstName;
        private string _lastName;
    

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value ?? throw new ArgumentNullException(nameof(value)); }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value ?? throw new ArgumentNullException(nameof(value)); }
        }


        public DateTime CreatedDate { get; set; }

        protected User(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            CreatedDate = DateTime.Now;
        }

        
    }
}