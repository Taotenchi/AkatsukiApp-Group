namespace AkatsukiApp.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }

        // 👇 THÊM DÒNG NÀY: Lưu tên file nhạc (ví dụ: bai_nghe_1.mp3)
        public string AudioPath { get; set; }
    }
}