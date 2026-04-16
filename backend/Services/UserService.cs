using BoschPizza.Models;
using System.Linq;

namespace BoschPizza.Services;

public static class UserService
{
    static List<UserLogin> UserLogins { get; }
    static int nextId = 1;

    static UserService()
    {
        UserLogins = new List<UserLogin>();
    }

    public static List<UserLogin> GetAll() => UserLogins;

    public static UserLogin? Get(int id) =>
        UserLogins.FirstOrDefault(u => u.Id == id);

    public static void Add(UserLogin userlogin)
    {
        userlogin.Id = nextId++;
        UserLogins.Add(userlogin);
    }

    public static void Delete(int id)
    {
        var user = Get(id);
        if (user is null) return;

        UserLogins.Remove(user); // ✅ aqui corrige
    }

    public static void Update(UserLogin userlogin)
    {
        var index = UserLogins.FindIndex(u => u.Id == userlogin.Id); // ✅ aqui corrige
        if (index == -1) return;

        UserLogins[index] = userlogin; // ✅ aqui corrige
    }
}