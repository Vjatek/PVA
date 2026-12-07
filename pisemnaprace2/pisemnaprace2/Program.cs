using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.CodeDom;

namespace pisemnaprace2
{
    internal class Program
    {
        static int binarni(float[] pole, float hledany)
        {
            int levy = 0;
            int pravy = pole.Length - 1;
            int vysledek = -1;

            while(levy <= pravy)
            {
                int stred = (levy + pravy) / 2;
                if (pole[stred] == hledany)
                {
                    vysledek = stred;
                    pravy = stred - 1;
                }
                else if (pole[stred] > hledany)
                {
                    levy = stred + 1;
                }
                else
                {
                    pravy = stred - 1;
                }
            }
            return vysledek;
        }
        static void Main(string[] args)
        {
            float[] pole = new float[1000];
            string cestaksouboru = @"C:\Users\L20240036\Desktop\cisla.txt";

            StreamReader sr = new StreamReader(cestaksouboru);
            for(int i = 0; i< pole.Length; i++)
            {
                pole[i] = float.Parse(sr.ReadLine().Replace('.', ','));
                Console.Write(pole[i] + ",");
            }
            sr.Close();

            Console.WriteLine();
            Console.Write("zadej hledane cislo");
            float hledany = float.Parse(Console.ReadLine().Replace('.',','));
            int pozice = binarni(pole, hledany);

            if(pozice != -1)
            {
                Console.WriteLine("Číslo " + hledany + " nalezeno na indexu " + pozice);
            }
            else
            {
                Console.WriteLine("Číslo " + hledany + " na indexu nenalezeno ");
            }
            Console.ReadKey();
        }
    }
}
    

