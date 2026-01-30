using RobloxAPI.Shared.Constants;
namespace RobloxAPI.API;

public class Groups
{
    private static HttpClient http = new HttpClient();
    private static Dictionary<string, string> apiList = Api.ApiList;

    public class FetchBulkDetails
    {
        public static async Task<(bool, object?)> GroupSearch(int[] groupIds)
        {
            var t = await http.GetAsync(apiList["GroupInfo"] + "?groupIds=" + string.Join(", ", groupIds));
            var resp = await t.Content.ReadAsStringAsync();
            return (true, resp);
        }
    }
}