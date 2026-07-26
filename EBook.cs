using System;

namespace SistemPerpustakaan
{
    // Inheritance: EBook mewarisi semua properti dan method dari Koleksi
    // Polymorphism via interface: mengimplementasi IBisaDipinjam
    public class EBook : Koleksi, IBisaDipinjam
    {
        // Properti tambahan khusus ebook
        public string FormatFile { get; set; }
        public double UkuranMB { get; set; }
        // Stok ebook tidak terbatas karena bersifat digital

        // Constructor: memanggil constructor parent dengan base()
        public EBook(string judul, string pengarang, int tahunTerbit,
                     string formatFile, double ukuranMB)
            : base(judul, pengarang, tahunTerbit)
        {
            this.FormatFile = formatFile;
            this.UkuranMB = ukuranMB;
        }

        // Polymorphism (virtual): override TampilkanInfo() dari parent
        public override void TampilkanInfo()
        {
            Console.WriteLine("[E-Book]");
            base.TampilkanInfo();
            Console.WriteLine("Format     : " + FormatFile);
            Console.WriteLine("Ukuran     : " + UkuranMB + " MB");
            Console.WriteLine("Stok       : Tidak terbatas");
        }

        // Abstraction: implementasi HitungDenda()
        // EBook tidak dikenakan denda karena bersifat digital
        public override decimal HitungDenda(int hariTerlambat)
        {
            return 0;
        }

        // Polymorphism (interface): implementasi Pinjam() dari IBisaDipinjam
        // EBook bisa dipinjam banyak reader sekaligus
        public void Pinjam(Reader reader)
        {
            // Cek apakah reader sudah mengakses ebook ini
            foreach (CatatanPinjam cp in reader.RiwayatPeminjaman)
            {
                if (cp.Koleksi == this && !cp.SudahDikembalikan)
                {
                    Console.WriteLine("Anda sudah mengakses \"" + Judul + "\".");
                    return;
                }
            }

            CatatanPinjam catatan = new CatatanPinjam(this, reader.Nama);
            reader.RiwayatPeminjaman.Add(catatan);

            Console.WriteLine("\"" + Judul + "\" berhasil diakses oleh " + reader.Nama + ".");
            Console.WriteLine("Link unduhan dikirim. Akses berlaku hingga: "
                + catatan.TanggalKembali.ToString("dd MMM yyyy"));
        }

        // Polymorphism (interface): implementasi Kembalikan() dari IBisaDipinjam
        // EBook dikembalikan dengan mencabut akses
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
                Console.WriteLine("Anda tidak sedang mengakses \"" + Judul + "\".");
                return;
            }

            catatanAktif.SudahDikembalikan = true;
            Console.WriteLine("Akses \"" + Judul + "\" telah dicabut. Tidak ada denda.");
        }
    }
}
