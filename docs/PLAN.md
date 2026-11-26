# RUVELU — Plan (öneri sırası)

Sıra bir öneridir; tarih içermez. Ferit onaylamadan değişmez. Her aşamada "öğrenilecek" kısmı asıl hedeftir.

**Aşama 1: Kimlik doğrulama ve temel sağlamlaştırma**
- `IPasswordHasher` DI kaydı, `User.Id` düzeltmesi, benzersiz indeksler, `Users` migration'ı.
- AuthService: kayıt ve giriş endpoint'leri; JWT üretimi; `UseAuthentication`; rol bazlı `[Authorize]` (Create/Update/Delete yalnızca Admin).
- DTO'lar ve girdi doğrulama (Product için de); merkezi hata yönetimi; loglama.
- Test: birim testler (xUnit) ve entegrasyon testi. README'ye kurulum.
- *Öğrenilecek:* stateless auth, hash ve salt, middleware sırası, DTO ve overposting, doğrulama, test yazmanın mantığı.

**Aşama 2: Temel e-ticaret alanı**
- Kategori, ürün genişletme (görsel), sepet, sipariş (Order, OrderItem), stok düşümü (transaction ve eşzamanlılık), ödeme (iyzico sandbox), sayfalama, filtreleme, arama.
- *Öğrenilecek:* ilişkisel modelleme, EF ilişkileri, transaction, idempotency, ödeme akışı ve webhook, iş kuralları.

**Aşama 3: Frontend**
- React + Vite: müşteri paneli (listeleme, sepet, giriş) ve admin paneli.
- *Öğrenilecek:* istemcide JWT kullanımı, CORS, API tüketimi.

**Aşama 4: AI özellikleri**
- Yazıyla takı tasarımı: kullanıcı metin yazar, Claude API ile tasarım istemi üretilir, görsel model çıktı verir.
- **AI sanal deneme** (hoca isteği): kullanıcı fotoğraf yükler, takı fotoğrafın üzerine yerleştirilir. Hibrit yaklaşım: önce klasik 2D yerleştirme (landmark tespiti, örn. MediaPipe), isteğe bağlı olarak AI ile gerçekçilik artırma. Fotoğraf yükleme endpoint'i, boyut/tür doğrulaması, **fotoğraf işlendikten sonra silinir** (KVKK).
- *Öğrenilecek:* dış API entegrasyonu, maliyet ve limit yönetimi, dosya yükleme güvenliği, görüntü işleme temelleri.

**Aşama 5: Docker**
- API için Dockerfile (çok aşamalı derleme), Docker Compose ile API + PostgreSQL (+ ilerleyen aşamada kuyruk), ortam değişkeniyle secret yönetimi, healthcheck.
- *Öğrenilecek:* imaj/konteyner farkı, katmanlı imaj, ağ ve volume, ortam bazlı konfigürasyon.

**Aşama 6: Mikroservislere geçiş**
- Modülleri servislere ayır (Identity → Catalog → Order → Payment → AI/Design), her servise kendi veritabanı, API Gateway, RabbitMQ ile olay tabanlı iletişim, servisler arası kimlik doğrulama, dağıtık tutarlılık (outbox/saga temelleri), merkezi log/metrik/izleme.
- *Öğrenilecek:* servis sınırlarını belirlemek, senkron/asenkron iletişim, dağıtık sistem sorunları, gözlemlenebilirlik.

**Aşama 7: DevOps ve canlıya alma**
- GitHub Actions: derleme, test, imaj üretme, container registry'ye gönderme; otomatik dağıtım; canlı ortam (VPS ya da bulut), domain, HTTPS, izleme, yedekleme.
- *Öğrenilecek:* CI/CD hattı, ortam yönetimi, secret'ların CI'da saklanması, canlı ortamda güvenlik ve izleme.

---

## Hedef mimari: mikroservisler

Yöntem: **önce monolit tamamlanır ve modüllere net ayrılır, sonra servisler tek tek dışarı çıkarılır** (strangler yaklaşımı). Baştan mikroservis kurmak, sınırlar netleşmeden yanlış bölmeye yol açar.

Önerilen servis sınırları (kesinleşmedi, Ferit onayıyla netleşir):

| Servis | Sorumluluk | Veri |
|---|---|---|
| Identity | Kayıt, giriş, JWT, roller | Users |
| Catalog | Ürünler, kategoriler, stok | Products, Categories |
| Order | Sepet, sipariş | Orders, OrderItems |
| Payment | Ödeme sağlayıcı entegrasyonu | Payments |
| AI / Design | Yazıyla tasarım, sanal deneme | Fotoğraflar, tasarımlar |
| API Gateway | Tek giriş noktası, yönlendirme, kimlik denetimi | Yok |

Prensipler: her servis kendi veritabanına sahip olur (başka servisin tablosuna doğrudan erişilmez); senkron iletişim HTTP ile, asenkron iletişim mesaj kuyruğu (RabbitMQ) üzerinden olay yayınlayarak yapılır; dağıtık tutarlılık (outbox, saga) ve gözlemlenebilirlik (merkezi log, metrik, izleme) öğrenme konusudur.
