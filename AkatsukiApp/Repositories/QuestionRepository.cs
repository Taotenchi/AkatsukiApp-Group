using System.Collections.Generic;
using System.Data.SQLite;
using AkatsukiApp.Models;

namespace AkatsukiApp.Repositories
{
    public class QuestionRepository
    {
        private const string ConnectionString = "Data Source=AkatsukiDB_NewAudio.db;Version=3;";

        public QuestionRepository()
        {
            CreateTableIfNotExists();
        }

        private void CreateTableIfNotExists()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                // 👇 ĐÃ SỬA: Thêm cột AudioPath TEXT
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Questions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Content TEXT,
                        OptionA TEXT,
                        OptionB TEXT,
                        OptionC TEXT,
                        OptionD TEXT,
                        CorrectAnswer TEXT,
                        AudioPath TEXT 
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
                // 👇 ĐÃ SỬA: Thêm AudioPath vào câu lệnh INSERT
                string sql = "INSERT INTO Questions (Content, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, AudioPath) VALUES (@c, @a, @b, @c_opt, @d, @ans, @audio)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@c", q.Content);
                    cmd.Parameters.AddWithValue("@a", q.OptionA);
                    cmd.Parameters.AddWithValue("@b", q.OptionB);
                    cmd.Parameters.AddWithValue("@c_opt", q.OptionC);
                    cmd.Parameters.AddWithValue("@d", q.OptionD);
                    cmd.Parameters.AddWithValue("@ans", q.CorrectAnswer);
                    cmd.Parameters.AddWithValue("@audio", q.AudioPath ?? ""); // Nếu không có file thì lưu rỗng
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
                                CorrectAnswer = reader["CorrectAnswer"].ToString(),
                                AudioPath = reader["AudioPath"].ToString() // 👇 Đọc thêm cột này
                            });
                        }
                    }
                }
                catch { }
            }
            return list;
        }
    }
}