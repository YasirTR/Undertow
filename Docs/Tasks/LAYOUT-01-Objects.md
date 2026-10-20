# LAYOUT-01 — GDD obje karşılaştırması ve giydirme

Kaynak: GDD metin dökümü sayfa 14–18 obje listeleri; öğretmen H04, H07, H08, H10, H11, H15.
Bu liste nihai model teslimi değildir. Sahne düzenleyicisi Ege, inceleyen Yasir.
“Var” basit blockout hacmi/yer tutucusu demektir; etkileşim/animasyon hazır demek değildir.

| Alan | GDD objeleri | Şimdiki karşılık / kalan |
|---|---|---|
| Oda | Yatak, gardırop, ayna, halı | Var; yatak örtüsü/yastık, dolap kapakları ve ayna çerçevesiyle okunur. |
| Oda | Pencere/perde | Pencere açıklığı var; perde giydirmede. Pencere collider'ı dışarı çıkışı engeller. |
| Oda | Tavandan ampul, masa lambası | Geçici tavan armatürü/ışık var; masa lambası sonraya. |
| Oda | Komodin, çalışma masası, eski sandalye | Henüz yok. Mevcut kompakt odada yatak–ayna–kapı/arama geçişi öncelikli. Masayı eklemeden oda planı ve çalışma alanı tekrar ölçülmeli; boş kalan her yere sıkıştırılmamalı. |
| Oda | Kalorifer, raf, posterler | Giydirme sırasında duvar yüzeyine; geçişe taşmamalı. |
| Oda | Şişe, çakmak, ilaç kutuları, kitap, sepet/çamaşır, ayakkabı, çanta | Küçük dekor teslimi; fizik/etkileşim otomatik eklenmeyecek. |
| Salon | Koltuk, TV, TV sehpası | Var; koltukta tek statik anne yer tutucusu. |
| Salon | Yemek masası, ahşap sandalyeler | Var; iki servis, iki sandalye, boş sandalye final bakış noktası. |
| Salon | Orta sehpa, kitaplık, lambader | Henüz yok; TV–anne görüşünü ve merkez geçişini daraltmamak için sonraki yerleşim denemesine bırakıldı. |
| Salon | Pencere/perde, kalorifer | Henüz yok; giydirme öncesi salon duvar açıklığı ayrı düzenlenecek. |
| Salon | Halı, çıplak ampul | Var; geçici armatür ve pratik ışık. |
| Salon | Saat, biblo/kitap/sigara paketi/içecek kutusu, saksı, priz/anahtar | Sonraki küçük dekor teslimi; saat ayrıca ses/anlatı bağlantısı gerektirir. |
| Ev | Kapılar | Açıklık/çerçeveler var; kanat, pivot, kilit ve aç/kapa DOOR-01. |
| Hikâye | Mücevher, toz izi | Takı ve rezerv iz noktası var; alınabilir eşya/decal sistemi yok. Diğer kaybolacak eşyalar henüz kesin değil (H10). |
| Hikâye | Kahvaltı/ekmek | İki tabak/bardak var; yiyecek modeli sonraya. |
| Hikâye | Eski fotoğraf, başarı belgeleri | Çekmece üstünde yer tutucular var; ortaya çıkma/fırlatma/fizik SEARCH-01. |
| Hikâye | Madde kalıntısı | D13 kararı bekliyor; model/etkileşim eklenmedi. |
| Sokak | Asfalt, kaldırım, apartman binaları | Var; cephe pencereleri, kat çizgisi, boru, giriş ve kepenk yer tutucuları eklendi. |
| Sokak | Çit, ağaç, sokak lambası | Çit/ağaç park sınırında; sokak direkleri ve deneme ışıkları var. |
| Sokak | Elektrik direği, kablolar | Yer tutucular var; kablo dekor, collider yok. |
| Sokak | Çöp konteyneri, eski araba, palet | Var; satıcı geçişi ve ana yaya rotası dışında. |
| Sokak | Apartman giriş kapısı, tabela | Görsel yer tutucular; girilebilir yeni iç mekânlar değil. |
| Sokak | Uydu, lastik, posterler, çöp/boru/karton | Cephe borusu var; kalan küçük dekor giydirmeye bırakıldı. |
| Park | Çimen, yürüme alanı, ağaç, bank, çöp kutusu | Kaba yerleşim var; giriş/oturma çevresi kontrol edilir. |
| Park | Lamba, demir/zincirli çit, duvar | Deneme ışığı ve çit hacimleri var; zincir ayrıntısı giydirmeye. |
| Park | Çalı, salıncak/kaydırak/oyun kulesi, top/izmarit/çöp | Eklenmedi. H07 uyarısı ve D10 nedeniyle oyun parkı üretimi açılmadı; kullanıcının dış mekân blockout isteği hikâye rolünü kesinleştirmez. |
| Hastane | Yatak, monitör, tekerlekli sehpa, serum/askı, koltuk | Yer tutucular var; sehpa tekerlek ayrıntısı giydirmeye. |
| Hastane | Kapı, pencere, tavan lambası | Giriş açıklığı/saçak, pencere yüzeyi, armatür/ışık var. Pencere yansıması/kuş/final kamera animasyonu yok. |
| Hastane | Poster, fayans, kirli duvar boyası | Materyal/doku teslimi; yeni doku üretilmedi. |
| Hastane | Çöp kutusu, sürahi, bardak, ilaç şişesi, doktor raporu | Kutu, sürahi ve rapor yer tutucuları var; bardak/ilaç şişesi sonraya. |

