# HOUSE-INTERIOR-YASIR-01 — Deneme evinin içini döşeme

- Sorumlu Yasir; inceleyen Ege; tek Day1 sahne düzenleyicisi Codex/Yasir.
- Kullanıcı mevcut codex/yasir-gunler-binalar üzerinde devam etmeyi onayladı. Başlangıç HEAD 4e13cec.
- Kapsam: yalnız Day1 deneme evine iç duvar/zemin/tavan, salon-yatak odası-küçük mutfak/yemek alanı, eski evden görsel mobilyalar ve dolaşılabilir basit çarpışma düzeni. Mevcut asıl ev ve oyun akışı korunur; dekor kopyalarında InteractionTarget/görev scriptleri çoğaltılmaz.
- Skybox ve önceki EV deneme görevinin henüz commit edilmemiş dosyaları korunur. Source EV FBX/blend/dokuları ve diğer günler değişmez. Yeni görev ayrı yerel Editor aracı, görev materyalleri ve döşenmiş prefab oluşturabilir.
- Durum: Geometri ve eski ev mobilyası incelemesi. Commit/push yetkisi yok.

## Uygulama — 10.11.2026
- Day1 > DayOne_EV_HouseTrial > Interior altında yaklaşık 8.89 x 5.32 m iç alan: salon, mutfak/yemek köşesi, koridor ve yatak odası. Ayrı iç duvarlar, gerçek kapı/pencere boşlukları, süpürgelik, ahşap döşeme ve tavan eklendi.
- Eski evden koltuk, TV/sehpa, halı, yemek masası/sandalyeler, yatak/yastık/örtü, dolap, çalışma masası/sandalye/laptop ve çekmecelerin yalnız görsel kopyaları kullanıldı. Kopyalardaki davranış/kimlik, animator, eski collider ve ses/ışık bileşenleri kaldırıldı; basit dekor collider'ları eklendi. Dört sıcak iç ışık gölgesizdir.
- Yeni assetler: Assets/_Undertow/Editor/FurnishDayOneHouse.cs ve meta; Art/HouseInterior klasörü ve yedi materyal/metaları; Prefabs/DayOneHouseFurnished.prefab ve meta. Day1 deneme kökü yeni döşenmiş prefaba bağlandı. Önceki DayOneHouseTrial prefabı korunur.
- Önceki tek büyük BoxCollider devre dışı. Zemine, duvarlara ve mobilyalara basit çarpışmalar eklendi. Girişte küçük görsel basamaklar ve takılmayı azaltan görünmez eğimli collider kullanıldı.

## Kontroller
- PASS: Açık Unity Editor üzerinden sahne/prefab kaydı ve derleme. İkinci Editor/batch açılmadı.
- PASS: Uygulama öncesi 3202 mevcut sahne bileşeni EditorJson karşılaştırmasıyla korundu; kopyalarda InteractionTarget kimliği yok. Artifacts/HouseInterior/Apply.txt.
- PASS: Unity Camera.Render ile Living.png, Kitchen.png, Bedroom.png görselleri incelendi; iç duvarlar ve mobilyalar görünür. Kaynak EV dosyaları değiştirilmedi.
- PASS: Day2/3/4 SHA256 değerleri bu görev öncesiyle aynı. Önceki skybox görevinin working tree farkları korunuyor. Kullanıcının Ground kopyaları korunur.
- Dolaşım testi: ilk basamak ve sundurma birleşimindeki takılma yeniden üretildi; çarpışma yüzeyi düzeltilerek yeniden deneniyor. Son sonuç aşağıya kaydedilecek.
- Foundation ve python -B -m unittest discover -s Tools/tests -v: YAPILAMADI, Python bulunamadı (Microsoft Store alias).
- PC build, tam gün akışı ve performans profili: YAPILMADI. Deneme evine eski oyunun etkileşim/görev akışı taşınmadı.
- Commit/push yapılmadı. Önceki skybox/EV deneme değişiklikleriyle aynı sahne dosyası paylaşıldığından commit kapsamı kullanıcı onayıyla seçilmelidir.
- Son dolaşım sonucu PASS: gerçek oyuncuyla aynı height/radius/center/stepOffset/skinWidth kullanan CharacterController 239 frame'de rampalı girişten sundurmaya, salon/mutfak/koridor/yatak odası kontrol noktalarına ulaştı. Artifacts/HouseInterior/PlayChecks.txt. İlk iki takılma denemesi başarılı sayılmadı; son geometriyle tekrar test edildi.
- PASS: Önizleme kamera temizliği Edit Mode için DestroyImmediate ile düzeltildi; geçici kameralar sahneden temizlendi. Test objeleri runtime'da oluşturuldu ve kaydedilmedi.
- Son durum: İç mekân uygulandı ve doğrulandı; commit onayı bekleniyor.

