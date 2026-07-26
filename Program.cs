using System;
using System.Collections.Generic;

namespace SistemPerpustakaan
{
    class Program
    {
        // Data global yang dipakai seluruh program
        static List<Koleksi> daftarKoleksi = new List<Koleksi>();
        static List<Reader> daftarReader = new List<Reader>();

        static void Main(string[] args)
        {
            IsiDataAwal();

            bool jalan = true;
            while (jalan)
            {
                // --- Layar Login ---
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        SISTEM PERPUSTAKAAN             ");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine("  Masuk sebagai:");
                Console.WriteLine("  [1] Librarian");
                Console.WriteLine("  [2] Reader");
                Console.WriteLine("  [0] Keluar");
                Console.WriteLine();
                Console.Write("  Pilihan: ");
                string pilihanLogin = Console.ReadLine();
                Console.WriteLine();

                if (pilihanLogin == "0")
                {
                    Console.WriteLine("Sampai jumpa!");
                    break;
                }

                Console.Write("  Masukkan nama: ");
                string nama = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nama))
                {
                    Console.WriteLine("Nama tidak boleh kosong.");
                    Console.ReadLine();
                    continue;
                }

                if (pilihanLogin == "1")
                {
                    // Login sebagai Librarian
                    Librarian librarian = new Librarian(nama);
                    JalankanMenuLibrarian(librarian);
                }
                else if (pilihanLogin == "2")
                {
                    // Login sebagai Reader
                    // Cari reader yang sudah ada, atau buat baru
                    Reader reader = CariAtauBuatReader(nama);
                    JalankanMenuReader(reader);
                }
                else
                {
                    Console.WriteLine("Pilihan tidak valid.");
                    Console.Write("Tekan Enter untuk lanjut...");
                    Console.ReadLine();
                }
            }
        }

        // Cari reader berdasarkan nama. Jika belum ada, daftarkan otomatis.
        static Reader CariAtauBuatReader(string nama)
        {
            foreach (Reader r in daftarReader)
            {
                if (r.Nama.ToLower() == nama.ToLower())
                    return r;
            }
            Reader baru = new Reader(nama);
            daftarReader.Add(baru);
            Console.WriteLine("  Akun reader baru dibuat untuk: " + nama);
            Console.Write("  Tekan Enter untuk lanjut...");
            Console.ReadLine();
            return baru;
        }

        // ============================================================
        //   MENU LIBRARIAN
        // ============================================================

        static void JalankanMenuLibrarian(Librarian librarian)
        {
            bool jalan = true;
            while (jalan)
            {
                Console.Clear();
                // Polymorphism virtual: TampilkanMenu() versi Librarian
                librarian.TampilkanMenu();

                Console.Write("  Pilih menu: ");
                string pilihan = Console.ReadLine();
                Console.WriteLine();

                switch (pilihan)
                {
                    case "1":
                        LibrarianLihatSemuaKoleksi();
                        break;
                    case "2":
                        LibrarianTambahBukuFisik();
                        break;
                    case "3":
                        LibrarianTambahEBook();
                        break;
                    case "4":
                        LibrarianLihatSemuaReader();
                        break;
                    case "5":
                        LibrarianLihatDetailReader();
                        break;
                    case "6":
                        LibrarianStatistikPengunjung();
                        break;
                    case "0":
                        jalan = false;
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid.");
                        break;
                }

                if (jalan)
                {
                    Console.WriteLine();
                    Console.Write("Tekan Enter untuk kembali ke menu...");
                    Console.ReadLine();
                }
            }
        }

        // Librarian Menu 1: Lihat semua koleksi
        // Polymorphism virtual: TampilkanInfo() tiap koleksi berbeda
        static void LibrarianLihatSemuaKoleksi()
        {
            Console.WriteLine("--- SEMUA KOLEKSI PERPUSTAKAAN ---");
            Console.WriteLine();

            if (daftarKoleksi.Count == 0)
            {
                Console.WriteLine("Belum ada koleksi.");
                return;
            }

            for (int i = 0; i < daftarKoleksi.Count; i++)
            {
                Console.WriteLine("Koleksi #" + (i + 1));
                daftarKoleksi[i].TampilkanInfo();
                Console.WriteLine("----------------------------------------");
            }
        }

        // Librarian Menu 2: Tambah buku fisik
        static void LibrarianTambahBukuFisik()
        {
            Console.WriteLine("--- TAMBAH BUKU FISIK ---");
            Console.WriteLine();

            Console.Write("Judul       : ");
            string judul = Console.ReadLine();

            Console.Write("Pengarang   : ");
            string pengarang = Console.ReadLine();

            Console.Write("Tahun terbit: ");
            int tahun;
            int.TryParse(Console.ReadLine(), out tahun);

            Console.Write("Jml halaman : ");
            int halaman;
            int.TryParse(Console.ReadLine(), out halaman);

            Console.Write("Rak         : ");
            string rak = Console.ReadLine();

            Console.Write("Stok        : ");
            int stok;
            int.TryParse(Console.ReadLine(), out stok);

            BukuFisik buku = new BukuFisik(judul, pengarang, tahun, halaman, rak, stok);
            daftarKoleksi.Add(buku);

            Console.WriteLine();
            Console.WriteLine("Buku fisik \"" + judul + "\" berhasil ditambahkan!");
        }

        // Librarian Menu 3: Tambah ebook
        static void LibrarianTambahEBook()
        {
            Console.WriteLine("--- TAMBAH E-BOOK ---");
            Console.WriteLine();

            Console.Write("Judul       : ");
            string judul = Console.ReadLine();

            Console.Write("Pengarang   : ");
            string pengarang = Console.ReadLine();

            Console.Write("Tahun terbit: ");
            int tahun;
            int.TryParse(Console.ReadLine(), out tahun);

            Console.Write("Format file : ");
            string format = Console.ReadLine();

            Console.Write("Ukuran (MB) : ");
            double ukuran;
            double.TryParse(Console.ReadLine(), out ukuran);

            EBook ebook = new EBook(judul, pengarang, tahun, format, ukuran);
            daftarKoleksi.Add(ebook);

            Console.WriteLine();
            Console.WriteLine("E-Book \"" + judul + "\" berhasil ditambahkan!");
        }

        // Librarian Menu 4: Lihat semua reader terdaftar
        static void LibrarianLihatSemuaReader()
        {
            Console.WriteLine("--- DAFTAR READER TERDAFTAR ---");
            Console.WriteLine();

            if (daftarReader.Count == 0)
            {
                Console.WriteLine("Belum ada reader yang terdaftar.");
                return;
            }

            for (int i = 0; i < daftarReader.Count; i++)
            {
                Reader r = daftarReader[i];
                int aktif = r.GetPinjamanAktif().Count;
                Console.WriteLine("[" + (i + 1) + "] " + r.Nama
                    + " — Pinjaman aktif: " + aktif);
            }
        }

        // Librarian Menu 5: Lihat detail satu reader
        static void LibrarianLihatDetailReader()
        {
            Console.WriteLine("--- LIHAT DETAIL READER ---");
            Console.WriteLine();

            if (daftarReader.Count == 0)
            {
                Console.WriteLine("Belum ada reader yang terdaftar.");
                return;
            }

            for (int i = 0; i < daftarReader.Count; i++)
            {
                Console.WriteLine("[" + (i + 1) + "] " + daftarReader[i].Nama);
            }
            Console.WriteLine("[0] Batal");
            Console.WriteLine();
            Console.Write("Pilih nomor reader: ");

            int pilihan;
            if (!int.TryParse(Console.ReadLine(), out pilihan)
                || pilihan < 0 || pilihan > daftarReader.Count)
            {
                Console.WriteLine("Pilihan tidak valid.");
                return;
            }
            if (pilihan == 0) return;

            Reader reader = daftarReader[pilihan - 1];
            List<CatatanPinjam> aktif = reader.GetPinjamanAktif();

            Console.WriteLine();
            Console.WriteLine("Detail Reader: " + reader.Nama);
            Console.WriteLine("Pinjaman aktif: " + aktif.Count + " koleksi");
            Console.WriteLine("----------------------------------------");

            if (aktif.Count == 0)
            {
                Console.WriteLine("Tidak ada pinjaman aktif.");
            }
            else
            {
                foreach (CatatanPinjam cp in aktif)
                {
                    int terlambat = cp.HitungHariTerlambat();
                    decimal denda = cp.Koleksi.HitungDenda(terlambat);

                    Console.WriteLine("Koleksi      : " + cp.Koleksi.Judul);
                    Console.WriteLine("Tgl pinjam   : " + cp.TanggalPinjam.ToString("dd MMM yyyy"));
                    Console.WriteLine("Batas kembali: " + cp.TanggalKembali.ToString("dd MMM yyyy"));

                    if (terlambat > 0)
                    {
                        Console.WriteLine("Status       : TERLAMBAT " + terlambat + " hari");
                        Console.WriteLine("Denda        : Rp " + denda.ToString("N0"));
                    }
                    else
                    {
                        Console.WriteLine("Sisa hari    : " + cp.HitungSisaHari() + " hari");
                        Console.WriteLine("Denda        : -");
                    }
                    Console.WriteLine("----------------------------------------");
                }
            }
        }

        // ============================================================
        //   MENU READER
        // ============================================================

        static void JalankanMenuReader(Reader reader)
        {
            bool jalan = true;
            while (jalan)
            {
                Console.Clear();
                // Polymorphism virtual: TampilkanMenu() versi Reader
                reader.TampilkanMenu();

                Console.Write("  Pilih menu: ");
                string pilihan = Console.ReadLine();
                Console.WriteLine();

                switch (pilihan)
                {
                    case "1":
                        ReaderLihatSemuaKoleksi();
                        break;
                    case "2":
                        ReaderPinjamKoleksi(reader);
                        break;
                    case "3":
                        ReaderKembalikanKoleksi(reader);
                        break;
                    case "4":
                        ReaderLihatKoleksiSaya(reader);
                        break;
                    case "5":
                        ReaderCekDenda(reader);
                        break;
                    case "6":
                        ReaderBacaDiTempat(reader);
                        break;
                    case "0":
                        jalan = false;
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid.");
                        break;
                }

                if (jalan)
                {
                    Console.WriteLine();
                    Console.Write("Tekan Enter untuk kembali ke menu...");
                    Console.ReadLine();
                }
            }
        }

        // Reader Menu 1: Lihat semua koleksi
        // Polymorphism virtual: TampilkanInfo() tiap koleksi berbeda
        static void ReaderLihatSemuaKoleksi()
        {
            Console.WriteLine("--- SEMUA KOLEKSI PERPUSTAKAAN ---");
            Console.WriteLine();

            if (daftarKoleksi.Count == 0)
            {
                Console.WriteLine("Belum ada koleksi.");
                return;
            }

            for (int i = 0; i < daftarKoleksi.Count; i++)
            {
                Console.WriteLine("Koleksi #" + (i + 1));
                daftarKoleksi[i].TampilkanInfo();
                Console.WriteLine("----------------------------------------");
            }
        }

        // Reader Menu 2: Pinjam koleksi
        // Polymorphism interface: Pinjam() dipanggil lewat IBisaDipinjam
        static void ReaderPinjamKoleksi(Reader reader)
        {
            Console.WriteLine("--- PINJAM KOLEKSI ---");
            Console.WriteLine();

            // Cek batas maksimal 3 pinjaman aktif
            if (reader.GetPinjamanAktif().Count >= 3)
            {
                Console.WriteLine("Anda sudah meminjam 3 koleksi (batas maksimal).");
                Console.WriteLine("Kembalikan koleksi terlebih dahulu.");
                return;
            }

            // Tampilkan koleksi yang tersedia
            List<int> indexTersedia = new List<int>();
            for (int i = 0; i < daftarKoleksi.Count; i++)
            {
                Koleksi k = daftarKoleksi[i];
                bool tersedia = true;

                // Buku fisik: cek stok
                if (k is BukuFisik)
                {
                    BukuFisik bf = (BukuFisik)k;
                    if (bf.Stok <= 0) tersedia = false;
                }

                if (tersedia)
                {
                    indexTersedia.Add(i);
                    string tipe = (k is EBook) ? "(E-Book)" : "(Buku Fisik)";
                    Console.WriteLine("[" + indexTersedia.Count + "] "
                        + k.Judul + " - " + k.Pengarang + " " + tipe);
                }
            }

            if (indexTersedia.Count == 0)
            {
                Console.WriteLine("Tidak ada koleksi yang tersedia saat ini.");
                return;
            }

            Console.WriteLine("[0] Batal");
            Console.WriteLine();
            Console.Write("Pilih nomor koleksi: ");

            int pilihan;
            if (!int.TryParse(Console.ReadLine(), out pilihan)
                || pilihan < 0 || pilihan > indexTersedia.Count)
            {
                Console.WriteLine("Pilihan tidak valid.");
                return;
            }
            if (pilihan == 0) return;

            Console.WriteLine();

            // Polymorphism interface: cast ke IBisaDipinjam, panggil Pinjam()
            Koleksi koleksiDipilih = daftarKoleksi[indexTersedia[pilihan - 1]];
            IBisaDipinjam koleksiInterface = koleksiDipilih as IBisaDipinjam;
            koleksiInterface.Pinjam(reader);
        }

        // Reader Menu 3: Kembalikan koleksi (pinjam biasa ATAU baca di tempat)
        // Polymorphism interface: Kembalikan() dipanggil lewat IBisaDipinjam
        // Abstraction: HitungDenda() berbeda tiap subclass, dihitung otomatis
        static void ReaderKembalikanKoleksi(Reader reader)
        {
            Console.WriteLine("--- KEMBALIKAN KOLEKSI ---");
            Console.WriteLine();

            List<CatatanPinjam> aktif = reader.GetPinjamanAktif();

            if (aktif.Count == 0)
            {
                Console.WriteLine("Anda tidak sedang meminjam atau membaca koleksi apapun.");
                return;
            }

            for (int i = 0; i < aktif.Count; i++)
            {
                CatatanPinjam cp = aktif[i];
                string tipe = (cp.Koleksi is EBook) ? "(E-Book)" : "(Buku Fisik)";
                string aktivitas = cp.TipeAktivitas == "BacaDiTempat" ? "[Baca di Tempat]" : "[Pinjam]";
                string statusWaktu = "";

                if (cp.TipeAktivitas == "BacaDiTempat")
                {
                    double sisaJam = cp.HitungSisaJam();
                    double jamLewat = cp.HitungJamLewat();
                    statusWaktu = jamLewat > 0
                        ? "Lewat " + jamLewat + " jam"
                        : "Sisa " + sisaJam + " jam";
                }
                else
                {
                    int terlambat = cp.HitungHariTerlambat();
                    statusWaktu = terlambat > 0
                        ? "TERLAMBAT " + terlambat + " hari"
                        : "Sisa " + cp.HitungSisaHari() + " hari";
                }

                Console.WriteLine("[" + (i + 1) + "] " + aktivitas + " "
                    + cp.Koleksi.Judul + " " + tipe + " — " + statusWaktu);
            }

            Console.WriteLine("[0] Batal");
            Console.WriteLine();
            Console.Write("Pilih nomor koleksi yang ingin dikembalikan: ");

            int pilihan;
            if (!int.TryParse(Console.ReadLine(), out pilihan)
                || pilihan < 0 || pilihan > aktif.Count)
            {
                Console.WriteLine("Pilihan tidak valid.");
                return;
            }
            if (pilihan == 0) return;

            Console.WriteLine();
            CatatanPinjam catatanDipilih = aktif[pilihan - 1];

            if (catatanDipilih.TipeAktivitas == "BacaDiTempat")
            {
                // Kembalikan baca di tempat: tidak ada denda, stok tidak berubah
                catatanDipilih.SudahDikembalikan = true;
                Console.WriteLine("Sesi baca di tempat \"" + catatanDipilih.Koleksi.Judul
                    + "\" selesai. Terima kasih!");
            }
            else
            {
                // Polymorphism interface: cast ke IBisaDipinjam, panggil Kembalikan()
                // Di dalam Kembalikan(), HitungDenda() (Abstraction) dipanggil otomatis
                Koleksi koleksiDipilih = catatanDipilih.Koleksi;
                IBisaDipinjam koleksiInterface = koleksiDipilih as IBisaDipinjam;
                koleksiInterface.Kembalikan(reader);
            }
        }

        // Reader Menu 4: Lihat koleksi yang sedang dipinjam
        static void ReaderLihatKoleksiSaya(Reader reader)
        {
            Console.WriteLine("--- KOLEKSI SAYA (" + reader.Nama + ") ---");
            Console.WriteLine();

            List<CatatanPinjam> aktif = reader.GetPinjamanAktif();

            if (aktif.Count == 0)
            {
                Console.WriteLine("Anda belum meminjam koleksi apapun.");
                return;
            }

            foreach (CatatanPinjam cp in aktif)
            {
                int terlambat = cp.HitungHariTerlambat();
                cp.Koleksi.TampilkanInfo();
                Console.WriteLine("Tgl pinjam   : " + cp.TanggalPinjam.ToString("dd MMM yyyy"));
                Console.WriteLine("Batas kembali: " + cp.TanggalKembali.ToString("dd MMM yyyy"));

                if (terlambat > 0)
                {
                    Console.WriteLine("Status       : TERLAMBAT " + terlambat + " hari");
                }
                else
                {
                    Console.WriteLine("Sisa hari    : " + cp.HitungSisaHari() + " hari");
                }
                Console.WriteLine("----------------------------------------");
            }
        }

        // Reader Menu 5: Cek total denda aktif
        // Abstraction: HitungDenda() dipanggil lewat referensi Koleksi,
        // hasilnya berbeda untuk BukuFisik (kena denda) dan EBook (Rp 0)
        static void ReaderCekDenda(Reader reader)
        {
            Console.WriteLine("--- CEK DENDA (" + reader.Nama + ") ---");
            Console.WriteLine();

            List<CatatanPinjam> aktif = reader.GetPinjamanAktif();

            if (aktif.Count == 0)
            {
                Console.WriteLine("Anda tidak sedang meminjam koleksi apapun.");
                return;
            }

            decimal totalDenda = 0;
            bool adaDenda = false;

            foreach (CatatanPinjam cp in aktif)
            {
                int terlambat = cp.HitungHariTerlambat();
                decimal denda = cp.Koleksi.HitungDenda(terlambat);

                string statusDenda = denda > 0
                    ? "Rp " + denda.ToString("N0") + " (" + terlambat + " hari telat)"
                    : "Tidak ada denda";

                Console.WriteLine(cp.Koleksi.Judul + " : " + statusDenda);
                totalDenda += denda;
                if (denda > 0) adaDenda = true;
            }

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Total denda  : Rp " + totalDenda.ToString("N0"));

            if (!adaDenda)
            {
                Console.WriteLine("Semua pinjaman masih dalam batas waktu.");
            }
        }

        // Reader Menu 6: Baca di tempat (khusus Buku Fisik, maks 10 jam, stok tidak berkurang)
        static void ReaderBacaDiTempat(Reader reader)
        {
            Console.WriteLine("--- BACA DI TEMPAT ---");
            Console.WriteLine();

            // Tampilkan hanya Buku Fisik yang stoknya ada
            List<int> indexTersedia = new List<int>();
            for (int i = 0; i < daftarKoleksi.Count; i++)
            {
                if (daftarKoleksi[i] is BukuFisik)
                {
                    BukuFisik bf = (BukuFisik)daftarKoleksi[i];
                    if (bf.Stok > 0)
                    {
                        // Cek reader belum sedang baca buku ini di tempat
                        bool sudahAktif = false;
                        foreach (CatatanPinjam cp in reader.RiwayatPeminjaman)
                        {
                            if (cp.Koleksi == bf && !cp.SudahDikembalikan
                                && cp.TipeAktivitas == "BacaDiTempat")
                            {
                                sudahAktif = true;
                                break;
                            }
                        }
                        if (!sudahAktif)
                        {
                            indexTersedia.Add(i);
                            Console.WriteLine("[" + indexTersedia.Count + "] "
                                + bf.Judul + " - " + bf.Pengarang
                                + "  (Stok: " + bf.Stok + ")");
                        }
                    }
                }
            }

            if (indexTersedia.Count == 0)
            {
                Console.WriteLine("Tidak ada Buku Fisik yang tersedia untuk dibaca di tempat.");
                return;
            }

            Console.WriteLine("[0] Batal");
            Console.WriteLine();
            Console.Write("Pilih nomor buku: ");

            int pilihan;
            if (!int.TryParse(Console.ReadLine(), out pilihan)
                || pilihan < 0 || pilihan > indexTersedia.Count)
            {
                Console.WriteLine("Pilihan tidak valid.");
                return;
            }
            if (pilihan == 0) return;

            // Buat catatan baca di tempat — stok tidak dikurangi
            Koleksi koleksiDipilih = daftarKoleksi[indexTersedia[pilihan - 1]];
            CatatanPinjam catatan = new CatatanPinjam(koleksiDipilih, reader.Nama, "BacaDiTempat");
            reader.RiwayatPeminjaman.Add(catatan);

            Console.WriteLine();
            Console.WriteLine("Selamat membaca \"" + koleksiDipilih.Judul + "\"!");
            Console.WriteLine("Jam mulai    : " + catatan.JamMulai.ToString("HH:mm, dd MMM yyyy"));
            Console.WriteLine("Batas waktu  : " + catatan.BatasJam.ToString("HH:mm, dd MMM yyyy")
                + "  (maks 10 jam)");
            Console.WriteLine("Gunakan menu [3] Kembalikan Koleksi untuk mengakhiri sesi.");
        }

        // Librarian Menu 6: Statistik pengunjung harian
        // Menghitung jumlah reader unik yang beraktivitas (pinjam + baca di tempat) per hari
        static void LibrarianStatistikPengunjung()
        {
            Console.WriteLine("--- STATISTIK PENGUNJUNG HARIAN ---");
            Console.WriteLine();

            if (daftarReader.Count == 0)
            {
                Console.WriteLine("Belum ada reader yang terdaftar.");
                return;
            }

            // Kumpulkan semua catatan dari seluruh reader
            // Key: tanggal (DateTime.Date), Value: list detail aktivitas
            // Menggunakan List of pair sederhana tanpa Dictionary agar tetap mudah dibaca
            List<DateTime> tanggalUnik = new List<DateTime>();
            List<List<string>> detailPerTanggal = new List<List<string>>();
            List<List<string>> readerPerTanggal = new List<List<string>>();

            foreach (Reader r in daftarReader)
            {
                foreach (CatatanPinjam cp in r.RiwayatPeminjaman)
                {
                    DateTime tgl = cp.TanggalPinjam.Date;
                    string labelAktivitas = cp.TipeAktivitas == "BacaDiTempat"
                        ? "Baca di tempat"
                        : "Pinjam";
                    string detail = "  - " + r.Nama.PadRight(15)
                        + ": " + labelAktivitas + " \"" + cp.Koleksi.Judul + "\"";

                    // Cari apakah tanggal ini sudah ada
                    int idxTgl = -1;
                    for (int i = 0; i < tanggalUnik.Count; i++)
                    {
                        if (tanggalUnik[i] == tgl)
                        {
                            idxTgl = i;
                            break;
                        }
                    }

                    if (idxTgl == -1)
                    {
                        // Tanggal baru
                        tanggalUnik.Add(tgl);
                        detailPerTanggal.Add(new List<string> { detail });
                        readerPerTanggal.Add(new List<string> { r.Nama });
                    }
                    else
                    {
                        // Tanggal sudah ada — tambah detail
                        detailPerTanggal[idxTgl].Add(detail);

                        // Hitung reader unik per hari
                        if (!readerPerTanggal[idxTgl].Contains(r.Nama))
                            readerPerTanggal[idxTgl].Add(r.Nama);
                    }
                }
            }

            if (tanggalUnik.Count == 0)
            {
                Console.WriteLine("Belum ada aktivitas peminjaman tercatat.");
                return;
            }

            // Tampilkan dari tanggal terbaru ke terlama
            for (int i = tanggalUnik.Count - 1; i >= 0; i--)
            {
                int jumlahPengunjung = readerPerTanggal[i].Count;
                Console.WriteLine(tanggalUnik[i].ToString("dd MMM yyyy")
                    + " — " + jumlahPengunjung + " pengunjung");

                foreach (string d in detailPerTanggal[i])
                    Console.WriteLine(d);

                Console.WriteLine();
            }

            // Total keseluruhan
            int totalSeluruhHari = 0;
            foreach (List<string> rList in readerPerTanggal)
                totalSeluruhHari += rList.Count;

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Total hari tercatat : " + tanggalUnik.Count + " hari");
            Console.WriteLine("Total kunjungan     : " + totalSeluruhHari);
        }

        // ============================================================
        //   DATA AWAL
        // ============================================================

        static void IsiDataAwal()
        {
            daftarKoleksi.Add(new BukuFisik("Pemrograman C#", "John Doe", 2022, 350, "Rak A1", 3));
            daftarKoleksi.Add(new BukuFisik("Belajar OOP", "Jane Smith", 2021, 280, "Rak A2", 2));
            daftarKoleksi.Add(new BukuFisik("Struktur Data", "Alan Turing", 2020, 410, "Rak B1", 1));
            daftarKoleksi.Add(new EBook("Clean Code", "Robert Martin", 2020, "PDF", 5.2));
            daftarKoleksi.Add(new EBook("Design Patterns", "Gang of Four", 2019, "EPUB", 3.8));
            daftarKoleksi.Add(new EBook("The Pragmatic Programmer", "David Thomas", 2018, "PDF", 7.1));
        }
    }
}
