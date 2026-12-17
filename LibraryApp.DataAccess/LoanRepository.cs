using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        private const string SelectSql =
            "SELECT l.Id, l.BookId, l.MemberId, l.LoanDate, l.ReturnDate, " +
            "b.Title AS BookTitle, m.FirstName + ' ' + m.LastName AS MemberName " +
            "FROM Loans l INNER JOIN Books b ON b.Id = l.BookId " +
            "INNER JOIN Members m ON m.Id = l.MemberId";

        public List<Loan> GetAll()
        {
            List<Loan> list = new List<Loan>();

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " ORDER BY l.Id", con))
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

        public Loan GetById(int id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " WHERE l.Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void Add(Loan entity)
        {
            string sql = "INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, @ReturnDate)";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, entity);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            string sql = "UPDATE Loans SET BookId = @BookId, MemberId = @MemberId, LoanDate = @LoanDate, ReturnDate = @ReturnDate WHERE Id = @Id";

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
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Loans WHERE Id = @Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Add və Update üçün ortaq parametrlər
        private static void AddParameters(SqlCommand cmd, Loan entity)
        {
            cmd.Parameters.AddWithValue("@BookId", entity.BookId);
            cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
            cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate.Date);
            cmd.Parameters.AddWithValue("@ReturnDate", entity.ReturnDate.HasValue ? (object)entity.ReturnDate.Value.Date : DBNull.Value);
        }

        // Oxunan sətri obyektə çevirir
        private static Loan Map(SqlDataReader reader)
        {
            return new Loan
            {
                Id = Convert.ToInt32(reader["Id"]),
                BookId = Convert.ToInt32(reader["BookId"]),
                MemberId = Convert.ToInt32(reader["MemberId"]),
                LoanDate = Convert.ToDateTime(reader["LoanDate"]),
                ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ReturnDate"]),
                BookTitle = reader["BookTitle"].ToString(),
                MemberName = reader["MemberName"].ToString()
            };
        }
    }
}