## Kullanıcının aynı ev düzenlemesi için devam isteği — kapılar ve görev modelleri
- Yeni kapsam onayı: Kapılar, ayna ve Day1 için gerekli mevcut görev modelleri eklenecek; modeli olmayan geçici dekor eklenmeyecek. Mevcut codex/yasir-gunler-binalar ve aynı görev devam eder.
- Assets/_Undertow/Editor/DayOneHouseGameplay.cs ve meta eklendi. İlk Editor uygulamasında kaldırılan dekorun referansı listede kalınca MissingReferenceException oluştu; liste null filtrelenerek düzeltildi, sonraki uygulama PASS. Kaynak sahne yedeği Artifacts/HouseInterior/BeforeGameplay.unity.
- Döşenmiş prefabdan küp sehpa/ayaklar, geçici mutfak alt/üst dolapları/tezgâhı ve dört küp lamba görseli kaldırıldı. Dört lamba mevcut CeilingFixture_ExistingModel kopyalarıyla değiştirildi. Duvar/zemin/tavan, pencere kaplaması ve teknik collider'lar mimari olarak korunur.
- DayOne_EV_Gameplay sahne köküne orijinal home.entrance, home.bedroom.door, home.mirror, PlanarMirror yüzeyi, Mirror_ObservePoint ve home.drug.use taşındı. Aynı InteractionTarget ve olay referansları kullanılır. Mevcut kapı modeli salon için home.living.door benzersiz kimliğiyle çoğaltıldı. Görev objeleri sahneye özgü kalır; döşenmiş prefabına dış sahne referansı yazılmaz.
- Pudra, Bedroom_Drawers modelinin üstüne kondu. Mevcut tüketim koşulu ve aynanın Day2 fade geçişi korunur. Başka günlerin objeleri/akışı taşınmaz. Day1'de mevcut çekmece/dolap kapatma koşulu korunur.
- Mevcut Phase01_HouseLigth dönüş rotası yeni eve yönlendirildi; torbacının objeyi etkinleştirme olay referansları korunur.
- Kapı kontrolünde E aç/kapat ve yatak odasında F kilit/aç geçti. İlk paket testi devre dışı objenin metodunu doğrudan çağırıyordu; gerçek oyuncunun FindTarget ışınıyla tek kullanım kontrolüne düzeltildi. Açık oda kapısının paketi kapatması yeniden üretildi; kapı açılma yönü/açısı düzeltilerek yeniden test ediliyor.
- Ayna koşulunda areaCenter eski BedroomFloor'a bağlıydı. Sadece Day1 home.mirror kuralı taşınan Mirror_ObservePoint'e bağlandı; requiredDay/tüketim/fade/Day2 sahnesi korunur. Bu konum koşulu hatası yeniden üretildi ve düzeltildi.
- PASS: Son GameplayPlay.txt, 121 frame; üç kapıda oyuncu ışını/E aç-kapat, yatak odası F kilit/aç, benzersiz kimlikler, mevcut model mobilyalar, çekmece üstündeki pakete ışın/tek tüketim, aynaya ışın ve tüketim önkoşulu, fade ardından Day2 yüklenmesi doğrulandı. Aynanın gerçek PlanarMirror render texture ve viewer referansları geçerli.

