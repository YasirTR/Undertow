# ART-DAYS-MODELS-01 — Kullanıcının yeni modellerini günlere bağlama

- Sorumlu Yasir, inceleyen Ege; tek sahne düzenleyicisi Codex/Yasir. Durum: Modeller ve dört gün ışıkları uygulandı; kontroller tamamlandı, tüm yerel değişiklikler için commit onayı alındı.
- Branch codex/gunler, başlangıç HEAD 5e60c7d. Kullanıcı bu yeni görev için mevcut branch'te devamı açıkça onayladı.
- Kapsam: Models/YENİ ek objeler altındaki dokuz modelin teknik/görsel incelemesi; uygun kutu/sokak dekoru, kahvaltı ve salon armatürü görsellerinin day 1/2/3/4 ve day 4 iki final kopyasına bağlanması. Kaldırım/yol dosyası veya yeni Road dokusu değiştirilmez.
- Sahneler Assets/_Undertow/Scenes/Sandbox/Yasir altında; kaynak Yasir Giydiirme, Phase sahneleri ve Ege sahnesi düzenlenmeyecek. Etkileşim kökü, collider, stableId, görev/ışık/kamera bağlantıları korunur. Modeller Visual çocuklarıdır.
- Başlangıç kullanıcı değişiklikleri: eski salon lambasının FBX/dokuları/meta dosyaları kullanıcı tarafından silinmiş; Industrial_Glow salon kopyası ve YENİ ek objeler klasörü eklenmiş. Bu silmeler geri alınmayacak. Önceki gün görevlerinin tüm yerel değişiklikleri korunacak.
- Dosyalar kullanıcı tarafından zaten Assets'e konulmuş/içe aktarılmış. Bu görev harici paket indirmiyor veya yeni üçüncü taraf kod çalıştırmıyor. Dosya türü incelemesinde FBX/PNG/meta ve tek Unity materyal dosyası bulundu; script/executable yok. İlk karantina kuralı bu dosyaların önceki kullanıcı içe aktarmasından önce uygulanmamış; kaynaklar otomatik taşınmaz. İnceleme manifesti ignore edilen IncomingAssets alanına, Unity teknik test sahnesi Art/Incoming/DayModels alanına yazılacak. Kaynak/lisans haklarının doğrulandığı iddia edilmez.
- İzinli çıktılar: bu göreve ait Editor aracı, yeni URP materyalleri ve inceleme sahnesi/metaları, hedef gün sahneleri ve bu görev kaydı. Asset GUID'leri ve kaynak model dosyaları korunur.
- Kontroller: model bounds/mesh/texture/materyal/rig; görünürlük ve geçiş açıklığı; altı sahnede eski işlev bileşenlerinin karşılaştırılması; uygun Unity Play regresyonları; Foundation/Python unittest. Commit/push onayı yok.
## Kullanıcı kapsam eki — dört günün ışıkları

- Kullanıcı model entegrasyonu sürerken dört günün ışıklarını da ayarlamamı istedi. Aynı gün sahneleri/görsel düzenleme işi mevcut codex/gunler branch'inde sürdürülüyor.
- Ek kapsam yalnız day 1/2/3/4 ışıkları: gece atmosferini koruyarak pratik iç mekân ışıklarındaki aşırı sıcak noktaları azaltmak, sokak dekoru okunurluğunu kontrollü dolgu ile artırmak, günler ilerledikçe daha düşük aydınlık kullanmak. Görev ışıklarının referans/etkinlik ve sahne akışları korunacak. İki finalin kendi hastane/salon ışık tasarımı korunacak.
- İzinli ek dosya Editor/TuneDayLights.cs ve meta; yukarıdaki dört sahne ve bu kayıt. Render pipeline, paket veya sürüm değişmez; ışık bake'i yapılmaz.
## Uygulanan modeller

