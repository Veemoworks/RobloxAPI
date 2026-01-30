using RobloxAPI.Shared.Constants;
using System.Text.Json;
using System.Text;

namespace RobloxAPI.API;

public class Players
{
    private static HttpClient http = new HttpClient();
    private static Dictionary<string, string> apiList = Api.ApiList;

    public class FetchDetails
    {

        public static async Task<(bool, string?)> FetchbyId(string userId)
        {
            var response = await http.GetAsync(apiList["UserId"] + userId);
            var data = await response.Content.ReadAsStringAsync();
            return !response.IsSuccessStatusCode ? (false, null) : (true, data);
        }

        public static async Task<(bool, object?)> FetchbyUsername(string username)
        {
            var body = new
            {
                usernames = new[] { username },
                excludeBannedUsers = true
            };
            var json = JsonSerializer.Serialize(body);
            var response = await http.PostAsync(apiList["Usernames"], new StringContent(json, Encoding.UTF8, "application/json"));
            var content = response.Content;

            var t = JsonSerializer.Deserialize<Dictionary<string, object>>(await content.ReadAsStringAsync())?["data"];

            if (!response.IsSuccessStatusCode || t?.ToString() == "[]")
            {
                return (false, null);
            }

            var data = await content.ReadAsStringAsync();
            return (true, data);
        }
    }

    public class FetchBulkDetails
    {
        public static async Task<(bool, object?)> BulkUsers(string[] users)
        {
            users = users.Select(users => users.Trim()).ToArray();
            var body = new
            {
                usernames = new[] { users },
                excludeBannedUsers = true
            };
            var json = JsonSerializer.Serialize(body);
            var response = await http.PostAsync(apiList["Usernames"], new StringContent(json, Encoding.UTF8, "application/json"));
            var content = response.Content;

            var t = JsonSerializer.Deserialize<Dictionary<string, object>>(await content.ReadAsStringAsync())?["data"];
            
            Console.WriteLine(t?.ToString(), await content.ReadAsStringAsync());

            if (!response.IsSuccessStatusCode || t?.ToString() == "[]")
            {
                return (false, null);
            }

            var data = await content.ReadAsStringAsync();
            return (true, data);
        }
    }
}