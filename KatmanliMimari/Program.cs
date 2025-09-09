using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeriErisimKatmani;

namespace KatmanliMimari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IslemSinifi islem = new IslemSinifi();

            #region Kategori Listele

            //List<Kategori> kategoris = islem.KategoriListele();

            //foreach (Kategori kategori in kategoris)
            //{
            //    Console.WriteLine($"{kategori.ID} - {kategori.isim} - {kategori.aciklama}");
            //}

            #endregion

            #region Kategori Ekle

            //Kategori kat = new Kategori();
            //kat.isim = "Kalorifer";
            //kat.aciklama = "Sıcak su ile ısıtılır";

            //if (islem.KategoriIsimKontrol(kat.isim))
            //{
            //    if (islem.kategoriekle(kat))
            //    {
            //        Console.WriteLine("Ekleme Başarılı");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Ekleme Başarısız");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Bu isimde kategori zaten var");
            //}

            #endregion

            #region Ürün Listeleyelim

            //List<Urun> urunler = islem.UrunListele();

            //foreach (Urun urun in urunler)
            //{
            //    if(!urun.SatistaMi)
            //    {
            //        Console.WriteLine($"{urun.UrunID} - {urun.UrunAdi} - {urun.Tedarikci} - {urun.Kategori} - {urun.Fiyat} - {urun.Stok}");
            //    }
            //}

            #endregion

            #region Satışı devam eden ürünler

            //List<Urun> urunler = islem.UrunListele(false);

            //foreach (Urun urun in urunler)
            //{
            //        Console.WriteLine($"{urun.UrunID} - {urun.UrunAdi} - {urun.Tedarikci} - {urun.Kategori} - {urun.Fiyat} - {urun.Stok}");
            //}

            #endregion

            #region Ürün Ekle

            //Urun u = new Urun();
            //u.UrunAdi = "Palamut Lakerdası";
            //u.TedarikciID = 8;
            //u.KategoriID = 5;
            //u.Fiyat = 450;
            //u.Stok = 1000;
            //u.GuvenlikStok = 100;
            //u.SatistaMi = false;
            //if (islem.UrunEkle(u))
            //{
            //    Console.WriteLine("Ürün Eklendi");
            //}
            //else
            //{
            //    Console.WriteLine("Ürün Eklenemedi");
            //}

            #endregion

            #region Ürün güncelle

            //Urun g = new Urun();

            //g.UrunID = 1;
            //g.UrunAdi = "Palamut";
            //g.TedarikciID = 8;
            //g.KategoriID = 5;
            //g.Fiyat = 450;
            //g.Stok = 1000;
            //g.GuvenlikStok = 100;
            //g.SatistaMi = false;
            //if (islem.UrunDuzenle(g))
            //{
            //    Console.WriteLine("Ürün Güncellendi");
            //}
            //else
            //{
            //    Console.WriteLine("Ürün Güncellenemedi");
            //}

            #endregion

            #region Tedarikçiye Göre Getir



            #endregion

        }
    }
}
