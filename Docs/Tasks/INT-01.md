# INT-01 — Ege, 3. hafta sessiz etkileşim prototipi

- Sorumlu ve sahne düzenleyicisi: Ege (@egedemmir). İnceleyen: Yasir (@YasirTR).
- Branch: `codex/ege-interaction-foundation`; başlangıç HEAD: `86727209ffcb746b1f57c9c45a02a9f184f7182b`.
- Yetki: Kullanıcı branch önerisini kabul etti; modeller gelene kadar uygulama istedi. Ses/müzik açıkça kapsam dışında.
- Kaynak: GDD kapıyı kilitleme, mücevheri alma, çekmece/dolap arama, fotoğraf/okul belgeleri; yeni 3. hafta iş planı; H10/H11 bağlantı hazırlığı.
- Durum: Prototip uygulandı; otomatik kontroller geçti, elle oynanış kontrolü bekliyor; kullanıcı commit ve GitHub gönderimini onayladı.
- Yeni sahne: `Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity`.
- Önceki GddBlockout ve Yasir sahnesi değiştirilmedi. Yeni sahne, mevcut layout'un etkileşim çalışması için kopyasıdır; iki sahneyi birlikte yüklemeyin.
- Değişiklik alanı: Scripts/Interaction, iki Editor aracı, yeni Ege sahnesi/metaları, bu görev kaydı ve sözleşme bağlantısı.

## Açılış ve kullanım

Unity 6000.3.9f1'de yeni sahneyi açıp Play'e basın. WASD/fare ile hareket; E etkileşim; oda kapısı kapalıyken F kilitle/kilidi aç; Esc fareyi bırakır, sol tıklama tekrar yakalar. R mevcut blockout davranışı gereği sadece oyuncuyu başlangıca taşır; eşyaları sıfırlamaz. Tam sıfırlama için Play'i durdurup yeniden başlatın.

- Giriş ve oda kapısı açılır/kapanır. Oda kapısı kilitlenebilir; açıkken kilitlenmez.
- Üç çekmece ve iki dolap kapağı açılır/kapanır. Hareket sürerken tekrar basma kabul edilmez. Oyuncu kapsülü hareket yolundaysa hareket durur; oyuncu çekilip yeniden E'ye basabilir.
- Fotoğraf, okul başarı belgesi ve arama noktaları ilgili bölme tamamen açıldıktan sonra incelenebilir.
- Mücevher bir kez alınabilir; görseli/collider'ı kapanır. Toz izi için mevcut anchor korunur; decal henüz üretilmez.
- 2,2 m bakış mesafesi, ilk katı collider ile görüş engeli, hedefe hafif renk vurgusu. Kullanıcının revizyonuyla alt eylem şeridi kaldırıldı: bakılan nesnenin collider merkezini takip eden kare E göstergesi, kilit uygunken yanında F görünür. Kullanılamayan E sönük gösterilir. İnceleme/sonuç metinleri altta kalır. Gösterge yalnız menzildeki hedefte görünür; kamera arkasındaki veya ekran dışındaki merkezlerde gizlenir.
- Giriş ve arama alanında bir kez gösterilen bilgilendirme. `ResetVisit()` ile tekrar gösterilebilir; sahne yeniden yüklenince sıfırlanır.
- Model gelince `Visual` değişir; etkileşim kökü, collider, stableId, pivot ve bağlantılar korunur. Hareket eden objelerin altına sabit çevre geometrisi taşınmaz.

## GDD pacing ve Yasir bağlantısı

Bu bir etkileşim test sahnesidir; otomatik gün/görev simülasyonu yoktur. Test kolaylığı için kapı, çekmece, dolap ve mücevher kullanılabilir durumdadır. Nihai akışa entegrasyonda Yasir aşağıdaki koşulları kendi progression sisteminden uygular:

