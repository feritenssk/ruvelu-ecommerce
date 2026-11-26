# RUVELU — Mevcut durum

Claude her oturumun başında bu dosyayı okur. Bir iş bitince Claude buraya ne yazılacağını önerir, Ferit onaylar.

Kaynak: GitHub, son commit `470c0c9` (22 Ekim 2026). Yerelde push edilmemiş iş olabilir; Ferit düzeltir.

**Bitenler**
- Üç katmanlı çözüm, proje referansları, PostgreSQL + EF Core, `InitialCreate` migration (yalnızca Products).
- Ürün CRUD'u: `GET` (liste, tekil), `POST`, `PUT`, `DELETE` (soft delete). `.http` dosyasıyla elle test edildi.
- `User` entity'si, `IUserRepository`/`UserRepository`, `Users` DbSet'i.
- `IPasswordHasher` + `PasswordHasher` (BCrypt, Data katmanında).
- Bağlantı dizesi user-secrets'a taşındı; BCrypt paketi Core'dan Data'ya alındı.

**Bitmeyenler / bilinen teknik borç**
- `User.id` küçük harfle yazılmış, `Id` olmalı (migration'dan önce düzeltilecek).
- `IPasswordHasher` DI'a kayıtlı değil.
- `Users` tablosu için migration yok; `Username` ve `Email` için benzersiz indeks yok.
- `POST`/`PUT` doğrudan `Product` entity'sini alıyor (DTO yok): istemci `Id`, `IsActive`, `CreatedAt` gibi alanları da gönderebilir (overposting). Bu bir kural değil, **düzeltilecek teknik borçtur**.
- Girdi doğrulaması, sayfalama, merkezi hata yönetimi, loglama, CORS yok.
- Authentication/JWT yok; `Program.cs`'te `UseAuthentication` yok; hiçbir endpoint korumalı değil.
- Test projesi yok.
- `README.md` iki satır; kurulum (user-secrets) anlatılmıyor.
- `Ruvelu.API.csproj` derlemede `Microsoft.OpenApi` kaynaklı NU1903 güvenlik uyarısı veriyor (paket güncellemesi gerekecek).
- `ProductsController.cs` girintisi bozuk; biçimlendirilmeli.

**Alınmış kararlar**
- Veritabanı şifresi bir kez yanlışlıkla commit edilmişti. user-secrets'a geçildi, şifre değiştirildi. Eski değer git geçmişinde kaldı; geçmiş yeniden yazılmadı (Ferit'in kararı).
- Silme işlemi soft delete'tir.
- Önce monolit, mikroservise sonra geçilir.
