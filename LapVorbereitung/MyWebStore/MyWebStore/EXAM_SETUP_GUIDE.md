# EXAM SETUP GUIDE (From Empty Computer)

Bu belge, VS Code olmayan bos bir bilgisayarda projeyi sinavda hizli kurmak icin hazirlandi.
Ultra hizli ozet icin: [EXAM_CRASH_SHEET.md](EXAM_CRASH_SHEET.md)

## 0) Hedef

Iki senaryo var:
1. Hazir projeyi acip calistirmak (onerilen).
2. Projeyi sifirdan MVC + EF Core SQLite ile olusturmak.

---

## 1) Gereken Kurulumlar (Once bunlari indir)

1. Visual Studio Code
- Resmi site: https://code.visualstudio.com/

2. .NET 10 SDK
- Resmi site: https://dotnet.microsoft.com/en-us/download
- SDK kur (sadece runtime degil, SDK lazim).

3. (Opsiyonel ama onerilir) Git
- Resmi site: https://git-scm.com/downloads

4. VS Code extension: SQLite (alexcvzz.vscode-sqlite)
- VS Code Extensions panelinden kur.
- Extension ID: alexcvzz.vscode-sqlite

---

## 2) Kurulum Kontrol Komutlari

PowerShell/Terminal ac ve kontrol et:

```powershell
dotnet --info
dotnet --version
```

Beklenen: net10.x bir SDK gorunmeli.

EF komutlari icin global tool kontrolu:

```powershell
dotnet tool list -g
```

`dotnet-ef` yoksa kur:

```powershell
dotnet tool install --global dotnet-ef
```

Varsa guncelle:

```powershell
dotnet tool update --global dotnet-ef
```

---

## 3) Senaryo A: Hazir Projeyi Acip Calistirma

1. Proje klasorunu bilgisayara al (zip ac veya git clone).
2. VS Code ile cozum klasorunu ac.
3. Terminali proje dosyasinin oldugu klasore getir (csproj klasoru):

```powershell
cd .\MyWebStore
```

4. Paketleri geri yukle:

```powershell
dotnet restore
```

5. Build al:

```powershell
dotnet build
```

6. Uygulamayi calistir:

```powershell
dotnet run
```

Not:
- Bu projede startup sirasinda migration + seed otomatik calisir.
- app.db yoksa olusturulur.

---

## 4) Senaryo B: Sifirdan MVC Projesi Olusturma

Bu kisim, sinavda "bastan kur" denirse kullan.

1. Bos klasor olustur ve gir:

```powershell
mkdir MyWebStore
cd MyWebStore
```

2. Solution olustur:

```powershell
dotnet new sln -n MyWebStore
```

3. MVC proje olustur:

```powershell
dotnet new mvc -n MyWebStore
```

4. Projeyi solution'a ekle:

```powershell
dotnet sln add .\MyWebStore\MyWebStore.csproj
```

5. Proje klasorune gir:

```powershell
cd .\MyWebStore
```

6. Gerekli NuGet paketlerini yukle:

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.3
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.3
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.3
dotnet add package BCrypt.Net-Next --version 4.0.3
```

7. EF migration olustur:

```powershell
dotnet ef migrations add InitialCreate
```

8. Veritabanini olustur/guncelle:

```powershell
dotnet ef database update
```

9. Calistir:

```powershell
dotnet run
```

---

## 5) Bu Projede <<Program.cs>> Icindeki Kritik Konfigurasyonlar

Aşağıdakiler mutlaka olmali:

1. DbContext + SQLite:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

2. MVC:

```csharp
builder.Services.AddControllersWithViews();
```

3. Session:

```csharp
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
```

4. Repository + Service kayitlari:

```csharp
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ITypeRepository, TypeRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IStatisticsRepository, StatisticsRepository>();

builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();
```

5. HttpContext accessor:

```csharp
builder.Services.AddHttpContextAccessor();
```

6. Middleware pipeline'da session ve route:

```csharp
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

7. Startup'ta migration + seed:

```csharp
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
    SeedData.Initialize(context);
}
```

---

## 6) appsettings.json Icindeki Kritik Alanlar

1. Connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=app.db"
}
```

2. Email ayarlari (email feature aciksa):

```json
"Email": {
  "SmtpHost": "smtp.example.com",
  "Port": "587",
  "Username": "your-email@example.com",
  "Password": "your-app-password",
  "From": "your-email@example.com"
}
```

---

## 7) SQLite DB'yi VS Code Icinde Gormek

1. Extension kur: SQLite (alexcvzz.vscode-sqlite).
2. Command Palette ac:
- Windows: Ctrl+Shift+P
3. Su komutu calistir:
- Explorer: Focus on SQLite Explorer View
4. SQLite panelinden app.db dosyasini ac.

Not:
- app.db genelde proje klasoru altinda olusur.

---

## 8) Hizli Sorun Giderme

1. dotnet bulunamiyor:
- .NET SDK kurulumunu tekrar yap.
- Terminali kapat-ac.

2. EF komutu calismiyor:
- `dotnet tool install --global dotnet-ef`
- Gerekirse terminal restart.

3. Port dolu / uygulama acilmiyor:
- Calisan eski dotnet processini kapat.
- Tekrar `dotnet run` yap.

4. Eski DB nedeniyle beklenmeyen login davranisi:
- app.db dosyasini silip yeniden run et (gelistirme ortami).

---

## 9) Sinavda 30 Saniye Checklist

1. dotnet --version (net10 var mi?)
2. dotnet restore
3. dotnet build
4. appsettings connection string var mi?
5. Program.cs: DbContext + Session + DI + Route var mi?
6. dotnet run
7. app.db olustu mu?
8. Gerekirse SQLite Explorer ile DB kontrol.
