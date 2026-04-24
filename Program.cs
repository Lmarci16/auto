using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Claims;
using System.Threading.Channels;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.Serialization;

namespace auto
{
    internal class Program
    {
        struct adat
        {
            public string rendszam;
            public int ora;
            public int perc;
            public int kmh;

            public adat(string Rendszam, int Ora, int Perc, int Kmh)
            {
                rendszam = Rendszam;
                ora = Ora;
                perc = Perc;
                kmh = Kmh;
            }
        }

        static void beolvas(List<adat> a)
        {
            StreamReader f=new StreamReader("jeladas.txt", Encoding.Default);
            do
            {
                string sor =f.ReadLine();
                string[] s = sor.Split("\t");
                adat seged;
                a.Add(new adat(s[0], int.Parse(s[1]), int.Parse(s[2]), int.Parse(s[3])));
            }
            while(!f.EndOfStream);
            f.Close();
        }

        static void utolso(List<adat> a)
        {
            int ora1 = 0, perc1 = 0;
            string rend="";

            for(int i = 0; i < a.Count; i++)
            {
                ora1 = a[i].ora;
                perc1 = a[i].perc;
                rend = a[i].rendszam;
            }

            Console.WriteLine("{0}:{1}, {2}\n",ora1,perc1,rend);

        }

        static void jel(List<adat> a)
        {
            string rend = "";
            for (int i = 0; i < a.Count; i++)
            {
                rend=a[i].rendszam;
                Console.Write(rend+", ");
                break;
            }

            for (int i = 0; i < a.Count; i++)
            {
                if (a[i].rendszam==rend)
                {
                    Console.Write("{0}:{1}\t", a[i].ora, a[i].perc);
                }
            }
        }

        static void hany(List<adat> a)
        {

            Console.Write("\n\nKérek egy órát: ");
            int ora2=Convert.ToInt32(Console.ReadLine());
            Console.Write("Kérek percet: ");
            int perc2 = Convert.ToInt32(Console.ReadLine());

            int szamol = 0;
            for (int i = 0;i < a.Count; i++)
            {
                if (a[i].ora==ora2 && a[i].perc==perc2)
                {
                    szamol++;
                }
            }
            Console.WriteLine("{0} jeladás történt {1}:{2} időpontban.",szamol,ora2,perc2);

        }

        static void nagy(List<adat> a)
        {
            int seb = 0;
            for(int i = 0; i < a.Count; i++)
            {
                if (a[i].kmh>seb)
                {
                    seb = a[i].kmh;
                }
            }
            Console.WriteLine("\nLegynagyobb sebesség amit mértek: {0}",seb);
            for(int i = 0;i<a.Count ; i++)
            {
                if (a[i].kmh==seb)
                {
                    Console.Write(a[i].rendszam+" ");
                }
            }
        }

        static void Main(string[] args)
        {
            List<adat> kiir =new List<adat>();
            beolvas(kiir);
            utolso(kiir);
            jel(kiir);
            hany(kiir);
            nagy(kiir);
        }
    }
}