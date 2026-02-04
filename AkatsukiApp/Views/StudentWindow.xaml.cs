using System.Collections.Generic;
using System.Windows;
using AkatsukiApp.Models;
using AkatsukiApp.Repositories;

namespace AkatsukiApp.Views
{
    public partial class StudentWindow : Window
    {
        private List<Question> _questions; // Danh sách câu hỏi
        private int _currentIndex = 0;     // Câu hỏi đang làm hiện tại
        private int _score = 0;            // Điểm số

        public StudentWindow()
        {
            InitializeComponent();
            LoadExam();
        }

        private void LoadExam()
        {
            // 1. Lấy tất cả câu hỏi từ Database
            var repo = new QuestionRepository();
            _questions = repo.GetAll();

            if (_questions.Count > 0)
            {
                _currentIndex = 0;
                _score = 0;
                ShowQuestion();
            }
            else
            {
                MessageBox.Show("Chưa có đề thi nào! Vui lòng bảo Giảng viên tạo đề.");
                this.Close();
            }
        }

        private void ShowQuestion()
        {
            // Hiển thị câu hỏi hiện tại
            var q = _questions[_currentIndex];

            txtQuestionCount.Text = $"Câu hỏi {_currentIndex + 1} / {_questions.Count}";
            txtContent.Text = q.Content;

            radA.Content = "A. " + q.OptionA;
            radB.Content = "B. " + q.OptionB;
            radC.Content = "C. " + q.OptionC;
            radD.Content = "D. " + q.OptionD;

            // Reset lựa chọn cũ
            radA.IsChecked = false;
            radB.IsChecked = false;
            radC.IsChecked = false;
            radD.IsChecked = false;

            // Nếu là câu cuối cùng thì đổi tên nút
            if (_currentIndex == _questions.Count - 1)
            {
                btnNext.Content = "NỘP BÀI 🏁";
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra xem sinh viên chọn đáp án nào
            string selectedAnswer = "";
            if (radA.IsChecked == true) selectedAnswer = "A";
            if (radB.IsChecked == true) selectedAnswer = "B";
            if (radC.IsChecked == true) selectedAnswer = "C";
            if (radD.IsChecked == true) selectedAnswer = "D";

            // Nếu chưa chọn thì nhắc nhở (hoặc cho qua tùy bạn)
            if (string.IsNullOrEmpty(selectedAnswer))
            {
                MessageBox.Show("Bạn chưa chọn đáp án!");
                return;
            }

            // 2. Chấm điểm ngay lập tức
            var currentQ = _questions[_currentIndex];
            // So sánh đáp án chọn với đáp án đúng trong Database
            // Lưu ý: Đôi khi AI trả về "A" hoặc "Option A", ta so sánh tương đối
            if (currentQ.CorrectAnswer.Contains(selectedAnswer))
            {
                _score++;
            }

            // 3. Chuyển sang câu tiếp theo
            _currentIndex++;

            if (_currentIndex < _questions.Count)
            {
                ShowQuestion();
            }
            else
            {
                // Hết câu hỏi -> Hiện kết quả
                MessageBox.Show($"Bạn đã hoàn thành bài thi!\n\nĐiểm số: {_score} / {_questions.Count}", "Kết quả", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close(); // Đóng màn hình thi
            }
        }
    }
}