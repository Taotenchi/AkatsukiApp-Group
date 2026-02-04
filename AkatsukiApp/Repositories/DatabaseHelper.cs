using System.Data.SQLite;
using System.IO;

namespace AkatsukiApp.Repositories
{
    public class DatabaseHelper
    {
        // Tên file database (sẽ tự sinh ra trong thư mục bin/Debug)
        private const string DbName = "AkatsukiDB.db";
        private const string ConnectionString = "Data Source=" + DbName + ";Version=3;";

        public DatabaseHelper()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            // Nếu chưa có file DB thì tạo mới
            if (!File.Exists(DbName))
            {
                SQLiteConnection.CreateFile(DbName);
            }

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                // Tạo bảng Users (Chứa thông tin đăng nhập)
                string sqlUser = @"CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT UNIQUE,
                    Password TEXT,
                    FullName TEXT,
                    Role INTEGER
                )";
                using (var cmd = new SQLiteCommand(sqlUser, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Tạo sẵn 1 tài khoản Admin mặc định để test (User: admin, Pass: 123)
                string sqlAdmin = "INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) VALUES ('admin', '123', 'Super Admin', 0)";
                using (var cmd = new SQLiteCommand(sqlAdmin, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}