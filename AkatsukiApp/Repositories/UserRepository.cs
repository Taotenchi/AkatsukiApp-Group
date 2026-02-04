using System.Data.SQLite;
using AkatsukiApp.Models;

namespace AkatsukiApp.Repositories
{
    public class UserRepository
    {
        private const string ConnectionString = "Data Source=AkatsukiDB_NewAudio.db;Version=3;";

        public UserRepository()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                // 1. Tạo bảng Users nếu chưa có
                string sqlTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT UNIQUE,
                        Password TEXT,
                        FullName TEXT,
                        Role INTEGER
                    )";
                using (var cmd = new SQLiteCommand(sqlTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // 2. Tạo tài khoản mẫu (Admin, GV, SV) nếu bảng đang trống
                string sqlCheck = "SELECT COUNT(*) FROM Users";
                using (var cmdCheck = new SQLiteCommand(sqlCheck, conn))
                {
                    long count = (long)cmdCheck.ExecuteScalar();
                    if (count == 0)
                    {
                        // Thêm Admin (Role = 0)
                        InsertUser(conn, "admin", "123", "Quản Trị Viên", 0);
                        // Thêm Giảng viên (Role = 1)
                        InsertUser(conn, "gv", "1", "Thầy Giáo AI", 1);
                        // Thêm Sinh viên (Role = 2)
                        InsertUser(conn, "sv", "1", "Nguyễn Văn Sinh Viên", 2);
                    }
                }
            }
        }

        private void InsertUser(SQLiteConnection conn, string u, string p, string name, int role)
        {
            string sql = "INSERT INTO Users (Username, Password, FullName, Role) VALUES (@u, @p, @n, @r)";
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", u);
                cmd.Parameters.AddWithValue("@p", p);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.ExecuteNonQuery();
            }
        }

        public User Login(string username, string password)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE Username = @u AND Password = @p";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User()
                            {
                                Id = int.Parse(reader["Id"].ToString()),
                                Username = reader["Username"].ToString(),
                                Password = reader["Password"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Role = int.Parse(reader["Role"].ToString())
                            };
                        }
                    }
                }
            }
            return null; // Đăng nhập sai
        }
    }
}