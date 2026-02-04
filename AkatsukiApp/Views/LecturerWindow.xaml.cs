#nullable disable // Tắt cảnh báo Nullable
using System;
using System.IO;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Windows;
using AkatsukiApp.Models;
using AkatsukiApp.Repositories;
using AkatsukiApp.Services;

namespace AkatsukiApp.Views
{
    public partial class LecturerWindow : Window
    {
        private GeminiService _geminiService;
        private QuestionRepository _questionRepo;

        // Biến lưu tên file nhạc hiện tại
        private string _selectedAudioPath = "";

        public LecturerWindow()
        {
            InitializeComponent();
            _geminiService = new GeminiService();
            _questionRepo = new QuestionRepository();
            LoadData();
        }

        private void LoadData()
        {
            gridQuestions.ItemsSource = _questionRepo.GetAll();
        }

        // 1. XỬ LÝ NÚT CHỌN FILE AUDIO
        private void btnUploadAudio_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Audio Files|*.mp3;*.wav;*.wma";

            if (openFileDialog.ShowDialog() == true)
            {
                // Logic copy file vào thư mục dự án
                string sourceFile = openFileDialog.FileName;
                string fileName = Path.GetFileName(sourceFile);

                string destFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AudioData");
                if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);

                string destFile = Path.Combine(destFolder, fileName);
                File.Copy(sourceFile, destFile, true);

                // Lưu lại tên file
                _selectedAudioPath = fileName;

                // Cập nhật giao diện
                txtAudioPath.Text = fileName;
                txtAudioPath.Foreground = System.Windows.Media.Brushes.Green;

                // 🔥 Kích hoạt nút Dịch sau khi đã có file
                btnTranscribe.IsEnabled = true;
            }
        }

        // 2. XỬ LÝ NÚT DỊCH AUDIO SANG VĂN BẢN (Mới)
        private async void btnTranscribe_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedAudioPath)) return;

            // Khóa nút để tránh bấm nhiều lần
            btnTranscribe.Content = "👂 Đang nghe...";
            btnTranscribe.IsEnabled = false;
            txtStatus.Text = "AI đang nghe file ghi âm...";

            try
            {
                // Lấy đường dẫn đầy đủ của file vừa chọn
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AudioData", _selectedAudioPath);

                // Gọi AI dịch
                string transcript = await _geminiService.TranscribeAudioAsync(fullPath);

                // Điền kết quả vào ô nhập liệu
                txtTranscript.Text = transcript;
                txtStatus.Text = "✅ Đã dịch xong!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi dịch Audio: " + ex.Message);
                txtStatus.Text = "❌ Lỗi dịch.";
            }
            finally
            {
                // Mở lại nút
                btnTranscribe.Content = "🔊 Dịch sang chữ";
                btnTranscribe.IsEnabled = true;
            }
        }

        // 3. XỬ LÝ NÚT TẠO CÂU HỎI
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string text = txtTranscript.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Bạn chưa có nội dung Transcript! Hãy nhập hoặc dùng chức năng Dịch Audio.", "Nhắc nhở");
                return;
            }

            btnGenerate.IsEnabled = false;
            btnGenerate.Content = "⏳ Đang suy nghĩ...";
            txtStatus.Text = "AI đang soạn câu hỏi...";

            try
            {
                // Gọi AI tạo câu hỏi từ văn bản Transcript
                List<Question> newQuestions = await _geminiService.GenerateQuestionsAsync(text);

                if (newQuestions != null && newQuestions.Count > 0)
                {
                    foreach (var q in newQuestions)
                    {
                        // Gán file nhạc vào câu hỏi (nếu có chọn)
                        q.AudioPath = _selectedAudioPath;
                        _questionRepo.SaveQuestion(q);
                    }

                    txtStatus.Text = $"✅ Thành công! Đã thêm {newQuestions.Count} câu hỏi.";
                    txtTranscript.Clear();

                    // Reset lại trạng thái
                    _selectedAudioPath = "";
                    txtAudioPath.Text = "Chưa chọn file nào";
                    txtAudioPath.Foreground = System.Windows.Media.Brushes.Gray;
                    btnTranscribe.IsEnabled = false;

                    LoadData();
                }
                else
                {
                    txtStatus.Text = "⚠️ AI không trả về kết quả nào.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                txtStatus.Text = "❌ Có lỗi xảy ra.";
            }
            finally
            {
                btnGenerate.IsEnabled = true;
                btnGenerate.Content = "✨ TẠO CÂU HỎI VỚI AI";
            }
        }
    }
}