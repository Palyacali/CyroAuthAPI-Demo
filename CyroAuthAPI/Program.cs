using CyroAuthAPI;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// JSON Dosya Yolu
string filePath = "Data/users.json";

// Yardımcı Metot: Dosyadan Kullanıcıları Oku
List<User> LoadUsers()
{
    if (!File.Exists(filePath)) return new List<User>();
    var json = File.ReadAllText(filePath);
    return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
}

// Yardımcı Metot: Kullanıcıları Dosyaya Kaydet
void SaveUsers(List<User> users)
{
    var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, json);
}

// 1. KAYIT OL (Kalıcı Kayıt)
app.MapPost("/register", (User newUser) => {
    var users = LoadUsers();
    if (users.Any(u => u.Username == newUser.Username))
        return Results.BadRequest("Bu kullanıcı adı CyroTech ağında zaten mevcut.");
    
    users.Add(newUser);
    SaveUsers(users);
    return Results.Ok($"{newUser.Username} sisteme kalıcı olarak tanımlandı.");
});

// 2. GİRİŞ YAP
app.MapPost("/login", (User loginData) => {
    var users = LoadUsers();
    var user = users.FirstOrDefault(u => 
        u.Username == loginData.Username && u.Password == loginData.Password);
    
    if (user is null) return Results.Unauthorized();

    return Results.Ok(new { Message = $"Hoş geldin, {user.Username}!", Rank = user.Rank });
});

app.Run("http://localhost:5010");