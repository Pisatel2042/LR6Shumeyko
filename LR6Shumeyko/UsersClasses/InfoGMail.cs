using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_SendingEmail.UsersСlasses;
using LR6Shumeyko.UsersClasses;

namespace LR6Shumeyko.UsersClasses
{
    public class InfoGMail : InfoEmail
    {
            public InfoGMail(StringPair emailAdressTo, string subject , string body) : base(emailAdressTo, subject , body) 
            {
            SmtpClientAdress = "smt.gmail.com";
            EmailAdressFrom = new StringPair("shumeyko.vasya@bk.ru", "Шумейко Василий Алексанродвич 41ИС");
            EmailPassword = "gryukcvbnzx23512@fds";
            Port = 587;
            }    }
}
