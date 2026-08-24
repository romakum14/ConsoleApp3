using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    abstract public class Bank
    {
        int amt;
        abstract public void Credit(int amt);
        abstract public void Debit(int amt);

        abstract public bool Login(int amt);
       
          void BankInf()
        {
            Console.WriteLine("SBI VKI");
        }

    }
}
