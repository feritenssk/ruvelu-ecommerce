# RUVELU — Mevcut durum

Claude her oturumun başında bu dosyayı okur. Bir iş bitince Claude buraya ne yazılacağını önerir, Ferit onaylar.

Kaynak: GitHub, son commit `4f6d8c3` (11 Aralık 2026). Yerelde push edilmemiş iş olabilir; Ferit düzeltir.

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
- **Product DTO'ları:** `CreateProductDto`, `UpdateProductDto` (DataAnnotations doğrulaması, Türkçe mesajlar), `ProductResponseDto` (`Id`, `Name`, `Description`, `Price`, `ImageUrl`, `CreatedAt`).
- **Eşleme:** `ProductMappings` extension metotları (`ToResponseDto`, `ToEntity`, `ApplyTo`).
- **Overposting kapatıldı:** `ProductsController` DTO alıyor ve DTO döndürüyor. `.http` ile test edildi: `id`, `isActive`, `createdAt` gönderilse de yok sayılıyor; geçersiz istek 400 alıyor.
- `404` cevapları ProblemDetails biçimine geçti (`Problem(detail: ..., statusCode: ...)`).
- `ProductsController.cs` girintisi düzeltildi.
- **NU1903 kapatıldı:** `Microsoft.AspNetCore.OpenApi` üzerinden geçişli gelen `Microsoft.OpenApi` 2.0.0'da CVE-2026-49451 vardı (döngüsel `$ref` ile stack taşması, DoS). `Ruvelu.API.csproj`'a doğrudan referans eklenip 2.7.5'e sabitlendi. `dotnet list package --vulnerable --include-transitive` temiz.

**Bitmeyenler / bilinen teknik borç**
- Merkezi hata yönetimi yok: beklenmeyen hatalar (500) için `AddProblemDetails` + `UseExceptionHandler` kurulmadı. 400 cevabındaki `title` İngilizce ("One or more validation errors occurred.").
- Sayfalama, loglama, CORS yok.
- Authentication/JWT yok; `Program.cs`'te `UseAuthentication` yok; hiçbir endpoint korumalı değil.
- `Users` tablosundaki metin kolonları `text`, uzunluk sınırı yok. User DTO doğrulamasında ele alınacak; gerekirse `HasMaxLength` ile veritabanına da sınır konacak. (Products için de aynı durum geçerli: sınır şu an yalnızca DTO'da.)
- PostgreSQL'de benzersiz indeks büyük/küçük harfe duyarlı (`Ali@x.com` ≠ `ali@x.com`). Kayıtta e-posta küçük harfe çevrilmeli.
- **Ürün durumu:** "Satışta mı?" ile "stok sayısı" ayrı kavramlar ama şu an ayrı alan yok. İleride `Status` alanı (örn. `Draft`, `Published`, `PreOrder`) eklenecek. `IsActive` bu iş için kullanılmamalı; o "silindi mi?" anlamına geliyor. (Aşama 2, ürün genişletme.)
- `[Range(50, 1_000_000)]` `decimal` için `double` karşılaştırması yapıyor; sınır değerlerinde çok küçük yuvarlama riski var. Gerekirse `Range(typeof(decimal), ...)` biçimine geçilir.
- Admin paneli için kesin stoğu gösteren ayrı bir response DTO gerekecek (müşteri DTO'sunda `Stock` yok).
- Test projesi yok.
- Kayıtta yarış durumu: eşzamanlı aynı e-posta/kullanıcı adı benzersiz indekse takılır ama 500 döner; merkezi hata yönetiminde `23505` → 409 yapılacak. Kayıtta rate limiting yok. (Ayrıntı: `docs/LEARNING-DEBT.md`.)
- `README.md` iki satır; kurulum (user-secrets) anlatılmıyor.
- `Program.cs` girintisi bozuk; biçimlendirilmeli.

**Alınmış kararlar**
- Veritabanı şifresi bir kez yanlışlıkla commit edilmişti. user-secrets'a geçildi, şifre değiştirildi. Eski değer git geçmişinde kaldı; geçmiş yeniden yazılmadı (Ferit'in kararı).
- Silme işlemi soft delete'tir.
- Önce monolit, mikroservise sonra geçilir.
- `PasswordHasher` singleton olarak kaydedildi: durumsuz ve bağımlılığı yok. Scoped bir bağımlılık eklenirse kayıt da değişmeli (captive dependency).
- İndeksler entity'de `[Index]` attribute'u ile değil, Data'da Fluent API ile tanımlanır; böylece Core paketsiz kalır.
- DTO'lar `Ruvelu.API/Dtos/` içinde, alana göre alt klasörlerde (`Products/`, `Auth/`); namespace klasörü takip eder (`Ruvelu.API.Dtos.Products`). Önceki "alt klasörsüz" kararı auth DTO'ları gelmeden değiştirildi (11 Aralık 2026). `Mappings/` alan başına tek dosya olduğu için düz kalır. DTO HTTP sözleşmesidir, iş kuralı değil; bu yüzden Core'a girmez.
- Create ve Update için ayrı DTO (ileride kısmi güncelleme ve stok kuralları ayrışacak). Girdi ve çıktı ayrı DTO'larla; DTO bir izin listesidir.
- Müşteriye kesin stok sayısı gösterilmez. `InStock` (var/yok) ihtiyaç doğunca eklenir; alan eklemek istemciyi bozmayan bir değişikliktir.
- Ürün doğrulama kuralları: `Name` zorunlu 10–100, `Description` zorunlu 10–2000, `Price` 50–1.000.000 TL, `Stock` 0–10.000, `ImageUrl` zorunlu, geçerli URL, en fazla 500.
- Eşleme elle, extension method ile, tek yerde; AutoMapper/Mapster yok.
- Yeni dosyalarda block-scoped namespace.
- Hata gövdesi ProblemDetails (RFC 9457); Türkçe mesaj `detail` alanında.
- Güvenlik açığı olan geçişli paket, doğrudan `PackageReference` ile yamalı sürüme sabitlenir. Aynı major sürümde kalınır (`Microsoft.OpenApi` için 2.x; 3.x'e geçilmez, ASP.NET Core 10 2.x'e göre yazıldı). `Microsoft.AspNetCore.OpenApi` kendisi yamalı sürümü getirmeye başlarsa doğrudan referans kaldırılabilir.

**Sıradaki iş**
- Aşama 1 devam ediyor. **Karar (11 Aralık 2026): önce kayıt/giriş ve JWT.**
- **Kayıt bitti (13 Aralık 2026):** `POST api/auth/register` çalışıyor ve elle test edildi (201, 409 e-posta, 409 kullanıcı adı, `role: Admin` yok sayıldı, 400 doğrulama). Bu adımı Claude yazdı; kararlar ve açıklamalar `docs/LEARNING-DEBT.md`'de, Ferit'e anlatılmayı bekliyor.
- Sıradaki: **giriş (login) ve JWT.** JWT projede yeni kavram.
- Ardından **merkezi hata yönetimi** (500'ler için ProblemDetails). Auth'tan sonra yapılırsa 401/403 cevapları da aynı seferde ProblemDetails'e bağlanır.
