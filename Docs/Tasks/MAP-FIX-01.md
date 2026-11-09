# MAP-FIX-01 — Fix sahnesi onarımı ve bina dolgusu

- Sahip / sahne düzenleyicisi: Ege. Tarih: 09.11.2026.
- Devam görevi: kullanıcı yalnız Fix sahnesinde pembe yüzeyleri düzeltmeyi ve boş alanlara bina eklemeyi istedi.
- Başlangıç branch'i bu oturumda `codex/gunler`, HEAD `462622c`; branch değiştirilmedi. Önceki `codex/ege-map-fix` çalışmasının Fix sahnesi untracked olarak duruyordu, MapFix art varlıkları ve editör araçları mevcut checkout'ta yoktu.
- Kullanıcının mevcut model/metalar, MainMenu taşıması, ışık verileri ve Build Settings değişiklikleri korunur. Kaynak Fix sahnesi önce `Artifacts/MapFixRecovery` içine yedeklendi; bu kopya önceki test sahnesinden farklıdır, eski sahneyle değiştirilmedi.

## Neden ve çözüm

Fix sahnesi 24 MapFix materyal/mesh GUID'ine başvuruyor; bunların dosyaları çalışma klasöründe eksikti. Pembe yüzeyler ve görünmeyen yol parçaları bundan kaynaklanıyordu. Önceki Unity doğrulama kopyasındaki `Art/MapFix` klasörü özgün metalarıyla geri getirildi. GUID üretilmedi/değiştirilmedi; ortak materyallere toplu shader dönüşümü yapılmadı.

Önceki BuildMapFix / MapFixChecks dosyalarının hedefte bulunmadığı doğrulandıktan sonra geri getirildi. `FixInfill` mevcut Fix üzerinde tek sefer çalışır ve aynı grup zaten varsa ikinci kez bina üretmez. Önceki nesnelerin transformları karşılaştırılır. Yeni sekiz bina `FIX_08_InfillBuildings` altında; güney servis avlularının arka tarafı ve park ile hastane arasındaki boş parsellerde, eski bina modelinin farklı yükseklik/yönleriyle oluşturulur. Her yeni bina için basit kutu collider vardır. Ev/park/hastane veya satıcı girişini taşımak kapsam dışıdır.

Test sahnesi Week4_Effects, ana menü, sesler, oyun akışı ve efekt kodu değiştirilmez. Harita hâlâ ayrı Fix sahnesinden açılır. Commit/push onayı beklenir.

## Doğrulama

Unity ayrı `Artifacts/BlockoutValidation` projesinde çalıştırılır. `FixInfill.CheckMaterials` aktif görünür MeshRenderer materyal/shader ve mesh eksiklerini denetler. Sahne üretimi ardından sokak zemin örnekleri ve CharacterController rotaları test edilir. Görseller `Artifacts/MapFix` altındadır. Sonuçlar test tamamlanınca aşağıya kaydedilir.

## Sonuç
PASS: Artifacts/FixInfill.log, Unity exit 0, FIX_INFILL_PASS; 8 bina ve eski transformların korunması. FIX_MATERIAL_PASS: 428 görünür materyal bağlantısı; eksik mesh/materyal veya shader derleme hatası yok. Overview/Street/Junction/Hospital görüntüleri üretildi, üstten görünüm incelendi.
PASS: Güncel Scripts ve Editor dosyaları test kopyasına senkronize edildikten sonra Artifacts/FixInfillPlay.log, exit 0 / MAP_FIX_PLAY_PASS; 318 yol zemin örneği, üç CharacterController rotası ve efekt/ayarlar kontrolü. Önceden bilinen Unity SearchDatabase indeksleme istisnası ayrıca sürüyor; bu görevde giderilmedi.
PASS: Foundation 40 belge/meta/GUID kontrolü ve 13 Python testi. Orijinal Fix yedeğiyle SHA256 kontrolü, test sırasında başka sahne değişikliği olmadığını doğruladı; test edilmiş sahne özgün metasını koruyarak projeye aktarıldı. PC build ve uzun manuel oynanış yapılmadı. Commit/push yapılmadı.

