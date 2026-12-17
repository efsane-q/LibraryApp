using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        private const string SelectSql =
            "SELECT Id, FirstName, LastName FROM Authors";

        public List<Author> GetAll()
        {
            List<Author> list = new List<Author>();

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " ORDER BY Id", con))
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

        public Author GetById(int id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " WHERE Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Author entity)
        {
            string sql = "INSERT INTO Authors (FirstName, LastName) VALUES (@FirstName, @LastName)";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, entity);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            string sql = "UPDATE Authors SET FirstName = @FirstName, LastName = @LastName WHERE Id = @Id";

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
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Authors WHERE Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Add və Update üçün ortaq parametrlər
        private static void AddParameters(SqlCommand cmd, Author entity)
        {
            cmd.Parameters.AddWithValue("@FirstName", entity.FirstName);
            cmd.Parameters.AddWithValue("@LastName", entity.LastName);
        }

        // Oxunan sətri obyektə çevirir
        private static Author Map(SqlDataReader reader)
        {
            return new Author
            {
                Id = Convert.ToInt32(reader["Id"]),
                FirstName = reader["FirstName"].ToString(),
                LastName = reader["LastName"].ToString()
            };
        }
    }
}
