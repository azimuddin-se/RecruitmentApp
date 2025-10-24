using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Recruitment.BLL.Entity;
using Recruitment.BLL.IRecruitmentService;

namespace Recruitment.BLL.RecruitmentService
{
    public class AdminAuthService : IAdminAuthService
    {
        private readonly HttpClient _httpClient;

        public AdminAuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<bool> ValidateAdminLoginAsync(string StaffId, string password)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "http://hrisapi.prangroup.com:8083/v1/Login/UserValidation");
            request.Headers.Add("S_KEYL", "RxsJ4LQdkVFTv37rYfW9b6");
            request.Headers.Add("Authorization", "Basic YXV0aDoxMlByYW5AMTIzNDU2JA==");

            var json = JsonSerializer.Serialize(new { UserName = StaffId, Password = password });
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return false;

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result?.successCode == "2000";
        }
    }
}
