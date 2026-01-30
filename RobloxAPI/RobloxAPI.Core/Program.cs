using RobloxAPI.API;
using System.Text.Json;
namespace RobloxAPI.Core;

internal abstract class Program
{

    private static async Task FetchUDetails()
    {
        Console.Clear();
        Console.Write("Fetch User Details:\n1. Username\n2. User ID\n\n> ");
        var input = Console.ReadLine();

        switch (input)
        {
            case "1":
                var t = false;
                var user = string.Empty;
                while (!t)
                {
                    Console.Clear();
                    Console.Write("Username: ");
                    user = Console.ReadLine();
                    if (user == string.Empty) continue;
                    t = true;
                    Console.WriteLine();
                }

                var data = await Players.FetchDetails.FetchbyUsername(user);
                Console.WriteLine(data.Item1 ? data.Item2 : "No user details found.");
                break;
            case "2":
                var q = false;
                var id = string.Empty;
                while (!q)
                {
                    Console.Clear();
                    Console.Write("User ID: ");
                    id = Console.ReadLine();
                    if (id == string.Empty) continue;
                    q = true;
                    Console.WriteLine("\n");
                }

                var value = await Players.FetchDetails.FetchbyId(id);
                if (value.Item1)
                {
                    var json = JsonSerializer.Deserialize<Dictionary<string, object>>(value.Item2);
                    foreach (var item in json)
                    {
                        Console.WriteLine($"{item.Key}: {item.Value}");
                    }
                }
                else
                {
                    Console.WriteLine("No user details found.");
                }
                break;
            default:
                Console.WriteLine("Invalid Input!");
                break;
        }
    }

    private static async Task BulkSearch()
    {
        string[] ids = { };
        int[] groupIds = [ ];
        Console.Clear();
        Console.Write("Bulk Search:\n1. Usernames\n2. Groups\n");
        var input = Console.ReadLine();

        switch (input)
        {
            case "1":
                while (true)
                {
                    Console.Clear();
                    Console.Write("Enter Usernames: ");
                    var usr = Console.ReadLine();
                    if (usr == string.Empty) continue;
                    ids = usr.Split(',');
                    break;
                }
                var data = await Players.FetchBulkDetails.BulkUsers(ids);
                Console.WriteLine(data.Item1 ? JsonSerializer.Serialize(data.Item2, new JsonSerializerOptions { WriteIndented = true }) : "No user details found.");
                break;
            case "2":
                while (true)
                {
                    Console.Clear();
                    Console.Write("Enter Group IDs: ");
                    var usr = Console.ReadLine();
                    if (usr == string.Empty) continue;
                    try
                    {
                        var tempIds = usr.Split(',');
                        groupIds = Array.ConvertAll(tempIds, int.Parse);
                    }
                    catch
                    {
                        Console.Beep();
                        Console.Write("Please enter integers only!");
                        continue;
                    }
                    break;
                }
                var datagroup = await Groups.FetchBulkDetails.GroupSearch(groupIds);
                Console.WriteLine(datagroup);
                //Console.WriteLine(datagroup.Item1 ? JsonSerializer.Serialize(datagroup.Item2, new JsonSerializerOptions { WriteIndented = true }) : "No user details found.");
                break;
            default:
                Console.Beep();
                Console.WriteLine("Invalid input!");
                break;
        }

    }

    private static void Main()
    {
        Console.Title = "RobloxAPI";
        while (true)
        {
            Console.Clear();
            Console.Write("RobloxAPI Project by AVeemo(@VeraVeemo) V0.1\n1. Fetch User Details\n2. Bulk Search\n\n> ");
            var inp = Console.ReadLine();

            switch (inp)
            {
                case "1":
                    _ = FetchUDetails();
                    break;
                case "2":
                    _ = BulkSearch();
                    break;
                default:
                    Console.Beep();
                    Console.WriteLine("Invalid input!");
                    break;
            }
            Console.ReadLine();
        }
    }
}
