using System;

namespace SistemPerpustakaan
{
    // Class pembantu untuk menyimpan data satu transaksi aktivitas
    // Encapsulation: semua data disimpan rapi lewat properti
    // Mendukung dua tipe aktivitas: "Pinjam" dan "BacaDiTempat"
    public class CatatanPinjam
    {
        public Koleksi Koleksi { get; set; }
        public string NamaPeminjam { get; set; }
        public string TipeAktivitas { get; set; }   // "Pinjam" atau "BacaDiTempat"
        public bool SudahDikembalikan { get; set; }

        // Properti khusus tipe Pinjam (durasi 7 hari)
        public DateTime TanggalPinjam { get; set; }
        public DateTime TanggalKembali { get; set; }

        // Properti khusus tipe BacaDiTempat (durasi 10 jam)
        public DateTime JamMulai { get; set; }
        public DateTime BatasJam { get; set; }

        // Constructor untuk Pinjam biasa (bawa pulang, 7 hari)
        public CatatanPinjam(Koleksi koleksi, string namaPeminjam)
        {
            this.Koleksi = koleksi;
            this.NamaPeminjam = namaPeminjam;
            this.TipeAktivitas = "Pinjam";
            this.TanggalPinjam = DateTime.Now;
            this.TanggalKembali = DateTime.Now.AddDays(7);
            this.SudahDikembalikan = false;
        }

        // Constructor untuk Baca di Tempat (10 jam, stok tidak berkurang)
        public CatatanPinjam(Koleksi koleksi, string namaPeminjam, string tipeAktivitas)
        {
            this.Koleksi = koleksi;
            this.NamaPeminjam = namaPeminjam;
            this.TipeAktivitas = tipeAktivitas;
            this.TanggalPinjam = DateTime.Now;      // dipakai untuk statistik harian
            this.JamMulai = DateTime.Now;
            this.BatasJam = DateTime.Now.AddHours(10);
            this.SudahDikembalikan = false;
        }

        // Hitung berapa hari sudah terlambat (khusus tipe Pinjam)
        public int HitungHariTerlambat()
        {
            if (TipeAktivitas != "Pinjam") return 0;
            if (SudahDikembalikan) return 0;

            int hariTerlambat = (int)(DateTime.Now - TanggalKembali).TotalDays;
            return hariTerlambat > 0 ? hariTerlambat : 0;
        }

        // Hitung sisa hari sebelum deadline (khusus tipe Pinjam)
        public int HitungSisaHari()
        {
            if (TipeAktivitas != "Pinjam") return 0;
            int sisaHari = (int)(TanggalKembali - DateTime.Now).TotalDays;
            return sisaHari > 0 ? sisaHari : 0;
        }

        // Hitung sisa jam baca di tempat (khusus tipe BacaDiTempat)
        public double HitungSisaJam()
        {
            if (TipeAktivitas != "BacaDiTempat") return 0;
            double sisaJam = (BatasJam - DateTime.Now).TotalHours;
            return sisaJam > 0 ? Math.Round(sisaJam, 1) : 0;
        }

        // Hitung berapa jam sudah melebihi batas (khusus tipe BacaDiTempat)
        public double HitungJamLewat()
        {
            if (TipeAktivitas != "BacaDiTempat") return 0;
            double jamLewat = (DateTime.Now - BatasJam).TotalHours;
            return jamLewat > 0 ? Math.Round(jamLewat, 1) : 0;
        }
    }
}
