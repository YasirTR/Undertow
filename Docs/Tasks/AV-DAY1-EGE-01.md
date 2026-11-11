# AV-DAY1-EGE-01 — Day 1 yürüyüş sesi, retro kamera ve rota

- Sorumlu: Ege. Branch: codex/ege-day1-audio-camera-route. Temel: 23c06d2.
- Sahne sahipliği: yalnız Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity; ev, yerleşim, collider ve görev kodları kapsam dışı.

## Uygulama
- Kullanıcının walk.mp3 kaydı Audio/Day1 altında (4.056 saniye, stereo). WalkingAudio gerçek yatay yer değiştirme ve grounded durumuna göre döngüyü açar; durma, pause, menü ve disable sırasında durdurur. Ses seviyesi mevcut Effects, genel seviye Master ayarını kullanır.
- RetroCameraLook yalnız oyuncu kamerasına bağlı. Kamera görüntüsü çalışma anında RenderTexture ve düşük sıralı, raycast almayan bir overlay RawImage üzerinden gösterilir. Menü/HUD ayrı ve okunur kalır; diğer kameralar/pipeline assetleri değiştirilmez.
- Hafif PS1 hissi: 480 satırlık örnekleme, %65 karışım, hafif renk basamaklama. Bu bir PS1 donanım emülasyonu değildir. Mevcut evre profilleri ve hikaye geçişleri korunur.
- TV paraziti: 18–35 saniyede bir yaklaşık 0.22 saniyelik yatay satır kayması, sınırlı renk ayrışması ve ince parazit. Sahne değiştirmez. Inspector'dan süre/aralık ayarlanabilir.
- Mevcut VisualEffects ayarı sıfır olduğunda yeni piksel/parazit efektleri kapanır. Pause sırasında parazit gösterilmez ve sayaç durur. Disable sırasında kamera hedefi geri yüklenir; üretilen kaynaklar temizlenir.
- Day 1 Phase01_DealerVisibleRoute: 24 katmanlı sis şeridi yerine tek katman, 11 cm genişlik, kesikli ve sabit renkli zemin işaretleri; yol/zemin yüzeyinin yaklaşık 2.5 cm üzerinde. Yardımcı rota ışıkları 0.25 yoğunluk/2 m menzil. Rota noktalarının X/Z konumu ve görevi değişmedi.
- VisibleLightRoute.crispGroundLine varsayılan false: diğer sahnelerin eski görünümü korunur. Day 1 ayrı Day1CrispRoute.mat kullanır; ortak eski materyal değişmez.

## Doğrulama ve sınırlar
- İzole Unity 6000.3.9f1 test projesinde derleme ve Play Mode: ses dosyası yükleme, idle sessizlik, gerçek CharacterController hareketinde ses başlangıcı, pause'da ses kesilmesi, kamera hedefi, burst, comfort=0 ve kamera cleanup kontrolleri.
- Yerel kanıtlar: Artifacts/BlockoutValidation/Artifacts/Day1AudioLook; test yardımcıları yalnız izole kopyada.
- Editör SearchDatabase indeksinde daha önce de görülen ArgumentOutOfRangeException test logunda mevcut; oyun kodu stack'i değil. Console bütünüyle hatasız sayılmadı.
- Kulakla ses döngüsü/miks kontrolü, tam hikaye, PC build, FPS/VRAM ölçümü yapılmadı. Tam çözünürlük ara RenderTexture bellek maliyeti getirir.
- Sonuçlar teslim öncesi aşağıya eklenir. Commit/push yapılmadı.


- PASS: son runtime kaynaklarında Play Mode testleri ve kamera disable/re-enable kontrolü. Son rota yüksekliği değişiminden sonra Edit Mode render kontrolü yapıldı; son yükseklikler için Play Mode tekrar edilmedi.
- PASS: rota shaderı destekleniyor; tek katmanlı rota 112 vertex; Route.png ile yol üstünde kesintisiz güzergah görsel kontrolü.
- PASS: Foundation ve 13 test; shader/C# derleme hatası yok. Asıl sahne dosyasının eşzamanlı değişmediği SHA-256 ile doğrulanarak aktarım yapıldı.

