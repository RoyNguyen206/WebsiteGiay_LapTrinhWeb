using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Website_Giay.ViewModels
{
    public class AuthViewModels
    {


        public LoginViewModel Login { get; set; }
        public RegisterViewModel Register { get; set; }
        public string ActiveForm { get; set; }

        public AuthViewModels()
        {
            Login = new LoginViewModel();
            Register = new RegisterViewModel();
            ActiveForm = "login";
        }
    }
}