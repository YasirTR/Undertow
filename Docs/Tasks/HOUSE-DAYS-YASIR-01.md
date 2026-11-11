# HOUSE-DAYS-YASIR-01 — Day 1 evini diğer günlere aktarma

- Sorumlu ve tek sahne düzenleyicisi: Codex/Yasir; inceleyen Ege.
- Branch: `codex/yasir-diger-gunler-ev`; kaynak `codex/ege-day1-audio-camera-route`, başlangıç HEAD `cfb6faca0e20ba120cb1a62e829588262a5f7852`.
- Kullanıcı yeni branch'i bu kaynaktan açmayı ve ev aktarımını açıkça onayladı.
- Kapsam: Day 1 ev mimarisi/dekorunu `day 2.unity`, `day 3.unity`, `day 4.unity` sahnelerine taşıma; mevcut gün akışlarının kendi nesne kimliklerini ve referanslarını koruyarak yeni konumlara uyarlama. Day 1, final sahneleri ve ortak prefablar değiştirilmeyecek.
- Başlangıç çalışma ağacı temiz. Önceki branch'teki takip edilmeyen `.vsconfig`, branch geçişinde çakıştığı için `C:/Users/yasir/AppData/Local/Temp/Undertow-vsconfig-1237473f40c241ee9cbc38233172e9fe.bak` altında korundu.
- Açık Editor `C:/Users/yasir/Desktop/Undertow` projesinde; bu deponun kökü `C:/Users/yasir/Documents/Undertow`. Aynı proje için ikinci Editor başlatılmadı. Bu kökte Unity 6000.3.9f1 batch ile sahne inceleme/düzenleme yapılır.
- Araç: `Assets/_Undertow/Editor/TransferDayHouse.cs`; yalnız açıkça çağrılır, import sırasında sahne üretmez.
- Durum: aktarım ve aşağıdaki kontroller tamamlandı; kullanıcı commit atılmasını açıkça onayladı. Bu teslim commit ediliyor; push/PR/merge yetkisi yok.

## Uygulama — 11.11.2026

- Day 1'deki güncel ev mimarisi, iç mekânı, mobilyaları ve ışıkları Unity üzerinden Day 2/3/4'e kopyalandı. Ortak prefab, kaynak model, GUID ve Day 1 değiştirilmedi.
- Hedef günlerin kendi giriş/oda kapısı, ayna/yansıma yüzeyi, ziynet/toz izi, çekmece/dolap ve arama nesneleri taşındı. Bu nesneler yeniden üretilmedi; akışların serialized nesne referansları ve ayarları korundu. Salon kapısı mevcut Day 1 görselinden eklendi; dış sahne callback'i kopyalanmadı.
- Eski ev geometrisi/dekoru kapatıldı. Day 3'te daha önceden bulunan pasif `House` denemesi `Archived_PreviousHouse` adıyla pasif tutuldu; içeriği silinmedi. İçindeki önceden var olan yinelenen etkileşim kimlikleri canlı hedef seçiminden hariç tutulur. Yeni oynanabilir bölümde kimlikler benzersizdir.
- Oyuncu başlangıcı yeni yatak odasına, kahvaltı/salon/odaya dönüş noktaları ve yönlendirme ışıkları yeni odalara, Day 2 çıkış düzlemi/kamerası yeni girişe uyarlandı. Day 4 sürünüş başlangıcı ve kapı hedefi yeni yatak odasına taşındı; QTE ayarları/finaller aynı kaldı.
- Day 3'te TV kayıp kalır ve izi yeni TV sehpasındadır. Mevcut pudra modeli, taşınan gerçek çekmece grubunun üst sınırına oturtuldu; arama/kapı kilidi/ayna sırası korundu. Annenin günlere özgü mevcut pozu yeni mekâna taşındı; yeni animasyon oluşturulmadı.
- Testlerin geçici `runInBackground` değişikliği başlangıç değerine getirildi; ProjectSettings diff'i yok. Son Unity kaydından sonra yalnız serialized boş alanlardaki satır sonu boşlukları temizlendi; anlam/referans değişikliği yapılmadı.

## Kontroller ve kanıt

