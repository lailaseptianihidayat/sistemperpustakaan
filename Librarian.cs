using System;

namespace SistemPerpustakaan
{
    // Inheritance: Librarian mewarisi properti dan method dari User
    public class Librarian : User
    {
        // Constructor: memanggil constructor parent dengan base()
        public Librarian(string nama) : base(nama, "Librarian")
        {
        }

        // Polymorphism (virtual): override TampilkanMenu() dari parent
        // Menampilkan menu khusus librarian
        public override void TampilkanMenu()
        {
            base.TampilkanMenu();
            Console.WriteLine("  [1] Lihat Semua Koleksi");
            Console.WriteLine("  [2] Tambah Buku Fisik");
            Console.WriteLine("  [3] Tambah E-Book");
            Console.WriteLine("  [4] Lihat Semua Reader");
            Console.WriteLine("  [5] Lihat Detail Reader");
            Console.WriteLine("  [6] Statistik Pengunjung Harian");
            Console.WriteLine("  [0] Keluar");
            Console.WriteLine();
        }
    }
}
