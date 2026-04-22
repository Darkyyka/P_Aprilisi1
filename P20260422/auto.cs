using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace P20260422
{
    internal class auto
    {
         int Sorszam;
         string   Marka;
        string Modell;
        int Gyartasi_ev; 
         string   Szin;
        int Eladottdb;
        double AtlagEladasi;

        public auto(int sorszam, string marka, string modell, int gyartasi_ev, string szin, int eladottdb, double atlagEladasi)
        {
            Sorszam = sorszam;
            Marka = marka;
            Modell = modell;
            Gyartasi_ev = gyartasi_ev;
            Szin = szin;
            Eladottdb = eladottdb;
            AtlagEladasi = atlagEladasi;
        }

        public int Sorszam1 { get => Sorszam; set => Sorszam = value; }
        public string Marka1 { get => Marka; set => Marka = value; }
        public string Modell1 { get => Modell; set => Modell = value; }
        public int Gyartasi_ev1 { get => Gyartasi_ev; set => Gyartasi_ev = value; }
        public string Szin1 { get => Szin; set => Szin = value; }
        public int Eladottdb1 { get => Eladottdb; set => Eladottdb = value; }
        public double AtlagEladasi1 { get => AtlagEladasi; set => AtlagEladasi = value; }

        public static List<auto> Beolvas(string fNev)
        {
            List<auto> autoList = new List<auto>();

            string[] sorok=File.ReadAllLines(fNev);
            for(int i=1; i< sorok.Length; i++)
            {
               string[] mezok= sorok[i].Split(';');
                auto a=new auto(int.Parse(mezok[0]), mezok[1], mezok[2], int.Parse(mezok[3]), mezok[4], int.Parse(mezok[5]), double.Parse(mezok[6]));
                autoList.Add(a);
            }

            return autoList;
        }
        
    }
}
