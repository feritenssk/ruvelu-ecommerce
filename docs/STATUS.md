# RUVELU — Mevcut durum

Claude her oturumun başında bu dosyayı okur. Bir iş bitince Claude buraya ne yazılacağını önerir, Ferit onaylar.

Ayrıntılı geçmiş `git log`'dadır; burada yalnızca özet tutulur.

**Bitenler**
- Katmanlı çözüm (Core / Data / API), PostgreSQL + EF Core. Migration'lar: `InitialCreate` (Products), `AddUsers`.
- Ürün CRUD'u (soft delete): DTO'lar + doğrulama, elle eşleme, 404'ler ProblemDetails. Overposting kapalı, `.http` ile test edildi.
- `User` + `IUserRepository`, BCrypt `PasswordHasher` (singleton), `Username`/`Email` benzersiz indeks, `POST api/auth/register` (e-posta ve kullanıcı adı normalize ediliyor).
- Bağlantı dizesi user-secrets'ta. NU1903 kapatıldı (`Microsoft.OpenApi` 2.7.5'e sabitlendi, CVE-2026-49451).

**Bitmeyenler / bilinen teknik borç**
- Merkezi hata yönetimi yok: beklenmeyen hatalar (500) için `AddProblemDetails` + `UseExceptionHandler` kurulmadı. 400 cevabındaki `title` İngilizce ("One or more validation errors occurred.").
- Sayfalama, loglama, CORS yok.
- Authentication/JWT yok; `Program.cs`'te `UseAuthentication` yok; hiçbir endpoint korumalı değil.
- `Users` tablosundaki metin kolonları `text`, uzunluk sınırı yok. User DTO doğrulamasında ele alınacak; gerekirse `HasMaxLength` ile veritabanına da sınır konacak. (Products için de aynı durum geçerli: sınır şu an yalnızca DTO'da.)
- E-posta: `[EmailAddress]` baştaki/sondaki boşluğa izin veriyor, temizliği mapping (`NormalizeEmail`) yapıyor. Doğrulama ile normalizasyonun ayrı yerlerde olması bilinçli; değiştirilirse ikisi birlikte düşünülmeli.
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
- Login tek alanla yapılır (`UsernameOrEmail`): değerde `@` varsa e-posta, yoksa kullanıcı adı olarak aranır (register regex'i kullanıcı adında `@`'yı yasaklıyor). Aranmadan önce ilgili `Normalize...` fonksiyonundan geçirilir. Login'de şifreye minimum uzunluk konmaz, yalnızca maksimum 64 olur (politika sızmasın, BCrypt yorulmasın); "en az 8" kuralı yeni şifre oluşturulan yerlerde (register, ileride şifre değiştirme) geçerlidir. (22 Aralık 2026)
- Zamanlama saldırısına karşı sahte hash `PasswordHasher` içinde tutulur; arayüzde açık isimli `VerifyAgainstDummyHash` metodu var (`null` alan `VerifyPassword` yerine, niyet açık olsun diye). (22 Aralık 2026)

**Sıradaki iş**
- Aşama 1 devam ediyor. **Karar (11 Aralık 2026): önce kayıt/giriş ve JWT.**
- **Kayıt bitti (13 Aralık 2026):** `POST api/auth/register` çalışıyor ve elle test edildi (201, 409 e-posta, 409 kullanıcı adı, `role: Admin` yok sayıldı, 400 doğrulama). Bu adımı Claude yazdı; `docs/LEARNING-DEBT.md`'deki 11 karar Ferit'e anlatıldı (22 Aralık 2026).
- Login başladı (22 Aralık 2026): `LoginDto` ve `IUserRepository.GetByEmailAsync` eklendi. Önerilen sıra: (1) şifre doğrulayan login endpoint'i, henüz token yok, 200/401 → (2) JWT üretimi → (3) `AddAuthentication`/`UseAuthentication` + `[Authorize(Roles = "Admin")]` → (4) ilk Admin kullanıcının nasıl oluşturulacağı.
- **Login endpoint'i yazıldı (22 Aralık 2026):** `POST api/auth/login`, kullanıcı yoksa sahte hash ile doğrulama yapıyor (zamanlama saldırısı). Sahte hash `PasswordHasher` constructor'ında bir kez üretiliyor (singleton), böylece maliyet faktörü gerçek hash'lerle otomatik eşleşiyor. **Henüz elle test edilmedi.**
- **Sıradaki:** `.http` ile login testi (doğru giriş 200, yanlış şifre 401, olmayan kullanıcı 401). Laptopta önce register çalıştırılmalı. Ardından JWT üretimi.
- Test kullanıcıları (`ferit.test`, `saldirgan`, şifre `GucluSifre123`) yalnızca masaüstündeki veritabanında var; laptopta login testi için önce register çalıştırılmalı.
- Ardından **merkezi hata yönetimi** (500'ler için ProblemDetails). Auth'tan sonra yapılırsa 401/403 cevapları da aynı seferde ProblemDetails'e bağlanır.
