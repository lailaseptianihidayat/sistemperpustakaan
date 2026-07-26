using System;

namespace SistemPerpustakaan
{
    // Abstract class sebagai parent dari semua jenis koleksi perpustakaan
    // Encapsulation: field disimpan private, diakses lewat properti public
    // Abstraction: HitungDenda() abstract, wajib diimplementasi subclass
    public abstract class Koleksi
    {
        // --- Encapsulation: field private ---
        private string judul;
        private string pengarang;
        private int tahunTerbit;

        // --- Properti public ---
        public string Judul
        {
            get { return judul; }
            set { judul = value; }
        }

        public string Pengarang
        {
            get { return pengarang; }
            set { pengarang = value; }
        }

        public int TahunTerbit
        {
            get { return tahunTerbit; }
            set { tahunTerbit = value; }
        }

        // --- Constructor ---
        public Koleksi(string judul, string pengarang, int tahunTerbit)
        {
            this.judul = judul;
            this.pengarang = pengarang;
            this.tahunTerbit = tahunTerbit;
        }

        // --- Virtual method: bisa di-override subclass ---
        // Polymorphism via virtual
        public virtual void TampilkanInfo()
        {
            Console.WriteLine("Judul      : " + judul);
            Console.WriteLine("Pengarang  : " + pengarang);
            Console.WriteLine("Tahun      : " + tahunTerbit);
        }

        // --- Abstract method: WAJIB diimplementasi subclass ---
        // Abstraction
        public abstract decimal HitungDenda(int hariTerlambat);
    }
}
