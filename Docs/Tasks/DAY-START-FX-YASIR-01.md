# DAY-START-FX-YASIR-01 — Anne pozu, yatak başlangıcı, Day 2 kamera ve efekt devamlılığı

- Sorumlu ve tek sahne düzenleyicisi Codex/Yasir; inceleyen Ege. Tarih 11.11.2026.
- Kullanıcı mevcut `codex/yasir-diger-gunler-ev` branch'inde, **açık Unity içinde** devam edilmesini açıkça istedi. Kaynak HEAD `cb9210ba8baf4676096b477b3f6938844bf728be`.
- Gerçek düzenlenen proje `C:/Users/yasir/Desktop/Undertow`; açık Unity 6000.3.9f1 bu klasörde. Chat'in çalışma klasörü olan `Documents/Undertow` aynı branch/HEAD'de ayrı checkout'tur; orada yalnız ignore edilen Artifacts altında araç hazırlığı yapıldı, sahne düzenlenmedi. İkinci Editor/batch başlatılmadı.
- İlk kapsam: Day 1–4 annesini koltuğa oturtma; yalnız Day 2–4 oyuncusunu yatağın merkezinde başlatma. Kullanıcının devam isteği: Day 2 kamera düzeltmesi, mevcut kullanım sonrası görsel efektlerin seviyesini sonraki günlere aktarma. İki finalin yerleşimi ve yeni tüketim/hikâye adımı kapsam dışı.
- Başlangıçta Desktop checkout'ta kullanıcıya ait `ProjectSettings/DynamicsManager.asset`, `TagManager.asset` farkları ve açık Day 2'de kaydedilmemiş düzenlemeler vardı. Fizik/katman ayarlarına dokunulmadı; bunlar bu görevin commit kapsamına alınmaz. Day 2 bellekteki sahnesi `Artifacts/SeatBedLive/BeforeDay2.unity` kopyasına yedeklendi ve mevcut düzenlemeler korunarak Unity'de kaydedildi. Day 2 diff'i kullanıcının önceki düzenlemelerini de içerir.

## Uygulama

- Day 1/2/3/4'te mevcut anne rig'inin oturma pozu koltuğun merkezine taşındı. Dizler/ayaklar ve gövde mevcut Day 4 oturma pozundan uyarlandı. Day 1'de eski pasif ev altındaki gerçek anne modeli yeni ev altına alınıp etkinleştirildi; blokout gövde görselleri gizlendi. Yeni model/animasyon üretilmedi. Dört günün pelvis hedefi yaklaşık `(-26.00, 1.34, -10.85)`.
- Day 1 oyuncu başlangıcı aynen korundu. Day 2/3/4 oyuncu X/Z başlangıcı gerçek yatağın merkezine `(-18.31, -13.50)` taşındı; mevcut oyuncu kök yüksekliği korundu. Day 4'ün kullanılan sürünüş kamerası/startPoint'i de yatağın merkezine, örtünün üstüne alındı.
- İlk canlı denemede yatağın içindeki başlangıç oyuncuyu sıkıştırdı. Yeni `Player/BedStartClearance.cs` yalnız Day 2/3 oyuncu CharacterController–yatak collider çiftini başlangıçta geçici yok sayar; oyuncu yataktan uzaklaşınca önceki çift durumunu geri yükler ve disable'da temizler. Proje collision matrix/layer ayarı değişmedi. Gerçek controller ile çıkış ve çiftin geri açılması test edildi.
- Day 2 `Week4_ViewPivot`, animasyonlu kafadan ayrılarak oyuncu altında `Day2_StableView` oldu; göz hizası 1.62m. Mouse-look/kamera gürültüsü ve uyanış kodunun referansları korunur. Kendi karakter renderer'ları mevcut 31 numaralı ayna katmanına alındı; birinci şahıs kamera gövdeyi göstermez, PlanarMirror mevcut reflectionOnlyLayer ile göstermeye devam eder. Çıkış kamerası gövdeyi görür.
- Day 2 çıkış kamerası koridor ortasında, eşikten 2.8m içeride ve 1.65m yüksekte konumlandı. İlk renderda görülen yan duvar engeli bu son konumla giderildi.
- Mevcut Day 1 `RetroCameraLook` shader/ayarları Day 2/3/4 kameralarına ve Day 2 çıkış kamerasına bağlandı. Kamera kapandığında kendi retro çıktı Canvas'ı da kapanır; FPS → çıkış kamerası kesmesinde donmuş görüntü diğer kamerayı örtmez. Yeni shader/efekt profili üretilmedi.

## Efekt seviyesi ve ortak API

