using System;
using System.Collections.Generic;
using System.IO;

namespace Belepteto
{
    class TanuloAdat
    {
        public string azonosito;
        public int ora;
        public int perc;
        public int kod;
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<TanuloAdat> adatok = new List<TanuloAdat>();
            string[] fajl = File.ReadAllLines("bedat.txt");

            for (int i = 0; i < fajl.Length; i++)
            {
                string[] s = fajl[i].Split(' ');
                string[] ido = s[1].Split(':');

                TanuloAdat uj = new TanuloAdat();
                uj.azonosito = s[0];
                uj.ora = int.Parse(ido[0]);
                uj.perc = int.Parse(ido[1]);
                uj.kod = int.Parse(s[2]);

                adatok.Add(uj);
            }

            Console.WriteLine("2. feladat");
            TanuloAdat elso = null;
            TanuloAdat utolso = null;

            foreach (var a in adatok)
            {
                if (a.kod == 1 && elso == null) elso = a;
                if (a.kod == 2) utolso = a;
            }

            Console.WriteLine("Az első tanuló {0:D2}:{1:D2}-kor lépett be a főkapun.", elso.ora, elso.perc);
            Console.WriteLine("Az utolsó tanuló {0:D2}:{1:D2}-kor lépett ki a főkapun.", utolso.ora, utolso.perc);

            StreamWriter sw = new StreamWriter("kesok.txt");
            foreach (var a in adatok)
            {
                int idoPercben = a.ora * 60 + a.perc;
                if (a.kod == 1 && idoPercben >= 471 && idoPercben <= 495)
                {
                    sw.WriteLine("{0:D2}:{1:D2} {2}", a.ora, a.perc, a.azonosito);
                }
            }
            sw.Close();

            Console.WriteLine("4. feladat");
            int ebedelt = 0;
            foreach (var a in adatok)
            {
                if (a.kod == 3) ebedelt++;
            }
            Console.WriteLine("A menzán aznap {0} tanuló ebédelt.", ebedelt);

            Console.WriteLine("5. feladat");
            List<string> konyvtarosok = new List<string>();
            foreach (var a in adatok)
            {
                if (a.kod == 4 && !konyvtarosok.Contains(a.azonosito))
                {
                    konyvtarosok.Add(a.azonosito);
                }
            }
            Console.WriteLine("Aznap {0} tanuló kölcsönzött a könyvtárban.", konyvtarosok.Count);

            if (konyvtarosok.Count > ebedelt)
            {
                Console.WriteLine("Többen voltak a könyvtárban, mint a menzán.");
            }
            else
            {
                Console.WriteLine("Nem voltak többen a könyvtárban, mint a menzán.");
            }

            Console.WriteLine("6. feladat");
            Console.WriteLine("Az érintett tanulók:");
            foreach (var a in adatok)
            {
                int p = a.ora * 60 + a.perc;
                if (a.kod == 2 && p >= 650 && p <= 660)
                {
                    Console.Write(a.azonosito + " ");
                }
            }
            Console.WriteLine();

            Console.WriteLine("7. feladat");
            Console.Write("Egy tanuló azonosítója=");
            string bekert = Console.ReadLine();

            int elso_ido = -1;
            int utolso_ido = -1;

            foreach (var a in adatok)
            {
                if (a.azonosito == bekert)
                {
                    int p = a.ora * 60 + a.perc;
                    if (elso_ido == -1) elso_ido = p;
                    utolso_ido = p;
                }
            }

            if (elso_ido == -1)
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
            }
            else
            {
                int diff = utolso_ido - elso_ido;
                Console.WriteLine("A tanuló érkezése és távozása között {0} óra {1} perc telt el.", diff / 60, diff % 60);
            }
        }
    }
}