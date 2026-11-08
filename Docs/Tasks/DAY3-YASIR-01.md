# DAY3-YASIR-01 — GDD üçüncü gün akışı

- Sorumlu Yasir, inceleyen Ege. Branch `codex/gunler`, başlangıç HEAD `5e60c7d`. Kullanıcı bu branch'te devam edilmesini açıkça onayladı.
- Tek sahne düzenleyicisi Codex/Yasir. Hedef `Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity`; mevcut sahne korunarak düzenlenir. Day 4 içeriği düzenlenmez, yalnız geçiş hedefi olarak Build Settings'e eklenir.
- Kullanıcı arama sonucu için mevcut pudra şekeri modelinin kullanılmasını istedi. D13 bu görevde model bulunması olarak çözüldü; kaynak GDD metni değiştirilmez.
- Kapsam: ağır uyanış/sesler; eksilmiş eşyalar ve toz izleri; anne başı kollarında; salondan odaya dönüş; mevcut arama fiziği/fotoğraf/belge/dolap noktaları; paketi bulma; kapıyı E ile kapatıp kilitleme; yoğun ayna; paketle kullanım ve blackout; day 4 yükleme.
- Işık ve yalnız E yönlendirmesi devam eder; ekranda görev metni yok. Kilit için bu güne ait E etkileşim kökü oluşturulur; genel kapı API'si değiştirilmez.
- Başlangıçta Day 1/2/3/4, bazı animasyon/aydınlatma varlıkları untracked; Day 2 görevinin dosyaları ve kullanıcının Phase01/Ege sahne değişiklikleri korunur.
- Değişecek alanlar: DayThreeFlow, DayThreeSoundscape, day 3 sahnesi, bu göreve ait Editor kurulum/Play kontrolü, Build Settings ve bu kayıt. Ortak PlanarMirror'a varsayılan 1 olan distortionGain alanı eklenir; diğer sahnelerin davranışı korunur. Bu küçük sunum sözleşmesi Ege incelemesine sunulacak şekilde kaydedilir; başka kişiye mesaj gönderilmez.
- Ses dosyası yok; düşük seviyeli geçici prosedürel nefes/saat/çınlama üretilir ve mevcut Effects/Master/Pause ayarlarına bağlanır. Gerçek ses tasarımı sonradan değiştirilebilir.
## Uygulanan dosyalar

- `Assets/_Undertow/Scripts/Progression/DayThreeFlow.cs` ve meta: sahneye ait önkoşullar, arama sayımı, E kilidi, ayna/kullanım ve tek day 4 geçişi.
- `Assets/_Undertow/Scripts/Presentation/DayThreeSoundscape.cs` ve meta: Effects/Master/Pause uyumlu üç geçici ses katmanı.
- `Assets/_Undertow/Scripts/Presentation/Week4/PlanarMirror.cs`: varsayılan 1 olan `distortionGain`; gün 3 son aynasında 1.45. Ortak sözleşme eki yalnız aynanın sunum çarpanıdır, görev yönetmez.
- `Assets/_Undertow/Editor/DayThreeSceneSetup.cs`, `DayThreePlayChecks.cs` ve metaları: Unity üzerinden kurulum, sahne referans/ışın ve otomatik Play Mode akış kontrolü.
- `Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity`: mevcut sahne düzenlendi; DayTwo akışı pasif, anne masa pozu, eksilen TV/mücevher izleri, arama/ışık/kilit/fade bağları. Mevcut pudrapaketi modeli etkileşim kökü altına alınarak yatak odası şifonyerine taşındı; ışığı hizalandı.
- `ProjectSettings/EditorBuildSettings.asset`: day 4 etkin geçiş hedefi eklendi. Day 4 sahnesinin içeriğine dokunulmadı.

## Kontrol ve kanıt