1. Evre 1: oda kapısının kilitlenmesi `Locked` olayını üretir. Kullanım/blackout/ayna koşulunu progression yönetir.
2. Evre 2: mücevher `SetAvailable(true)` ile hırsızlık görevi sırasında açılır. `Collected` görev sistemine bildirilir; anneye görünme sonucu NPC/görev kapsamındadır.
3. Evre 3: arama noktaları görev sırasında açılır. İnceleme olayları görev yöneticisinde tekilleştirilir. Madde/kalıntı bulma kararı D13 açık olduğundan arama otomatik başarı veya madde üretmez.
4. Yatak ve ayna `Action` bağlantıları vardır; varsayılan kapalıdır. Yasir yalnız geçerli görev sırasında açar. `Used` kendi başına gün değiştirmez, sahne yüklemez veya final başlatmaz.

### Gerçek C# bağlantısı

`InteractionTarget.completed` bir `UnityEvent<string,string>`: ilk parametre stableId, ikinci parametre eylem. Inspector veya `AddListener` ile bağlanır; kodla abone olan taraf `RemoveListener` ile kendi yaşam döngüsünde ayrılır. Global statik olay deposu yoktur.

| Kimlik | Eylemler / anlam |
|---|---|
| home.entrance | Opened, Closed |
| home.bedroom.door | Opened, Closed, Locked, Unlocked |
| home.drawer.0 / .1 / .2 | Opened, Closed |
| home.search.0 / .1 / .2 | Inspected; fotoğraf / belge / arama |
| home.wardrobe.0 / .1 | Opened, Closed |
| home.wardrobe.search.0 / .1 | Inspected |
| home.jewelry | Collected; tek yerel toplama |
| home.bed / home.mirror | Used; varsayılan görev kapısı kapalı |
| home.entry.info / home.search.info | InformationArea.entered: Entered |

Kapı/çekmece Opened/Closed ancak hareket tamamlandığında yayınlanır. Engellenen hareket tamamlanma olayı üretmez. Inspect/Used her başarılı kullanıcı eyleminde yayınlanabilir; görev tamamlanmasını tekilleştirmek progression sorumluluğudur.

- `SetAvailable(bool)`: görev koşulu. `unavailableMessage`: oyuncuya gösterilecek kısa gerekçe.
- `SetLocked(bool)`: yalnız kapalı ve hareketsiz kapıda; görevden kilit durumu yükleme. Olay üretmez.
- `RestoreCollected(bool)`: progression/kayıt durumunu sunuma uygulama; olay üretmez. Disk kayıt sistemi eklenmedi.
- `requiredContainer`: içerik etkileşimi için tamamen açık olması gereken bölme.
- `dustAnchor`: 4. haftadaki toz/decal bağlantısı.

## Kapsam sınırı

Ses, müzik, envanter menüsü, final arayüz tasarımı, gün geçişi, NPC konuşma/animasyonu, gerçek ayna, QTE ve fiziksel eşya dökme bu görevde uygulanmadı. Üçüncü hafta metinleri kısa geçici içeriktir. Fotoğraf/belgeyi kenara atma ve dökülme fiziği yeni plandaki 4. hafta fizik işine aittir. Mevcut sandbox atmosferi korunur; yeni efekt eklenmedi. Sahne build başlangıcı yapılmadı.

## Kontroller