## Kolay ekleme ve çıkarma

- `07_ExteriorLayout_v5` altında `Park_Provisional`, `Street_Props`, `Hospital_Staging`, `DistantScenery_VisualOnly`, `Boundary_Closures` grupları var.
- Tek objeyi veya grubunu Inspector'dan pasifleştirerek dene; geri açmak yerleşimi geri getirir. Geçiş kontrolünden sonra kalıcı silme kararı ver.
- Yeni çevre objesini ilgili grup altına bir kök olarak ekle: kök ölçeği 1, collider kökte, model `Visual` altında. Yeni kopyaya açıklayıcı benzersiz ad ver. Bu ad bir görev/item kimliği değildir.
- Model giydirirken yalnız `Visual` değişir; kök/collider/bağlantı noktaları silinmez. Her modelin pivot/ölçek ve collider uyumu ayrıca doğrulanır.
- DistantScenery yalnız görünüş içindir, collider içermez. Oynanabilir yolu uzatmak için bu grubu kullanma; zemin, sınır ve rota testini birlikte genişlet.
- Boundary_Closures ve mevcut 05_Boundaries oynanabilir alanı sınırlar. Rastgele kapatılmaları, çevre dışına çıkışı açabilir.
- Tek seferlik üretim menülerini düzenleme aracı olarak tekrar çalıştırma; sahne tamamlandıktan sonra normal Unity Transform/Prefab iş akışını kullan.

## Atmosfer denemesi

`08_AtmosphereTrial` üzerindeki `BlockoutAtmosphereTrial`:

- `intensity`: 0 = yakalanan temel sis/ambient değerlerini geri getir; 0–1 = deney yoğunluğu.
- `fogStart`, `fogEnd`, `fogColor`, `ambientColor`: Inspector üzerinden düzenlenebilir.
- Grubu veya bileşeni kapatmak sis/ambient temelini geri getirir ve deneme ışıklarını/Volume ağırlığını kapatır. Temel RenderSettings düzenlemeden önce denemeyi kapat.
- `AtmosphereTrial.asset`: hafif saturation/contrast, Bloom ve Vignette. Deneme tüm kameraya etki eder; evre profili veya ayna efekti değildir. Ayna bozulması hâlâ MIRROR-01'dir.
- Blur, chromatic aberration ve kamera sallanması eklenmedi. Bu Inspector kontrolü oyuncu ayarlar menüsünün yerine geçmez (H16 açık).
- Bu test gerçek gece aydınlatması, baked ışık veya FPS bütçesi doğrulaması değildir. Deneme ışıkları gölgesiz; nihai gölge/doku üretimi ayrı çalışmadır.
