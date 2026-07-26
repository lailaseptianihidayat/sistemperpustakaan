using System;

namespace SistemPerpustakaan
{
    // Interface untuk semua koleksi yang bisa dipinjam
    // Polymorphism via interface: BukuFisik dan EBook mengimplementasi
    // interface ini dengan cara berbeda
    public interface IBisaDipinjam
    {
        void Pinjam(Reader reader);
        void Kembalikan(Reader reader);
    }
}
