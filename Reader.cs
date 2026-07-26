using System;
using System.Collections.Generic;

namespace SistemPerpustakaan
{
    // Inheritance: Reader mewarisi properti dan method dari User
    public class Reader : User
    {
        // Tambahan khusus reader: riwayat semua peminjaman
        public List<CatatanPinjam> RiwayatPeminjaman { get; set; }

        // Constructor: memanggil constructor parent dengan base()
        public Reader(string nama) : base(nama, "Reader")
        {
            RiwayatPeminjaman = new List<CatatanPinjam>();
        }

        // Polymorphism (virtual): override TampilkanMenu() dari parent
        // Menampilkan menu khusus reader
        public override void TampilkanMenu()
        {
            base.TampilkanMenu();
            Console.WriteLine("  [1] Lihat Semua Koleksi");
            Console.WriteLine("  [2] Pinjam Koleksi");
            Console.WriteLine("  [3] Kembalikan Koleksi");
            Console.WriteLine("  [4] Lihat Koleksi Saya");
            Console.WriteLine("  [5] Cek Denda Saya");
            Console.WriteLine("  [6] Baca di Tempat");
            Console.WriteLine("  [0] Keluar");
            Console.WriteLine();
        }

        // Ambil daftar pinjaman yang masih aktif (belum dikembalikan)
        public List<CatatanPinjam> GetPinjamanAktif()
        {
            List<CatatanPinjam> aktif = new List<CatatanPinjam>();
            foreach (CatatanPinjam cp in RiwayatPeminjaman)
            {
                if (!cp.SudahDikembalikan)
                {
                    aktif.Add(cp);
                }
            }
            return aktif;
        }
    }
}
