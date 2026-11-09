# DAY1-YASIR-02 — İlk gün dolap/çekmece ve pudra paketi

- Sorumlu ve tek sahne düzenleyicisi: Yasir / Codex.
- İnceleyen: Ege.
- Durum: Devam ediyor.
- Branch: `codex/yasir-gün-düzenlemeler`; başlangıç HEAD: `462622caac2095c9b4bcbc4beb95f1ffd73cae40`.
- Kullanıcı branch adını açıkça onayladı; proje kopyası ayrıca Desktop olarak doğrulandı.
- Proje: `C:/Users/yasir/Desktop/Undertow`.
- Kapsam: yalnız `Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity`, bu görevin Editor kurulumu ve görev kaydı.
- Beklenen: dolap/çekmeceler ve iç arama nesneleri kullanılamaz; fiziksel çarpışmaları korunur. Mevcut pudrapaketi modeli çekmecenin üstünde E ile tek kullanımlık tüketim yapar. Mevcut ayna tüketim önkoşulu korunur.
- Ortak runtime sözleşmesi, diğer günler ve ortak prefablar değişmeyecek.

## Başlangıç
Branch açıldığında temizdi. Devam kontrolünde day 1 sahnesinde kullanıcıya ait dört URP ışık bileşeni ve bir kapatılmış InteractionTarget bulundu; korunur. Sahne yedeği `Artifacts/DayOneProps/Before.unity`.

## Yapılanlar
Unity üzerinden kurulum ve Play kontrolü için `DayOneInteractionSetup.cs` hazırlandı; henüz sonuç bekleniyor. Mevcut DrugUseOnInteraction kullanılır; etkileşim kökü ve model ayrılır. Dolap/çekmece kuralları yalnız Day1 yerel koşul listesinden çıkarılır, böylece yeniden etkinleşmez.

## Kontroller
Henüz tamamlanmadı. Unity raporu `Artifacts/DayOneProps/Checks.txt`; görsel `Artifacts/DayOneProps/PowderE.png`.

## Teslim
Commit/push yapılmadı ve yetkisi yok. Sonraki adım: açık Editor'de kurulum, Play doğrulaması ve Foundation/Python kontrolleri.

## Uygulama ve güncel sonuç (2026-11-09)
- Durum: Commit onayı bekliyor.
- Day1 sahnesi açık Unity 6000.3.9f1 üzerinden kaydedildi. Yalnız bu sahne, Editor kurulum/kontrol dosyası ve meta dosyası ile bu görev kaydı değişti.
- 10 dolap/çekmece ve iç arama InteractionTarget bileşeni hem enabled hem available olarak kapatıldı. Day1 yerel koşul listesindeki bu hedeflere ait kurallar çıkarıldı.
- Mevcut pudrapaketi modeli yeni DayOne_PowderInteraction köküne alındı; çekmecenin üstüne yerleştirildi (merkez yaklaşık -19.15, 1.06, -8.55; taban çekmece üstünden 1.5 cm yukarıda). Ayrı BoxCollider ve mevcut DrugUseOnInteraction bağlandı. Önceden görsele eklenmiş InteractionTarget köke taşınan davranışla değiştirilerek hedef çakışması giderildi.
- E-only gösterim açık. Kullanım tek sefer tüketim durumunu kaydedip paketi gizler.
- İlk kurulumdaki Unity null kontrolü sorunu tekrar üretilip dar düzeltmeyle giderildi. İlk Play kontrolünde ayna koşulu beklentisi başarısız oldu: kaynak Day1 sahnesinde PrototypeDayProgression ve GddInteractionConditionsPrototype zaten disabled. Bu görevde o ayar değiştirilmedi; ayna ilerlemesi bu teslimin parçası değildir. Önceki beklenen davranış satırındaki ayna önkoşulu varsayımını bu bulgu düzeltir.