- PASS: açık Unity 6000.3.9f1 üzerinden derleme; yeni bir Editor/batch çalıştırılmadı.
- PASS: Unity sahne incelemesi `Artifacts/DayThreeSceneReview.txt`; missing script 0, gerekli arama kapları etkin, PlayerInteractor.FindTarget ile kilit ve pudra ışın hedefleri doğru. `Artifacts/DayThreeMother.png` anne pozu görsel olarak incelendi.
- İlk Play kontrolü kap hareketinde zaman aşımına uğradı. Kopyalanan sahnede InteractionTarget bileşenleri kapalıydı; yalnız ilgili kap/arama bileşenleri etkinleştirildi. Oyuncu testte çekmece hareket alanından uzaklaştırıldı; akış yeniden denendi.
- İlk E ışın kontrolü pudra modelinin dışarıdaki bank yanında kaldığını gösterdi. Aynı model odadaki şifonyere taşındı ve hedef ışığı güncellendi; kilit/pudra ışın kontrolü tekrar PASS.
- PASS: son yerleşimle Play Mode kontrolü 621 karede tamamlandı (`Artifacts/DayThreePlayChecks.txt`); tam kararma sonrası gerçek day 4 yüklemesi görüldü. Kontrol salon/oda sırası, dört benzersiz arama, erken/tekrar etkileşim engeli, çekmece fiziği, fotoğraf/belge etkileşimi, mevcut pudra modeli, kapı kapalı olmadan kilitleyememe, E kilidi, ayna önkoşulu, düşük efekt/sessiz Effects ayarı, eski müziğin çalmaması, pause sırasında fade durması, tam kararma ve tek day 4 yüklemesini kapsar.
- YAPILAMADI: `./Tools/Check-Foundation.ps1` ve `python -B -m unittest discover -s Tools/tests -v`; bilgisayarda Python yürütülebilir dosyası bulunmuyor (Microsoft Store alias). Kurulum yapılmadı.
- PASS: görevin tracked PlanarMirror/BuildSettings diff whitespace kontrolü. Tam depo kontrolünde önceden bulunan Phase01 sahnesindeki boşluk satırı raporlandı; kullanıcının sahnesi değiştirilmedi.
- YAPILMADI: bağımsız PC build ve baştan sona insan tarafından klavye/fare oynanış testi. Play kontrolü gerçek Unity runtime API'lerini çağırır; E klavyesi yerine hedefleme ve TryInteract ayrı doğrulanır.

## Bilinen eksik / sonraki adım

- Nefes/saat/çınlama prosedürel geçici seslerdir; nihai ses tasarımı değildir. Anne pozu statiktir; yeni animasyon üretilmedi.
- Day 4 yalnız yükleme hedefidir; içeriği bu görevin kapsamına alınmadı.
- Sonraki adım kullanıcının gün 3'ü oynaması ve commit kararı. Commit/push yetkisi yok; kullanıcıya commit sorulacak. Başlangıçtaki kullanıcı ve Day 2 değişiklikleri korunuyor.

## Ayna erişimi hata düzeltmesi — 08.11.2026

