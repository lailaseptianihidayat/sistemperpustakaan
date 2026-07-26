using System;

namespace SistemPerpustakaan
{
    // Abstract class sebagai parent dari semua jenis pengguna
    // Encapsulation: field private, diakses lewat properti
    // Abstraction: TampilkanMenu() abstract, wajib diimplementasi subclass
    public abstract class User
    {
        // --- Encapsulation: field private ---
        private string nama;
        private string peran;

        // --- Properti public ---
        public string Nama
        {
            get { return nama; }
            set { nama = value; }
        }

        public string Peran
        {
            get { return peran; }
            set { peran = value; }
        }

        // --- Constructor ---
        public User(string nama, string peran)
        {
            this.nama = nama;
            this.peran = peran;
        }

        // --- Virtual method: bisa di-override subclass ---
        // Polymorphism via virtual
        public virtual void TampilkanMenu()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("        SISTEM PERPUSTAKAAN             ");
            Console.WriteLine("  " + peran + "  |  Halo, " + nama + "!");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }
    }
}
