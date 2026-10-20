# LAYOUT-01 — GDD blockout ve birinci şahıs dolaşım

- Sorumlu / sahne düzenleyicisi: Ege. İnceleyen: Yasir.
- Durum: Unity üretimi/derlemesi ve otomatik geometri kontrolleri geçti; manuel Play incelemesi bekliyor; kullanıcı 20.10.2026 tarihinde commit ve görev branch alanına push istedi.
- Branch: `codex/ege-character-blockout` (kullanıcı açıkça ayrı branch istedi).
- Taban: `f3d573d` hazırlık commit'i. Görev açılışındaki main `8726d03`; bu branch PR #1'e bağımlıdır. Hazırlık birleşmeden bu görev main'e gönderilmemeli. Sonrasında güncel main uyumu tekrar kontrol edilecek.
- Kaynak: GDD sayfa 12 dış layout ve 13 ev planı; D04 birinci şahıs kullanıcı onayı, 20.10.2026.
- Kapsam: ayrı Ege sahnesi, basit geometriler, temel WASD/fare dolaşımı. Kullanıcının isteğiyle PLAYER-01'in yalnız dolaşım kısmı bu blockout'a dahil edildi; etkileşim sistemi dahil değil.
- Dosyalar: Assets/_Undertow/Scenes/Sandbox/Ege/GddBlockout.unity; Scripts/Player/BlockoutFirstPerson.cs; Editor/BuildGddBlockout.cs ve Editor/LayoutScaleRevision.cs ve Editor/LayoutReadabilityRevision.cs; Art/Blockout materyalleri ve metaları; kamera karar kaydı.
- Dokunulmayacak: SampleScene, paketler, eski üç Unity ayarı, Yasir görev/NPC/ayna sistemleri.

## Yerleşim ve varsayımlar
Kuzey +Z: sol üst park, üst orta bina, sağ üst hastane; ortada sokak; sol alt ev; alt orta/sağ binalar ve aralarında satıcı. Evde batıda salon, doğuda karakter odası. GDD ölçeksizdir; aşağıdaki metre değerleri kullanıcı tarafından istenen ölçek düzenlemesi için prototip başlangıcıdır, GDD ölçüsü değildir. 1 Unity birimi = 1 metre. Salon 5 × 6 m, oda 3.5 × 4.5 m (duvar eksenleri arası; net iç ölçüler 4.8 × 5.8 ve 3.3 × 4.3 m). Duvar yüksekliği 2.7 m, kalınlığı 0.2 m; ev ve oda kapısının net boşluğu 1 × 2.1 m. Oyuncu boyu 1.8 m, çapı 0.6 m, göz yüksekliği 1.65 m ve FOV 70 derece korundu. Dış plandaki sokağa bağlantı için ev girişi kuzeydedir; iç çizimin sayfadaki giriş yönü referans alınarak birebir pusula yönü iddia edilmez. Evde 2.7 m net yükseklikte tavan var; üstten düzenleme için Scene Visibility göz simgesinden Ceiling_LivingRoom ve Ceiling_Bedroom nesneleri gizlenebilir. Nihai sanat/ışıklandırma değildir.

Park yalnız yer tutucu alan; park kapsamı ve arkadaş sayısı onaylanmadı. Arkadaşlar için tek alan işareti var, NPC sayısı üretilmedi. Hastane içi yalnız final mekânı yer tutucusu; normal oyunda buraya serbest erişim kararı verilmedi. Bu test sahnesinde mekânlar ölçü kontrolü için erişilebilir. Kapı boşlukları açık, ayna yansıma üretmez, satıcı yalnız kapsüldür. Mobilya konumları akışı denemek için öneridir.

## Kontroller
Unity orijinal proje ayarlarını değiştirmemek için Artifacts/BlockoutValidation kopyasında çalıştırılır. Üretilen yeni _Undertow varlıkları doğrulama sonrası asıl projeye aktarılır; mevcut dosyalar geri alınmaz. Sonuçlar tamamlanınca aşağıya yazılacak.

