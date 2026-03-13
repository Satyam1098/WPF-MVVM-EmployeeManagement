using PracticeForMVVM.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows;

namespace PracticeForMVVM.Services
{
    public class ApiService
    {
        private readonly HttpClient _client = new HttpClient();
        private readonly string baseUrl = "http://localhost:5121/api";

        public async Task<string> Login(LoginUser loginUser)
        {
            string json = JsonSerializer.Serialize(loginUser);
            var response = await _client.PostAsync(baseUrl + "/auth/login",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode ? "Success" : "Fail";
        }

        public async Task<string> Signup(User user)
        {
            string json = JsonSerializer.Serialize(user);
            var response = await _client.PostAsync(baseUrl + "/auth/register",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode ? "Success" : "Fail";
        }

        public async Task<string> AddEmployee(Employee employee)
        {
            string json = JsonSerializer.Serialize(employee);
            var response = await _client.PostAsync(baseUrl + "/Employee/AddEmployee",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode ? "Success" : "Fail";
        }

        public async Task<List<Employee>> GetEmployee()
        {
            var response = await _client.GetAsync(baseUrl + "/Employee/GetEmployee");
            string json = await response.Content.ReadAsStringAsync();
           // MessageBox.Show(json);
            return JsonSerializer.Deserialize<List<Employee>>(json);
            
        }

        public async Task<string> UpdateEmployee(Employee employee)
        {
            string json = JsonSerializer.Serialize(employee);
            var response = await _client.PutAsync(baseUrl + "/Employee/UpdateEmployee",
                new StringContent(json, Encoding.UTF8, "application/json"));
            // MessageBox.Show(json);
            return response.IsSuccessStatusCode ? "Success" : "Fail";
        }
    }
}