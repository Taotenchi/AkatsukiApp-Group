using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using AkatsukiApp.Services;
using AkatsukiApp.Models;

namespace AkatsukiApp.Views
{
    public partial class LecturerWindow : Window
    {
        private GeminiService _geminiService;
        private string _selectedAudioPath = "";

        public LecturerWindow()
        {
            InitializeComponent();
            _geminiService = new GeminiService();
        }

        private void btnUploadAudio_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Audio Files|*.mp3;*.wav;*.m4a;*.ogg;*.wma";

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedAudioPath = openFileDialog.FileName;
                txtAudioPath.Text = Path.GetFileName(_selectedAudioPath);
                txtAudioPath.Foreground = Brushes.Black;
                txtAudioPath.FontWeight = FontWeights.Bold;
                btnTranscribe.IsEnabled = true;
            }
        }

        private async void btnTranscribe_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedAudioPath)) return;

            btnTranscribe.IsEnabled = false;
            btnUploadAudio.IsEnabled = false;
            progressBarAI.Visibility = Visibility.Visible;
            txtStatus.Text = "🤖 AI đang nghe và phân tích nội dung...";

            try
            {
                string transcript = await _geminiService.TranscribeAudioAsync(_selectedAudioPath);
                txtTranscript.Text = transcript;
                txtStatus.Text = "✨ Phân tích hoàn tất! Bạn có thể tạo câu hỏi ngay.";
                txtStatus.Foreground = (Brush)new BrushConverter().ConvertFrom("#059669");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                txtStatus.Text = "❌ Có lỗi xảy ra.";
                txtStatus.Foreground = Brushes.Red;
            }
            finally
            {
                btnTranscribe.IsEnabled = true;
                btnUploadAudio.IsEnabled = true;
                progressBarAI.Visibility = Visibility.Collapsed;
            }
        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTranscript.Text) || txtTranscript.Text.Contains("..."))
            {
                MessageBox.Show("Vui lòng thực hiện Bước 2 trước!", "Thông báo");
                return;
            }

            btnGenerate.IsEnabled = false;
            progressBarAI.Visibility = Visibility.Visible;
            txtStatus.Text = "🚀 Đang thiết kế bộ đề thi...";

            try
            {
                List<Question> questions = await _geminiService.GenerateQuestionsAsync(txtTranscript.Text);
                string fileName = Path.GetFileName(_selectedAudioPath);

                foreach (var q in questions)
                {
                    q.AudioPath = fileName;
                }

                gridQuestions.ItemsSource = questions;
                txtStatus.Text = $"✅ Đã tạo xong {questions.Count} câu hỏi!";
                txtStatus.Foreground = (Brush)new BrushConverter().ConvertFrom("#059669");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                btnGenerate.IsEnabled = true;
                progressBarAI.Visibility = Visibility.Collapsed;
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Xác nhận đăng xuất?", "Akatsuki AI", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                new LoginWindow().Show();
                this.Close();
            }
        }
    }
}