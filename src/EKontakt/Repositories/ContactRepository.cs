using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EKontakt.Models;
using EKontakt.Services;

namespace EKontakt.Repositories
{
    public sealed class ContactRepository
    {
        private readonly string connectionString;

        public ContactRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Nedostaje konfiguracija baze podataka.");
            this.connectionString = connectionString;
        }

        public static ContactRepository FromConfiguration()
        {
            string value = Environment.GetEnvironmentVariable("EKONTAKT_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(value))
            {
                var setting = ConfigurationManager.ConnectionStrings["connstrng"];
                value = setting == null ? null : setting.ConnectionString;
            }
            return new ContactRepository(value);
        }

        public DataTable GetContacts(string keyword, int? categoryId)
        {
            const string sql = @"SELECT c.IDKorisnika, c.Ime, c.Prezime, c.Broj, c.Adresa, c.Pol,
                              k.NazivKategorije, c.IDKategorije
                              FROM dbo.EKontaktDB c JOIN dbo.KategorijaKontakta k ON c.IDKategorije = k.IDKategorije
                              WHERE (@categoryId IS NULL OR c.IDKategorije = @categoryId)
                                AND (c.Ime LIKE @keyword ESCAPE N'~' OR c.Prezime LIKE @keyword ESCAPE N'~'
                                  OR c.Broj LIKE @keyword ESCAPE N'~' OR c.Adresa LIKE @keyword ESCAPE N'~'
                                  OR c.Pol LIKE @keyword ESCAPE N'~' OR k.NazivKategorije LIKE @keyword ESCAPE N'~'
                                  OR CONVERT(nvarchar(20), c.IDKorisnika) LIKE @keyword ESCAPE N'~')
                              ORDER BY c.IDKorisnika";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@categoryId", SqlDbType.Int).Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;
                command.Parameters.Add("@keyword", SqlDbType.NVarChar, 402).Value = SearchPattern.Contains(keyword);
                using (var adapter = new SqlDataAdapter(command))
                {
                    var result = new DataTable();
                    adapter.Fill(result);
                    return result;
                }
            }
        }

        public DataTable GetCategories()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT IDKategorije, NazivKategorije FROM dbo.KategorijaKontakta ORDER BY IDKategorije", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                var result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        private static void BindContact(SqlCommand command, Contact contact)
        {
            command.Parameters.Add("@Ime", SqlDbType.NVarChar, 100).Value = contact.FirstName;
            command.Parameters.Add("@Prezime", SqlDbType.NVarChar, 100).Value = contact.LastName;
            command.Parameters.Add("@Broj", SqlDbType.NVarChar, 32).Value = contact.Phone;
            command.Parameters.Add("@Adresa", SqlDbType.NVarChar, 255).Value = contact.Address ?? "";
            command.Parameters.Add("@Pol", SqlDbType.NVarChar, 20).Value = contact.Gender ?? "";
            command.Parameters.Add("@IDKategorije", SqlDbType.Int).Value = contact.CategoryId;
        }

        public bool Insert(Contact contact)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("INSERT INTO dbo.EKontaktDB (Ime, Prezime, Broj, Adresa, Pol, IDKategorije) VALUES (@Ime, @Prezime, @Broj, @Adresa, @Pol, @IDKategorije)", connection))
            {
                BindContact(command, contact);
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool Update(Contact contact)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("UPDATE dbo.EKontaktDB SET Ime=@Ime, Prezime=@Prezime, Broj=@Broj, Adresa=@Adresa, Pol=@Pol, IDKategorije=@IDKategorije WHERE IDKorisnika=@IDKorisnika", connection))
            {
                BindContact(command, contact);
                command.Parameters.Add("@IDKorisnika", SqlDbType.Int).Value = contact.Id;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool Delete(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("DELETE FROM dbo.EKontaktDB WHERE IDKorisnika=@IDKorisnika", connection))
            {
                command.Parameters.Add("@IDKorisnika", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}
