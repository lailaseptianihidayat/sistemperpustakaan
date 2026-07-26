using System;

namespace SistemPerpustakaan
{
    // Inheritance: BukuFisik mewarisi semua properti dan method dari Koleksi
    // Polymorphism via interface: mengimplementasi IBisaDipinjam
    public class BukuFisik : Koleksi, IBisaDipinjam
    {
        // Properti tambahan khusus buku fisik
        public int JumlahHalaman { get; set; }
        public string RakPenyimpanan { get; set; }
        public int Stok { get; set; }   // stok berkurang saat dipinjam

        // Constructor: memanggil constructor parent dengan base()
        public BukuFisik(string judul, string pengarang, int tahunTerbit,
                         int jumlahHalaman, string rakPenyimpanan, int stok)
            : base(judul, pengarang, tahunTerbit)
        {
            this.JumlahHalaman = jumlahHalaman;
            this.RakPenyimpanan = rakPenyimpanan;
            this.Stok = stok;
        }

        // Polymorphism (virtual): override TampilkanInfo() dari parent
        public override void TampilkanInfo()
        {
            Console.WriteLine("[Buku Fisik]");
            base.TampilkanInfo();
            Console.WriteLine("Halaman    : " + JumlahHalaman);
            Console.WriteLine("Rak        : " + RakPenyimpanan);
            Console.WriteLine("Stok       : " + Stok + " tersisa");
        }

        // Abstraction: implementasi HitungDenda()
        // Denda Rp 1.000 per hari setelah melewati 7 hari
        public override decimal HitungDenda(int hariTerlambat)
        {
            decimal dendaPerHari = 1000;
            return hariTerlambat * dendaPerHari;
        }

        // Polymorphism (interface): implementasi Pinjam() dari IBisaDipinjam
        // Stok dikurangi dan catatan pinjam ditambahkan ke reader
        public void Pinjam(Reader reader)
        {
            if (Stok <= 0)
            {
                Console.WriteLine("Maaf, stok \"" + Judul + "\" habis.");
                return;
            }

            // Cek apakah reader sudah pinjam buku ini
            foreach (CatatanPinjam cp in reader.RiwayatPeminjaman)
            {
                if (cp.Koleksi == this && !cp.SudahDikembalikan)
                {
                    Console.WriteLine("Anda sudah meminjam \"" + Judul + "\".");
                    return;
                }
            }

            Stok--;
            CatatanPinjam catatan = new CatatanPinjam(this, reader.Nama);
            reader.RiwayatPeminjaman.Add(catatan);

            Console.WriteLine("\"" + Judul + "\" berhasil dipinjam oleh " + reader.Nama + ".");
            Console.WriteLine("Batas kembali: " + catatan.TanggalKembali.ToString("dd MMM yyyy"));
        }

        // Polymorphism (interface): implementasi Kembalikan() dari IBisaDipinjam
        // Stok ditambah kembali dan catatan pinjam ditandai selesai
        public void Kembalikan(Reader reader)
        {
            CatatanPinjam catatanAktif = null;

            foreach (CatatanPinjam cp in reader.RiwayatPeminjaman)
            {
                if (cp.Koleksi == this && !cp.SudahDikembalikan)
                {
                    catatanAktif = cp;
                    break;
                }
            }

            if (catatanAktif == null)
            {
                Console.WriteLine("Anda tidak meminjam \"" + Judul + "\".");
                return;
            }

            int hariTerlambat = catatanAktif.HitungHariTerlambat();
            decimal denda = HitungDenda(hariTerlambat);

            if (denda > 0)
            {
                Console.WriteLine("Keterlambatan : " + hariTerlambat + " hari");
                Console.WriteLine("Denda         : Rp " + denda.ToString("N0"));
            }
            else
            {
                Console.WriteLine("Tidak ada denda. Tepat waktu!");
            }

            catatanAktif.SudahDikembalikan = true;
            Stok++;
            Console.WriteLine("\"" + Judul + "\" berhasil dikembalikan. Stok sekarang: " + Stok);
        }
    }
}
