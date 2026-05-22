using System;
using System.Collections.Generic;
using System.Text;

namespace Mohammad_Ilham_Zaki_Mubarok_2019_F_UTSPBO_E
{
    internal class SewaKendaraan
    {
        private string namaPenyewa {  get; set; }
        private int idSewa { get; set; }
        private string tipeMobil { get; set; }

    private SewaKendaraan(string nama, int id, string tipe)
        {
            namaPenyewa = nama;
            idSewa = id;
            tipeMobil = tipe;
        }
        private void tampilInfo()
        {
            Console.WriteLine($"Nama: {namaPenyewa}");
            Console.WriteLine($"Id: {idSewa}");
            Console.WriteLine($"Tipe: {tipeMobil}");
        }
    }
}
