using System.Collections.Generic;
using System.Data.SQLite;
using AkatsukiApp.Models;
using System.IO;

namespace AkatsukiApp.Repositories
{
    public class QuestionRepository
    {
        // ???ng d?n file Database
        private const string ConnectionString = "Data Source=AkatsukiDB.db;Version=3;";

        public QuestionRepository()
        {
            // ?? T? ??NG T?O B?NG KHI KH?I T?O
            CreateTableIfNotExists();
        }

        private void CreateTableIfNotExists()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Questions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Content TEXT,
                        OptionA TEXT,
                        OptionB TEXT,
                        OptionC TEXT,
                        OptionD TEXT,
                        CorrectAnswer TEXT
                    )";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SaveQuestion(Question q)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Questions (Content, OptionA, OptionB, OptionC, OptionD, CorrectAnswer) VALUES (@c, @a, @b, @c_opt, @d, @ans)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@c", q.Content);
                    cmd.Parameters.AddWithValue("@a", q.OptionA);
                    cmd.Parameters.AddWithValue("@b", q.OptionB);
                    cmd.Parameters.AddWithValue("@c_opt", q.OptionC);
                    cmd.Parameters.AddWithValue("@d", q.OptionD);
                    cmd.Parameters.AddWithValue("@ans", q.CorrectAnswer);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Question> GetAll()
        {
            var list = new List<Question>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                // N?u l? ch?a có b?ng thì return list r?ng luôn ?? tránh crash
                try
                {
                    using (var cmd = new SQLiteCommand("SELECT * FROM Questions", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Question()
                            {
                                Id = int.Parse(reader["Id"].ToString()),
                                Content = reader["Content"].ToString(),
                                OptionA = reader["OptionA"].ToString(),
                                OptionB = reader["OptionB"].ToString(),
                                OptionC = reader["OptionC"].ToString(),
                                OptionD = reader["OptionD"].ToString(),
                                CorrectAnswer = reader["CorrectAnswer"].ToString()
                            });
                        }
                    }
                }
                catch
                {
                    // N?u l?i thì thôi, tr? v? danh sách r?ng
                }
            }
            return list;
        }
    }
}