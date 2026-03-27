using System.Text.Json;

namespace MyWebStore.Extensions;

public static class SessionExtensions
{
    // These extension methods allow you to store and retrieve complex objects in the session by serializing them to JSON strings.
    public static void SetObject<T>(this ISession session, string key, T value)
    {
        string jsonValue = JsonSerializer.Serialize(value);
        session.SetString(key, jsonValue);
    }

    // The GetObject method retrieves a JSON string from the session using the specified key and
    // deserializes it back into an object of type T. If the key does not exist or the value is null or whitespace,
    //  it returns the default value for type T.
    public static T? GetObject<T>(this ISession session, string key)
    {
        string? jsonValue = session.GetString(key);
        if (string.IsNullOrWhiteSpace(jsonValue))
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(jsonValue);
    }
}
