# AUDIO-UNDERTOW-YASIR-01 — Kullanıcının oyun sesleri

- Sorumlu / tek sahne düzenleyicisi Yasir/Codex; inceleyen Ege. Kullanıcı açıkça Son-degişiklikler branch'inde devam edilmesini seçti. Başlangıç HEAD 02bd941870f85df633d62fec12298c4d3eff4be5.
- Gerçek açık proje C:/Users/yasir/Desktop/Undertow; Unity 6000.3.9f1 ve URP korunur, ikinci Editor açılmaz.
- Başlangıç değişiklikleri: kullanıcıya ait Day 1–4 sahne farkları ve untracked Audio/UndertowSounds klasörü/metası. Önceki diskteki gün sahneleri Artifacts/UndertowSounds/UserBefore içinde kopyalandı. Kullanıcı düzenlemeleri korunur, otomatik stash/reset yok.
- İstek: UndertowSounds kayıtlarını oyuna bağlamak; mevcut yürüyüş sesi kapsam dışı. Önerilen eşleme: Opening menü; evre 1 Day1; evre 2 Day2; yalnızlık Day3; kalp atışı Day4; Final iki final; sigara içme kullanım hareketleri. Yalnız ses sunumu, hikaye/tüketim kararlarını değiştirmez.
- Düzenlenecek sahneler: Game/MainMenu, Yasir day1–4 ve iki final sahnesi. Kaynak MP3/meta GUID'leri, WalkingAudio ve yürüme referansları korunur. Mevcut SettingsAudioSource Music/Effects ayarları kullanılır; AudioMixer kurma/routing kapsamda değil.
- Durum: mevcut kaynak/akış incelemesi; uygulama ve test sürüyor. Commit/push yok.

## Uygulama
- Opening: MainMenu, Music, taban seviye .40, loop.
- evre 1: Day 1 mevcut Music kaynağı, taban seviye .40, loop.
- evre 2: Day 2 mevcut Music kaynağı, taban seviye .40, loop; DayTwoFlow artık kaydı .75 hızına zorlamaz, kaynakta tanımlı özgün pitch'i korur (1).
- yalnızlık: Day 3 mevcut Music kaynağı, taban seviye .36, loop; DayThreeFlow.previousMusic null yapıldı çünkü eski boş kaynağın yerine yeni müzik bağlandı, Start'ta yeni müziğin durdurulması önlenir. Mevcut prosedürel çevre efektleri korunur.
- kalp atışı: Day 4 mevcut Effects kaynağı, taban seviye .42, loop; DayFourCrawlQte.heartbeat referansı ve Resolve sırasında Stop eklendi. Başarı ve başarısızlıkta mevcut ses ortamıyla birlikte durur.
- Final: Hospital ve EmptyChair final sahneleri, mevcut Music, taban seviye .42, loop.
- sigara içme: Day 1/2/3 mevcut PowderUseGesture.breathClip; hareketin mevcut nefes anında PlayOneShot ile oynar, Effects seviyesine uyar. Görsel/oyuncu hareketi/tüketim kararları değişmedi.
- walk.mp3 bu görevde bağlanmadı; mevcut WalkingAudio scripti, clip alanı ve oyuncu AudioSource ayarları birebir korundu. Kullanıcının Audio/UndertowSounds kaynakları ve metaları taşınmadı/değiştirilmedi.
- Mevcut SettingsAudioSource Music/Effects ve MenuSettings/AudioListener master-pause yolu kullanılır. Sahneye ikinci müzik eklenmez; yalnız MainMenu'de eksik olan ses kökü/Music oluşturuldu. Yeni mixer/paket/sürüm/import ayarı yok.

## Dosyalar / kullanıcı değişiklikleri
- Scenes/Game/MainMenu.unity; Scenes/Sandbox/Yasir/day 1–4.unity ve day 4 - Hospital/EmptyChair.unity.
- Scripts/Progression/DayTwoFlow.cs ve DayFourCrawlQte.cs: yalnız pitch/heartbeat bağlama ve durdurma.
- Editor/UndertowSoundsLive.cs ve Unity metası; bu görev kaydı. Kullanıcıya ait yeni Audio/UndertowSounds kaynakları sahne referanslarının bağımlılığıdır.
- Unity'de sahneler kaydedildiği için önceki kullanıcı sahne değişiklikleri ve mevcut nesne bloklarının yeniden serialization/sıralama farkları diff içinde bulunur. Kullanıcının görev başındaki sahne sürümleri Artifacts/UndertowSounds/UserBefore, audio öncesi canlı kayıtlar Before_*.unity içinde tutulur. Otomatik stash/reset/clean yapılmadı. Kullanıcı düzenlemeleri izinsiz commit kapsamına alınmaz.

