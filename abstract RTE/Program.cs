using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace abstract_RTE
{
    abstract class HMWBS
    {
        public void billdetails()
        {
            Console.WriteLine("HMWBS bill generated");
        }
        public abstract void getbill(double units);
    }
    class residentialcustomers : HMWBS
    {
        public override void getbill(double units)
        {
            double bill = units * 7;
            Console.WriteLine("Residental Customers bill is" + bill);
        }
    }
          class commericalcustomers : HMWBS
          {
            public override void getbill(double units)
            {
                double bill = units * 10;
                Console.WriteLine("Commerical Customers bill is" + bill);

            }
          }
    class industrycustomers : HMWBS
    {
        public override void getbill(double units)
        {
            double bill = units * 15;
            Console.WriteLine("industry Customers bill is" + bill);
        }
    }
    class agriculturecustomers : HMWBS
    {
        public override void getbill(double units)
        {
            double bill = units * 0;
            Console.WriteLine("Agriculture Customers bill is" + bill);
        }
    }






    internal class Program
    {
        static void Main(string[] args)
        {
            HMWBS obj = new  residentialcustomers();
            obj.billdetails();
            Console.WriteLine("enter number of units consumed");
            double unit = Convert.ToDouble(Console.ReadLine());
            obj.getbill(unit);
            obj=new commericalcustomers();
            obj.getbill(unit);
            obj= new industrycustomers();
            obj.getbill(unit);
            obj=new agriculturecustomers();
            obj.getbill(unit);

        }
    }
}