## Yeni evin eski ev yerine geçirilmesi — kullanıcı devam onayı
- Kullanıcı aynı Day1 ev çalışmasında yeni evi eski evin yerine koymayı, içini mevcut birkaç modelle doldurmayı ve görev eşyalarının taşındığını doğrulamayı istedi. Aynı codex/yasir-gunler-binalar üzerinde devam edilir; önceki eski evi koruma sınırı bu açık istekle değişti. Diğer günler ve dış sokak kapsam dışında.
- Planlanan tek sahne düzenleyicisi Codex/Yasir. Assets/_Undertow/Editor/DayOneReplaceHouse.cs ile eski parsele taşıma, eski geometriyi geri alınabilir şekilde kapatma ve mevcut model dekorları. Önceki bekleyen kapılı dolaşım testi sonradan PASS olmuş: Artifacts/HouseInterior/PlayChecks.txt, 2777 frame.
- UYGULANDI: Yeni ev root position (-22,0,-11.5), eski (-27..-17) x aralığındaki parsele yerleştirildi. DayOne_EV_Gameplay aynı konuma alındı; orijinal giriş/oda kapısı, salon kapısı, ayna, yansıma yüzeyi, Mirror_ObservePoint ve pudra paketi birlikte taşındı. Tüm mevcut InteractionTarget kimlikleri korundu. Artifacts/HouseReplacement/Apply.txt aktif görev manifestini içerir.
- Eski 03_Home kökü, eski ev sınırındaki 06_GameplayLayout_v4/Yasir_Dressing_Decor çocukları, eski dolap/çekmece etkileşim kökleri, eski referans resimleri ve kullanılmayan arama spill/decal görselleri devre dışı bırakıldı; silinmedi. Sokak, park, NPC ve apartmanlar korunur.
- Dokuz mevcut model dekoru: kitaplık, komodin, pasif ilaç kutusu, çanta, çamaşır sepeti, ayaklı lamba, masa kitapları, mevcut çalışma lambası ve kahvaltı. Kopyalarda görev/script/etkileşim kimliği yok; kitaplık ve komodinde basit collider var. Modeli olmayan yeni dekor yapılmadı.
- Dönüş ışık rotası ve bounce ışıkları yeni girişe uyarlandı; mevcut üç ev dolgu ışığı yeni oda konumlarına taşındı.
- PASS: Yeni konumda GameplayPlay.txt tekrar çalıştı: 121 frame; üç kapı E aç/kapat ve oyuncu ışını, F kilidi, paket tek kullanım ve aynanın tüketim önkoşulu, görünür aynaya ışın, geçerli yansıma texture/viewer ve fade sonrası Day2 yüklemesi. Bu sonuç yer değiştirme sonrasına aittir.
- Foundation ve python -B -m unittest discover -s Tools/tests -v tekrar denendi: YAPILAMADI, Python PATH'te yok (Microsoft Store alias). PC build ve tüm sokak yolunun baştan sona manuel testi yapılmadı.
- Yeni parselde dolaşım testi salon kapısında waypoint=4'te takılmayı yeniden üretti. TV ünitesi kapı boşluğuna yakın kaldığı için Living_TVStand local z -.05 -> -.65 olarak .6m uzaklaştırıldı; model, görev ve collider ölçüleri korunur. Dolaşım testi son geometriyle tekrar başlatıldı.
- MirrorInNewHouse.png son runtime görüntüsü görsel olarak incelendi: ayna yeni oda, mobilyalar, kapı ve oyuncuyu yansıtıyor. Önceki tek kare kamera taşıma kaynaklı boş yansıma önizlemesi güncel görüntüyle değiştirildi.
- PASS son geometri: PlayChecks.txt 245 frame; gerçek oyuncuyla aynı CharacterController ölçülerinde rampalı giriş, açık kapılar, salon/mutfak/koridor/yatak odası dolaşımı geçti. Önceki waypoint=4 takılması son yerleşimle yeniden denendi ve giderildi.
- PASS: Day2/3/4 SHA256 bu görev öncesiyle aynı. Yeni Editor dosyaları/prefabın meta dosyaları var. Day1'e Unity'nin eklediği iki boş serialized alanın sondaki boşlukları anlam değiştirmeden temizlendi; git diff --check PASS.
- Teslim: Day1 eski parselde yeni ev etkin, eski 56 kök/çocuk geometri kapalı ve geri alınabilir, görev manifestindeki beş hedef yeni DayOne_EV_Gameplay içinde etkin. Dokuz yeni dekor yalnız mevcut modellerden oluşur. Kaynak model/meta/GUID ve diğer günler korunur. Commit/push yapılmadı; kullanıcı commit onayı beklenecek.

