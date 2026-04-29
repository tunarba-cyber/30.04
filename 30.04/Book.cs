using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _30._04
{
    internal class Book
    {
        public string _name {  get; set; }
        public string _author { get; set; }
        public bool _isaviable { get; set; } = true;

        public void GetInfo()
        {
            Console.WriteLine($"Name: {_name}\nAuthor: {_author}\nIs Aviable: {_isaviable}");
        }
    }
}
