namespace RobloxAPI.Shared.Constants;

public static class Api
{
    public static readonly Dictionary<string, string> ApiList = new()
    {
        { "UserId", "https://users.roblox.com/v1/users/" },
        { "Usernames", "https://users.roblox.com/v1/usernames/users"},
        { "GroupInfo", "https://groups.roblox.com/v2/groups" },
    };
}