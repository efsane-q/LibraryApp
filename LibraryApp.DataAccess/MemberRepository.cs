using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        private const string SelectSql =
            "SELECT Id, FirstName, LastName, Email, Phone FROM Members";

        public List<Member> GetAll()
        {
            List<Member> list = new List<Member>();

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

        public Member GetById(int id)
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

        public void Add(Member entity)
        {
            string sql = "INSERT INTO Members (FirstName, LastName, Email, Phone) VALUES (@FirstName, @LastName, @Email, @Phone)";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, entity);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            string sql = "UPDATE Members SET FirstName = @FirstName, LastName = @LastName, Email = @Email, Phone = @Phone WHERE Id = @Id";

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
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Members WHERE Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Add və Update üçün ortaq parametrlər
        private static void AddParameters(SqlCommand cmd, Member entity)
        {
            cmd.Parameters.AddWithValue("@FirstName", entity.FirstName);
            cmd.Parameters.AddWithValue("@LastName", entity.LastName);
            cmd.Parameters.AddWithValue("@Email", entity.Email);
            cmd.Parameters.AddWithValue("@Phone", (object)entity.Phone ?? DBNull.Value);
        }

        // Oxunan sətri obyektə çevirir
        private static Member Map(SqlDataReader reader)
        {
            return new Member
            {
                Id = Convert.ToInt32(reader["Id"]),
                FirstName = reader["FirstName"].ToString(),
                LastName = reader["LastName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"] == DBNull.Value ? null : reader["Phone"].ToString()
            };
        }
    }
}
