using System;
namespace Uppgift7_2
{
    class Program
    {
        static void Main(string[] args)
        {
            buss pp = new buss();
            pp.name = "Ann";
            pp.antalåk = 10;
            pp.kostnad = 15.50;
            pp.plånbok = 100;
            
            pp.öka();
            
        }
    }
}