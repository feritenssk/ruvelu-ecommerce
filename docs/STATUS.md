# RUVELU — Mevcut durum

Claude her oturumun başında bu dosyayı okur. Bir iş bitince Claude buraya ne yazılacağını önerir, Ferit onaylar.

Kaynak: GitHub, son commit `c728538` (2 Aralık 2026). Yerelde push edilmemiş iş olabilir; Ferit düzeltir.

**Bitenler**
- Üç katmanlı çözüm, proje referansları, PostgreSQL + EF Core, `InitialCreate` migration (yalnızca Products).
- Ürün CRUD'u: `GET` (liste, tekil), `POST`, `PUT`, `DELETE` (soft delete). `.http` dosyasıyla elle test edildi.
- `User` entity'si, `IUserRepository`/`UserRepository`, `Users` DbSet'i.
- `IPasswordHasher` + `PasswordHasher` (BCrypt, Data katmanında).
- Bağlantı dizesi user-secrets'a taşındı; BCrypt paketi Core'dan Data'ya alındı.
- `User.id` → `Id` düzeltildi.
- `IPasswordHasher` DI'a **singleton** olarak kaydedildi.
- `Username` ve `Email` için benzersiz indeks eklendi (Fluent API, `RuveluDbContext.OnModelCreating`).
- `AddUsers` migration'ı oluşturuldu ve veritabanına uygulandı.

**Bitmeyenler / bilinen teknik borç**
- `POST`/`PUT` doğrudan `Product` entity'sini alıyor (DTO yok): istemci `Id`, `IsActive`, `CreatedAt` gibi alanları da gönderebilir (overposting). Bu bir kural değil, **düzeltilecek teknik borçtur**.
- Girdi doğrulaması, sayfalama, merkezi hata yönetimi, loglama, CORS yok.
- Authentication/JWT yok; `Program.cs`'te `UseAuthentication` yok; hiçbir endpoint korumalı değil.
- `Users` tablosundaki metin kolonları `text`, uzunluk sınırı yok. DTO doğrulamasında ele alınacak; gerekirse `HasMaxLength` ile veritabanına da sınır konacak.
- PostgreSQL'de benzersiz indeks büyük/küçük harfe duyarlı (`Ali@x.com` ≠ `ali@x.com`). Kayıtta e-posta küçük harfe çevrilmeli.
- Test projesi yok.
- `README.md` iki satır; kurulum (user-secrets) anlatılmıyor.
- `Ruvelu.API.csproj` derlemede `Microsoft.OpenApi` kaynaklı NU1903 güvenlik uyarısı veriyor (paket güncellemesi gerekecek).
- `ProductsController.cs` girintisi bozuk; biçimlendirilmeli.

**Alınmış kararlar**
- Veritabanı şifresi bir kez yanlışlıkla commit edilmişti. user-secrets'a geçildi, şifre değiştirildi. Eski değer git geçmişinde kaldı; geçmiş yeniden yazılmadı (Ferit'in kararı).
- Silme işlemi soft delete'tir.
- Önce monolit, mikroservise sonra geçilir.
- `PasswordHasher` singleton olarak kaydedildi: durumsuz ve bağımlılığı yok. Scoped bir bağımlılık eklenirse kayıt da değişmeli (captive dependency).
- İndeksler entity'de `[Index]` attribute'u ile değil, Data'da Fluent API ile tanımlanır; böylece Core paketsiz kalır.

**Sıradaki iş**
- Aşama 1 devam ediyor. Seçenekler: **B** (Product DTO ve doğrulama, overposting düzeltmesi) ya da doğrudan **kayıt/giriş ve JWT**. Karar Ferit'in. Claude B'yi önce öneriyor, çünkü DTO kalıbı Register/Login'de tekrar kullanılacak.
