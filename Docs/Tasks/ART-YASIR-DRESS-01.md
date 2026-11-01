# ART-YASIR-DRESS-01 — Yasir giydirme sahnesi model yerleşimi

- Tarih: 01.11.2026. Sorumlu ve tek sahne düzenleyicisi: Yasir. İnceleyen: Ege.
- Branch: `codex/yasir-giydirme-models`; başlangıç HEAD: `194dd0b76bde1eb2929130a4cfaf2e796e054e6d`.
- Kullanıcı branch açılmasını ve giydirmenin yeniden denenmesini onayladı.
- Sahne: `Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity`.
- Durum: 23 model görseli yerleştirildi ve sahne kaydedildi. Bütün model klasörünün entegrasyonu veya tüm blockout'un tamamlanması değildir.

## Başlangıç / korunan kullanıcı çalışması

Hedef sahne, Anne Model/Hastane/Salon/oda/park/sokak klasörleri başta izlenmeyen kullanıcı dosyalarıydı. İki Packages dosyasında önceden yapılan sprite paketi değişikliği korunur. Ana checkout'taki `.vsconfig` ve `archive.zip` değiştirilmedi. Kaynak FBX, Blender, PNG ve GUID'leri değiştirilmedi. Model kaynak/lisans onayı verildiği iddia edilmez.

## Uygulama

- İlk batch denemesi lisans hatasıyla durdu. Sonraki denemede zaten açık Unity 6000.3.9f1 oturumu kullanıldı; ikinci Unity başlatılmadı.
- Düzenleme öncesinde açık sahnenin kopyası `Artifacts/YasirDressingBackup/Before-20261101-173126.unity` olarak kaydedildi.
- 23 aktif görsel: yatak, yatak odası halısı, ayna çerçevesi, koltuk, TV, TV sehpası, salon armatürü, hastane yatağı/monitör/koltuk/serum/komodin, park çöp kutusu/ağaç/iki bank, sokak konteyneri/palet/araba/elektrik direği/üç sokak lambası.
- Görseller köklerin `Visual_Model` çocuğudur. Eski görseller geri alınabilir biçimde pasifleştirildi; ayna yüzeyi korundu. Koltuk/araç/bench gibi parçalı yer tutucuların ek görselleri modelle birlikte kapatıldı. Kaynak collider ve etkileşim scriptleri değiştirilmedi.
- Modellerin yatay uzun ekseni ve taban hizası düzeltildi. Renk dokuları URP/Lit materyallere bağlandı; materyaller `Assets/_Undertow/Art/Incoming/YasirGiydirme` altındadır. Normal/metallic/roughness haritaları bu geçişte bağlanmadı.
- Hastane raporu ve sokak tabelası modelleri yer tutucuyla uyumsuz bulundu; model örnekleri pasif, eski görseller aktiftir.
- Görev aracı: `Assets/_Undertow/Editor/InstallYasirDressing.cs` ve metası. Unity menüsü: Undertow > Models > Dress Yasir scene; ardından Fit Yasir models. Mevcut yerleştirilmiş sahnede Dress komutunu yeniden çalıştırmak gerekmez.

## Kontroller

- PASS: Unity editöründe derleme ve menü komutları çalıştı. Son kayıt: `YASIR_FIT_PASS active=23` (Editor.log).
- PASS: Yedek ve son sahne karşılaştırmasında 177 collider/script bileşeni birebir aynı; eski serialized nesnelerden kayıp yok.
- PASS: Koltuk sahne görünümünde dokulu ve uygun hacimde incelendi. Play Mode açıldı; duraklatma menüsünden oyuna devam edildi, sokak/araç/direk/çöp kutusu görüntülendi; sonra Edit Mode'a dönüldü.
- PASS: Foundation, Python regresyonları 13/13 ve `git diff --check`.
- Ölçü kanıtı: `Artifacts/YasirBounds.txt`. İlk import sırasında dosya zaman damgası uyuşmazlığı görüldü; Refresh sonrası araç derlendi ve çalıştı.
- YAPILMADI: Tüm alanların tek tek görsel incelemesi, WASD ile bütün rotalar, kapı/çekmece/toplama regresyonları, PC build ve performans ölçümü. Kısa Play açılışı tam oynanış doğrulaması değildir.

## Kalan iş

Hareketli kapı/çekmece/gardırop için kaynak model parçaları ve pivotlar ayrıca eşlenmeli. Kalan küçük dekorlar, ikinci ağaç, mimari yüzeyler ve diğer modeller bu geçişte yerleştirilmedi. Annenin mevcut T pozu ve blockout uzuvları kullanıcı sahnesindeki haliyle kaldı; animasyon/oturma düzeltmesi yapılmadı. Tam giydirme ve son görsel onay henüz tamamlanmış sayılmaz.

Commit/push/merge yapılmadı. Önceden izlenmeyen kaynak modeller, ayrı kullanıcı değişiklikleri olarak korunur; commit öncesi bağımlılıkların kapsamı açıkça değerlendirilmelidir.