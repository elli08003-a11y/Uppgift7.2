using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Uppgift7_2
{
    internal class buss
    {
        public string name;
        public int antalåk;
        public double plånbok;
        public double kostnad;

        public void namn()
        {
            Console.WriteLine("Namn "+name);
        }
        public void Åk()
        {
            Console.WriteLine("Du har "+ antalåk);
        }
        public void bok()
        {
            Console.WriteLine("I din plånbok har du "+plånbok + "Kr");
        }
        public void öka()
        {
            while (antalåk != 0)
            {
               
                Console.WriteLine(name);
                Console.WriteLine("Vill du åkar en gång skriv [1] om du vill köpa mer skriv [2]");
                int i = int.Parse(Console.ReadLine());
                Console.Clear();
                switch (i)
                {
                    case 2:
                        if (kostnad > plånbok)
                        {
                            Console.WriteLine("Du kan inte köpa mer åk");
                        }
                        else
                        {
                            antalåk++;
                            plånbok = plånbok - kostnad;
                            Console.WriteLine("Du har " + plånbok + " åk var och " + antalåk + " åk kvar");
                        }
                        break;
                    case 1:
                        if (antalåk <= 0)
                        {
                            break;
                        }
                        else
                        {
                            antalåk--;
                            Console.WriteLine("Du har " + antalåk + " åk kvar");
                        }
                        break;


                }
               
            }
            
        }
    }

   
}
