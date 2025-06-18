using Conda_AI.Database;
using Conda_AI.Model;
using Newtonsoft.Json;

namespace Conda_AI.Service;

public class UserService
{
    public async Task<User> GetUserAsync()
    {
        var filePath = Constants.GetUserFilePath();
        var json = await File.ReadAllTextAsync(filePath);
        return JsonConvert.DeserializeObject<User>(json);
    }

    public async Task<UserPreferences> GetPreferencesAsync()
    {
        return null;
    }

    public async Task SavePreferencesAsync(UserPreferences prefs)
    {
    }
}