- Kullanıcı dolaptaki paketlerden sonra aynanın açılmadığını, yönlendirme ışığının arama alanında kaldığını bildirdi. Editor.log son kullanıcı denemelerinde Searching adımını gösterdi. Akış hâlâ dört arama noktasını bekliyordu.
- Neden: çekmeceden dökülen görünür fizik nesnelerinin kendi InteractionTarget sinyalleri vardı; DayThreeFlow yalnız sabit fotoğraf/belge hedeflerini dinliyordu. Ayrıca tamamlanan ve tamamlanmayan tüm arama ışıkları birlikte yanıyordu.
- DayThreeFlow artık aynı sahnedeki SearchPhysicsSpill nesnelerinin Used/Inspected/Collected sinyallerini ilgili çekmecenin arama noktasına bağlar. Aynı çekmecedeki ikinci nesne yeni bir arama sayılmaz. Ana hedefte Collected eylemi de desteklenir. Abonelikler OnDisable ile temizlenir.
- Searching sırasında yalnız tamamlanmamış arama noktalarının ışığı yanar; odaya dönüş sırasında yalnız dönüş ışığı yanar. Dört arama, asıl pudra paketi, kapıyı kapatıp E ile kilitleme ve ayna sırası korunur. Sahne dosyasının üzerine kurulum çalıştırılmadı; kullanıcının yerleşimi korunuyor.
- Değişen dosyalar: DayThreeFlow.cs, DayThreePlayChecks.cs ve bu görev kaydı.
- PASS: Unity Play Mode regresyonu son kodla 678 karede tamamlandı. Görünür dökülen nesne sayımı, aynı çekmeceden yinelenen sinyalin engellenmesi, tamamlanan ışığın sönmesi, kalan ışığın yanması, gerçek PlayerInteractor.FindTarget ile ayna hedeflemesi ve gerçek day 4 geçişi doğrulandı. Önceki kapı/ayna/efekt/ses/pause/blackout kontrolleri de geçti. Kanıt: Artifacts/DayThreePlayChecks.txt.
- YAPILAMADI: Foundation ve Python unittest tekrar denendi, Python yürütülebilir dosyası hâlâ bulunmuyor. PC build ve insan klavye/fare kontrolü yapılmadı.
- Commit/push yapılmadı. Kullanıcıya dört arama noktası ardından paket, kapı kilidi ve ayna sırası açıklanacak; commit onayı sorulacak.
## Güncel kilit kontrolü — F ve tek tuş göstergesi

- Kullanıcı kapıyı F ile kilitlemeyi ve kilit hazırken ekranda E yerine yalnız F görünmesini istedi. Aynı gün 3 akış düzeltmesi `codex/gunler` üzerinde sürdürüldü.
- DayThreeFlow artık kapının yerleşik `canLock` / `TryInteract(true)` / `Locked` sinyalini kullanır. Kilit yalnız paket alındıktan sonra oda kapalı ve oyuncu odadayken kullanılabilir. Locked sinyali aynayı açar. Eski E kilit vekili pasif tutulur. Açma/kapama E olarak kalır.
- PlayerInteractor mevcut kompakt OnGUI göstergesinde kilit hazırken yalnız F çizer; ikinci bir E/F kutusu eklemez. Diğer etkileşimlerde E ve mevcut ayrıntılı gösterge korunur. Görev metni eklenmedi.
- Değişen dosyalar: DayThreeFlow.cs, PlayerInteractor.cs, DayThreePlayChecks.cs ve bu kayıt. Sahne kurulum aracı yeniden çalıştırılmadı; kullanıcı yerleşimi korunuyor.
- Önceki F testinde test kodu kapının etkileşim kökünde doğrudan Collider aradı; kullanıcı kapısındaki collider alt objede olduğundan test başarısız oldu. Test gerçek alt collider'ı kullanacak şekilde düzeltildi. Önceki tur Escape ile durduruldu; sonuç başarılı diye raporlanmadı.
- PASS: son kod ve gösterge değişikliğiyle Unity Play Mode kontrolü 708 karede geçti. Gerçek kapı ray hedefi, açıkken F kilidinin reddi, kapandıktan sonra CanToggleLock ve F kilidi, eski E vekilinin pasif olması, aynanın gerçek ray hedefi, ayna/kullanım/blackout ve tek day 4 yüklemesi doğrulandı. Kanıt Artifacts/DayThreePlayChecks.txt. F kutusunun ekranda çizimi ayrıca görsel olarak denenmedi; çizim koşulu kaynakta kontrol edildi.
- PASS: PlayerInteractor diff whitespace kontrolü. YAPILAMADI: Foundation ve Python unittest yeniden denendi, Python bulunmuyor. Bağımsız PC build yapılmadı.
- Commit/push yapılmadı; kullanıcının commit onayı beklenecek.
## F ipucunun arama öncesinde E görünmesi düzeltmesi

