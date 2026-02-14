using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AkatsukiApp.Models; // Cần thiết để nhận diện class Question
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AkatsukiApp.Models
{
    public class GeminiService
    {
        // Lấy API Key từ class AppConfig bạn đã tạo
        private const string ApiKey = AppConfig.ApiKey;

        // Sử dụng model Flash 1.5 để tối ưu tốc độ và chi phí
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        /// <summary>
        /// Bước 3: Chuyển văn bản transcript thành danh sách câu hỏi trắc nghiệm JSON
        /// </summary>
        public async Task<List<Question>> GenerateQuestionsAsync(string transcript)
        {
            using (var client = new HttpClient())
            {
                string prompt = $@"
                    Dựa vào văn bản sau: ""{transcript}""
                    Hãy tạo 3 câu hỏi trắc nghiệm tiếng Anh để kiểm tra kỹ năng nghe.
                    Yêu cầu quan trọng: Trả về kết quả dưới dạng JSON thuần (mảng object), không bao gồm markdown hay văn bản giải thích.
                    Định dạng: [ {{ ""Content"": ""..."", ""OptionA"": ""..."", ""OptionB"": ""..."", ""OptionC"": ""..."", ""OptionD"": ""..."", ""CorrectAnswer"": ""A"" }} ]";

                var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{ApiUrl}?key={ApiKey}", content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("Lỗi AI khi tạo câu hỏi: " + response.StatusCode);

                var jsonResponse = JObject.Parse(responseString);
                string rawAiText = jsonResponse["candidates"][0]["content"]["parts"][0]["text"].ToString();

                // Làm sạch chuỗi JSON nếu AI vô tình trả về kèm markdown ```json
                string cleanJson = rawAiText.Replace("```json", "").Replace("```", "").Trim();

                return JsonConvert.DeserializeObject<List<Question>>(cleanJson);
            }
        }

        /// <summary>
        /// Bước 2: Gửi file Audio lên Gemini để lấy Transcript (Lời thoại)
        /// </summary>
        public async Task<string> TranscribeAudioAsync(string filePath)
        {
            using (var client = new HttpClient())
            {
                byte[] audioBytes = File.ReadAllBytes(filePath);
                string base64Audio = Convert.ToBase64String(audioBytes);

                // Tự động nhận diện mime_type dựa trên đuôi file thực tế
                string extension = Path.GetExtension(filePath).ToLower().Replace(".", "");
                string mimeType = extension == "mp3" ? "audio/mp3" : $"audio/{extension}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new object[]
                            {
                                new { text = "Please listen to this audio and write down the full transcript in English exactly as spoken." },
                                new
                                {
                                    inline_data = new
                                    {
                                        mime_type = mimeType,
                                        data = base64Audio
                                    }
                                }
                            }
                        }
                    }
                };

                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{ApiUrl}?key={ApiKey}", content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("Lỗi AI khi dịch Audio: " + response.StatusCode);

                var jsonResponse = JObject.Parse(responseString);
                return jsonResponse["candidates"][0]["content"]["parts"][0]["text"].ToString();
            }
        }
    }
}