## 09.11.2026 — Eksik lamba prefabı ve kapalı bina hacimleri
Kullanıcı ekranındaki 794991d045b207d4cabbff344f615264 GUID'i eski Vintage Industrial salon lambası FBX'ine aittir. Önceki görünür MeshRenderer taraması bu bağımlılığı yakalamamıştı; doğrulama kopyasında kaynak hâlâ bulunduğundan hata orada oluşmamıştı. Eksik kaynak klasörü özgün metalarıyla geri getirildi. Mevcut Assets + Packages + PackageCache GUID taramasında yalnız Unity builtin e/f GUID'leri çözümlenmemiş olarak kalıyor.
Bina prefabları Front/Back/Left/Right/Roof SpriteRenderer yüzeylerinden oluşuyordu. FixBuildingStructure yalnız Fix sahnesinde 103 örneğe kapalı gövde collider'ı, çatı döşemesi, köşe kalınlığı, korniş ve uygun ilk cepheye balkon plakası/korkuluk ekler. Eski sprite yüzeyleri devre dışı bırakılır; aynı sprite UV ve dokuları URP Lit/alpha-clipped mesh olarak çizilir. Kaynak bina prefabları ve texture importer'ları değiştirilmez. Eski nesne transformları korunur. Ek detaylar bina başına materyale göre birleştirildi: görünür materyal slotu sayısı 3953'ten 1205'e indi (FPS ölçümü değildir).
Yeni Verify kontrolü eksik prefab instance ve missing script tarar. Mevcut geniş geçişleri koruyarak 35 cm'den dar komşu bina birleşimleri kontrol edilir. Çalışma öncesi Fix yedeği Artifacts/FixStructureBackup içindedir. Nihai test sonucu aşağıda kaydedilecek.

Nihai Unity sonucu: Artifacts/FixStructureJoints.log ve Artifacts/FixStructureFinalPlay.log exit 0. FIX_PREFAB_PASS, FIX_MATERIAL_PASS (1205 slot), MAP_FIX_PLAY_PASS; 318 zemin örneği ve üç CharacterController rotası geçti. 35 cm altındaki ek komşu duvar birleştirme sayısı 0; açık büyük geçitler kapatılmadı, cephe köşe açıklıkları yapısal gövde/piyer ile kapatıldı. Yakın Junction ve Street görselleri incelendi. Test edilmiş sahne ve yeni Structure varlıkları projeye aktarıldı; aktarım öncesinde kaynak Fix'in yedek SHA256'sı eşleşti. Mevcut bina 1 prefabı test kopyasıyla SHA256 olarak aynı. Kaynak prefablar ve eski Week4 test sahnesi değiştirilmedi. SearchDatabase indeksleme istisnası logda ayrı olarak sürüyor; Missing Prefab hatası giderildi. PC build yapılmadı.

## 09.11.2026 — Çatı titremesi ve cephe canlılığı
Kullanıcı çatı dokularında titreşme bildirdi. FixBuildingStructure gövde üstü, çatı döşemesinin üstü ve çatı dokusunu aynı yerel y yüksekliğinde oluşturmuştu. FixRoofPolish çatı mesh'ini yerel 4.5 cm yukarı ayırır; gövdenin görsel üstünü 18 cm aşağı alır. Collider/oynanış rotası değişmez. 103 binada yüzey ayrımı doğrulanır. Özgün Structure mesh dosyaları değiştirilmez; düzeltilmiş gövdeler RoofPolish altında ayrı varlıklardır.
Fix'e özel bina doku kopyalarında mipmap, trilinear ve 8x anisotropic filtre açılır. Kaynak sprite importer/metaları korunur. Üç hafif cephe paleti ve kaynak dokudaki parlak sıcak pencere bölgelerinden türetilen emission maskesi ile gece görünümü canlandırılır; gerçek zamanlı ek ışık veya yeni ses eklenmez. Karanlık genel atmosfer korunur. Çalışma öncesi sahne yedeği Artifacts/FixRoofBackup altındadır.
Unity üretim sonucu: Artifacts/FixRoof.log exit 0 / FIX_ROOF_PASS; 103 çatı ayrımı, prefab/script ve 1205 materyal kontrolü geçti. RoofCloseup ve Junction görselleri incelendi. Uzun süreli elle kamera hareketi / PC build yapılmadı; Play Mode sonucu aşağıya işlenecek.

PASS: Artifacts/FixRoofPlay.log exit 0 / MAP_FIX_PLAY_PASS; yollar, efekt/ayar kontrolleri geçti. Foundation ve 13 regresyon testi geçti. Önceden mevcut SearchDatabase indeksleme istisnası ayrıdır. Kaynak sahnenin yedekle SHA256 eşleşmesi kontrol edilerek test edilmiş Fix ve yeni RoofPolish varlıkları projeye aktarıldı. Commit/push yapılmadı.

## 10.11.2026 — Ayrı branch üzerinden paylaşım
Kullanıcı map fix 3 benzeri ayrı branch açılmasını ve push yapılmasını onayladı. Teslim branch'i codex/ege-map-fix-3; başlangıç HEAD 462622c. Mevcut Fix sahnesi doğrulama kopyasıyla SHA256 olarak aynı. Foundation ve 13 regresyon testi yeniden geçti. FixBuildingStructure ve FixRoofPolish üretim scriptleri paylaşım öncesinde çalışma klasöründe bulunmuyordu; otomatik geri getirilmedi. Oluşturdukları mesh/materyal/dokular sahneyle birlikte teslim edilir. Kullanıcının diğer model/meta, menü taşıma, ışık verisi ve Build Settings değişiklikleri commit kapsamı dışındadır.
