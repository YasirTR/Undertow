# TRAILER-YASIR-01 — En az bir dakikalık Unity fragmanı

- Sorumlu / tek kayıt düzenleyicisi: Yasir/Codex; inceleyen Ege. Kullanıcı codex/yasir-fragman açılmasını seçti. Branch Son-degişiklikler f26dc33a851ede2b9c823fc3af3900158e5f7e0c üzerinden açıldı; başlangıç Git temiz.
- Kesin gereksinim: yaklaşık 1 dakika, hiçbir koşulda 60 saniyeden kısa değil. Hedef 65 saniye / 1950 kare / 30 fps / 1920x1080 / MP4 ve stereo ses.
- Kayıt açık Unity 6000.3.9f1 üzerinden. Yeni Editor/batch Unity, paket veya Recorder kurulumu yok; yerel UnityEditor.Media.MediaEncoder kullanılacak.
- İçerik: mevcut sokak/ev, anne, mücevher, ayna, arama ve kullanım görüntüleri; final sonucu gösterilmez. Türkçe kısa ara yazılar ve UNDERTOW kapanışı. Kullanıcının mevcut müzik/seslerinden fragman miksajı.
- Sahne/asset düzenleme yerine geçici Play Mode kamera, ekran yazıları ve çekim yönetimi; kalıcı oyun sahnesi kaydedilmez. Düzenlenecek dosyalar Editor/TrailerCapture.cs, Editor/TrailerDirector.cs, Unity metaları ve bu görev kaydı; yerel video/kanıtlar ignore edilen Artifacts/Trailer içinde.
- Durum: fragman üretildi; aşağıdaki teslim ve doğrulama kaydı geçerlidir. Bu devam oturumunda commit/push yapılmadı.

## Devam ve teslim — 11.11.2026
- Kullanıcı mevcut fragmanın tamamlanmasını istedi; aynı görev/branch: `codex/yasir-fragman`, başlangıç HEAD `2a032c319f3013fed85b729a273344e5453b27f7`, çalışma ağacı temiz. Sorumlu/tek düzenleyici Yasir/Codex.
- Değişen takipli dosyalar: `Assets/_Undertow/Editor/TrailerDirector.cs`, bu görev kaydı. Giriş planında kapıyı kapatıp yeniden açma kaldırıldı; kamera geçişinde kapı açık tutuldu. İlk kayıtta görülen kapının kamerayı kapatma sorunu son kaydın `Recorded_01.png` karesinde giderildi.
- Teslim: ignore edilen `Artifacts/Trailer/Undertow_Trailer_65s.mp4` (49.767.476 bayt). Eski iki çekim FirstPass/SecondPass adlarıyla aynı yerel klasörde korundu; teslim dosyası bunlar değildir. Video Git'e eklenmedi.
- PASS: açık Unity 6000.3.9f1 üzerinde gerçek Play Mode kaydı; 1950 kare, 30 fps, 65 saniye, 1920x1080. `CaptureComplete.txt`: tamamlandı, son çekim 64,064 saniye duvar süresi.
- PASS: `Verify-Trailer.ps1` MP4 yapısı: H264/avc1, AAC/mp4a, video 65 sn, ses 65,0027 sn / 48000 Hz; en az 60 sn koşulu sağlandı. Kanıt `Artifacts/Trailer/Verification.json`. Kaynak miks stereo; AudioMix.txt tepe değeri yaklaşık 0,50, kaynak klipler çözüldü.
- PASS: kayıt sırasında üretilen örnek karelerde koridor, anne, mücevher, kullanım eli, alçak koridor ve kapanış kontrol edildi. Video baştan sona bağımsız oynatıcıda izlenmedi/ses dinlenmedi; MP4 metadata kontrolü tam decode testi değildir.
- PASS: `git diff --check`. Unity değişen Editor kodunu derledi ve çekim tamamlandı; kayıt sonunda Play Mode kapalı, başlangıçtaki day 4 sahnesi geri açık. Kalıcı sahne/prefab değişikliği yok. Editörde ek ışık gölge atlası çözünürlük uyarısı mevcut; proje render ayarı değiştirilmedi.
- YAPILMADI: Foundation ve `python -B -m unittest discover -s Tools/tests -v` denendi; Python kurulu değil (WindowsApps Store alias). Başarılı sayılmadı. Genel oynanış regresyonu ve build yapılmadı; bu görev fragman çekimiyle sınırlı.
- Sonraki adım: kullanıcı videoyu izleyip sanatsal/ses değerlendirmesini yapar; commit onayı beklenir. Bu devam oturumunda commit/push yapılmadı.
