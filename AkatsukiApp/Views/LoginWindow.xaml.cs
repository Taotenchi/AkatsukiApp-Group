using System.Windows;
using AkatsukiApp.Models;
using AkatsukiApp.Repositories;

namespace AkatsukiApp.Views
{
    public partial class LoginWindow : Window
    {
        private UserRepository _userRepo;

        public LoginWindow()
        {
            InitializeComponent();
            // Khởi tạo Repository (Nó sẽ tự tạo Database và User mẫu luôn ở đây)
            _userRepo = new UserRepository();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string u = txtUser.Text;
            string p = txtPass.Password;

            // Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            // Gọi Database kiểm tra
            User user = _userRepo.Login(u, p);

            if (user != null)
            {
                Window nextWindow = null;

                // Điều hướng dựa vào Role (0=Admin, 1=GV, 2=SV)
                switch (user.Role)
                {
                    case 0:
                        // Nếu chưa làm màn hình Admin thì báo tạm
                        MessageBox.Show("Xin chào Admin! (Chưa có màn hình Admin)");
                        break;
                    case 1:
                        nextWindow = new LecturerWindow(); // Mở màn hình Giảng viên
                        break;
                    case 2:
                        nextWindow = new StudentWindow(); // Mở màn hình Sinh viên
                        break;
                }

                if (nextWindow != null)
                {
                    nextWindow.Show();
                    this.Close(); // Đóng màn hình đăng nhập
                }
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!\n\nGợi ý:\n- GV: gv / 1\n- SV: sv / 1", "Đăng nhập thất bại", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}