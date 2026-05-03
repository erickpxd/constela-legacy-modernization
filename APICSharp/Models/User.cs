using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace C__API.Models
{
    public class User
    {
        public string username { get; set; }

        public string login { get; set; }

        public string password { get; set; }

        public override string ToString()
        {
            return $"username: [{username}], login: [{login}], password: [{password}]";
        }
    }
}
