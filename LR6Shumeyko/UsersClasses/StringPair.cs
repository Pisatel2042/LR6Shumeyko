using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR6Shumeyko
{
    public class StringPair
    {
        private string _emailAdres;
        public string EmailAdress { get { return _emailAdres; } set { _name = String.IsNullOrWhiteSpace(value) ? throw new ArgumentNullException(nameof(_emailAdres)) : value; } }
        private string _name;
        public string Name { get { return _name; } set { _name = String.IsNullOrWhiteSpace(value) ? throw new ArgumentNullException(nameof(_name)) : value; } }

        public StringPair(string emailAdres,  string name)
        {
            EmailAdress = emailAdres;
            Name = name;
        }
    }
}