- Dokuz FBX görsel olarak incelendi. Z-yukarı kaynak eksenleri yalnız sahne örneklerinde 270 derece X dönüşüyle düzeltildi; importer veya kaynak GUID değiştirilmedi. Kaynaklar 98–1518 üçgen/model ve 2048x2048 taban renk dokusu içeriyor; teknik rapor Artifacts/DayModels/Audit.txt. UV/materyal görünümü test görüntülerinde kontrol edildi, modelden yeni script çalıştırılmadı.
- Industrial_Glow bir masa lambasıdır; her sahnede çalışma masasındaki eski görselin yerine bağlandı. Silinmiş eski salon tavan lambası için mevcut yatak odasındaki tavan armatürü görseli çoğaltıldı. Yeni masa lambası tavana takılmadı. Tavan ışığının işlevi modelden ayrı kaldı.
- Turkish_Breakfast mevcut masanın üstüne hizalandı; eski plate/cup, geçici ekmek, eski sigara/dağınık masa dekoru ve vazo rendererları kapatıldı. Kökleri/colliderları korunur.
- Stacked_Cardboard, Weathered_Cargo, Open_Cardboard, Cardboard_Box, Back_Alley_Debris, Discarded_Cardboard ve Forgotten_Rest torbacı sokağının kenarlarına yerleştirildi. Forgotten_Rest yerdeki terk edilmiş örtü/yastık dekorudur; bank yerine kullanılmadı. Orta yürüyüş geçişi açık bırakıldı; yeni ağır mesh collider eklenmedi.
- Altı gün/final kopyasında dokuzar yeni görsel, toplam 54 yeni model örneği var. Native sahne düzenlemesi Unity üzerinden yapıldı; Before yedekleri Artifacts/DayModels/Before altında. Önceden açık day 4 sahnesinde Unity önbelleğinden kalan pasif eski lamba görseli ayrıca kaldırıldı; eski silinmiş FBX GUID'si altı hedef sahnede kalmadı.

## Uygulanan ışıklar

- Kullanıcının ek talebiyle yalnız day 1/2/3/4 pratik ışıkları dengelendi. PhaseNightSky korundu; ay ışığı etkin ve sırasıyla 0.16/0.14/0.12/0.10. Ortam dolgusu gün ilerledikçe azaldı. Tavandaki parlak noktaları azaltmak için oda pratikleri yüzeyden uzaklaştırıldı, şiddetleri/rangeleri düşürüldü.
- Her güne yatak odası/salon yumuşak dolgusu, yeni masa lambasına düşük şiddetli sıcak ışık ve sokak dekoruna soğuk okunurluk dolgusu eklendi. Bu dört dolgu gölgesizdir. Görev/yol ışıklarının serialized değerleri ve transformları birebir korundu.
- BlockoutAtmosphereTrial sahne instance'larının ambient/fog ve geri yükleme renkleri yeni gece değerleriyle eşlendi; çalışma zamanında eski ortam rengini geri yazmaması sağlandı. Ortak script dosyası değiştirilmedi. Global pipeline/kalite/paket/sürüm değişimi ve bake yok; dört sahnede baked lightmap sayısı 0.
- Dört sahne kaydedildikten sonraki Editor başlangıç sahnesine dönüş adımında geçersiz Scene handle/yol hatası oluştu. Araç dönüş yolunu string olarak saklayacak şekilde düzeltildi; sahneler tekrar açılıp doğrulandı, ışıklar tekrar üst üste uygulanmadı. Denetim metodundaki eski değişken adı derleme hatası da düzeltildi; sonraki Play kontrolleri güncel Editor koduyla geçti.

## Değişen dosyalar

- Yeni Editor/DressDaysNewModels.cs, Editor/TuneDayLights.cs ve metaları.
- Art/DayModels altındaki dokuz URP/Lit materyali ve metaları; Art/Incoming/DayModels/ModelsReview.unity teknik test sahnesi ve metaları.
- Scenes/Sandbox/Yasir/day 1.unity, day 2.unity, day 3.unity, day 4.unity, day 4 - EmptyChair.unity, day 4 - Hospital.unity. Son iki sahnede yalnız model entegrasyonu yapıldı; kendi final ışıkları korunur.
- Bu görev kaydı. Ignore edilen IncomingAssets/DayModelsReview/manifest.json kaynak envanteridir; Arşiv/Git yedeği değildir. Artifacts raporları/görselleri ve Before kopyaları Git'e eklenmez.
- Kullanıcının FBX/PNG/meta ve mevcut materyal dosyaları taşınmadı veya yeniden yazılmadı. Salon klasöründeki Industrial_Glow kopyası ayrıca korunur. Kullanıcının eski lamba kaynak silmeleri geri alınmadı.

## Son kontrol kanıtı

