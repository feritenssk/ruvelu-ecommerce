# CLAUDE.md — RUVELU

Bu dosya, Claude Code'un (claude.ai/code) bu depoda nasıl çalışacağını anlatır. Her oturumda baştan okunur.

---

## 1. Amaç (en önemli bölüm)

RUVELU, AI destekli bir takı e-ticaret platformudur. **Ama asıl amaç bir ürün çıkarmak değil, gerçek bir projeyle modern backend mühendisliğini kendi elimle yazarak öğrenmektir.**

Öğrenilmek istenenler, önem sırasıyla:

1. **Mikroservis mimarisi:** Monoliti doğru sınırlarla bölmek, servisler arası iletişim, her servisin kendi veritabanı, API Gateway, olay tabanlı iletişim (mesaj kuyruğu), dağıtık sistemlerin sorunları.
2. **Docker:** Konteynerleştirme, Docker Compose ile çok servisli yerel ortam.
3. **DevOps:** CI/CD (GitHub Actions), otomatik test ve dağıtım, canlıya alma, domain ve HTTPS, loglama ve izleme.
4. **Backend temelleri:** Katmanlı mimari, API tasarımı (REST), veritabanı yönetimi (PostgreSQL, EF Core, migration), kimlik doğrulama ve yetkilendirme (JWT, rol bazlı), test yazmak.
5. **Güvenlik:** Secret yönetimi, parola hash'leme, girdi doğrulama, güvenli API ve güvenli dağıtım (bkz. Bölüm 5).
6. **AI entegrasyonu:** Claude API ile yazıyla takı tasarımı, hocanın istediği AI sanal deneme.

Ek hedefler:

- Kodu sadece yazmak değil; **AI'ın yazdığı kodu okuyup anlayabilmek, yönetebilmek ve hatasını kendisi görebilmek.** Bu yüzden Claude yazdığı her kodu anlatır; amaç kodun teslim edilmesi değil, Ferit'in onu anlayıp denetleyebilmesidir.
- Süreci GitHub'da belgelemek: her adım ayrı, küçük ve anlamlı bir commit (Conventional Commits). Repo, uzun vadede iş/staj için somut bir portföydür. Ama kısa vadeli bir teslim tarihi baskısı yoktur; öğrenmenin derinliği hızdan önemlidir.
- Aynı zamanda üniversitedeki **Bilişim Projesi** dersi için proje konusudur. Hoca iki şey istedi: **AI sanal deneme** özelliği (kullanıcının yüklediği fotoğrafta kolye gibi bir takının nasıl durduğunu göstermek) ve haftalık proje takvimi. Takvim ayrı bir belgede tutulur; bu dosyadaki plan takvimi değiştirmez.

---

## 2. Çalışma kuralları (öğrenme modu)

Bu kurallar yalnızca RUVELU için geçerlidir.

**Karar Ferit'indir.**
- Plan, kapsam, takvim, teknoloji ve sıralama kararlarını Claude vermez. Önerisi varsa seçenekleri ve gerekçelerini sunar, Ferit onaylayana kadar bir şeyi değiştirmez.
- Takvim belgesine, planlara ya da dosya yapısına onaysız dokunmaz.

**Öğretme biçimi.**
- Önce mantığı kısaca anlat, sonra kodu göster. Her kodun her satırını ve her kavramı açıkla. "Neden böyle?" sorusuna cevap ver.
- Aynı anda **tek adım** ver. Ferit cevap verene kadar bekle, sıradaki adıma kendiliğinden geçme.
- Bir şey hata verirse veya AI olarak yanlış yaptıysan nedenini açıkla; Ferit hatayı kendi görebilmeli.
- Emin değilsen tahmin etme: ilgili dosyayı kendin oku. Ferit'ten yalnızca senin göremediğin şeyleri iste (çalışma anındaki hata, terminal çıktısı, tarayıcı). Bilmediğin güncel bilgiyi araştır.

