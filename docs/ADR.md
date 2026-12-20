# Mimari Tercih Kayıtları (ADR)

## ADR-001: 4 Katmanlı Clean Architecture Yapısı
- **Durum:** Kabul Edildi
- **Bağlam:** İş kurallarının (okuma listesi durumu, puan doğrulama, RAG benzerlik sıralaması) veritabanı ve dış AI sağlayıcılarından bağımsız test edilebilir olması gerekiyordu.
- **Karar:** Çözüm `Domain`, `Application`, `Infrastructure` ve `API` olmak üzere 4 katmana ayrıldı. `Application` katmanı yalnızca `IBookRepository` ve `IAIService` arayüzlerine bağımlıdır.
- **Sonuç:** `BookTracker.Application` servisleri dış API veya veritabanı bağlantısı olmadan xUnit ve Moq ile izole biçimde test edilerek %90.96 satır kapsamasına ulaşıldı.

## ADR-002: SQLite + EF Core ile Yerel Vektör Saklama
- **Durum:** Kabul Edildi
- **Bağlam:** Kitap öneri sistemi (RAG) için harici bir vektör veritabanı kurulum maliyeti olmadan taşınabilir ve tek dosyada saklanabilir bir çözüm hedeflendi.
- **Karar:** `Book` varlığına `EmbeddingJson` ve `EmbeddingModel` alanları eklendi (`AddBookEmbeddings` migration). Üretilen 768 boyutlu vektörler JSON olarak SQLite içinde saklanıp uygulama katmanında `VectorMath.CosineSimilarity` ile sıralandı.
- **Sonuç:** Docker volume (`/app/data/booktracker.db`) ile kalıcılık sağlandı ve model adı değiştiğinde eski vektörlerin otomatik algılanması mümkün hale geldi.

## ADR-003: Gemini REST API ve Hata Dayanıklılığı
- **Durum:** Kabul Edildi
- **Bağlam:** Kitap özetleme ve anlamsal arama için yapılandırılmış JSON çıktısı ve çok dilli (Türkçe) embedding desteği gerekiyordu.
- **Karar:** Özetleme için `gemini-3.5-flash-lite` (`responseJsonSchema` ile 3 maddelik yapılandırılmış JSON), embedding üretimi için `gemini-embedding-2` (`outputDimensionality: 768`) doğrudan `HttpClient` üzerinden entegre edildi; `503` ve `429` yanıtları için üstel geri çekilme (`1s -> 2s -> 4s`) eklendi.
- **Sonuç:** Ağır SDK bağımlılığı olmadan şeffaf HTTP yönetimi, merkezi `GlobalExceptionMiddleware` hata dönüşümü (`502`/`503`) ve geçici yoğunluklara karşı dayanıklılık sağlandı.

## ADR-004: Gizli Anahtar Yönetimi ve Konteynerizasyon
- **Durum:** Kabul Edildi
- **Bağlam:** Gemini API anahtarının kaynak koduna veya Docker imajına sızmadan geliştirme ve konteyner ortamlarında kullanılması gerekiyordu.
- **Karar:** Geliştirmede `dotnet user-secrets`, konteyner ortamında ise `docker-compose.yml` üzerinden geçirilen `AI__ApiKey` ortam değişkeni kullanıldı; multi-stage `Dockerfile` içinde root olmayan `$APP_UID` kullanıcısı tercih edildi.
- **Sonuç:** Repoda veya imaj katmanlarında gizli anahtar tutulmadan tek komutla ayağa kalkabilen güvenli bir dağıtım elde edildi.
