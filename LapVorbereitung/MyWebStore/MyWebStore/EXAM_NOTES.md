# EXAM NOTES (Quick On/Off Guide)

Bu dosya sinav aninda hizli ekleme-cikarma yapmak icin tek merkez notudur.
Panik aninda 30-60 saniyelik kisaltma: [EXAM_CRASH_SHEET.md](EXAM_CRASH_SHEET.md)
Tam kurulum/sifirdan baslatma adimlari icin: [EXAM_SETUP_GUIDE.md](EXAM_SETUP_GUIDE.md)

## CURRENT STATUS (Mevcut Durum Ozeti)

Bu bolum bugunku kod durumunu ozetler. Sinavda once burayi kontrol et.
Last updated: 2026-03-12

### Aktif olanlar
1. Login/Register akisi aktif.
- `AccountController` login/register/logout action'lari calisiyor.
- Yeni register edilen kullanicilarin sifresi hash'li kaydediliyor.
2. Email feature aktif.
- `Program.cs` icinde `IEmailService` DI kaydi var.
- `CartController.SendEmail` action'i var.
- `Views/Cart/Invoice.cshtml` icinde email gonderme butonu/formu var.
3. TempData alert auto-dismiss aktif.
- `data-auto-dismiss="true"` olan alert'ler `site.js` ile otomatik kayboluyor.

### Kismen aktif / deaktif olanlar
1. `IsAdmin` alani modelde var ama admin authorization akisi aktif degil.
- `User` entity'de `IsAdmin` property var.
- Login sirasinda session'a `IsAdmin` yazilmiyor.
- Layout'ta Report bolumu su an tum kullanicilara gorunuyor.
- ProductAdmin/Statistics icin server-side admin guard su an yok.
2. Seed kullanici sifreleri artik hash'li (guncel durum: aktif).
- `SeedData` icinde `BCrypt.Net.BCrypt.HashPassword(...)` kullaniliyor.
- Sifirdan olusan yeni veritabaninda seed user login'i calisir.
- Eski DB dosyasi tasinmissa (icinde onceki plain text veriler varsa) otomatik duzelmeyebilir.

### Hizli not
- Sinavda email istenmezse: Bolum 1 OFF adimlari.
- Sinavda admin kisiti istenirse: Bolum 2 ON + Bolum 3 adimlari.
- Seed user ile login testi istenirse: Bolum 4 adimlari.

## 1) Email Feature On/Off

### ON yapmak icin
1. `Program.cs` icine DI kaydi ekle:
```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
```
2. `appsettings.json` icine `Email` bolumunu ekle:
```json
"Email": {
  "SmtpHost": "smtp.example.com",
  "Port": 587,
  "Username": "your-email@example.com",
  "Password": "your-password",
  "From": "your-email@example.com"
}
```
3. `CartController` icinde `SendEmail` action olmasi gerekir.
4. `Views/Cart/Invoice.cshtml` icinde "Send invoice email" form/buton olmasi gerekir.

### OFF yapmak icin
1. `Program.cs` icindeki `IEmailService` DI kaydini sil.
2. `CartController` icinden `IEmailService` bagimliligini sil.
3. `CartController.SendEmail` action'ini sil.
4. `Views/Cart/Invoice.cshtml` icindeki email gonderme formunu sil.
5. Gerekirse `Services/EmailService` klasorunu ve `appsettings.json` Email bolumunu sil.

---

## 2) Admin Feature (IsAdmin) On/Off

### ON yapmak icin
1. `Models/Entities/User.cs` icinde `IsAdmin` property zaten olmalidir:
```csharp
public bool IsAdmin { get; set; }
```
2. Login basarili oldugunda session'a admin bilgisi yaz:
- Dosya: `Services/UserService/UserService.cs`
```csharp
_httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);
_httpContextAccessor.HttpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString());
```
3. Layout'ta admin kontrolu yap:
- Dosya: `Views/Shared/_Layout.cshtml`
```csharp
var isAdmin = string.Equals(
    HttpContextAccessor.HttpContext?.Session.GetString("IsAdmin"),
    "True",
    StringComparison.OrdinalIgnoreCase);
```
4. "Report" bolumunu sadece admin ise goster:
```cshtml
@if (isAdmin)
{
    <aside> ... reports links ... </aside>
}
```
5. Guvenlik icin controller tarafinda da kontrol et (UI gizleme tek basina yeterli degil):
- `ProductAdminController`
- `StatisticsController`

Ornek minimal kontrol:
```csharp
private bool IsAdmin()
{
    return string.Equals(HttpContext.Session.GetString("IsAdmin"), "True", StringComparison.OrdinalIgnoreCase);
}

if (!IsAdmin())
{
    return RedirectToAction("Login", "Account");
}
```

### OFF yapmak icin
1. Session'a yazilan `IsAdmin` satirini kaldir.
2. `_Layout.cshtml` icindeki admin kosullu render bloklarini kaldir.
3. Controller'lardaki admin guard kodunu kaldir.
4. Tum kullanici akislarini normal user gibi birak (`IsAdmin = false`).

---

## 3) Report'u sadece Admin gorsun

