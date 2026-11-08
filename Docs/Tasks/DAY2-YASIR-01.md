# DAY2-YASIR-01 — Yasir 2. gün oynanış akışı

- Sorumlu Yasir; inceleyen Ege. Branch `codex/gunler`, başlangıç HEAD `5e60c7d`. Kullanıcı yeni branch için günler adını açıkça istedi; mevcut çalışma ağacı korunarak açıldı.
- Hedef ve tek sahne düzenleyicisi: Codex/Yasir, `Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity`. Kullanıcının mevcut sahnesi üzerinden çalışılır; başka eski sahneden yeniden üretilmez.
- Başlangıçta day 1/day 2 ve Week4_Effects 1 ışık varlıkları untracked; PlayerLocomotion, Phase01 ve Ege Week4_Effects kullanıcı değişiklikleri mevcut. Bu görevde ilgisiz sahne/animasyonlara dokunulmaz.
- Kaynak GDD sayfa 7: yatakta uyanma; yavaşlatılmış ilk gün müziği; ayna/solgun yüz/bozulma; soluk salon/kahvaltı ve ayakta annenin baş takibi; mücevheri alma ve temiz toz izi; anneye görünmeden çıkış ve kapının kapanması.
- Kullanıcı yakalanma/ceza olmayacağını onayladı; yalnız baş takibi var.
- İlk incelemede Week4 sunum, PlanarMirror, PickupDustTrace ve InteractionTarget bileşenleri bulundu. Bunlar progression akışına bağlanacak; ortak etkileşim API'si değiştirilmeyecek.
- Durum: Sahne/kod uygulandı, Unity Play akış kontrolü geçti. Müzik klibi ve özgün morluk dokusu içerik eksikleri aşağıda kayıtlı. Commit/push yapılmadı.

## Onaylanan çıkış tasarımı

Kullanıcı yakalanma/ceza olmayacağını, mücevheri alıp çıkınca günün biteceğini belirtti. Kapıyla etkileşimde yalnız kamera dışarıdaki sinematik kameraya geçer; BlockoutFirstPerson, CharacterController ve PlayerInteractor açık kalır. Çıkış hareketini kullanıcı yapar. Eşik dışına çıktıktan sonra kapı kapanır, kararma sonrası dayFinished olayı bir kez bildirilir; üçüncü gün sahnesi henüz tanımlı olmadığı için başka sahne otomatik yüklenmez.

İlk gün müziği için projede AudioClip yok; mevcut Music AudioSource referansı ve 0.75 pitch bağlantısı hazırlanır, klip atanması gerekir. Yeni HUD font/kaynak paketi eklenmez; kullanıcının son isteğiyle görev metinleri ekrana yazılmaz; etkileşim için yalnız E kutucuğu gösterilir. Mevcut Week4 ayna/yoksunluk ve mücevher toz izi kullanılır. Anneye ait mevcut görsel sahne içinde ayakta konumlandırılır ve yalnız baş takibi eklenir.

## Yalnız ışık ve E tercihi

- DayTwoFlow görev yazılarını artık ShowMessage ile basmaz. PlayerInteractor.onlyInteractionKey sahnede true: açıklama, etkileşim etiketi, F etiketi ve nişangâh noktası çizilmez; kullanılabilir hedef üzerinde yalnız E kutucuğu çizilir. Bu seçenek diğer sahnelerde varsayılan false, önceki HUD davranışı korunur.
- Ayna, kahvaltı, mücevher ve çıkış için dört sıcak ışık grubu görev durumuyla sırayla açılır. Önceki Phase01 ışık rotaları bu day 2 sahnesinde kapatılır; diğer sahneler değiştirilmez.
- Ortak API eklemesi (Ege incelemesine): PlayerInteractor'a yalnız UI çizimini etkileyen, varsayılan kapalı onlyInteractionKey bool alanı eklendi. Giriş/etkileşim/menzil API'si değişmedi.
- Önceki Play kontrolü: görev sırası, erken çıkış engeli, tek toplama/toz izi, FPS açıkken kamera değişimi, dışarı çıkmadan günün bitmemesi, kapı kapanışı ve tek gün bitiş olayı geçti (603 kare). Yeni UI/ışık düzeninden sonraki kontrol henüz bekleniyor.

## Son uygulama ve kontrol

