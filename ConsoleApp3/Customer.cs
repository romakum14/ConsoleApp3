using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Customer:BankImplementation
    {
        public static void Main(string[] args)
        {
            Bank obj=new BankImplementation();
            obj.Debit(500);
        }
    }
}