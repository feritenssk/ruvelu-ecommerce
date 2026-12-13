# RUVELU — Öğrenme borcu

Ferit'in "bu sefer sen yap" dediği işler burada tutulur. Claude işi yaptı, ama mantığı henüz Ferit'e anlatılmadı ya da kararlar Ferit'in onayından geçmedi. Ferit istediğinde Claude her maddeyi tek tek anlatır. Anlatılan ve Ferit'in onayladığı madde `[x]` ile işaretlenir.

---

## 13 Aralık 2026: Kayıt (register) endpoint'i

### Yapılanlar

| Dosya | Ne yapıldı |
|---|---|
| `Dtos/Auth/RegisterDto.cs` | Kullanıcı adına `[RegularExpression("^[a-zA-Z0-9._]+$")]` eklendi. |
| `Core/Interfaces/IUserRepository.cs`, `Data/Repositories/UserRepository.cs` | `EmailExistsAsync`, `UsernameExistsAsync` (`AnyAsync` ile) eklendi. |
| `Dtos/Auth/UserResponseDto.cs` | Yeni: `Id`, `Username`, `Email`. |
| `Mappings/UserMappings.cs` | `NormalizeEmail`, `NormalizeUsername` yardımcıları ve `ToResponseDto()` eklendi; `ToEntity` artık bu yardımcıları kullanıyor. |
| `Controllers/AuthController.cs` | Yeni: `POST api/auth/register`. |
| `Ruvelu.API.http` | Dört kayıt senaryosu eklendi (başarılı, aynı e-posta, `role: Admin` denemesi, doğrulama hatası). |

### Anlatılacak kararlar

- [ ] **Regex `^...$` ve neden Türkçe karakter yok.** `^` ve `$` olmadan kural metnin tamamını kontrol etmez. Türkçe karakter yasağı URL dostu kullanıcı adı ve `İ/ı` tuzağından kaçınmak için.
- [ ] **`AnyAsync` vs `GetBy... != null`.** Biri `SELECT EXISTS` gönderir ve `bool` döner, öteki satırın tamamını çekip nesne oluşturur.
- [ ] **Normalizasyon neden tek yerde (`UserMappings.NormalizeEmail`).** Controller "var mı?" diye sormadan önce normalize etmeli, mapping de kaydederken. Kural iki yere ayrı ayrı yazılsaydı biri değişip öteki unutulabilirdi. Login de aynı yardımcıyı kullanacak.
- [ ] **Neden `User.NormalizeEmail(...)` gibi entity üzerinde değil?** Controller içinde `User` adı `ControllerBase.User` property'si (giriş yapmış kullanıcının `ClaimsPrincipal`'ı) ile çakışır. Klasik bir tuzak.
- [ ] **Sıra: önce "var mı?", sonra hash.** BCrypt bilerek yavaştır (~100ms). Zaten kayıtlı bir e-posta için boşuna hash hesaplanmaz; aksi halde saldırgan sunucuyu kolayca yorabilir.
- [ ] **409 Conflict, 400 değil.** İstek biçim olarak doğru; sorun sunucudaki mevcut veriyle çakışması. 400 "isteğin bozuk" demektir, 409 "isteğin doğru ama mevcut durumla çelişiyor" demektir.
- [ ] **201 ama `CreatedAtAction` değil.** `CreatedAtAction`, yeni kaynağı okuyabileceğin bir GET endpoint'i ister (`Location` başlığı için). Kullanıcıyı getiren bir endpoint henüz yok. İleride `GET api/users/me` gelince değiştirilir.
- [ ] **Route'ta fiil (`register`) var, kuralı bozuyor mu?** `api/[controller]` + kaynak adı kuralı CRUD kaynakları için. Kayıt/giriş bir kaynak değil, bir *işlem*. `api/auth/register` ve `api/auth/login` sektörde yerleşik istisnalar.
- [ ] **"Bu e-posta zaten kayıtlı" mesajı (kullanıcı keşfi).** Kayıtta bilerek söylendi (kullanıcı deneyimi). Girişte söylenmeyecek (CLAUDE.md kuralı). Bu dengenin nedeni ve riski (bkz. teknik borç).
- [ ] **`UserResponseDto`'da `Role` neden yok.** Cevap bir izin listesi; şu an istemcinin role ihtiyacı yok. Rol bilgisi ileride JWT'nin içinde (claim) taşınacak.
- [ ] **Neden `AuthService` yok, iş controller'da.** Şimdilik `ProductsController` ile aynı yaklaşım. Login + JWT gelince controller'ın bağımlılıkları artacak; o zaman bir servis katmanı tartışılacak (PLAN'da "AuthService" geçiyor).

### Bu işten doğan teknik borç

- **Yarış durumu (race condition):** "Var mı?" kontrolü ile kayıt arasında iki eşzamanlı istek aynı e-postayı geçirebilir. Veritabanındaki benzersiz indeks ikinciyi reddeder, ama bu `DbUpdateException` olarak **500** döner. Merkezi hata yönetimi adımında PostgreSQL `23505` (unique violation) hatası 409'a çevrilecek.
- **Kayıtta hız sınırı yok:** Kullanıcı keşfine ve spam kayda karşı rate limiting eklenecek (ASP.NET Core'un yerleşik `AddRateLimiter`'ı).
- **E-posta için Trim sonrası doğrulama:** `[EmailAddress]` baştaki/sondaki boşluğa izin veriyor, mapping temizliyor. Sorun yok, ama doğrulama ile normalizasyonun ayrı yerlerde olması bilinçli bir tercih olarak bilinmeli.

### Veritabanındaki test verisi

Claude elle test ederken iki kullanıcı oluşturdu: `id=1 ferit.test` ve `id=2 saldirgan`. İkisi de `Customer`. Silinebilir ya da login testinde kullanılabilir (şifre: `GucluSifre123`).