- Kullanıcı kapı kapalıyken hâlâ E gördüğünü doğruladı. Önceki kompakt gösterge F yazısını yalnız CanToggleLock true olduğunda seçiyordu; hikâye kilidi henüz açılmadığında E'ye dönüyordu.
- PlayerInteractor'a varsayılan null olan `lockKeyTarget` eklendi. DayThreeFlow kendi oda kapısını OnEnable'da bu alana bağlar ve OnDisable'da önceki referansı geri yükler. Bu kapı kapalı/duruyorken kompakt gösterge F seçer; hikâye kilitlemeye izin vermiyorsa F soluk, izin veriyorsa parlaktır. Diğer hedef/sahnelerin tuş tercihi korunur. Etkileşim menzili veya görev önkoşulları atlanmaz.
- Değişen dosyalar: PlayerInteractor.cs, DayThreeFlow.cs, DayThreePlayChecks.cs ve bu kayıt. Sahne kurulumu yeniden uygulanmadı.
- PASS: gerçek Play Mode oyun ekranından `Artifacts/DayThreeFReady.png` alındı ve görsel olarak incelendi: kapalı oda kapısında tek F kutusu görünüyor, E kutusu yok. Test kamerası yalnız geçici Play Mode durumunda sabitlenir; sahneye kaydedilmez.
- PASS: güncel runtime ile 727 karede tam akış, gerçek kapı rayı, F kilitleme, ayna hedefi/kullanımı, pause/blackout ve tek day 4 yüklemesi doğrulandı; Artifacts/DayThreePlayChecks.txt. Build yapılmadı.
- Foundation ve Python unittest yeniden denendi; Python yürütülebilir dosyası bulunmadığından çalıştırılamadı. Commit/push yapılmadı; onay beklenecek.
## Çekmece aramasının dökülen nesnelere bağımlılığının kaldırılması

- Kullanıcı dolap nesnelerini aldığını, çekmeceden yalnız yere nesneler düştüğünü ve bunlarla etkileşemediği için F kilidinin açılmadığını bildirdi. Önceki kontroller bu nesnelere doğrudan TryInteract çağırdığı için kullanıcının yalnız çekmece açma yolunu kapsamıyordu.
- DayThreeFlow artık arama noktalarının Drawer türündeki requiredContainer hedeflerinin tamamlanan Opened olayını dinler. Çekmece tamamen açıldığında ilgili arama noktası tamamlanır ve ışığı söner; yere düşen fizik nesnelerini almak/itmek ilerleme şartı değildir. Arama öncesinde açık bırakılmış çekmeceler de odaya dönüp Searching başladığında sayılır. HashSet aynı noktayı tekrar saymaz; abonelikler OnDisable'da temizlenir.
- Dolaptaki iki arama, asıl pudra paketini E ile alma, kapıyı kapatma, F kilidi ve ayna sırası korunur. Aynı görev/branch üzerinde yalnız DayThreeFlow.cs, DayThreePlayChecks.cs ve bu kayıt değiştirildi; sahne kurulumu yeniden çalıştırılmadı.
- PASS: güncel Unity runtime kontrolü 1128 karede tamamlandı. İki çekmece yalnız açılarak sayıldı; test yere düşen nesnelerle hiç etkileşmedi. Tamamlanan çekmece ışıkları söndü, kalan dolap ışığı yandı, dört arama sonrası pudra açıldı, F ile kapı kilitlendi, gerçek ayna rayı ve etkileşimi çalıştı, tam blackout sonrası day 4 bir kez yüklendi. Kanıt Artifacts/DayThreePlayChecks.txt; F ekran görüntüsü Artifacts/DayThreeFReady.png.
- Test raporu metninden bu son testte yapılmayan fotoğraf/belge itme iddiası çıkarıldı; yalnız rapor metni değişti, oyun kodu testten sonra değiştirilmedi.
- YAPILAMADI: Foundation/Python unittest yeniden denendi; Python yok. Bağımsız PC build ve insan tarafından tam klavye/fare oynanışı yapılmadı.
- Commit/push yapılmadı. Kullanıcı Play'i yeniden başlatıp çekmeceleri tam açmalı, dolap aramalarını yapmalı, ışığın gösterdiği asıl pudra paketini almalı ve kapıyı kapatarak F ile kilitlemeli.