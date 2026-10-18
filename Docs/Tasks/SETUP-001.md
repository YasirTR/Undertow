# SETUP-001 — AI ve ekip çalışma temeli

- Sorumlu: Ege (uygulayan AI, Ege'nin açık isteğiyle)
- İnceleyen: Yasir — henüz incelemedi
- Tarih: 19.10.2026
- Durum: Kullanıcı commit/push ve PR ile paylaşımı onayladı; teslim işlemi başlatıldı, Yasir incelemesi bekleniyor
- Branch: `codex/ege-project-foundation`
- Başlangıç commit'i: `8726d03513138cf43ad4de9776405b98bd1e2f61`
- Yetki: Kullanıcı hazırlık düzeni ve GitHub branch'i açılmasını açıkça istedi. Yeni görevde branch, görev sonunda test sonrası commit sorulmasını istedi.
- Kapsam: Belgeler, Git yardımcı ayarları, kaynak GDD kopyası, hazırlık kontrolü ve PR/CI şablonu. Oyun kodu/sahnesi/paket sürümü kapsam dışı.

## Başlangıç durumu
`main` ile canlı remote main aynı commit'teydi. Önceden değiştirilmiş ve bu göreve dahil olmayan dosyalar:
- `Assets/Settings/Mobile_RPAsset.asset`: serialized alan/sürüm farkları; otomatik güncellemeye benziyor fakat nedeni kesinleştirilmedi.
- `ProjectSettings/EditorBuildSettings.asset`: Git değişmiş gösteriyor; içerik diff'i boş (satır sonu/stat etkisi olabilir).
- `ProjectSettings/ShaderGraphSettings.asset`: Git değişmiş gösteriyor; içerik diff'i boş (satır sonu/stat etkisi olabilir).

Bu dosyalar geri alınmadı, stage edilmedi ve hazırlık commit'ine dahil edilmemeli.

## Yapılanlar
- GitHub'da hazırlık branch'i oluşturuldu ve upstream bağlandı; yeni commit henüz yok.
- PC hedefi onaylı karar olarak kaydedildi; kamera/OS/karakter sayısı açık bırakıldı.
- GDD, hocanın H01–H16 geri bildirimi, görev/sahiplik ve AI model teslim akışı belgelendi.
- AGENTS.md ile yeni görevde branch, test sonrası commit sorusu kalıcı proje kuralı oldu.
- Git LFS/Unity merge yardımcı kurulumu ve salt okuma Foundation kontrolü hazırlandı.
- PR şablonu ve GitHub Foundation workflow dosyası eklendi. Remote'a henüz gönderilmedi; GitHub'da çalıştırılmış sayılmaz.

## Kontroller
- PASS: Foundation kontrolü; belge bağlantıları, Unity/URP sürümü, serialization/meta ayarları, izlenen cache kontrolü.
- PASS: Geçici fixture üzerinde kontrol aracı bozuk belge bağlantısını ve eksik Unity meta dosyasını reddetti.
- PASS: UnityYAMLMerge aynı SampleScene kopyalarıyla geçici klasörde çalıştı (gerçek çakışma çözümü testi değildir).
- PASS: Git LFS yerel kurulum; tekrar çalıştırmada kurulum başarılı. PDF/model LFS, meta normal text, sahne Unity merge driver eşleşmeleri doğrulandı.
- PASS: Orijinal PDF ile proje kopyası SHA256 eşit; 32 sayfa. SHA256: `eb445c54a10769c4223b9a2d9dc93588012fb1ad5cb691e72c0dba9437cae880`.
- PASS: GitHub remote hazırlık branch'i oluşturuldu; index boş, yeni commit yok.
- YAPILMADI: Unity derleme, Play Mode ve PC build; oyun kodu/sahne değişikliği yok. Uygulama görevlerinde gerekli.
- YAPILMADI: GitHub Actions çalışması (workflow commit/push edilmedi). Yerel özel YAML parser denemesinde PyYAML yoktu; workflow'nun sunucuda doğrulandığı iddia edilmiyor.
- Önceden var olan üç Unity dosyası korundu. Hazırlıkta oyun dosyalarına yazılmadı.

## Kalanlar
- Aşağıdaki teslim onayıyla yalnız hazırlık dosyaları paylaşılacak; Yasir incelemesi ve main'e birleştirme ayrı aşamadır.
- CODEOWNERS `@egedemmir` / `@YasirTR` ile hazırlandı. GitHub main koruması kurulmadı; yönetici/yazma yetkileri ayrıca doğrulanmalı.
- Yasir yerel kurulumunu kendi klonunda yapmalı; hazırlık main'e birleşmeden geliştirmeye başlamamalı.
- PLAN-01 açık kararları, sonra ilk oyun görevi için yeni branch onayı.

## İkinci inceleme — 19.10.2026
Kullanıcı mevcut hazırlığın farklı AI araçları ve iki geliştirici açısından yeniden incelenmesini/düzeltilmesini istedi. Aynı görev/branch üzerinde devam edildi; yeni görev veya branch açılmadı.

- İlk evrenin eksik kapı/satıcı/HUD önkoşulları, CAM-01, BOOT-01 ve PHASE-02/03 plan görevleri tamamlandı (yalnız plan; oyun uygulaması değil).
- CLAUDE.md tek AGENTS.md kaynağını import eder; modelden bağımsız AI-Handoff ve görev devir kayıtları eklendi.
- İlk asset karantinası Assets dışına taşındı; bilinmeyen script/paketin otomatik import riski belgelerde düzeltildi.
- CODEOWNERS karşı geliştirici incelemesine yönlendirildi; main güncelliği, stale approval ve revert PR düzeni yazıldı.
- PASS: güncellenmiş Foundation kontrolü. Orijinal GDD SHA doğrulandı; yerel PDF kopyası değişmedi.
- PASS: `python -B -m unittest discover -s Tools/tests -v` — 13 izole regresyon testi. Bozuk bağlantı, path case çakışması, eksik Claude import, kod conflict, kopya/geçersiz GUID, root meta eksikliği, orphan meta, bilinmeyen görev ve yanlış GDD pointer reddediliyor; geçerli fixture/asset ve LF/Windows pointer durumları geçiyor.
- Test sırasında Windows CRLF LFS pointer tanıma hatası bulundu, düzeltildi, son çalışmada 13/13 geçti.
- PASS: `git diff --check`. Önceden kalan üç Unity dosyasının inceleme öncesi/sonrası SHA256 değerleri aynı; index boş ve commit yapılmadı.
- GitHub remote main ve hazırlık branch'i hâlâ `8726d03`. Kimliksiz yönetim API okuması 404; koruma/yetki durumu bundan çıkarılamaz, doğrulanmadı.
- YAPILMADI: Claude çalıştırma, GitHub Actions sunucu çalışması, Unity derleme/Play Mode/PC build. Bu kontrol yalnız hazırlık araçlarını ve belgeleri doğrular.
- Ayrıntılı kapsam/risk kaydı: [Foundation-Audit](../Foundation-Audit.md).
- Commit/push/merge için yeni onay verilmedi; hazırlık dosyaları hâlâ yerel ve stage edilmemiştir.

## Teslim onayı — 19.10.2026
Yukarıdaki kontroller inceleme anının tarihsel kaydıdır. Kullanıcı, commit/push/PR ve Yasir incelemesiyle paylaşım sırası anlatıldıktan sonra “tamamdır ulaştır” dedi. Hazırlık dosyaları mevcut branch'te commit edilip GitHub'a gönderilecek ve main hedefli PR açılacak. Yasir'in incelemesi atlanmayacak; bu işlem otomatik merge yetkisi olarak kullanılmayacak. Önceden kalan üç Unity ayarı teslim kapsamı dışındadır. Kesin commit/PR ve sunucu kontrol sonuçları teslim mesajında doğrulanacaktır.
