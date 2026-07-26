# 📚 Sistem Perpustakaan Sederhana

Program konsol berbasis **C#** yang mensimulasikan sistem manajemen perpustakaan dengan menerapkan 4 pilar **Object Oriented Programming (OOP)**.

---

## 🗂️ Tentang Program

Program ini dibuat sebagai Tugas UAS mata kuliah Pemrograman. Sistem ini memiliki dua jenis pengguna dengan menu yang berbeda — **Librarian** untuk pengelolaan, dan **Reader** untuk aktivitas membaca dan meminjam.

---

## ✅ Fitur

### Reader
- Lihat semua koleksi perpustakaan
- Pinjam koleksi (Buku Fisik / E-Book) — durasi **7 hari**
- Kembalikan koleksi + hitung denda otomatis
- Baca buku di tempat — durasi maks **10 jam**
- Lihat koleksi yang sedang dipinjam
- Cek total denda aktif

### Librarian
- Lihat semua koleksi beserta stok
- Tambah Buku Fisik baru
- Tambah E-Book baru
- Lihat semua reader terdaftar
- Lihat detail pinjaman per reader
- Statistik pengunjung harian

---

## 🏗️ Struktur Kode

```
SistemPerpustakaan/
├── IBisaDipinjam.cs     → Interface: Pinjam() & Kembalikan()
├── CatatanPinjam.cs     → Class data transaksi aktivitas
├── Koleksi.cs           → Abstract class koleksi (parent)
├── BukuFisik.cs         → Subclass buku fisik
├── EBook.cs             → Subclass e-book
├── User.cs              → Abstract class pengguna (parent)
├── Reader.cs            → Subclass reader
├── Librarian.cs         → Subclass librarian
└── Program.cs           → Main program & menu interaktif
```

---

## 🧱 Penerapan 4 Pilar OOP

| Pilar | Diterapkan Pada |
|---|---|
| **Encapsulation** | `Koleksi`, `User`, `CatatanPinjam` — field `private`, akses lewat properti |
| **Inheritance** | `BukuFisik` & `EBook` → `Koleksi` / `Reader` & `Librarian` → `User` |
| **Polymorphism** | Virtual: `TampilkanInfo()`, `TampilkanMenu()` / Interface: `Pinjam()`, `Kembalikan()` |
| **Abstraction** | `HitungDenda()` abstract di `Koleksi` — implementasi berbeda tiap subclass |

---

## ⚙️ Cara Menjalankan

**Requirement:** Visual Studio dengan .NET Framework 4.7.2

1. Clone repository ini
   ```bash
   git clone https://github.com/[username]/[nama-repo].git
   ```
2. Buka file `SistemPerpustakaan.sln` di Visual Studio
3. Tekan **F5** atau klik **Start** untuk menjalankan program

---

## 📋 Aturan Bisnis

| Aturan | Nilai |
|---|---|
| Durasi pinjam | 7 hari |
| Durasi baca di tempat | Maks 10 jam |
| Denda Buku Fisik | Rp 1.000 / hari keterlambatan |
| Denda E-Book | Rp 0 |
| Batas pinjam per reader | Maks 3 koleksi aktif |
| Stok E-Book | Tidak terbatas |

---

## 🖥️ Tampilan Program

```
========================================
        SISTEM PERPUSTAKAAN
========================================

  Masuk sebagai:
  [1] Librarian
  [2] Reader
  [0] Keluar

  Pilihan: _
```

---

*Tugas UAS — Mata Kuliah Pemrograman*