### Doğrulama
- PASS: Unity derlemesi; güncel çalıştırmada compile hatası yok.
- PASS: kurulumda missing script taraması ve paket/çekmece bounds kontrolü.
- PASS: Play kontrolü 61. frame'e ilerledi; dolap/çekmeceler tüketim öncesi ve sonrası E/F ile açılamıyor; oyuncunun gerçek FindTarget ışını pakete erişiyor; tüketim kaydediliyor; paket gizleniyor ve tekrar kullanılamıyor. Rapor: Artifacts/DayOneProps/Checks.txt.
- PASS: PowderE.png görselinde çekmece üzerindeki model ve E istemi görüldü.
- PASS: düzenleme öncesi yedek ile mevcut sahnenin tüm eski collider blokları karşılaştırıldı; değişmedi. Yeni etkileşim köküne tek BoxCollider eklendi.
- Foundation: YAPILAMADI, Python çalıştırılabilir dosyası yok (Microsoft Store alias mesajı).
- python -B -m unittest discover -s Tools/tests -v: YAPILAMADI, aynı eksik Python.
- PC build ve diğer günlerin Play regresyonları: YAPILMADI; değişiklik yalnız Day1 sahnesinde ve Editor aracında.
- Bilinen mevcut uyarı: URP ek ışık gölge atlası çözünürlüğünü azaltıyor; bu görev ışık ayarlarını değiştirmedi.

### Teslim ve devir
Kullanıcının sahnedeki ışık ekleri ve kapattığı çekmece bileşeni korundu. Ortak runtime kodu/prefab, diğer günler ve paketler değişmedi. Commit/push yapılmadı. Sonraki adım kullanıcı commit onayı; sahnede önceden bulunan kullanıcı değişiklikleri commit kapsamına ayrıca açıkça belirtilmeli. Görev için commit yetkisi henüz yok.
- Ek statik kontrol: 152 mevcut collider bloğu aynı; tüm Assets meta taramasında yinelenen GUID grubu 0.
- git diff --check: Unity'nin serialize ettiği boş m_Name/description alanlarında 7 trailing-whitespace bildirimi var; bunların dördü başlangıçtaki kullanıcı ışık bileşenlerine ait. Unity formatını yeniden yazmak için sahneye elle müdahale edilmedi.

## Ayna hata takibi — aynı görevin devamı, 2026-11-09
Kullanıcı Day1 aynasının parladığı halde çalışmadığını bildirdi. Aynı codex/yasir-gün-düzenlemeler branch'inde hata tekrar üretildi ve düzeltildi; önceki "ayna ilerlemesi bu teslimin parçası değildir" sınırı bu kullanıcı talebiyle güncellendi.

- Kök neden: PrototypeDayProgression.enabled=false ve GddInteractionConditionsPrototype.enabled=false. Ayna available=true kaldığından halo görünüyor; gerçek FindTarget aynayı buluyor ve home.mirror/Used olayı çıkıyor, ancak dinleyen koşul sistemi kapalı olduğu için tepki/fade olmuyor.
- İlk Play kanıtı: Artifacts/DayOneProps/MirrorBeforeFix.txt; doğrudan etkileşim true, bir Used sinyali, sonuç gün 1.
- Dar düzeltme: yalnız Day1 sahnesinde bu iki bileşen etkinleştirildi; ayna başlangıçta available=false olarak kaydedildi. Mevcut tüketim ve oda alanı önkoşulu, mevcut fade coroutine'i kullanılır. Runtime script/prefab değişmedi.
- Yeni Editor kontrolü: Assets/_Undertow/Editor/DayOneMirrorChecks.cs ve Unity'nin ürettiği .meta. Açık Editor'de açık istek dosyasıyla çalışır; normal açılışta çalışmaz. Düzenleme öncesi sahne kopyası Artifacts/DayOneProps/BeforeMirrorFix.unity.
- PASS Play: başlangıçta tüketim yokken ayna kullanılamıyor; pudra tüketiliyor; yatak odasında koşul yenilendikten sonra görünür ayna yüzeyine 1.22m ışın gerçek home.mirror hedefine ulaşıyor; tek Used sinyaliyle fade başlıyor; gün sayısı tam bir kez 2 oluyor, yinelenen ayna etkileşimi reddediliyor; dolap ve çekmece hedefleri kapalı kalıyor. Güncel rapor MirrorCheck.txt, 140 frame; görsel MirrorAim.png.
- Mevcut eksik açıkça doğrulandı: GddInteractionConditionsPrototype yalnız aynı sahnede gün sayısını ilerletir. Day2 sahnesini yüklemez. Bu hata düzeltmesi sahne yükleme akışı eklemez; kullanıcıya bildirildi.
- Önceki 61-frame paket testi ayna düzeltmesinden öncedir; güncel 140-frame test paket tüketimini, ayna akışını ve dolap/çekmece regresyonunu birlikte tekrar doğrular.
- Commit/push yok. Commit onayı beklenecek; mevcut kullanıcı sahne değişiklikleri korunuyor.
- Son Foundation ve unittest denemeleri ayna düzeltmesinden sonra da Python yokluğu nedeniyle çalıştırılamadı. Build yapılmadı.
- Test sırasında oluşan runInBackground ayarı başlangıçtaki 0 değerine geri alındı; ProjectSettings'te görev farkı bırakılmadı. Kontrol aracı arka plan çalışmasını artık yalnız Play Mode içinde açar.
- Ayna düzeltmesi öncesi/sonrası sahne karşılaştırması tam üç alan farkını doğruladı: ayna available ve iki enabled bayrağı. Collider/ışık/model değişmedi.