- PASS: Unity 6000.3.9f1 batch üretimi, son çıkış kodu 0; yeni C# scriptleri derlendi.
- PASS: Sahne tek main camera/oyuncu içeriyor; missing script yok; ev/oda/hastane kapı açıklıkları kapsül için boş.
- PASS: Sokak → satıcı önü → ev girişi → oda rotasında kapsül taraması engel bulmadı. Bu kontrol gerçek tuş/fare testinin yerine geçmez.
- PASS: Unity'den üstten render alınıp incelendi; evin içine taşan yol düzeltildi ve sahne yeniden üretildi. Son görüntü `Artifacts/GddBlockout-Overview.png` (ignore edilen yerel önizleme).
- PASS: Yeni sahne/materyal/script/metalar asıl projeye aktarıldı; Foundation kontrolü ve 13 hazırlık regresyon testi geçti. Sandbox temp erişim hatası nedeniyle regresyonlar onaylı normal ortamda yeniden çalıştırıldı.
- YAPILMADI: Etkileşimli Play Mode'da fare/klavye hissi, build, farklı PC testi. Kullanıcı sahneyi açıp yürüme hızını ve ölçeği gözden geçirmeli.
- Mevcut SampleScene ve eski üç Unity ayarı göreve dahil edilmedi. Bu oturumda commit/push yapılmadı. Son durumda branch origin/codex/ege-character-blockout takibinde; remote içeriğinin güncelliği bu layout kontrolünde doğrulanmadı.

## Kullanım
GddBlockout sahnesini Unity'de açıp Play'e bas. WASD hareket; fare bakış; Esc imleci bırakır, tıkla yeniden yakalar; R başlangıca döner. Zıplama, koşma, etkileşim, görev, ayna shader'ı ve QTE bu görevde yok. Editor menüsündeki Create komutu var olan sahneyi ezmez; günlük düzenleme doğrudan sahne üzerinden yapılır.

## 20.10.2026 — kompakt layout ve eksik yerleşimler
- Aynı görev/branch devamı. Sahnenin mevcut nesne kimlikleri ve meta GUID'i korunarak Unity Editor üzerinden tek seferlik ölçek revizyonu uygulanır. Tekrar çalıştırma engellenir; elle düzenlenmiş sahne yeniden üretilmez. İşlem öncesi sahne Artifacts/LayoutBackups altında yedeklenir.
- Salon/oda küçültüldü; oda güney duvarı ve salon dönüş duvarı eklendi. Dış haritada GDD yön ilişkileri korundu. Cadde 6 m, kaldırım 2 m, ev yaklaşımı 1.8 m, satıcı yolu 4 m genişliğinde. Ana kütleler 6 m yüksekliğinde yer tutuculardır; nihai mimari değildir.
- Yatak 1.4 × 2 m, masa 1.4 × 0.85 m / 0.75 m yüksek, sandalye oturma yüksekliği 0.45 m; çekmece, gardırop, fotoğraf ve belge yerleri ayrıldı. Bunlar üretim modeli değil, hacim/erişim denemesidir.
- Annenin TV, ayakta takip ve başı masada durumları ayrı Transform noktalarıyla işaretlendi. Bunlar aynı anda duran üç NPC değildir; henüz model, animasyon veya IK çalıştırmaz. Kahvaltı için iki sandalye ve boş sandalye finali için bakış noktası var.
- Ayna 0.8 × 1.5 m; merkezi yerden 1.45 m. Önünde yaklaşma noktası ayrıldı. Yansıma ve evre değiştirme uygulanmadı. Arama fiziği/animasyonu ve toz decal'i sonraki görevlerdir.
- Bu ilk revizyonda tavan/üretim ışığı yoktu; aşağıdaki okunabilirlik devamında eve tavan eklendi. Hastane hâlâ kaba final yer tutucusu; oda ölçeği ve hastane kamera sahnelemesi final göreviyle belirlenecek. Park kararı açık kalır.
- PASS: Güncel kullanıcı sahnesi üzerinden son Unity revizyonu çıkış kodu 0; Foundation denetimi ve git diff --check geçti. 12 kapsül rota kesiti ve 0.2 m aralıklı zemin destek örnekleri, ana kamera ve eksik script denetimi. Kanıt: Artifacts/BlockoutValidation/layout-final.log. Ev ve tüm alan için Unity önizlemeleri alındı. 13 hazırlık regresyon testi geçti. Önceden değişmiş üç Unity ayarının hash değerleri aynı kaldı.
- Aktarım öncesinde asıl sahnenin değiştiği tespit edildi: salon/oda/satıcı etiketleri ve URP ışık bileşeni. Güncel sahne yeniden kaynak alındı; etiketlerin oda içindeki göreli konumları yeni ölçeğe taşınır, elle belirlenmiş boyutları ve ışık bileşeni korunur.
- YAPILMADI: Manuel Play Mode yürüyüş/fare hissi, kapılarda dönüş ve build. Bu revizyon bütün 2. hafta işlerinin tamamlandığı anlamına gelmez. Sonraki adım: Ege sahnede dolaşıp ölçüyü onaylar; ardından ayrı etkileşim/kapı görevi açılır.
- Son kontrolde yeni ProjectSettings/SceneTemplateSettings.json görüldü; bu görevin üretimi olmadığı için değiştirilmedi ve commit kapsamına alınmayacak.

