using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPolaSegitiga
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                TampilkanMenu();
                int pilihan = InputAngka("masukkan pola yang diinginkan : ");
                int jumlah = InputJumlahBintang();
                switch (pilihan)
                {
                    case 1: SikuSiku(jumlah); break;
                    case 2: SikuSikuTerbalik(jumlah); break;
                    case 3: DuaSikuSiku(jumlah); break;
                    case 4: DuaSikuSikuTerbalik(jumlah); break;
                    case 5: SamaSisi(jumlah); break;
                    case 6: SamaSisiTerbalik(jumlah); break;
                    default: Console.WriteLine("pilih pola dari angka 1 hingga 6 saja"); break;
                }
                if (!UlangProgram())
                {
                    break;
                }
                Console.Clear();
                {

                }


            }
        }
        static int InputJumlahBintang()
        {
            return InputAngka("masukkan jumlah bintang : ");
        }
        static int InputAngka(string pesan)
        {
            int angka;
            while (true)
            {
                Console.Write(pesan);
                if (int.TryParse(Console.ReadLine(), out angka) && angka > 0)
                {
                    return angka;
                    Console.WriteLine("input tidak valid. masukkan angka lebih dari 0");

                }
            }
        }
        static void TampilkanMenu()
        {
            Console.WriteLine("");
            PilihPola();
            Console.WriteLine(new string('=', 50));

        }
        static void PilihPola()
        {
            Console.WriteLine("1. segitiga siku-siku");
            Console.WriteLine("2. segitiga siku-siku terbalik");
            Console.WriteLine("3. dua segitiga siku-siku");
            Console.WriteLine("4. dua segitiga siku-siku terbalik");
            Console.WriteLine("5. dua segitiga sama sisi");
            Console.WriteLine("6. dua segitiga sama sisi terbalik");
        }

        static bool UlangProgram()
        {
            Console.Write("Ingin Mengulang ? (Y/N) ");
            string input = Console.ReadLine()?.ToLower();
            return input == "y";
        }
        static void SikuSiku(int n)
        {
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(new string('*', i));
            }
        }
        static void SikuSikuTerbalik(int n)
        {
            for (int i = n - 1; i > 0; i--)
            {
                Console.WriteLine(new string('*', i));
            }
        }
        static void DuaSikuSiku(int n)
        {
            int spasi = 2 * n;
            for (int i = 1; i <= n; i++)
            {
                Console.Write(new string('*', i));
                Console.Write(new string(' ', spasi));
                Console.Write(new string('*', i));
                Console.WriteLine("");
                spasi -= 2;
            }
        }
        static void DuaSikuSikuTerbalik(int n)
        {
            int spasi = 2;
            for (int i = n; i >= 0; i--)
            {
                Console.Write(new string('*', i));
                Console.Write(new string(' ', spasi));
                Console.Write(new string('*', i));
                Console.WriteLine("");
                spasi += 2;

            }
        }
        static void SamaSisi(int n)
        {
            for (int i = 1; i < n; i++)
            {
                Console.Write(new string(' ', n - i));
                Console.Write(new string('*', 2 * i - 1));
                Console.WriteLine("");
            }

        }
        static void SamaSisiTerbalik(int n)
        {
            for (int i = n; i > 0; i--)
            {
                Console.Write(new string(' ', n - i));
                Console.Write(new string('*', 2 * i - 1));
                Console.WriteLine("");
            }
        }
    }
    
}