## Day1 -> Day2 sahne bağlantısı — kullanıcı devam talebi, 2026-11-09
Kullanıcı "day 2 i bağla" dedi. Aynı görev ve branch'te kapsam mevcut ayna fade'inden gerçek Day2 sahnesini yüklemeye genişletildi.

- GddInteractionConditionsPrototype.Rule için isteğe bağlı nextScenePath eklendi. Alan boşsa önceki aynı sahnede gün sayısını ilerletme davranışı korunur; bu ortak sözleşme değişikliği Ege incelemesi için burada kayıtlıdır.
- Hedef belirtilmişse yüklenebilirliği geçişten önce doğrulanır. Ayna kullanımından sonra fade alpha=1 ve siyah bekleme tamamlanır; menü duraklatması bitmeden yükleme yapılmaz; ardından Single modda asenkron sahne yüklenir.
- Day1 ayna kuralı `Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity` hedefine bağlandı. Day1 ve Day2 sahneleri EditorBuildSettings listesine etkin olarak eklendi; eski sıra korunur. Bu ayar PC build'de de yükleme için gereklidir.
- Değişen ek dosyalar: Scripts/Progression/GddInteractionConditionsPrototype.cs, ProjectSettings/EditorBuildSettings.asset. Day2 sahnesinin kendisi değiştirilmedi.
- DayOneMirrorChecks artık bağlantıyı Unity üzerinden kurup gerçek geçiş kontrolünü çalıştırır; geçici istek dosyası yoksa otomatik çalışmaz.

### Güncel test kanıtı
PASS Play, Artifacts/DayOneProps/DayOneToTwo.txt, 403 frame:
1. Hedef alanı yalnız runtime'da boş bırakıldığında eski aynı-sahne davranışı gün sayısını 2 yapıyor ve sahne yüklemiyor; dolap/çekmeceler kapalı.
2. Day1 yeniden yüklenip gerçek kayıtlı hedefle pudra -> ayna akışı çalışıyor. Tüketimden önce ayna kapalı; aynaya ışın ulaşıyor; tekrarlı kullanım ikinci geçiş üretmiyor.
3. Tam siyah ekranda pause sırasında 0.5 saniye beklenmesine rağmen sahne yüklenmiyor.
4. Resume sonrası alpha=1'den yalnız bir Day2 yüklemesi oluyor. DayTwoFlow etkin, kamera referansı geçerli; uyanış tamamlanıp Mirror adımında oyuncu FPS kontrolü ve ayna kullanılabilir oluyor.

Önceki "Day2 yükleme bağlantısı yok" eksikliği bu uygulamayla giderildi. Test, açık Unity 6000.3.9f1 Editor'de yapıldı; ikinci Unity/batch açılmadı. PC build henüz yapılmadı. Commit ve push yapılmadı; kullanıcı commit onayı beklenecek.
- Bu bağlantıdan sonraki Foundation ve unittest denemeleri: YAPILAMADI; Python bulunamadı. Ortak C# dosyasında diff --check geçti. ProjectSettings.asset farkı yok; build ayarında yalnız Day1/Day2 etkin girdileri eklendi.