## 20.10.2026 — layout okunabilirliği devamı
- Kullanıcı ek layout iyileştirmesi istedi; aynı LAYOUT-01 branch'i ve Ege sahnesinde devam edildi.
- Eve 2.7 m net yükseklikte tavan, açıklığı daraltmayan kapı çerçeveleri, koltuk ve sandalyelere sırtlık eklendi. Takı dolabının üstüne ayrı takı yer tutucusu kondu; toplama/toz sistemi yok.
- Anne ayakta durma noktası sandalye konumundan boş alana taşındı. Bu yerleşim önerisi, görülme/yakalanma davranışını karara bağlamaz.
- Scene görünümünde Gizmos açıkken anne pozları, ayna/arama yaklaşma noktaları ve final bakış noktası yön oklarıyla görünür. Bunlar yalnız Editor çizimleridir; oyun görevi veya etkileşim bileşeni değildir.
- Üstten önizlemede tavan renderer'ları geçici olarak gizlenip geri açılır; sahneye gizli kaydedilmez. Ayrıca oyuncuyla aynı 1.65 m göz yüksekliği ve 70 derece FOV ile GddBlockout-Eye.png üretilir.
- Tek seferlik revizyon, güncel sahnenin yedeği alınarak uygulanır; mevcut nesneler/meta GUID'leri korunur. Yeni bir sahne üretirken Create komutu kompakt v2 üretir, ardından Improve layout readability (once) komutu uygulanabilir. Mevcut teslim sahnesinde ikisi de zaten uygulanmıştır; tekrar üretme.
- Kontrol kapsamı: 12 rota kesiti/zemin desteği, anne ayakta durma kapsülünün boşluğu, iki odanın tavan altının 2.7 m olması, script/kamera denetimi ve göz hizası görsel inceleme. Manuel Play ve build hâlâ yapılmadı.
- PASS: Son Unity çalışması çıkış kodu 0 ve UNDERTOW_READABILITY_PASS; 13 hazırlık regresyon testi geçti. Kanıt: Artifacts/BlockoutValidation/layout-readability.log. Commit/push yapılmadı.

