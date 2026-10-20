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