- İzole Unity projesi: `Artifacts/BlockoutValidation`; açık kullanıcı editörüne ikinci editör bağlanmadı. İlk başlatma girişimi proje açık olduğu için çıkış 1 verdi; işlem orada durdurulup izole kopyaya geçildi.
- Unity derleme + sahne ID/referans kontrolü: başarılı (15 etkileşim hedefi).
- Edit Mode ve Play Mode otomatik kontrolleri: kilit, aç/kapat, hızlı tekrar, tek tamamlanma/toplama olayı, kapalı bölme ve görev koşulu, duvar/mesafe, toplama/geri yükleme, oyuncu engeli başarılı. Üç çekmece ve iki dolabın içeriğine 1,65 m göz hizasından raycast erişimi de doğrulandı. Dolap gövdesinin arka yüzü ve kapakların dışa açılma yönü bu kontrolde düzeltildi.
- Son kanıt: `Artifacts/InteractionChecks.log` içinde INTERACTION_EDIT_CHECKS_PASS; `Artifacts/InteractionPlay.log` içinde INTERACTION_PLAY_CHECKS_PASS. Teslim edilen sahne ile test edilen sahnenin SHA256 değeri aynı: `C39015126A74FBFD86F0879E2CB006D235CA6254040C6949F404943CE0D247D7`. Üç yeni runtime script GUID referansı doğrulandı.
- Unity SearchDatabase editör indeksinde mevcut ArgumentOutOfRangeException tekrar görüldü; test kodu tamamlandı. Bu nedenle Console tamamen hatasız diye raporlanmaz.
- Foundation kontrolü ve 13 regresyon: başarılı. İlk regresyon çalıştırması sandbox geçici klasör erişiminden başarısız oldu; test geçici kökü proje içindeki `Artifacts/FoundationTestTemp` yapılarak 13/13 geçti.
- Elle klavye/fare oynanışı, görsel HUD değerlendirmesi, trigger alanlarının yürüyerek denenmesi ve PC build: henüz yapılmadı.
- Nesne üzerinde E/F revizyonu: Unity derlemesi ve mevcut Play Mode regresyonları `Artifacts/InteractionObjectKeysPlay.log` içinde INTERACTION_PLAY_CHECKS_PASS ile geçti; Foundation ve 13 regresyon yeniden başarılı. Headless test kare göstergenin görsel yerleşimini doğrulamaz; görsel kontrol hâlâ bekliyor. Mevcut SearchDatabase hatası bu koşuda da var.
- Hedefleme/etiket revizyonu: merkez rayı hedef bulamazsa 18 cm yarıçap ve en fazla 12 derece toleransla görünür nesne aranır. Adaya ayrıca görüş rayı atılır; 2,2 m mesafe ve duvar engeli korunur. Hedef seçimi kamera Update işleminden sonra LateUpdate'te yapılır; gösterge ile E aynı hedefi kullanır. Kare E'nin yanında “Etkileşim”, alt satırdaki F'nin yanında duruma göre “Kilitle / Kilidi aç” görünür. `Artifacts/InteractionAimAssistPlay.log`: küçük mücevheri merkezden kaçırarak seçme, aynı durumda duvarla engelleme ve mevcut regresyonlar başarılı (INTERACTION_PLAY_CHECKS_PASS). Foundation ve 13 regresyon başarılı; görsel/elle oynanış kontrolü bekliyor, mevcut SearchDatabase hatası tekrarlandı.
- Tekrar çalıştırma: ayrı Unity kopyasında `-executeMethod Undertow.EditorTools.InteractionChecks.Run -quit`; Play kontrolünde `-executeMethod Undertow.EditorTools.InteractionChecks.StartPlay` (`-quit` verilmez, test çıkış yapar).

## Başlangıçtaki kullanıcı değişiklikleri ve devir

Mobile_RPAsset.asset değişikliği, .idea/, Yasir sandbox sahnesi/metaları ve SceneTemplateSettings.json önceden vardı; bu göreve dahil edilmedi. Kullanıcı bu görev için commit ve GitHub gönderimini onayladı; teslim commit geçmişi ve origin branch üzerinden doğrulanır. Sonraki AI mevcut diff'i yeniden okumalı; test sahnesi üreticisini mevcut sahnenin üstüne çalıştırmamalı. `BuildInteractionBlockout.Build` yalnız ilk oluşturma içindir ve mevcut dosyada durur. Normal geliştirme yeni sahnede yapılır.

Sonraki adım: kullanıcı yeni sahnede elle oynanışı kontrol edebilir. Kullanıcının “githubdan commit at” talimatıyla commit/push yetkisi alındı; main birleştirme yetkisi verilmedi. Görev ve gün akışı bağlanırken Yasir önce bu kayıttaki API/kimlik tablosunu okumalıdır.