## GitHub teslimi
- Kullanıcı commit ve push için açık onay verdi (20.10.2026). Hedef: codex/ege-character-blockout. Main birleştirmesi bu teslimin kapsamında değil.
- Yasir: git fetch origin sonrası görev branch alanını aç; Unity 6000.3.9f1 ile Assets/_Undertow/Scenes/Sandbox/Ege/GddBlockout.unity sahnesini açıp Play testi yap. Sahne zaten hazırdır, üretim/revizyon menülerini tekrar çalıştırma.
- Commit kapsamı: _Undertow varlıkları ve metaları, D04 kamera kararı, bu görev kaydı. Mevcut diğer Unity ayarları ve SceneTemplateSettings.json hariç.
## 20.10.2026 — GDD odaklı detaylı blockout (v4)
- Aynı layout görevine devam: LayoutGameplayDetailRevision.cs ve metası eklendi; oyuncu scriptindeki OnGUI kontrol kutusu kaldırıldı. Dünya içindeki TextMesh geliştirme yazıları render edilmez; Scene/Gizmos üzerinden okunur. Kontroller hâlâ WASD/fare, Esc, tıklama ve R; gerçek HUD eklenmedi.
- GDD obje havuzundan: kahvaltı masası üstü/ayakları, iki tabak/bardak; yatak yastığı/örtüsü, geçişi daraltmayan halılar, TV sehpası, çekmece önleri/tutamakları, gardırop kapakları, ayna çerçevesi ve oda penceresi. Pencerede görsel açıklık vardır; eski duvar collider'ı dışarı çıkışı engeller. Bunlar basit geometrilerdir, son modeller değildir.
- H04: yalnız ilk evrenin oturan annesi için statik görsel yer tutucu eklendi. Diğer poz noktaları korunur; animasyon ve look-at IK henüz yok.
- H08: salon/oda için sıcak/soğuk iki geçici pratik ışık ve armatür yer tutucusu eklendi. Kullanıcının güneş yönü değişikliği korunur; nihai karanlık atmosfer, bake ve performans ayarı LIGHT-01 işidir.
- H10/H11: takı için DustTrace rezerv bağlantı noktası, arama mobilyalarında okunur ön yüzler; gerçek toplama/decal, çekmece hareketi ve belge fiziği uygulanmadı. H15: ayna hâlâ yansımasız, global ekran bozulması eklenmedi.
- Sokakta satıcı yolunun dışına konteyner/palet, dolaşımın dışına lamba direkleri yerleştirildi. Park için yeni üretim yok (H07/D10 açık). Hastane finali için pencere yüzeyi ve yatak bakış noktası ayrıldı; final akışı değil.
- Sürünme finali için odadan kapıya başlangıç/ara konumları boşluk kontrolüne eklendi; QTE koşulları ve sonuçları belirlenmedi.
- Dosyalar: GddBlockout.unity, BlockoutFirstPerson.cs, LayoutReadabilityRevision.cs, yeni LayoutGameplayDetailRevision.cs/.meta ve bu görev kaydı. Önceki GitHub teslimi b15357c'dir; bu devamın commit/push onayı ayrıdır.
### Model giydirme ve geliştirme devri
- Kullanıcının ek isteğiyle geometrik nesneler kök + Visual yapısına ayrıldı. Kök Transform ölçeği (1,1,1); mevcut renderer/mesh Visual altında, collider kökte. Eski görsel hacim Visual ölçeğine, çarpışma hacmi collider ölçüsüne taşınır. Nesne kökleri ve sahne GUID'i korunur. Yeni detaylarda kardeş adları benzersizdir.
- Model tesliminde kökü silme veya sahneyi yeniden üretme. Yalnız Visual çocuğunu onaylı model/prefab ile değiştir; model pivotu ve gerçek metre ölçüsüne göre yalnız görselin yerel konum/ölçeğini ayarla. Eski küpün boyut ölçeğini yeni modele körlemesine uygulama. Collider, yaklaşma noktası ve ileride bağlanacak kimlik/etkileşim bileşeni kökte kalmalı.
- Görsel teslim karşılaştırması: aynı dış hacim, aynı zemin teması, kapı/koridorun açık kalması, ayna göz hizası, çekmece açılma payı ve anne oturma hizası. Her model değişiminde Scene görünümü ve Play geçişi tekrar kontrol edilir. Yeni modelin collider'larını otomatik etkin bırakma; çift collider oluşmasın.
- AI modelleri önce Assets dışındaki IncomingAssets karantinasına, ardından AI-Asset-Pipeline kontrolüyle projeye alınır. Dokular/prefablar henüz üretilmedi. Bu görev root/Visual sınırını sağlar; etkileşim API'si, kalıcı item kimliği ve prefab varyant sistemi kurulmuş sayılmaz.
- Ege bu sahnenin tek düzenleyicisi. Yasir giydirme sırasında bu branch teslimi üzerinden çalışmalı; aynı sahneyi eşzamanlı düzenlememeli. Her varlık grubu için küçük görev/PR ve ayrı test uygulanır.
- PASS: Son Unity derlemesi çıkış kodu 0; Visual/kök dönüşümü, 12 rota kesiti, zemin ve sürünme konumu kontrolleri, OnGUI kaldırma kontrolü başarılı. Göz hizası ve üstten render incelendi. 13 hazırlık regresyon testi geçti. Kanıt: Artifacts/BlockoutValidation/layout-gameplay.log. Manuel Play tuş/fare testi ve PC build yapılmadı. Bu devam henüz commit/push edilmedi.