- `day 2` sahnesi Unity içinde düzenlendi ve kaydedildi. Mevcut sahne üzerinden çalışıldı; başka sahneyle değiştirilmedi. Gün 2'ye ait Week4 debug kısayolları kapatıldı, yoksunluk sunumu başlangıç aşaması olarak ayarlandı.
- Önceki sahnede kapalı gelen FPS bileşeni açıldı. Çıkış kamerası başlangıçta kapalı; kapı açılmaya başladığında yalnız iki Camera.enabled değeri değişir. Oyuncunun hareket/kamera bakış/etkileşim bileşenleri açık kalır. Erken çıkışta devam eden kalkış animasyonu varsa avatar locomotion idle durumuna döner; kullanıcı animasyon controller dosyası değiştirilmez.
- Son ışık/E-only Play kontrolü PASS (573 kare): yalnız E HUD ayarı, ayna/kahvaltı/mücevher/çıkış ışık sırası, görev önkoşulları, tek mücevher ve toz izi, FPS açıkken kamera geçişi, oyuncu çıkmadan bitmeme, kapı kapanışı ve bir kez dayFinished olayı.
- PASS: Son kamera poz iyileştirmesinden sonraki Play kontrolü de geçti (662 kare); sinematik görüntüde avatar ayakta ve HUD metinsiz olarak doğrulandı. Sinematik görüntü `Artifacts/DayTwoExitCamera.png`, metin raporu `Artifacts/DayTwoPlayChecks.txt` (Git'e eklenmez).
- Foundation ve Python unittest yeniden çalıştırıldı: Python bulunamadığı için testler başlayamadı. Unity Play testi bunlardan bağımsız çalıştı. PC build ve baştan sona klavyeyle manuel yürüyüş yapılmadı.
- Eksik içerik: Müzik AudioClip bulunmuyor; Music kaynağına ilk gün müziği atanmalı. 0.75 pitch bağlantısı hazır. Ayrı solgun/göz altı morluğu dokusu bulunmadığından mevcut Withdrawal profilinin soluk renk/ayna bozulması kullanıldı.
- Sahne yeni/untracked ve kullanıcının yeni PlayerLocomotion 1/Week4 Effects aydınlatma varlıklarına referans içeriyor. Commit sırasında yalnız bu göreve ait dosyalar ve açık onaylı bağımlılıklar stage edilmeli; mevcut kullanıcı değişiklikleri otomatik dahil edilmemeli.
- Commit/push yapılmadı.

## Teslim dosyaları

- Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity ve meta (kullanıcının mevcut sahnesi).
- Scripts/Progression/DayTwoFlow.cs, Scripts/NPC/MotherDayTwoLook.cs ve metaları.
- Editor/DayTwoSceneSetup.cs, Editor/DayTwoPlayChecks.cs ve metaları.
- Scripts/Interaction/PlayerInteractor.cs (yalnız opsiyonel E-only UI çizimi).
- Docs/Tasks/DAY2-YASIR-01.md.
- Test fixture son koşuda bitince Play Mode'dan çıktı; açık day 2 sahnesi korunur. Kontrol raporları/ekran görüntüsü Artifacts altında ignore edilir.

## Güncel karar — çıkış otomatik

Kullanıcı son tercihini değiştirdi: kapı etkileşiminden sonraki çıkış hareketini karakter kendisi yapacak. Önceki kamera-only/oyuncu yürüyüşü kararı bu son bölüm için geçersizdir. Gün içindeki kontrol değişmez; sadece çıkış sekansında FPS hareket bileşeni geçici devralınır, CharacterController açık kalır. Karakter kapının iç yaklaşım noktasından dış eşiğe collision-aware Move ile yürür; IsWalking animasyonu kullanılır. Kapı oyuncuyu tamamen geçtikten sonra kapanır ve gün bir kez biter. Pause sekansı da durdurur. Flow devre dışı kalırsa önceki FPS/kamera/cursor durumu geri yüklenir.

Önceki 662 karelik test sonucu manuel çıkış revizyonuna aittir; bu yeni hareket kodunun testi henüz bekleniyor.
- İlk otomatik çıkış testinde gün içi kontrolün kapalı geldiği yeniden üretildi: kullanıcı sahnesinin FPS başlangıcı false idi ve eski kalkış animasyonuna bağlı kalıyordu. Dar düzeltme: DayTwoFlow uyanma sonunda avatarı locomotion durumuna getirir ve FPS'i açar; yalnız çıkış sekansında devralır. Animator asset'i değiştirilmedi. Yeni test sonucu bekleniyor.

## Son geçerli karar — kamera içeride, kontrol oyuncuda

Kullanıcı otomatik çıkışı istemediğini belirtti: kamera evin içinde kapıyı gören noktaya alınacak, hareket yine oyuncuda kalacak. Önceki otomatik yürüme revizyonu geri alındı. WalkOut/otomatik CharacterController.Move ve FPS devralma kodu kaldırıldı. Kamera eşiğin iç tarafında, kapıya bakar. Uyanma sonunda normal kontrol açılır; çıkışta yalnız Camera.enabled değerleri değişir. Oyuncu dışarı geçince kapı kapanır ve gün biter. E-only HUD ve ışık sırası korunur. Bu son revizyonun Play kontrolü henüz bekleniyor.

### Son geçerli revizyon doğrulaması

- PASS: Kamera evin içinde kaydedildi (`UNDERTOW_DAY_TWO_INSIDE_CAMERA_SAVED`). Kapı açılışını ve dışarı yönünü içeriden görür. Render edilen `Artifacts/DayTwoExitCamera.png` görsel olarak incelendi.
- PASS: Son Play kontrolü 588 karede tamamlandı: E-only HUD, sırayla görev ışıkları, görev önkoşulları, tek toplama/toz izi, kameranın eşiğin iç tarafında olması, FPS/etkileşim/CharacterController açık kalması, otomatik oyuncu hareketi olmaması, oyuncunun çıkışını bekleme, kapı kapandıktan sonra bir gün bitiş olayı.
- Otomatik yürüyüş kodu ve FPS'i kapatan kod kaldırıldı. Güncel DayTwoFlow yalnız Camera.enabled değiştirir; uyanma sonunda kapalı gelen kontrolü açar. Bu paragraf önceki otomatik çıkış denemesinin yerine geçen güncel davranıştır.
- Son Foundation ve Python unittest denemeleri Python bulunmadığı için çalışamadı. Son dar diff kontrolü temiz. Son Play koşusu bittiğinde Editor Play Mode'dan çıktı.
- Commit/push yapılmadı.

## Fade sonrası day 3 geçişi

Kullanıcı fadeout bitince Yasir/day 3 sahnesinin yüklenmesini istedi. Bu sahne kullanıcı tarafından oluşturulmuş ve proje genelindeki son taramada bulundu; eski Phase03_Search kullanılmaz. DayTwoFlow.nextScenePath bu sahneye atanır, yalnız bu hedef Build Settings'te etkinleştirilir; mevcut sahne sırası korunur. Fade alpha=1 olduktan sonra bir kare gösterilir, pause varsa beklenir, dayFinished bir kez bildirilir ve LoadSceneAsync(Single) bir kez başlar. Kamera içeride/oyuncu kontrolü/E-only tercihi aynen korunur. Hedef sahnenin içeriği bu görevde değiştirilmez. Önceki Play sonucu son yükleme kodundan önceye aittir; güncel uçtan uca geçiş testi bekleniyor.

### Day 3 yükleme sonucu

- PASS: Son Unity Play kontrolü 544 karede tamamlandı. Kapı kapanışı, siyaha ulaşmış fade (alpha>=0.999), tek dayFinished bildirimi ve SceneManager.sceneLoaded ile gerçekten Yasir/day 3 sahnesinin bir kez yüklendiği doğrulandı.
- PASS: İç kamera, oyuncu kontrolü, otomatik hareket olmaması, E-only HUD, görev/ışık sırası ve tek toplama/toz izi kontrolleri aynı koşuda tekrar geçti.
- `day 2` nextScenePath kaydedildi; ProjectSettings/EditorBuildSettings.asset içinde yalnız kullanıcıya ait day 3 hedefi etkin olarak eklendi. Mevcut sıralama/menü sahnesi değişmedi. Yeni hedef sahnenin kendi içeriğine müdahale edilmedi.
- Foundation ve Python unittest denendi: Python bulunamadığından çalışamadı. Göreve ait mevcut tracked dosyalar için git diff --check temiz. Geçici istek dosyaları tüketildi; Play kontrolü bitince Edit Mode'a dönüldü.
- Commit/push yapılmadı. Day 3 sahnesi kullanıcı tarafından yeni oluşturulduğu için geçişin başka bilgisayarda çalışması, onaylı commit'e day 3 ve gerekli kullanıcı varlıklarının dahil edilmesine bağlıdır.
