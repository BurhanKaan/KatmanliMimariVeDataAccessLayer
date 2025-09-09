using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriErisimKatmani
{
    public class IslemSinifi
    {
        SqlConnection con; SqlCommand cmd;

        public IslemSinifi()
        {
            //con = new SqlConnection(@"Data Source=KAAN\SQLEXPRESS;Initial Catalog=NORTHWND;Integrated Security=True");
            con = new SqlConnection(BaglantiYollari.LocalYol);
            cmd = con.CreateCommand();
        }

        #region Kategori Metotları

        //Kategori Ekleme
        public bool kategoriekle(string isim, string aciklama)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Categories (CategoryName, Description) VALUES (@isim, @aciklama)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", isim);
                cmd.Parameters.AddWithValue("@aciklama", aciklama);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool kategoriekle(Kategori kat)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Categories (CategoryName, Description) VALUES (@i, @a)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@i", kat.isim);
                cmd.Parameters.AddWithValue("@a", kat.aciklama);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public List<Kategori> KategoriListele()
        {
            List<Kategori> kategoriler = new List<Kategori>();
            try
            {
                cmd.CommandText = "SELECT CategoryID, CategoryName, Description FROM Categories";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategori kat = new Kategori();
                    kat.ID = reader.GetInt32(0);
                    kat.isim = reader.GetString(1);
                    kat.aciklama = reader.GetString(2);
                    kategoriler.Add(kat);
                }
                return kategoriler;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public void Sil(int katID)
        {
            try
            {
                cmd.CommandText = "DELETE FROM Categories WHERE CategoryID = @id";
                cmd.Parameters.Clear();
                con.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                con.Close();
            }
        }

        public bool kategoriduzenle(Kategori kat)
        {
            try
            {
                cmd.CommandText = "UPDATE Categories SET CategoryName = @i, Description = @a WHERE CategoryID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@i", kat.isim);
                cmd.Parameters.AddWithValue("@a", kat.aciklama);
                //SqlParameter sp = new SqlParameter("@id", kat.ID);
                //cmd.Parameters.Add(sp);
                cmd.Parameters.AddWithValue("@id", kat.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool KategoriIsimKontrol(string isim)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Categories WHERE CategoryName = @cn";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@cn", isim);
                con.Open() ;

                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                con.Close();
            }
        }

        #endregion

        #region Ürün Metotları

        public List<Urun> UrunListele()
        {
            List<Urun> urunler = new List<Urun>();
            try
            {
                cmd.CommandText = "SELECT P.ProductID, P.ProductName, P.SupplierID, S.CompanyName, P.CategoryID, C.CategoryName, p.UnitPrice, P.UnitsInStock, P.ReorderLevel, P.Discontinued FROM Products AS P JOIN Suppliers AS S ON P.SupplierID = S.SupplierID JOIN Categories AS C ON P.CategoryID = C.CategoryID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Urun u = new Urun();
                    u.UrunID = reader.GetInt32(0);
                    u.UrunAdi = reader.GetString(1);
                    u.TedarikciID = reader.GetInt32(2);
                    u.Tedarikci = reader.GetString(3);
                    u.KategoriID = reader.GetInt32(4);
                    u.Kategori = reader.GetString(5);
                    u.Fiyat = reader.GetDecimal(6);
                    u.Stok = reader.GetInt16(7);
                    u.GuvenlikStok = reader.GetInt16(8);
                    u.SatistaMi = reader.GetBoolean(9);
                    urunler.Add(u);
                }
                return urunler;
            }
            catch
            {
                return null;    
            }
            finally
            {
                con.Close();
            }
        }

        public List<Urun> UrunListele(bool satisdurum)
        {
            List<Urun> urunler = new List<Urun>();
            try
            {
                cmd.CommandText = "SELECT P.ProductID, P.ProductName, P.SupplierID, S.CompanyName, P.CategoryID, C.CategoryName, p.UnitPrice, P.UnitsInStock, P.ReorderLevel, P.Discontinued FROM Products AS P JOIN Suppliers AS S ON P.SupplierID = S.SupplierID JOIN Categories AS C ON P.CategoryID = C.CategoryID WHERE P.Discontinued = @sd";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Urun u = new Urun();
                    u.UrunID = reader.GetInt32(0);
                    u.UrunAdi = reader.GetString(1);
                    u.TedarikciID = reader.GetInt32(2);
                    u.Tedarikci = reader.GetString(3);
                    u.KategoriID = reader.GetInt32(4);
                    u.Kategori = reader.GetString(5);
                    u.Fiyat = reader.GetDecimal(6);
                    u.Stok = reader.GetInt16(7);
                    u.GuvenlikStok = reader.GetInt16(8);
                    u.SatistaMi = reader.GetBoolean(9);
                    urunler.Add(u);
                }
                return urunler;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public bool UrunEkle(Urun urun)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Products (ProductName, SupplierID, CategoryID, UnitPrice, UnitsInStock, ReorderLevel, Discontinued) VALUES (@un, @tid, @kid, @fiyat, @stok, @guvenlikstok, @satista)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@un", urun.UrunAdi);
                cmd.Parameters.AddWithValue("@tid", urun.TedarikciID);
                cmd.Parameters.AddWithValue("@kid", urun.KategoriID);
                cmd.Parameters.AddWithValue("@fiyat", urun.Fiyat);
                cmd.Parameters.AddWithValue("@stok", urun.Stok);
                cmd.Parameters.AddWithValue("@guvenlikstok", urun.GuvenlikStok);
                cmd.Parameters.AddWithValue("@satista", urun.SatistaMi);
                con.Open();
                cmd.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool UrunDuzenle(Urun urun)
        {
            try
            {
                cmd.CommandText = "UPDATE Products SET ProductName = @un, SupplierID = @tid, CategoryID = @kid, UnitPrice = @fiyat, UnitsInStock = @stok, ReorderLevel = @guvenlikstok, Discontinued = @satista WHERE ProductID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@un", urun.UrunAdi);
                cmd.Parameters.AddWithValue("@tid", urun.TedarikciID);
                cmd.Parameters.AddWithValue("@kid", urun.KategoriID);
                cmd.Parameters.AddWithValue("@fiyat", urun.Fiyat);
                cmd.Parameters.AddWithValue("@stok", urun.Stok);
                cmd.Parameters.AddWithValue("@guvenlikstok", urun.GuvenlikStok);
                cmd.Parameters.AddWithValue("@satista", urun.SatistaMi);
                cmd.Parameters.AddWithValue("@id", urun.UrunID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public void UrunSil(int urunID)
        {
            try
            {
                cmd.CommandText = "DELETE FROM Products WHERE ProductID = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", urunID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                con.Close();
            }
        }

        public bool UrunIsimKontrol(string isim)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE ProductName = @pn";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@pn", isim);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                con.Close();
            }
        }

        #region Tedarikçiye göre sıralama



        #endregion

        #endregion


        #region ÖDEV-Güncelle kategoriye göre getir tedarikçiye göre getir sil tedarikçiler personeller ve ürünler satışlar


        #endregion

    }
}