Minimum gerekenler:
1. Login sirasinda session'a `IsAdmin` yaz.
2. `_Layout.cshtml` icinde report menu/aside'i `if (isAdmin)` ile sar.
3. `ProductAdminController` + `StatisticsController` action'larinda server-side admin kontrolu yap.

Not: Sadece layout'ta gizlemek guvenlik degildir; URL bilen kullanici yine erisebilir.

---

## 4) Seed Data sifrelerini Hash'li ekleme (BCrypt)

Guncel durum: Bu proje icinde seed sifreleri zaten hash'li hale getirildi.
Not: `BCrypt.Net.BCrypt.HashPassword(...)` tam adla cagrildigi icin ek `using` zorunlu degildir.

### Gerekli kod
- Dosya: `Models/SeedData.cs`
- User olustururken `PasswordHash` alanina hash yaz:
```csharp
new User
{
    Username = "Admin",
    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123"),
    IsAdmin = true,
    Email = "admin@example.com",
    Address = "0 main street,wien,Austria"
}
```
Ayni sekilde diger seed user'lar icin de uygula.

### Dikkat
- Sifirdan olusan DB'de yeni seed kayitlari hash'li olarak eklenir.
- Eger DB'de eski (plain text) seed kayitlari varsa, sadece kodu degistirmek yetmeyebilir.
- Cunku seed kodu ayni email'i gorurse user'i tekrar eklemez/guncellemez.
- En temiz yol: eski `app.db` dosyasini silip uygulamayi yeniden baslatmak (veya Users tablosundaki ilgili kayitlari temizleyip yeniden seed etmek).

---

## 5) Login feature'i tamamen kaldirma adimlari

1. `_Layout.cshtml` icindeki account dropdown (Login/Register/Logout) kisimlarini kaldir.
2. `AccountController` kullanimini kaldir (route/link/action).
3. `Program.cs` icinde auth ile ilgili servis kayitlarini kaldir:
- `IUserService` / `UserService`
- `IUserRepository` (eger baska yerde kullanilmiyorsa)
- `IHttpContextAccessor` (eger sadece auth icin kullaniyorsan)
4. Session'daki `CurrentUserId` bagimliliklarini kaldir:
- `CartController` ve login'e bagli akislardaki kontrol kodlari.
5. `Views/Account` altindaki sayfalari kaldir (opsiyonel temizlik).

Not: Checkout'ta saved profile/login baglantili ozellik varsa, login kalkinca o akis da sadeleştirilmeli.

---

## 6) Sinavda hizli karar matrisi 

- Mail istenmedi -> Bolum 1 OFF adimlari
- Admin istenmedi -> Bolum 2 OFF adimlari
- Sadece admin report isteniyor -> Bolum 2 ON + Bolum 3
- Seed user ile login test isteniyor -> Bolum 4
- Login hic istenmiyor -> Bolum 5

Bu dosya tek merkez referanstir; kod icine daginik uzun yorum yazma.

------------------------------------------------------------------------
**************************************************************************
**ZEITSCHÄTZUNG**
-------------
Zeitschaetzung (max. 6 Stunden, von Grund auf)
**PLANEN & VORBEREITUNG**
Aufgabenanalyse und Planung: 30 Minuten
ER-Diagramm und Datenmodell: 30 Minuten
Projekt-Setup (VS Code, .NET, MVC, Pakete): 40 Minuten
**IMPLEMENTIERUNG**
Datenbank, Migration, Seed-Daten: 1 Stunde
Hauptfunktionen implementieren (CRUD, Warenkorb, Checkout, ??Login/Register??): 2 Stunden 20 Minuten
Funktionstest (manuell) und Fehlerbehebung: 30 Minuten
Dokumentation und kurze Vorbereitung fuer Erklaerung: 30 Minuten
Pufferzeit fuer unerwartete Probleme: 30 Minuten
---------------------------------
---------------------------------
PAP / Gantt-ähnlicher Zeitplan (MyWebStore)

ASAGIDAKI SEKILDE ZAMANLARI DEGISTIREREK GANTT DIAGRAMI HAZIRLA :
gantt
    title MyWebStore - Gantt-Diagramm (7 Stunden)
    dateFormat HH:mm
    axisFormat %H:%M
    todayMarker off

    section Planung
    Zeitmanagement + Aufgabenanalyse :08:00, 60m
    ER-Diagramm + Datenmodell :08:30, 60m
    Datenbank-Design + Migration/Seed :09:15, 45m
    Projekt-Setup (.NET, MVC, Pakete) :09:50, 40m

    section Implementierung
    Produktliste + Produktdetailseite :10:20, 40m
    Warenkorb-System :11:00, 60m
    Checkout :12:30, 40m
    Produktverwaltung (CRUD) :13:00, 45m
    Statistik :13:30, 35m

    section Abschluss
    Funktionstest + Fehlerbehebung :14:00, 30m
    Dokumentation :14:30, 10m
    Pufferzeit :14:40, 20m

ARDINDAN : Mermaid Live Editor aç: https://mermaid.live
    yukaridaki kodu kopyala ve yapistir . otomatik cizecek sana

Kurz als Ablauf (PAP)
Start
-> Planung
-> Datenmodell
-> Setup
-> Implementierung (Produktseiten, Warenkorb, Checkout, CRUD, Statistik)
-> Test
-> Dokumentation
-> Puffer
-> Ende