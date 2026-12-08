# Membership XXI: CRUD MVC + REST API + MySQL

Proyek ini mengikuti pola modul Week 12 dan 13 (EF Core 8, Pomelo MySQL 8, .NET 8).
Semua data di sini fiktif. Jangan memakai data pribadi asli.

## 1. Buat proyek dan salin file

1. Visual Studio > **ASP.NET Core Web App (Model-View-Controller)**, nama proyek `MembershipXXI`, framework **.NET 8**.
2. Salin folder `Models`, `Dtos`, `Data`, `Controllers`, `Views/Member`, dan `wwwroot/css/membership.css` dari zip ini ke proyek.
3. Ganti isi `Program.cs` dengan file dari zip ini.
4. Hapus `Controllers/HomeController.cs` bawaan **hanya jika** Anda ingin halaman awal langsung ke member. Jika tidak, biarkan dan lanjut.
5. Tambahkan menu di `Views/Shared/_Layout.cshtml`, di dalam `<ul class="navbar-nav ...">`:

```html
<li class="nav-item">
    <a class="nav-link text-dark" asp-controller="Member" asp-action="Index">Member</a>
</li>
```

## 2. Paket dan database

```bash
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.11
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.11
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 8.0.2
dotnet tool install --global dotnet-ef --version 8.0.11
```

Buat database (jalankan sebagai admin MySQL, ganti password):

```sql
CREATE DATABASE IF NOT EXISTS membership_xxi_db;
CREATE USER IF NOT EXISTS 'xxiapp'@'localhost' IDENTIFIED BY 'GANTI_PASSWORD_LOKAL';
GRANT ALL PRIVILEGES ON membership_xxi_db.* TO 'xxiapp'@'localhost';
```

Simpan connection string di user secrets (bukan di appsettings.json):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=127.0.0.1;port=3306;database=membership_xxi_db;user=xxiapp;password=samcina"
```

Migrasi:

```bash
dotnet ef migrations add InitialMemberDatabase
dotnet ef database update
```

## 3. Jalankan

```bash
dotnet run
```

Halaman web: `/Member`. Seeder mengisi 3 member fiktif saat pertama kali jalan (mode Development).

## 4. Uji REST API dengan curl

Ganti port sesuai output `dotnet run`.

```bash
# Create (201)
curl -i -X POST http://localhost:5000/api/members -H "Content-Type: application/json" \
  -d '{"cardNumber":"TEST9001","fullName":"Demo Member","email":"demo9001@example.com","phone":"081299990001","birthDate":"2002-05-20"}'

# Read
curl -i http://localhost:5000/api/members
curl -i http://localhost:5000/api/members/TEST9001

# Update (204)
curl -i -X PUT http://localhost:5000/api/members/TEST9001 -H "Content-Type: application/json" \
  -d '{"cardNumber":"TEST9001","fullName":"Demo Member Updated","email":"demo9001@example.com","phone":"081299990001","birthDate":"2002-05-20"}'

# Tambah poin, tier naik otomatis (200)
curl -i -X POST http://localhost:5000/api/members/TEST9001/points -H "Content-Type: application/json" -d '{"points":1200}'

# Delete (204), lalu GET harus 404
curl -i -X DELETE http://localhost:5000/api/members/TEST9001
curl -i http://localhost:5000/api/members/TEST9001
```

| Skenario | Status |
|---|---|
| POST CardNumber atau Email duplikat | 409 |
| POST nama kosong, telepon salah, tanggal lahir di masa depan | 400 |
| PUT CardNumber di URL beda dengan body | 400 |
| PUT / DELETE / points untuk member yang tidak ada | 404 |

## 5. Struktur tier poin

| Poin | Tier |
|---|---|
| 0 - 999 | Regular |
| 1.000 - 4.999 | Silver |
| 5.000 - 9.999 | Gold |
| 10.000+ | Platinum |

Ubah angka di `Member.TierFor` jika dosen meminta aturan lain.

## 6. Git

```bash
git switch -c feature/membership-crud
git add Models Dtos Data Controllers Views Migrations Program.cs wwwroot MembershipXXI.csproj
git commit -m "Implement Membership XXI CRUD (MVC + REST API + MySQL)"
git push -u origin feature/membership-crud
```

Pastikan password tidak ikut ter-commit (cek `git status` dan `appsettings.json`).

## Catatan

- API tidak memakai autentikasi. Hanya untuk lingkungan praktikum dengan data fiktif.
- Delete di sini permanen (hard delete), sama seperti modul. Untuk versi yang lebih realistis, ubah `Delete` agar mengisi `IsActive = false`.
- Jika `Views/_ViewImports.cshtml` Anda tidak otomatis mengenali `MembershipXXI.Models`, ganti namespace sesuai nama proyek Anda.