## Kamera/kapı/yürüme düzeltmesi — kullanıcı geri bildirimi
- Ekrana doğrudan render yapan kamera kalmadığı için Unity Game View “No cameras rendering” yazıyordu. RetroCameraLook artık cullingMask=0 olan bir display kamerasını çıktı Canvas'ıyla oluşturur ve temizler. Efektli dünya yine ayrı RenderTexture'da; UI etkilenmez.
- Parazit: satır kayması ve renk ayrışması güçlendirildi, süre Day 1'de 0.28 saniye; aralık ve VisualEffects=0 davranışı korunur.
- Üç ev kapısının kanat merkezi korundu; kanat genişliği kasaya pay bırakacak şekilde ayarlandı, görselin collider'dan kayması giderildi; sabit kasa parçaları eklendi. Hepsi 90 derece içeri açılır. Bedroom'daki 180 derecelik dönüş kaldırıldı. InteractionTarget davranışı/kimlikleri/lock olayı değiştirilmedi.
- House_base modelinde hareketli giriş kapısının arkasında kalan sabit yüzey için yalnız Day 1'e bağlı Day1HouseEntrance.asset üretildi. Orijinal FBX ve ortak house prefabı değiştirilmedi. UV/normal/tangent/submesh bilgisi korunarak giriş açıklığı kesildi.
- BlockoutFirstPerson yürüyüş parametresini giriş tuşundan değil gerçek yatay yer değiştirmeden belirler; kontrol/odak kaybı ve disable durumunda bayrak temizlenir.
- Day1PlayerLocomotion.controller oyuncuya özel kopyadır: IsWalking geçişlerinde exit-time kaldırıldı, 0.12 saniye geçiş. NPC'lerin ortak controller'ı değiştirilmedi. Get/GettingUp olayları korundu.
- PASS: izole Unity derleme ve Play Mode — üç kapı 90 derece açılıyor, kapalı pozuna dönüyor; IsWalking disable'da temizleniyor; aktif, targetTexture=null Display 1 kamerası var. Ses/comfort/burst/disable-reenable regresyonu geçti.
- PASS: dışarıdan kapalı/açık giriş ve içeriden açık kapı renderları incelendi. Kanıt: Artifacts/DoorCameraFix ve Artifacts/Day1AudioLook (izole test projesi altında).
- Sınır: tam hikaye, kapı aralığında karakterle tüm çarpışma senaryoları ve PC build/performance denenmedi. Editör SearchDatabase indeks hatası oyun kodundan bağımsız olarak kayıtlarda devam ediyor.

## Kapalı kapı kenar açıklığı düzeltmesi
- Önceki daraltma kapı kanadını 1.089 m bırakırken kasa açıklığı 1.20 m idi; iki tarafta yaklaşık 5.55 cm boşluk oluştu.
- Üç kanat gerçek renderer sınırları kasa uzayında ölçülerek 1.194 m genişliğe getirildi; yan/üst boşluk 3 mm, alt boşluk 8 mm. Menteşe yönü ve merkez hizası korunur.
- Kasa arkasına üç sabit kapı dayama çıtası eklendi; kalan ince aralıktan karşı taraf görünmez. Çıtalar görseldir, geçişe yeni collider eklemez.
- PASS: üç kapıda yan/üst/alt açıklık ölçümü; kanıt Artifacts/DoorCameraFix/GapFit.txt (izole proje).
- PASS: son ölçülerle Play Mode üç kapı aç/kapat regresyonu, kamera/ses testleri, kapalı giriş render incelemesi, Foundation ve 13 test. Tam karakter geçiş senaryoları ayrıca denenmedi.

## Day 1 ve Day 2 kamera ve sigara animasyonu rötuşu

- Ege. Yerel branch `Cutscene+yasir-birleştirme3`, temel `9fb9dc6`. Birinci şahıs görüntüsü Day 1, Day 2 ev ve Day 2 sokak için ayarlandı.
- Retro görüntü 400 satır örnekleme, hafif ekran greni ve sınırlı sıcak gölge açması kullanır. Yürüme paraziti yalnız yerde yatay hareket algılandığında kısa aralıklarla çalışır. Parazit ve gren görsel efekt yoğunluğu ayarına bağlıdır.
- Anne paraziti iki tarafın birbirine bakması, yakın mesafe ve açık görüş hattı koşullarıyla kısa bir kez çalışır. Day 1 ve Day 3’te mevcut anne pozu korunur. Day 2’deki baş takibi kullanılır.
- Day 1–3 birinci şahıs sigara hareketinde el bileği, sigara modeli, köz ve duman düzenlendi. Dünya eli ile birinci şahıs eli farklı kamera katmanlarında. Day 2 park çekiminde dört karakterin el hareketi ve dumanı da düzenlendi.
- İzole Unity Play Mode kontrolü geçti. Yürüyüş paraziti hareketle açılıp durunca kesildi. Göz teması engel varken tetiklenmedi, görüş açılınca kısa darbe üretti. Day 1, Day 2 ve Day 3’te sigara modeli, Day 2’de ayna katmanları ve park geçişi doğrulandı. Foundation ve 13 Python testi geçti. PC build alınmadı.