## 20.10.2026 — dış çevre ve değiştirilebilir atmosfer (v5)
- Kullanıcı park/hastane/diğer binalar için blockout, uzayan sokak hissi, mahalle atmosferi ve değiştirilebilir ışık/efekt denemesi istedi. Aynı görev/branch devamı. H07/D10 parkın hikâye rolü hâlâ açık; yalnız kaba çevre çalışıldı.
- Park: 2 m giriş yürüyüşü, enine bağlantı, çitler, bank sırtlıkları, ağaç/saksı hacimleri ve çöp kutusu. Hastane: giriş saçağı, işaret, resepsiyon, mahremiyet paravanı, monitör, serum, sehpa/rapor/sürahi, oturma, çöp kutusu, tavan ve pratik ışık. Binalar: pencere, kepenk, giriş, boru ve kat çizgisi.
- Sokak: geçiş dışında araba, elektrik direği/kablo/tabela; ana cadde ve ara sokak devamında yalnız görsel uzak kütleler. Harita sonsuz değildir; oynanabilir uçlarda görünür yol kapatma bariyerleri ve korunmuş sınır collider'ları vardır.
- Yeni nesneler alan grupları altında, birim ölçekli kök + Visual + kök collider düzeninde. Uzak dekor collider içermez. GDD obje karşılaştırması ve ekleme/çıkarma talimatı: [Obje listesi ve giydirme](LAYOUT-01-Objects.md).
- 08_AtmosphereTrial: ExecuteAlways sandbox kontrolü; intensity 0 veya bileşen/grup kapatma ile eski sis/ambient geri gelir, Volume ağırlığı/deneme ışıkları kapanır. Sis başlangıç/bitiş/rengi ve ambient Inspector'da değiştirilebilir. Güneş yönüne dokunulmaz.
- AtmosphereTrial.asset: düşük doygunluk, hafif kontrast/Bloom/Vignette. URP ana kamerada post-processing açıldı. Mevcut proje pipeline/paket ayarları değiştirilmedi. Bu ilk görsel deneme FX-01/hafta 2 çalışmasına katkıdır; evre profilleri, konfor menüsü, ayna shader'ı ve bütün 2. hafta işleri tamamlanmış sayılmaz.
- İlk kontrol: mevcut 12 rota kesiti + park/hastane için 5 rota, zemin desteği ve atmosfer kapatma/geri getirme testi. Deneme ışıkları gölgesizdir; FPS/bake/hedef PC testi yok. Genel/ev/sokak/ara sokak renderları Artifacts altında yerel olarak üretilir.
- PASS: Son Unity üretimi/derlemesi çıkış kodu 0; mevcut 12 + yeni 5 rota kesiti ve atmosfer geri alma kontrolü geçti. 13 hazırlık regresyon testi geçti. Kanıt: Artifacts/BlockoutValidation/layout-exterior.log. Görsel önizlemeler incelendi.
- TAMAMLANAMADI: Ayrı kopyada otomatik Play denemesi UnityEditor.Search.SearchDatabase ArgumentOutOfRangeException ve tamamlanmayan test nedeniyle başarılı sayılmadı; yalnız test süreci durduruldu. Manuel Play/klavye-fare ve PC build hâlâ yapılmadı. Kanıt: Artifacts/BlockoutValidation/layout-play-smoke.log. Test yardımcısı yalnız ignored doğrulama kopyasındadır, oyun projesine aktarılmadı.
- 20.10.2026: Kullanıcı son iç/dış layout, Visual ayrımı, HUD kaldırma, atmosfer ve obje belgeleri için commit ve görev branch alanına push onayı verdi. Bu teslim main birleştirmesi içermez.


### Yasir için güncel teslim
- GitHub Desktop: Fetch origin, codex/ege-character-blockout seçimi, Pull origin. Mevcut yerel işi kaydetmeden branch değiştirme.
- Unity 6000.3.9f1 ile GddBlockout sahnesini aç; üretim/revizyon komutlarını yeniden çalıştırma.
- Son doğrulama kopyasından sonra sekiz URP ışık veri bileşeni ve iki cephe Visual konum düzenlemesi kaydedilmiş; bu güncel sahne korunarak teslim edildi. Bu son görsel düzenlemelere manuel Play sonucu atfedilmez.
- Play incelemesi: park/sokak/satıcı/ev ve hastane geçişleri, kontrol yazısının yokluğu, 08_AtmosphereTrial kapat/aç ve intensity 0/0.65 karşılaştırması.
- Giydirme ve kapsam listesi LAYOUT-01-Objects.md içinde. Test logları ve önizlemeler yerel ignored Artifacts altında; commit kapsamına dahil değil.
