# DAY4-YASIR-01 — GDD dördüncü gün ve iki final

- Sorumlu Yasir, inceleyen Ege. Durum: Oynanış ve iki final kontrol edildi; eksik ses kaydıyla commit onayı bekliyor.
- Branch codex/gunler, başlangıç HEAD 5e60c7d4bf5a11e22820386064527b7aba529f7a. Kullanıcı day 4 için mevcut branch üzerinde devamı açıkça onayladı.
- Kaynak GDD sayfa 10. Kapsam: ağır uyanış, kapıya QTE sürünüşü, bozulma ve kararma; başarısızlıkta anne/boş sandalye salon finali, başarıda beyaz hastane/cam/tavana dönüş/nefes finali.
- Tek sahne düzenleyicisi Codex/Yasir. Mevcut Assets/_Undertow/Scenes/Sandbox/Yasir/day 4.unity korunarak düzenlenecek. İki final aynı Yasir klasöründe yeni sahneler olarak oluşturulacak; ortak/önceki gün sahneleri düzenlenmeyecek.
- İzinli alanlar: yeni DayFour runtime/Editor dosyaları, day 4 ve yeni iki final sahnesi/metaları, gerekirse bu göreve ait materyaller, Build Settings, bu görev kaydı. Var olan kullanıcı/day 2/day 3 değişiklikleri korunacak; otomatik stash/reset/clean yok.
- QTE değerleri tasarım onayı olarak kesinleştirilmeyecek; mevcut PrototypeQte yapılandırması (Space, 8 basış, 6 saniye varsayılanı) okunup gün 4 Inspector alanlarına taşınacak. Yeni görev metni eklenmez; QTE için gerekli tuş ve zaman/ilerleme göstergesi kullanılır.
- Mevcut kaynakta ses dosyası bulunmuyor. Annenin yardım çağrısı için gerçek ses kaydı eksik; ses klibi bağlanabilir alan bırakılacak ve eksik açıkça raporlanacak. Mevcut modeller/ışıklarla çalışılacak, yeni AI model içe aktarılmayacak.
- Başlangıçta day 1/2/3/4 ve önceki görev kodları untracked; PlayerInteractor/PlanarMirror/BuildSettings ve kullanıcının animasyon/Phase01/Ege sahne değişiklikleri mevcut. Bunlar başka göreve mal edilmeyecek.
- Kabul: QTE başlama/başarı/zaman aşımı/tekrar/pause/efekt ayarı; her iki sonucun gerçek sahne yüklemesi; final kameraları/cama bakış/tavana dönüş/bitirme; derleme ve missing script kontrolü. Foundation/Python unittest çalıştırılacak; eksik Python bilinen ortam engeli. Build testi yapılmadı.
- Commit, push, PR veya merge yetkisi yok. Sonuç ve eksikler kaydedilip commit sorulacak.
## Güncel kaynak düzeltmesi

- Kullanıcının paylaştığı GDD sayfası (08.11.2026) başarılı finalde kuş içermiyor: beyaz hastane, cama bakış, tavana dönüş ve nefes, bitiş. Bu görsel görev için esas alındı.
- Depodaki Docs/References/GDD-Extracted.md:202 satırında "4.Camdaki kuş uçar" bulunuyor; kullanıcı görseliyle çelişiyor. Döküm dosyası kaynak kimliği korunarak değiştirilmedi. İlk kurulan kuş geçici modeli, uçuş kodu, sahne objeleri ve bu görevde üretilen Bird.mat/metası kaldırıldı. Son test kuşsuz sırayı doğrular.

## Uygulanan dosyalar ve davranış

