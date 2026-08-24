using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class BankImplementation : Bank
    {
        int bal = 12000;
        int password = 1997;
        

        public override void Credit(int amt)
        {
            if(Login(1997))
            {
                bal += amt;
                Console.WriteLine(bal);

            }
            else
            {
                Console.WriteLine("invalid password");
            }
        }

        public override void Debit(int amt)
        {
            if (Login(1997))
            {
                bal -= amt;
                Console.WriteLine(bal);
                

            }
            else
            {
                Console.WriteLine("invalid password");
            }
        }

        

        public override bool Login(int password)
        {
            if(password==1997)
            {
                return true;
            }
           else
            {
               
             return false;
            }
        }
    }
}