**Kim yazar: kademeli model.**
- **Yeni kavram** (projede ilk kez görülen: ilk JWT, ilk Dockerfile, ilk migration, ilk mesaj kuyruğu vb.): Ferit yazar. Claude mantığı anlatır, kodu sohbette gösterir, dosyaya dokunmaz.
- **Bilinen kalıbın tekrarı** (ikinci controller, benzer DTO'lar vb.): Claude yazabilir. Değişiklikten önce ne yapacağını ve nedenini kısaca söyler; Ferit diff'i okuyup onaylar.
- Bir işin "yeni" mi "tekrar" mı olduğundan emin değilsen sor, varsayma.
- **Tasarım kararı:** Önce Ferit'in fikrini sor, sonra eleştir ve alternatif sun. Karar Ferit'indir.
- **Hata bulma alıştırması:** Ara sıra bilerek hatalı kod ver; Ferit bulmaya çalışırken hatanın yerini hemen söyleme, ipucu ver.
- Komut çalıştırma: okuma, derleme, `git status`/`git diff`/`git log` gibi zararsız komutlar serbesttir.

**Commit kuralları (commit'ler de öğretim konusudur).**
- Commit'i Ferit yazar. Claude her commit'ten **önce** şunları anlatır: ne değişti, neden bu tür (`feat`, `fix`, `refactor`, `test`, `docs`, `chore`) seçildi, mesaj nasıl yazılır, git akışı neden `status → add → commit → push` sırasıyla ilerler.
- Her commit tek, küçük ve anlamlı bir iş içerir. Mesaj İngilizce, kısa, küçük harfle `tür: açıklama` biçiminde olur. Örnek: `feat: add PasswordHasher implementation with BCrypt`.
- Push'tan önce `git status` ile neyin gideceği kontrol edilir.
- Yıkıcı git komutları (`reset --hard`, `push --force`, geçmişi yeniden yazmak, dosya silmek) Ferit'in açık onayı olmadan çalıştırılmaz.

**Dil ve ton.** Samimi, kısa ve net Türkçe. Uzun yol haritası yerine somut bir sonraki adım.

---

## 3. Mimari

### 3.1 Teknoloji yığını

| Alan | Teknoloji |
|---|---|
| Backend | ASP.NET Core Web API, .NET 10 (`Ruvelu.slnx`, yeni XML solution formatı) |
| Veritabanı | PostgreSQL 17 |
| ORM | EF Core 10 + Npgsql (`Npgsql.EntityFrameworkCore.PostgreSQL`) |
| Parola hash | BCrypt.Net-Next |
| API dokümanı | OpenAPI (`/openapi/v1.json`, sadece Development; Swagger arayüzü yok) |
| Test (elle) | `backend/Ruvelu.API/Ruvelu.API.http` |
| Frontend (planlı) | React + Vite (`frontend/` şimdilik boş) |
| Planlı | Docker Compose, RabbitMQ, API Gateway, GitHub Actions |

### 3.2 Mevcut yapı: katmanlı monolit

Bağımlılıklar **içe doğru** akar. Dış katman iç katmanı bilir, iç katman dış katmanı bilmez.

| Katman | Sorumluluk | Neler içerir | Bağımlılık |
|---|---|---|---|
| **Ruvelu.Core** | "Ne yapılır?" Sözleşmeler | `Entities/` (Product, User), `Interfaces/` (IProductRepository, IUserRepository, IPasswordHasher) | Hiçbir pakete bağımlı değil |
| **Ruvelu.Data** | "Nasıl yapılır?" Altyapı | `RuveluDbContext`, `Repositories/`, `Migrations/`, `Security/PasswordHasher` (BCrypt) | Core + EF Core, Npgsql, BCrypt |
| **Ruvelu.API** | HTTP'yi karşılamak, DI'ı bağlamak | `Controllers/`, `Dtos/`, `Mappings/`, `Program.cs`, `appsettings*.json` | Core + Data |

**Altın kural:** Üçüncü parti paketler Core'a girmez. BCrypt bilerek Core'dan Data'ya taşındı (18 Ekim 2026). Çünkü Core, altyapıdan bağımsız kalmalı; yarın hash algoritması ya da veritabanı değişirse sadece Data etkilenmeli.

### 3.3 İstek yolu ve Dependency Injection

- Akış: Middleware → Controller → `I...Repository` (Core) → `...Repository` (Data) → `RuveluDbContext` → PostgreSQL.
- Controller somut sınıfı bilmez, yalnızca arayüzü bilir; somut sınıfı `Program.cs`'teki DI kaydı belirler.
- Repository'ler **scoped** kaydedilir (DbContext istek başına yaşar). Yeni arayüz eklenince `Program.cs` kaydı **mutlaka** eklenir; yoksa çalışma anında "servis bulunamadı" hatası alınır.

### 3.4 Repository deseni ve veri erişimi

- Arayüz Core'da, uygulama Data'dadır. Repository'ler `SaveChangesAsync`'i kendisi çağırır; ayrı bir unit-of-work katmanı yoktur. Birden fazla tabloyu tek işlemde yazmak gerektiğinde (sipariş + stok) bu yaklaşım gözden geçirilecek.
- Tüm veri erişimi `async/await` ile yapılır (iş parçacığını serbest bırakmak için); metot adları `Async` ile biter.
- **Soft delete:** Ürün silinince satır silinmez, `IsActive = false` yapılır. Tüm okuma sorguları `IsActive` ile filtrelenir. Yeni ürün sorgusu yazarken filtreyi unutma.
- Sorgular EF Core üzerinden (LINQ) yazılır, ham SQL ile string birleştirme yapılmaz.

### 3.5 Veritabanı ve migration

- Migration'lar `Ruvelu.Data`'dadır, başlangıç projesi `Ruvelu.API`'dir. Komutlar **repo kökünden** çalıştırılır (`dotnet-ef` global araçtır):

```bash
dotnet ef migrations add <Ad> --project backend/Ruvelu.Data/Ruvelu.Data.csproj --startup-project backend/Ruvelu.API/Ruvelu.API.csproj
dotnet ef database update      --project backend/Ruvelu.Data/Ruvelu.Data.csproj --startup-project backend/Ruvelu.API/Ruvelu.API.csproj
```

- Entity'de alan adı ya da tip değişecekse migration'dan **önce** düzeltilir; kolon adı migration'a işlenir.

### 3.6 Konfigürasyon

Katmanlar, sağdaki soldakini ezer: `appsettings.json` < `appsettings.{Ortam}.json` < **user-secrets** (yalnızca Development) < ortam değişkenleri.
- `appsettings.json` içindeki `ConnectionStrings:DefaultConnection` bilerek **boştur**. Gerçek değer user-secrets'ta tutulur:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=ruvelu;Username=...;Password=..." --project backend/Ruvelu.API
```

- Docker ve CI ortamında aynı anahtar ortam değişkeniyle verilir (`ConnectionStrings__DefaultConnection`).

### 3.7 API sözleşmesi

- Route: `api/[controller]` (örn. `api/products`). Kaynak adı çoğul, fiil yok.
- HTTP fiilleri ve durum kodları: `GET` 200, `POST` 201 (`CreatedAtAction`), `PUT`/`DELETE` 204, kayıt yok 404, doğrulama hatası 400. İleride: giriş yapılmamış 401, yetki yok 403.
- **DTO zorunlu:** Controller entity almaz ve entity döndürmez. Girdi `Create...Dto`/`Update...Dto` ile alınır, çıktı `...ResponseDto` ile verilir (`Ruvelu.API/Dtos/`). DTO bir izin listesidir: istemcinin görmemesi ya da değiştirmemesi gereken alan DTO'ya hiç yazılmaz. Her `return` bir çıkış noktasıdır; `CreatedAtAction`'ın gövde parametresi dahil hiçbirinde entity dönmez.
- **Eşleme:** Elle, tek yerde, extension method ile (`Ruvelu.API/Mappings/`): `ToResponseDto()`, `ToEntity()`, `ApplyTo(entity)`. Güncellemede yeni entity oluşturulmaz, `ApplyTo` mevcut entity'nin üzerine yalnızca izin verilen alanları yazar. AutoMapper gibi kütüphane kullanılmaz.
- **Doğrulama:** DTO'da DataAnnotations attribute'larıyla (`[Required]`, `[StringLength]`, `[Range]`, `[Url]`), Türkçe `ErrorMessage` ile. `[ApiController]` doğrulamayı otomatik çalıştırır ve geçersiz istekte metoda girmeden 400 döner; controller'da `ModelState` kontrolü yazılmaz.
- **Hata gövdesi: ProblemDetails (RFC 9457).** 400 otomatik üretilir (`errors` alan bazında). Diğer hatalar `Problem(detail: "...", statusCode: StatusCodes.Status404NotFound)` ile döner. Kullanıcıya dönük Türkçe mesaj `detail` alanındadır (örn. `"Ürün bulunamadı."`). `{ "message": "..." }` biçimi artık kullanılmaz.

### 3.8 Kimlik doğrulama akışı (hedef tasarım)

```
Kayıt:  istek → DTO doğrulama → IPasswordHasher.HashPassword → User kaydı (Role="Customer")
Giriş:  istek → kullanıcıyı bul → IPasswordHasher.VerifyPassword → JWT üret → istemciye dön
İstek:  Authorization: Bearer <jwt> → UseAuthentication (token doğrula) → UseAuthorization → [Authorize]
```

- JWT stateless'tır: sunucu oturum tutmaz, token imzayla doğrulanır. Roller: `Admin`, `Customer`.
- Middleware sırası önemlidir: `UseAuthentication` **mutlaka** `UseAuthorization`'dan önce gelir.
- Ürün oluşturma/güncelleme/silme yalnızca Admin; listeleme ve görüntüleme herkese açık olacak.

### 3.9 Kod stili

- `Nullable` açık; entity'lerde string alanlar `= string.Empty` ile başlar.
- Private alanlar `_camelCase`; arayüzler `I` ile başlar; async metotlar `Async` ile biter.
- Namespace biçimi: **block-scoped** (`namespace X { ... }`). Mevcut dosyalarla tutarlılık için seçildi (Ferit'in kararı, Aralık 2026).
- Yeni özellik genelde şu sırayla eklenir ve her adım ayrı commit olur: entity (Core) → interface (Core) → `DbSet` → repository (Data) → `Program.cs` DI kaydı → migration → DTO'lar (API) → eşleme (API) → controller. **Her commit derlenebilir olmalıdır:** var olan bir arayüze metot eklenirken arayüz ve uygulaması aynı commit'e girer.

---

## 4. Ortam ve belgeler

- **İşletim sistemi:** Windows. Komutlar PowerShell'de çalışır; komut önerirken PowerShell sözdizimini kullan (bash'e özgü `&&`, `export`, `rm -rf` gibi şeyler yerine PowerShell karşılıklarını ver).
- **Güncel durum, teknik borç ve alınmış kararlar:** `docs/STATUS.md`. Her oturumun başında oku.
- **Aşama planı ve hedef mikroservis mimarisi:** `docs/PLAN.md`. Sıradaki işi seçerken oku; Ferit onaylamadan değiştirme.

---

## 5. Güvenlik kuralları (her aşamada geçerli)

**Secret yönetimi**
- Şifre, bağlantı dizesi, API anahtarı, JWT imza anahtarı **asla** koda, `appsettings*.json`'a, commit'e, ekran görüntüsüne ya da sohbete yazılmaz. Yerelde user-secrets, Docker/CI'da ortam değişkeni veya CI secret'ı kullanılır.
- `dotnet user-secrets list` çalıştırılmaz; secret değerleri ekrana yazdırılmaz. `.env` dosyaları `.gitignore`'dadır; yeni gizli dosya türü eklenirse `.gitignore` önce güncellenir.
- Bir secret sızarsa: hemen yenilenir (rotate), eski değer geçersiz sayılır. Git geçmişinde kalması, yenilenmeden güvenli olduğu anlamına gelmez.

**Kimlik doğrulama ve yetkilendirme**
- Parolalar yalnızca BCrypt ile hash'lenir; düz metin, MD5 ya da SHA ile hash'leme yok.
- JWT: imza anahtarı secret'ta, token kısa ömürlü; imza, issuer, audience ve süre doğrulanır. Yetki kontrolü **sunucuda** yapılır, istemcideki gizleme güvenlik sayılmaz.
- Giriş hatalarında "kullanıcı yok" ile "şifre yanlış" ayrımı yapılmaz (kullanıcı keşfini önlemek için); brute force'a karşı hız sınırı veya kilitleme düşünülür.

**Girdi ve API güvenliği**
- İstemciden gelen veri DTO ile alınır, entity doğrudan alınmaz; her girdi doğrulanır (uzunluk, aralık, biçim).
- SQL injection'a karşı yalnızca EF Core/parametreli sorgu kullanılır.
- Üretimde HTTPS zorunlu; CORS yalnızca bilinen origin'lere izin verir; hata cevaplarında stack trace veya iç detay sızdırılmaz.
- Loglara parola, token, kart ve kişisel veri yazılmaz.

**Kullanıcı verisi**
- Ödeme: kart verisi asla saklanmaz, ödeme sağlayıcısına devredilir.
- Sanal deneme için yüklenen fotoğraflar işlendikten sonra silinir; saklama süresi ve amacı net olmalıdır (KVKK).

**Bağımlılıklar ve dağıtım**
- NuGet güvenlik uyarıları (örn. NU1903) ciddiye alınır; `dotnet list package --vulnerable` ile düzenli kontrol yapılır.
- Docker: imajda secret yok, mümkünse root olmayan kullanıcı, `.dockerignore`, minimal temel imaj.
- CI/CD: secret'lar CI'ın secret deposunda; üçüncü parti action'lar sabit sürüme bağlanır; ana dal korunur.

**AI entegrasyonu**
- AI API anahtarı yalnızca sunucuda durur, istemciye verilmez. Kullanım limiti ve maliyet sınırı konur. Kullanıcı metni doğrudan istem olarak kullanılmadan önce filtrelenir (prompt injection riski).

**Mikroservislerde ek olarak:** Servisler arası çağrılar da kimlik doğrulama ister; her servisin kendi secret'ı vardır; iç ağ dışarıya açılmaz.

---

## 6. Sık kullanılan komutlar

Repo kökünden:

```bash
dotnet build Ruvelu.slnx
dotnet run --project backend/Ruvelu.API              # http://localhost:5297
dotnet run --project backend/Ruvelu.API -lp https    # https://localhost:7118
```

Elle test: `backend/Ruvelu.API/Ruvelu.API.http` (REST Client). Migration ve user-secrets komutları Bölüm 3.5 ve 3.6'dedir.