## Salon ziyneti — aynı ev düzenlemesi devam isteği
- Kullanıcı salona yatak odasındaki küçük çekmecenin kopyasını ve üstüne çalınacak ziyneti istedi. Küçük model Added_Bedside (komodin) kullanılır; yatak odasındaki asıl kopya korunur. Aynı branch/Day1 sahnesi.
- Mevcut home.jewelry kimliği/etkileşimi ve toz izi/anchor yeni komodine taşınır; yeni ziynet modeli üretilmez. Mevcut görev koşulu korunur. Kod/scene düzenleyici yalnız Codex/Yasir. Commit yetkisi yok.
- UYGULANDI: Interior/Living_JewelryCabinet, Added_Bedside modelinin kopyasıdır. Asıl yatak odası komodini korunur. Mevcut home.jewelry hedefi eski pasif evden DayOne_EV_Gameplay köküne alındı; yeni kimlik/ziynet modeli üretilmedi. Aynı dustAnchor ve PickupDustTrace.trace taşındı. Komodin üstü oturma/sınırlar kontrolü PASS.
- PASS: Artifacts/HouseReplacement/JewelryPlay.txt, 25 frame; oyuncu ışını üstteki ziynete ulaşır; mevcut Day1 kilidi korunur; yalnız test runtime'ında mevcut requiredDay=2 simüle edilince açılır; bir kez toplanır, collider/görsel kapanır, toz izi belirir ve reset'te kaybolur. Gerçek Day2 sahnesi akışı bu kontrolde çalıştırılmadı. Koşul yöneticisi serialized JSON'u yerleşim öncesi/sonrası aynı.
- Foundation ve python -B -m unittest discover -s Tools/tests -v denendi; Python bulunamadığı için YAPILAMADI. Commit/push yapılmadı.
- PASS son yerleşim: salon komodini eklendikten sonra dolaşım testi yeniden çalıştı, PlayChecks.txt 245 frame; giriş ve oda geçişleri açık. Day2/3/4 hashleri değişmedi; git diff --check temiz.
- JewelryBefore.png/JewelryAfter.png görüntüleri incelendi. Ziynet mevcut turuncu küp prototip görselini kullanır; yeni model oluşturulmadı. Toplama/toz izi görseli mevcut malzemelerle korunur. Bu yerleşim Day1 sahnesindedir; mevcut alma kuralı requiredDay=2 olarak korunmuştur, Day2 sahnesi değiştirilmemiştir.
- Son durum: Day1 > DayOne_EV_HouseTrial > Interior > Living_JewelryCabinet. Ziynet ve toz izi DayOne_EV_Gameplay altında, eski home.jewelry kimliğiyle. Commit/push yapılmadı; onay bekleniyor.
