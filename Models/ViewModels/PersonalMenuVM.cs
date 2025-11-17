using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH113555_LTW.Models.ViewModels
{
    public class PersonalMenuVM
    {
        public bool IsLoggedIn { get; set; }
        public string Username { get; set; }
        public int CartCount { get; set; }
    }
}