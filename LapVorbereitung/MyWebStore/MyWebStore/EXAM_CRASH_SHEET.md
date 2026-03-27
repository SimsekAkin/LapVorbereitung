# EXAM CRASH SHEET (30-60 Seconds)

Panik aninda sadece bu sayfayi takip et.

## A) Calistirma (hazir proje)

1. Terminali csproj klasorune getir:
```powershell
cd .\MyWebStore
```
2. Paketleri yukle:
```powershell
dotnet restore
```
3. Build:
```powershell
dotnet build
```
4. Run:
```powershell
dotnet run
```

## B) Hata cikarsa hizli cozum

1. `dotnet` yoksa:
- .NET 10 SDK kur.

2. EF komutu yoksa:
```powershell
dotnet tool install --global dotnet-ef
```

3. DB bozuk/eskise:
- `app.db` sil, tekrar `dotnet run`.

4. Port doluysa:
- Eski calisan `dotnet` processini kapat, tekrar run.

## C) Zorunlu kontrol (kod)

1. `Program.cs`:
- AddDbContext + UseSqlite
- AddControllersWithViews
- AddSession + UseSession
- Repository/Service DI
- Migrate + SeedData.Initialize

2. `appsettings.json`:
- `ConnectionStrings:DefaultConnection = Data Source=app.db`
- Email feature aciksa `Email` bolumu dolu olmali.

## D) Feature ON/OFF (tek satir)

1. Email kapat:
- `IEmailService` DI + `SendEmail` action + invoice email butonu kaldir.

2. Admin ac:
- Login'de session'a `IsAdmin` yaz + layoutta report'u admin'e kisitla + controller'da server-side guard ekle.

3. Login kapat:
- Account dropdown/linkler + Account akisi + auth bagimliliklarini kaldir.

## E) SQLite paneli (VS Code)

1. Extension kur: `alexcvzz.vscode-sqlite`
2. Ctrl+Shift+P
3. Komut: `Explorer: Focus on SQLite Explorer View`
4. `app.db` ac.

## F) Son 10 saniye

1. Site aciliyor mu?
2. Home, Cart, Checkout calisiyor mu?
3. Register/Login calisiyor mu?
4. Gecici mesajlar otomatik kayboluyor mu?
