using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriErisimKatmani
{
    public class İslemSinifi
    {
        SqlConnection con; SqlCommand cmd;

        public İslemSinifi()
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

        #endregion
    }
}