- `Assets/_Undertow/Scripts/Progression/DayFourCrawlQte.cs` ve meta: iki saniyelik uyanış, alçak kamera, mevcut QTE ayarlarını kullanan Space basışlarıyla kapıya ilerleme, süre dolması/başarı, tek sonuç ve tam blackout sonrası asenkron final yüklemesi. Inspector başlangıç değerleri mevcut prototipten alındı; bunlar nihai D14 tasarım kararı değildir.
- `Assets/_Undertow/Scripts/Endings/DayFourEnding.cs` ve meta: EmptyChair/Hospital kamera akışları, pause uyumu, son kararma ve Enter ile ana menüye tek dönüş. Hastanede mevcut beyazlaştırılmış oda ve pencere, tavana dönüşte geçici prosedürel nefes vardır. Başarısızlıkta geniş salon/oturan anne çekimi, boş sandalyeye kamera geçişi, iki kişilik masa/ekmek ve GDD kapanış cümlesi vardır.
- `Assets/_Undertow/Editor/DayFourSceneSetup.cs`, `DayFourPlayChecks.cs` ve metaları: açık Unity üzerinden sahne/Canvas oluşturma, kaynak yerleşimi koruma, görsel inceleme, kayıtlı referans denetimi ve gerçek iki sonuç yolu kontrolleri. Test istekleri görsel düzenleme isteği tamamlandıktan sonra çalışır; eski kayıt üzerine otomatik sahne kurulumu yapılmaz.
- Mevcut `Assets/_Undertow/Scenes/Sandbox/Yasir/day 4.unity` düzenlendi. Yeni `day 4 - Hospital.unity` ve `day 4 - EmptyChair.unity`, bu mevcut giydirme sahnesinin Unity ile kaydedilen kopyalarıdır; eski Phase04 sahnesinden üretilmedi. Day 1/2/3 içerikleri değiştirilmedi; day 3 yalnız geçiş regresyonu için açılıp test edildi.
- `Assets/_Undertow/Art/DayFour/`: Bread, Daylight, Hospital_WhiteWalls materyalleri ve metaları. Var olan ortak materyallerin üzerine yazılmadı; hastane beyazlığı yalnız yeni hastane finalindeki referanslara uygulandı. Ekmek basit geometrik temsil, hazır nihai sanat varlığı değildir.
- `ProjectSettings/EditorBuildSettings.asset`: iki yeni Yasir final sahnesi etkinleştirildi. Day 4 ve ana menü mevcut bağlantıları korundu.
- Eski DayTwo/PrototypeQte/progression/etkileşim/yol yönlendirme işlevleri yalnız day 4 kopyalarında devre dışı bırakıldı; QTE sürünüşünde yeni kamera kontrolü kullanılır. Diğer günlerdeki FPS/F kilidi davranışı değiştirilmedi. Menü/pause ve VisualEffects/Effects/Master sözleşmeleri kullanıldı.

## Güncel kontrol kanıtı

- PASS: Unity 6000.3.9f1 ile Editor kodu ve runtime derlemesi; ikinci Unity/batch açılmadı.
- PASS: son kuşsuz DayFour Play Mode kontrolü 6845 karede tamamlandı (`Artifacts/DayFourPlayChecks.txt`). Uyanış sırasında erken basış engeli; Space ilerlemesi; pause sırasında süre/giriş/kameranın durması; sıfır efekt; Effects mute; başarı ve zaman aşımının bir kez çözülmesi; her iki gerçek final yüklemesinden önce tam siyah; hastanede pencereye/tavana dönüş ve pause; boş sandalye kapanış metni; iki finalin bitişi ve gerçek ana menüye dönüşleri doğrulandı.
- PASS: day 3 akışı güncel day 4 kaydıyla yeniden denendi, 709 karede gerçek geçiş tamamlandı (`Artifacts/DayThreePlayChecks.txt`). Bu kontrol day 3'ün kendi kaydını değiştirmeden day 4 görevinin regresyon kanıtı olarak burada kaydedilir.
- PASS: üç sahnede kayıtlı referans kontrolü (`Artifacts/DayFourSceneReview.txt`): missing script 0; her sahnede bir etkin kamera ve AudioListener; gerekli akış/final/UI referansları bağlı; hastane sahnesinde kuş objesi yok.
- PASS: görsel inceleme. `Artifacts/DayFourQteHud.png`, `DayFourHospitalWindow.png`, `DayFourHospitalCeiling.png`, `DayFourEmptyChairWide.png` ve runtime kapanış görüntüleri incelendi. İlk pencere kuşu örttüğü için kamera önündeki panel yerleşimi düzeltildi; kullanıcı kaynak düzeltmesinden sonra kuş bütünüyle kaldırıldı. Anne ve boş sandalye genişten başlayıp sandalyede sonlanan çekimde kullanılır.
- PASS: görevin Build Settings diff whitespace kontrolü. Önceden var olan kullanıcı değişiklikleri ve önceki görev dosyaları korunuyor; stage/commit/push yapılmadı.
- YAPILAMADI: `./Tools/Check-Foundation.ps1` ve `python -B -m unittest discover -s Tools/tests -v`; Python yürütülebilir dosyası bulunmuyor. Kurulum/paket/Editor sürümü değişimi yapılmadı.
- YAPILMADI: bağımsız PC build ve baştan sona insan klavye/fare oynanışı. Otomatik kontrol gerçek Unity runtime ve sahne yüklemelerini kullanır; Space testte Press API üzerinden verilmiştir.

## Eksikler ve teslim

- Annenin yardım çağrısı için ses dosyası yok. `DayFourEnding.motherHelpCall` alanı hazır fakat atanmadı; bu ses uygulanmış sayılmaz. Son nefes düşük seviyeli prosedürel geçici sestir.
- Nihai ses/animasyon/sanat iyileştirmeleri kapsam dışı bırakıldı. Uyanış ve sürünüş kamera hareketidir; yeni karakter sürünme animasyonu üretilmedi.
- Açık branch `codex/gunler`, HEAD 5e60c7d; bütün çalışma yereldir, GitHub'a gönderilmedi. Commit onayı sorulacak; push/merge yetkisi yok.