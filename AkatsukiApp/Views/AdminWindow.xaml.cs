using System;
using System.IO;
using System.Windows;
using System.Windows.Media; // Thư viện xử lý màu sắc
using Microsoft.Win32;      // Thư viện mở hộp thoại file
using AkatsukiApp.Services; // Kết nối với GeminiService

namespace AkatsukiApp.Views
{
    public partial class LecturerWindow : Window
    {
        // Khai báo Service và biến lưu đường dẫn
        private GeminiService _geminiService;
        private string _selectedAudioPath = "";

        public LecturerWindow()
        {
            InitializeComponent();
            _geminiService = new GeminiService();
        }

        // ==========================================
        // 1. SỰ KIỆN NÚT CHỌN FILE (BƯỚC 1)
        // ==========================================
        private void btnUploadAudio_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // Cho phép chọn nhiều loại file âm thanh
            openFileDialog.Filter = "Audio Files|*.mp3;*.wav;*.m4a;*.ogg;*.wma";
            openFileDialog.Title = "Chọn bài giảng cần tạo câu hỏi";

            if (openFileDialog.ShowDialog() == true)
            {
                // Lưu đường dẫn file
                _selectedAudioPath = openFileDialog.FileName;

                // --- CẬP NHẬT GIAO DIỆN ---
                // Chỉ lấy tên file (vd: bai_giang_1.mp3) cho gọn
                txtAudioPath.Text = Path.GetFileName(_selectedAudioPath);

                // Đổi màu chữ sang ĐEN ĐẬM để dễ nhìn
                txtAudioPath.Foreground = Brushes.Black;
                txtAudioPath.FontWeight = FontWeights.Bold;

                // Hiện Tooltip khi di chuột vào sẽ thấy đường dẫn đầy đủ
                txtAudioPath.ToolTip = _selectedAudioPath;

                // Mở khóa nút Bước 2 (Dịch)
                btnTranscribe.IsEnabled = true;

                // Thông báo trạng thái
                txtStatus.Text = "✅ Đã tải file thành công. Nhấn nút 'Bắt đầu dịch'.";
                txtStatus.Foreground = Brushes.Green;
            }
        }

        // ==========================================
        // 2. SỰ KIỆN NÚT DỊCH AUDIO (BƯỚC 2)
        // ==========================================
        private async void btnTranscribe_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra kỹ lại xem đã có file chưa
            if (string.IsNullOrEmpty(_selectedAudioPath))
            {
                MessageBox.Show("Vui lòng chọn file Audio trước!", "Chưa có file");
                return;
            }

            // --- KHÓA GIAO DIỆN KHI ĐANG XỬ LÝ ---
            btnTranscribe.IsEnabled = false;
            btnUploadAudio.IsEnabled = false;
            progressBarAI.Visibility = Visibility.Visible; // Hiện thanh loading

            txtStatus.Text = "⏳ AI đang nghe và phân tích nội dung...";
            txtStatus.Foreground = Brushes.Blue;

            txtTranscript.Text = ""; // Xóa nội dung cũ

            try
            {
                // GỌI AI ĐỂ XỬ LÝ (Chạy bất đồng bộ)
                string transcript = await _geminiService.TranscribeAudioAsync(_selectedAudioPath);

                // --- KẾT QUẢ THÀNH CÔNG ---
                txtTranscript.Text = transcript; // Hiển thị văn bản

                txtStatus.Text = "✨ Phân tích xong! Bạn có thể tạo câu hỏi ngay.";
                txtStatus.Foreground = Brushes.Green;
            }
            catch (Exception ex)
            {
                // --- XỬ LÝ LỖI ---
                MessageBox.Show("Lỗi khi gọi AI: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "❌ Gặp lỗi khi phân tích file.";
                txtStatus.Foreground = Brushes.Red;
            }
            finally
            {
                // --- MỞ LẠI GIAO DIỆN (Dù thành công hay lỗi) ---
                btnTranscribe.IsEnabled = true;
                btnUploadAudio.IsEnabled = true;
                progressBarAI.Visibility = Visibility.Collapsed; // Ẩn thanh loading
            }
        }

        // ==========================================
        // 3. SỰ KIỆN TẠO CÂU HỎI (BƯỚC 3)
        // ==========================================
        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra xem đã dịch chưa
            if (string.IsNullOrEmpty(txtTranscript.Text) || txtTranscript.Text.Contains("..."))
            {
                MessageBox.Show("Vui lòng thực hiện Bước 2 (Dịch Audio) để có nội dung trước!", "Thiếu thông tin");
                return;
            }

            MessageBox.Show("Tính năng 'Tạo câu hỏi trắc nghiệm' đang được xây dựng!\n\nNội dung Transcript đã sẵn sàng để gửi đi.", "Thông báo");
        }

        // ==========================================
        // 4. SỰ KIỆN ĐĂNG XUẤT
        // ==========================================
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Mở lại màn hình đăng nhập
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();

                // Đóng cửa sổ hiện tại
                this.Close();
            }
        }
    }
}