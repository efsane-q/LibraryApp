using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        private const string SelectSql =
            "SELECT b.Id, b.Title, b.AuthorId, b.PublishYear, a.FirstName + ' ' + a.LastName AS AuthorName " +
            "FROM Books b INNER JOIN Authors a ON a.Id = b.AuthorId";

        public List<Book> GetAll()
        {
            List<Book> list = new List<Book>();

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " ORDER BY b.Id", con))
            {
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(Map(reader));
                    }
                }
            }

            return list;
        }

        public Book GetById(int id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " WHERE b.Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Book entity)
        {
            string sql = "INSERT INTO Books (Title, AuthorId, PublishYear) VALUES (@Title, @AuthorId, @PublishYear)";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, entity);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            string sql = "UPDATE Books SET Title = @Title, AuthorId = @AuthorId, PublishYear = @PublishYear WHERE Id = @Id";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Add və Update üçün ortaq parametrlər
        private static void AddParameters(SqlCommand cmd, Book entity)
        {
            cmd.Parameters.AddWithValue("@Title", entity.Title);
            cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
            cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
        }

        // Oxunan sətri obyektə çevirir
        private static Book Map(SqlDataReader reader)
        {
            return new Book
            {
                Id = Convert.ToInt32(reader["Id"]),
                Title = reader["Title"].ToString(),
                AuthorId = Convert.ToInt32(reader["AuthorId"]),
                PublishYear = Convert.ToInt32(reader["PublishYear"]),
                AuthorName = reader["AuthorName"].ToString()
            };
        }
    }
}