## Doğrulama
- PASS: açık Unity 6000.3.9f1 runtime/Editor derlemesi; yedi sahne kaydı; missing script 0; mevcut yürüme bileşeni ve kaynak JSON'ları işlem öncesi/sonrası aynı. Artifacts/UndertowSounds/Apply.txt.
- PASS: son gerçek Play Mode testi 590 ilerleyen kare; MainMenu, Day1/2/3/4, Hospital ve EmptyChair sahnelerinde doğru tek authored track, isPlaying ve ilerleyen audio timeSamples. Music/Effects ayar API'siyle mute ve .5 seviye çarpımı; Day2 pause/resume; pitch 1. Day3 Start yeni kaydı durdurmuyor. Mevcut PowderUseGesture yeni sigara kaydını oynatıyor. QTE Press başarı ve Tick timeout başarısızlığı kalp atışını durduruyor. Artifacts/UndertowSounds/PlayChecks.txt.
- Testler sahne yüklemelerini doğrudan kullanır; tam yürüyüş/hikaye turu oynanmadı. İnsan tarafından kulaklıkla tüm parçaları baştan sona dinleme ve nihai miks dengesi değerlendirmesi yapılmadı.
- PASS: git diff --check; yedi sahnede çözülemeyen yerel fileID sayısı 0; yeni Editor metası mevcut. Unity'nin eklediği boş serialized alanlarda yalnız trailing whitespace temizlendi, anlam/ref değişmedi. Kullanıcı ses tercihleri ve runInBackground test öncesi değerlerine döndürüldü. Test sonunda Play Mode kapalı, kullanıcının önceki Day 3 sahnesi açık.
- YAPILAMADI: ./Tools/Check-Foundation.ps1 ve python -B -m unittest discover -s Tools/tests -v çalıştırıldı; Python bulunamadı (Microsoft Store alias). Kurulum yapılmadı.
- YAPILMADI: PC build, performans ve tam oyun regresyonu. Mevcut ek ışık gölge atlası çözünürlük uyarısı ses kapsamında değiştirilmedi.

## Teslim
- Durum: commit onayı bekliyor. Commit/push yapılmadı, yerel değişiklikler GitHub'a gönderilmedi.
- Commit onayında yalnız görev dosyaları ve gerekli MP3/meta bağımlılıkları açıkça stage edilmeli; Day 1–4'ün görev öncesi kullanıcı farkları ayrıca ayrılmalı. Kullanılmayan yeni walk kaydı otomatik olarak bu görevin değişikliği sayılmaz.

## Kapsam genişlemesi: hiçbir sahne müziksiz kalmasın
- Kullanıcı netleştirdi: hepsinde müzik olsun. Aynı ses görevi/branch devamı. Assets altındaki 20 Unity sahnesi (Build Settings, eski evreler, sandbox/test ve model inceleme dahil) kapsama alındı; mevcut çalan müzik korunur, eksik Music loop tamamlanır.
- Day 4'e Effects kalp atışına ek olarak düşük seviyede yalnızlık Music (.28) eklenir. Opening menü/örnek/model inceleme; evre1 ilk evre/blockout/ev testleri; evre2 ikinci evre/sokak/efekt testleri; yalnızlık üçüncü/dördüncü evreler. Mevcut müzikli sahneler yeniden düzenlenmez.
- Ses dinleyicisi olmayan test sahnesinde var olan etkin kameraya AudioListener eklenir; kamera da yoksa yalnız ses dinleyicisi kökü oluşturulur. Başka layout/oynanış düzenlemesi yapılmaz. Yürüme bileşenleri/kaynakları karşılaştırılarak korunur.
- Yeni tüm-sahne coverage uygulama ve Play Mode testi sürüyor. Kullanıcı sahnelerinin audio öncesi coverage yedekleri Artifacts/UndertowSounds/CoverageBefore_*.unity içindedir.
- İlk coverage uygulaması eski Yasir.unity sahnesindeki önceden var olan missing script kontrolünde durdu. Yeni ses bu eksikliğe neden olmadı; bu sahne görev başlangıcında değiştirilmemişti. Kontrol yeni missing script oluşmaması ve önceki sayının korunması olarak düzeltildi; eksik script onarımı kapsam dışında bırakıldı. Yarım kalan yalnız kendi audio eklemesi kaydedilip kalan sahne tamamlanır.
