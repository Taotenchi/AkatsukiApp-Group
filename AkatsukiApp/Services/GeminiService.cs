using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AkatsukiApp.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AkatsukiApp.Services
{
    public class GeminiService
    {
        private const string ApiKey = "AIzaSyDaTaG8pvm14K6T0twI_Kw348o2Tt_zd40";

        // Dùng bản Flash (có khả năng nghe & đọc nhanh nhất)
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        // 1. Hàm cũ: Tạo câu hỏi từ văn bản (Giữ nguyên)
        public async Task<List<Question>> GenerateQuestionsAsync(string transcript)
        {
            using (var client = new HttpClient())
            {
                string prompt = $@"
                    Dựa vào văn bản sau: ""{transcript}""
                    Hãy tạo 3 câu hỏi trắc nghiệm tiếng Anh.
                    Yêu cầu: Trả về JSON thuần (List object), không markdown.
                    Mẫu: [ {{ ""Content"": ""..."", ""OptionA"": ""..."", ""OptionB"": ""..."", ""OptionC"": ""..."", ""OptionD"": ""..."", ""CorrectAnswer"": ""A"" }} ]";

                var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{ApiUrl}?key={ApiKey}", content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode) throw new Exception(responseString);

                var jsonResponse = JObject.Parse(responseString);
                string rawAiText = jsonResponse["candidates"][0]["content"]["parts"][0]["text"].ToString();
                return JsonConvert.DeserializeObject<List<Question>>(rawAiText.Replace("```json", "").Replace("```", "").Trim());
            }
        }

        // 2. HÀM MỚI: Nghe Audio và chép ra lời (Transcript) 🎤
        public async Task<string> TranscribeAudioAsync(string filePath)
        {
            using (var client = new HttpClient())
            {
                // Đọc file Audio và chuyển sang mã Base64
                byte[] audioBytes = File.ReadAllBytes(filePath);
                string base64Audio = Convert.ToBase64String(audioBytes);

                // Cấu trúc gói tin gửi Audio lên Gemini
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new object[]
                            {
                                new { text = "Please listen to this audio and write down the full transcript in English exactly as spoken." }, // Lệnh cho AI
                                new
                                {
                                    inline_data = new
                                    {
                                        mime_type = "audio/mp3", // Định dạng file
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

                if (!response.IsSuccessStatusCode) throw new Exception("Lỗi khi dịch Audio: " + response.StatusCode);

                var jsonResponse = JObject.Parse(responseString);

                // Trả về văn bản AI nghe được
                return jsonResponse["candidates"][0]["content"]["parts"][0]["text"].ToString();
            }
        }
    }
}