- `Progression/DayEffectProgression.cs` yalnız gerçek tüketim bildirimiyle seviyeyi bir kez artırır. Day 1'de `PrototypeDayProgression.MarkDrugConsumed`, Day 3'te `DayThreeFlow` gerçek Consume → Blackout yolu bu bileşeni çağırır. Day 3'te paketi yalnız almak seviye artırmaz.
- Yeni oyun Day 1 normal/seviye 0; ilk kullanım mevcut `FirstUse` profiliyle seviye 1. Day 2 bu profil/güçlerle açılır. Mevcut Day 2 akışında tüketim olmadığı için seviye artmaz; Day 3 de seviye 1 ile başlar. Day 3'ün gerçek kullanımı mevcut `Search` profil/güçlerini seviye 2 yapar; Day 4 aynı profil/güçlerle açılır.
- Süreklilik oyun oturumu içinde tutulur; disk kayıt/checkpoint sistemi eklenmedi. Editor'den doğrudan Day 2/3 açmak için seviye 1, Day 4 için seviye 2 başlangıç fallback'i vardır. Day 1'e yeni giriş ve SubsystemRegistration önceki oyunun etkisini sıfırlar. Hastane finaline oynanış bozulması taşınmaz.
- **Ege/Yasir sözleşmesi:** `PhasePresentation.Stage` hikâye evresidir; arama/dökülme/QTE koşulları bunu kullanmaya devam eder. Yeni `EffectStage`/`EffectProfile` taşınan görsel seviyeyi belirtir. `CaptureEffects(stage)` mevcut profil ve shake/glitch/mirror/renk katsayılarının snapshot'ını verir; `ApplyEffects(state)` bunu sunuma uygular. Seviye/gün kararının sahibi progression'dır; presentation gün geçirmez. `SetStage` mevcut diğer sahne/sandboxlarda önceki davranışını korur.
- Kaynak VolumeProfile assetleri değiştirilmedi; çalışma zamanı profil kopyası ve mevcut VisualEffects ayarı kullanılır. Bloom/renk/gren/lens/CA/ayna/sallanma eski efekt sisteminden gelir. Retro taban görünümü tüm günlerde korunur.

## Dosyalar

- Sahne: `Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity`, `day 2.unity`, `day 3.unity`, `day 4.unity`.
- Yeni: `Scripts/Player/BedStartClearance.cs`, `Scripts/Progression/DayEffectProgression.cs`, `Editor/SeatBedLive.cs`, `Editor/DayEffectsLive.cs` ve Unity metaları (tümü `Assets/_Undertow/` altında).
- Değişen runtime: `Scripts/Progression/PrototypeDayProgression.cs`, `DayThreeFlow.cs`; `Scripts/Presentation/Week4/PhasePresentation.cs`; `Scripts/Presentation/RetroCameraLook.cs`.
- Sahne/asset düzenlemeleri açık Editor aracı üzerinden yapıldı. Başka checkout'tan sahne dosyası kopyalanmadı; kaynak model, prefab, Unity/paket sürümleri ve Build Settings değiştirilmedi. Editor araçları yalnız açık istek dosyalarıyla çalışır.

## Doğrulama

- PASS: açık Unity'de runtime/Editor derlemesi ve dört sahne kaydı; eksik script kontrolü; ilk anne/yatak uygulaması `Artifacts/SeatBedLive/Apply.txt`, `Clearance.txt`. Day 1 başlangıcı uygulama öncesi/sonrası aynı.
- PASS: son kamera konumuyla tek Play Mode oturumunda gerçek paket/ayna/gün akışları üzerinden Day 1 → Day 2 → Day 3 → Day 4 → Hospital → Day 1. 1298 kare; `Artifacts/DayEffectsLive/PlayChecks.txt`.
- PASS: profil **asset kimliği ve shake/glitch/mirror katsayıları** sahne geçişlerinde aynı; iki gerçek tüketim tek sayılır; paketi alma/arama etki artırmaz; yeni oyunda önceki seviye 2 sıfırlanır.
- PASS: Day 2 kamera animasyonlu kafanın altında değil; köke göre 1.62m göz hizası ve yatay konum kontrolü. Gerçek CharacterController yataktan çıkar; normal yatak çarpışması geri açılır. Day 2 kamera kesmesinde tek etkin retro dünya çıktısı bulunur; sonraki sahneye yükleme tamamlanır. Day 3 yataktan çıkış/dört arama/F kilidi/ayna/tüketim sırası ve Day 4 merkez başlangıç/QTE başarı yolu/hastane yüklemesi geçti.
- PASS: `VisualEffects=0` gren/renk ayrışması bozulmasını kaldırır; kullanıcı ayarı sonrasında geri yüklenir. Testler boyunca kullanılan runInBackground geçici ayarı geri alındı; ProjectSettings.asset görev farkı bırakılmadı.
- PASS görsel: `Artifacts/DayEffectsLive/Day2_Start_Carried.png`, `Day2_Exit_Camera.png`, `Day4_Start_Carried.png` incelendi. Son çıkış görüntüsünde oyuncu ve açık giriş koridor ortasından görünür. Day1_AfterUse/Day3_AfterUse renderları da üretildi. Açık Unity'de anne oturur pozda gözlendi.
- İlk test Day 1'in eskiden zaten FirstUse profiliyle başladığını yakaladı; serialized başlangıç Normal yapıldı ve yeni oyun reset'i eklendi. Bu başarısız deneme başarı sayılmadı; yukarıdaki sonuç son kod ve kamera konumunundur.
- YAPILAMADI: Foundation ve `python -B -m unittest discover -s Tools/tests -v`; Python kurulu değil, WindowsApps kısayolu Microsoft Store uyarısıyla çıkıyor. Kurulum/paket değişimi yapılmadı.
- YAPILMADI: bağımsız PC build, insan tarafından baştan sona klavye/fare oynama, hedef PC performans ölçümü ve bu görevde QTE başarısızlık finalinin tekrar testi. Otomatik testler gerçek Unity runtime API'lerini kullanır.
- Bilinen ortam bildirimi: Unity ek ışık gölgelerini mevcut atlasa sığdırmak için çözünürlüğü azaltma uyarısı verebiliyor. Pipeline/ışık bütçesi değiştirilmedi; Console tamamen bildirimsiz diye değerlendirilmedi.

## Teslim

- Day 2 açık Editor'de bırakılır. Commit/push yapılmadı; bu değişiklikler için kullanıcıdan commit onayı istenecek. Kullanıcının fizik/katman dosyaları ve Day 2'de görev öncesindeki düzenlemeleri izinsiz stage edilmez. Day 2 ortak diff'i commit onayında ayrıca incelenmelidir.