- PASS: Unity 6000.3.9f1 açık oturumunda derleme ve kayıt; ikinci Editor/batch başlatılmadı.
- PASS: Artifacts/DayModels/Apply.txt: altı sahnede 412/428/449/441/438/438 mevcut işlev bileşeni JSON'u aynı kaldı; dokuz modelin URP/doku bağlantıları ve bounds geçerli; orta sokak geçişi açık; missing script 0. Artifacts/DayModels/FinalReview.txt day 4'teki son pasif lamba temizliğinde 441 işlev bileşeninin aynı kaldığını doğrular.
- PASS: Artifacts/DayLights/Apply.txt: dört gün kaydı tekrar açıldı; dört dolgu, kademeli ay/ortam değerleri, PhaseNightSky, eksik script olmaması doğrulandı. Düzenleme öncesi/sonrası korumalı işlevler ve 13/19/28/20 görev ışığının JSON/transform karşılaştırması aynı kaldı.
- PASS: model ve son ışık değişikliklerinden sonra gün 2, gün 3 ve gün 4 gerçek Play Mode regresyonları sırayla çalıştı: 466 / 525 / 5329 kare. Aynalar, arama/çekmece, F kapı kilidi, player kontrollü çıkış, Space QTE başarı/süre dolması, pause, düşük efekt/sessiz Effects, tam kararma, iki gerçek final yüklemesi ve ana menü dönüşleri geçti. Birleşik kanıt Artifacts/DayModels/PlayChecks.txt. Bu sonuçlar önceki görev kayıtlarına yazılmadı.
- PASS: dokuz inceleme modeli, kahvaltı yerleşimi, masa/tavan lambası, sokak kenarları ve dört günün salon/yatak odası/sokak PNG'leri görsel olarak incelendi. Kanıt Artifacts/DayModels ve Artifacts/DayLights. Gün 1 için görsel/static kontrol yapıldı; tam oynanış zinciri denenmedi.
- YAPILAMADI: ./Tools/Check-Foundation.ps1 ve python -B -m unittest discover -s Tools/tests -v tekrar denendi; Python yürütülebilir dosyası bulunmuyor.
- YAPILMADI: PC build, tam insan klavye/fare oynanışı ve FPS/GPU bellek ölçümü. D19 bütçesi kararlaştırılmadı; performans hedefinin sağlandığı iddia edilmez. Kaynak lisans/kullanım hakkı sanatçı onayı da bu görevde doğrulanmadı.

## Teslim

- Bütün değişiklikler yerel codex/gunler branch'inde, HEAD hâlâ 5e60c7d. Commit/stage/push/merge yapılmadı.
- Kullanıcının yeni modelleri ve önceki gün görevleri commit edilmemiş durumda; onay olmadan bunlar otomatik stage edilmez. Sonraki adım kullanıcının günleri açıp yerleşim/ışık tercihlerini görmesi ve commit kararıdır.
## Toplu commit yetkisi

- Kullanıcı önce "at", ardından kapsamı genişleterek "hepsini commit at" dedi. Bu açık onay, önceki gün görevlerini, mevcut kullanıcı animasyon/Phase01/Ege sahne değişikliklerini, yeni model/doku/ışık varlıklarını ve eski salon lambası kaynak silmelerini de kapsar. Kapsam dosya manifestiyle açıkça stage edilir; git add . kullanılmaz.
- Önceki görevlerde onay bekleyen yerel gün 1/2/3/4, iki final, runtime/Editor dosyaları, ilgili meta/materyal/Build Settings ve görev kayıtları bu tek commit kapsamına alındı. Kullanıcının bağımsız varlıkları otomatik stash/reset/clean ile değiştirilmedi.
- Commit öncesi meta taraması: yinelenen GUID 0. Git LFS 3.8.1 kullanılabilir. İkili LightingData.asset yanlışlıkla *.asset text kuralına bağlı olduğundan .gitattributes'e bu Unity ışık verisi için -text istisnası eklendi; dosyanın ham baytları korunacak. Diğer Unity text/meta kuralları korundu.
- Tüm diff kontrolünde kullanıcının Phase01 sahnesinde mevcut m_Name boşluk satırı bildirildi; sahne sırf boşluk temizliği için yeniden yazılmadı. Tüm kullanıcı sahnelerinin tam oynanış/build kontrolü yapılmış sayılmaz; gün 2/3/4 test kanıtları yukarıdadır.
- Foundation ve Python unittest ortamda Python bulunmadığı için çalıştırılamıyor. Commit yalnız yerel kayıt içindir; push/PR/merge onayı verilmedi.- Stage kontrolü: 167 açık yol, Git rename eşleştirmeleriyle 161 değişen dosya. 22 FBX/PNG/EXR LFS pointerı doğrulandı. LightingData.asset ham çalışma dosyası ile index blob hash'i aynı; ikili baytlar korunuyor. GUID tekrar sayısı 0.
- Staged git diff --check Unity'nin ürettiği controller/sahne/meta boş değer satırlarında trailing whitespace bildirdi (tam rapor ignore edilen Artifacts/CommitAll.diff-check.txt). Seri hale getirilmiş kullanıcı varlıkları topluca yeniden yazılmadı; bu kontrol temiz olarak raporlanmıyor. Foundation/Python kontrolleri commit öncesinde de denendi, Python eksikliği sürüyor.