- PASS: Unity 6000.3.9f1 runtime/Editor derlemesi, sahne kaydı, mevcut akış ayarları/referanslarının işlem öncesi/sonrası karşılaştırması; canlı hedef kimliği ve missing script kontrolü. `Artifacts/DayHouseTransfer/Apply.txt`.
- PASS: üç günün tüm serialized nesne referansları çözülüyor ve aynı sahnede kalıyor; eksik script yok. `Artifacts/DayHouseTransfer/Validation.txt`.
- PASS: gerçek oyuncuyla aynı height/radius/center/stepOffset/skinWidth/slopeLimit kullanan CharacterController, her gün 326 hareket örneğinde sundurma/salon/mutfak/koridor/yatak odasına ulaştı. Bu Edit Mode geometrik dolaşım kontrolünde kapı collider'ları geçici kapatıldı; sonrasında sahne diskten yeniden açıldı. Kapı etkileşimi ayrıca gerçek Play Mode'da sınandı. `Artifacts/DayHouseTransfer/Walking.txt`.
- PASS Day 2: mücevherin önkoşulu/tek toplama/toz izi, iç çıkış kamerası ve oyuncu kontrolü, oyuncunun çıkışını bekleme, kapıyı kapama, tam siyah sonrası tek gerçek Day 3 yüklemesi. 2901 kare; `Artifacts/DayHouseTransfer/Day2Play.txt`.
- PASS Day 3 **son yerleşimle tekrar**: salon/odaya dönüş, dört benzersiz arama, yalnız çekmece açarak sayım, dökülen nesneler, pudra, gerçek kapı ışını/F kilidi ve ayna ışını, tüketim, düşük efekt/ses/pause, tam siyah sonrası tek gerçek Day 4 yüklemesi. 2906 kare; `Artifacts/DayHouseTransfer/Day3Play.txt`, `Artifacts/DayHouseTransfer-day3-final.log`.
- PASS Day 4: uyanış, Space sürünüşü, süre aşımı/başarı, pause, düşük efekt/ses, tam kararma sonrası iki gerçek final yüklemesi, hastane pencere/tavan ve boş sandalye akışları, iki menü dönüşü. 85713 kare; `Artifacts/DayHouseTransfer/Day4Play.txt`, `Artifacts/DayHouseTransfer-play-four.log`.
- PASS: ev dışı, yatak odası ve salon Camera.Render önizlemeleri alındı; yatak odası/salon görüntüleri gözle incelendi. İlk yatak odası önizleme kamerası kapıya çok yakın kaldığı için yalnız önizleme açısı düzeltildi. Kanıtlar `Artifacts/DayHouseTransfer/Day*View*.png`.
- PASS: test aracının son temizleme değişikliğiyle Unity derlemesi ve son sahne incelemesi; `Artifacts/DayHouseTransfer-final-compile.log`, çıkış 0. `git diff --check` temiz. Day 1, iki final sahnesi, Build Settings, ortak prefablar ve proje ayarlarında diff yok.
- YAPILAMADI: `./Tools/Check-Foundation.ps1` ve `python -B -m unittest discover -s Tools/tests -v`. PATH'teki WindowsApps Python alias'ı çalıştırılamadı; kullanılabilir Python kurulumu bulunamadı.
- YAPILMADI: bağımsız PC build, insan tarafından klavye/fareyle baştan sona oynama ve hedef PC performans profili. Otomatik akışlar gerçek Unity runtime API'lerini kullanır; fiziksel tuş basışını taklit etmez.

## İnceleme notları / sonraki adım

- İlk araç denemesi, Day 2'de bulunmayan Day 1 pudra kimliğini varsaydığı için kayıttan önce durdu. Günlerin gerçek hedef listesi ve Day 3 pasif yedeği esas alınarak düzeltildi. Başarılı aktarım bunun sonrasındadır.
- Ardışık testlerde önce pasif yedeği seçen önizleme sorgusu, sonra önceki checker'ın kalan SessionState bayrağı sorun çıkardı. Bunlar araçta düzeltildi; Day 3 ve Day 4 ayrı oturumlarda tamamlandı. İlk başarısız denemeler PASS sayılmadı.
- Loglarda lisans token yenileme uyarısı ve altı ek ışık gölgesinin atlas çözünürlüğünü azaltma bildirimi var; Editor çalıştı ve testler tamamlandı. Console tamamen bildirimsiz diye değerlendirilmedi; ışık/pipeline ayarı bu görevde değiştirilmedi.
- İnceleme için bu branch'te Day 2/3/4 açılmalı. Kullanıcı commit atılmasını açıkça onayladı; sonraki adım kullanıcının oynanış incelemesidir. Push/PR/merge yetkisi yok.
