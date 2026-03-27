using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using WFA_SendingEmail.UsersСlasses;

namespace LR6Shumeyko.UsersClasses
{
    public class InfoMailRu : InfoEmail
    {
         public InfoMailRu(StringPair emailAdressTo, string sunject , string body) : base( emailAdressTo, sunject, body) 
        {
            SmtpClientAdress = "smtp.mail.ru";
            EmailAdressFrom = new StringPair("shumeyko.vasya@bk.ru", "Шумейко Василий Алексанродвич 41ИС");
            EmailPassword = "gryukcvbnzx23512@fds";
            Port = -1; 
        }
    }
}
