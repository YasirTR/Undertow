# Birlikte geliştirme

## Branch düzeni
`main` çalışan ortak taban; görevler `codex/ege-<is>` veya `codex/yasir-<is>`. Hazırlık branch'i `codex/ege-project-foundation`. Bu görev için açma ve GitHub'a gönderme yetkisi kullanıcı tarafından verildi; sonraki görevler için tekrar sorulacak.

1. AI salt inceleme yapar, mevcut değişiklikleri ve görev sahibini bildirir.
2. Yeni uygulama görevi için branch adıyla kullanıcıya sorar. Yanıt gelmeden açmaz.
3. Temiz çalışma alanında `git fetch origin`; yeni görev güncel `origin/main` tabanından açılır. Kirli alanda otomatik stash/reset yapılmaz; mevcut iş önce kullanıcıyla sonuçlandırılır.
4. Kısa görev, küçük diff, ayrı test sahnesi. Aynı checkout'ta iki AI çalıştırılmaz. Paralel AI gerekiyorsa ayrı worktree/klon ve Unity proje kopyası kullanılır.
5. Test sonucu ve diff özeti sunulur; commit sorulur. Yalnız onaylanan görevin dosyaları stage edilir.
6. Push/PR yetkisi ayrıca açık olmalı. PR diğer kişi tarafından incelenir. Tercih: squash merge; force push yok.
7. Başka PR önce birleşmişse temiz görev branch'ine `origin/main` merge edilir, çakışmalar çözülür, ilgili kontroller yeniden yapılır. Paylaşılan branch rebase edilmez.
8. Onaylı birleştirmeden sonra sonraki görev güncel main'den başlar. Hazırlık main'e birleşmeden Yasir eski main'den uygulamaya başlamamalı.

## Çakışma çözümü
- Kod: iki değişikliğin amacını koru; derleme + etkilenen davranış testi.
- Scene/prefab: sahiplik koordinasyonu; YAML birleştirme sonrası Unity'de aç ve missing reference kontrolü yap. Körlemesine ours/theirs seçme.
- Binary: birleştirilmez; kaynak üretim sahibi ve doğru sürüm seçilir. Model/doku aynı anda düzenlenmez.
- Meta: GUID değiştirerek çözme. Asset ile meta aynı değişiklikte gitmeli.
- Paketler ve ProjectSettings: tek görev sahibi; diğer geliştirici incelemesi.

## Yerel yardımcı ayarlar
`Tools/Configure-Git.ps1` yalnız bu deponun Git ayarlarını yapar: Git LFS local ve kurulu UnityYAMLMerge yolu. Her geliştirici kendi bilgisayarında çalıştırır. Global Git ayarı değiştirmez. Mevcut başka merge driver varsa otomatik ezmez.

`.gitattributes` yeni oyun asset alanındaki büyük ikili dosyaları LFS'e alır. Mevcut geçmişi taşımak için `lfs migrate` çalıştırılmaz. Depodaki orijinal GDD PDF'si de LFS'tedir. Kullanım/kota takibi gereklidir; AI hizmetine dosya yükleme bu düzenin parçası değildir.

## GitHub tarafı
Remote branch oluşturuldu. Henüz repo ayarlarında koruma kurulduğu iddia edilmez.
Repo yöneticisiyle kurulacak önerilen main kuralı: PR gereksinimi, 1 diğer geliştirici onayı, görüşmelerin çözülmesi, force push/silme engeli, çalıştıktan sonra Foundation check zorunluluğu. Özellik kullanılabilirliği repo planına bağlıdır.
Ek kapılar: yeni commit sonrası eski onayın geçersizleşmesi, son main ile güncel olma, kural atlatmanın kapalı olması. İki kişilik ekip için merge queue zorunlu değil; küçük PR ve güncel branch yeterli başlangıçtır. Check adı sunucudaki ilk başarılı çalışmadan doğrulanmalı. Foundation yalnız depo kontrolüdür; Unity kontrolü PR'da ayrı kanıt ister.
Ege kullanıcı adını `egedemmir` olarak verdi; Yasir depo sahibi `YasirTR`. `.github/CODEOWNERS` bu hesaplarla eklendi. Hesapların repo yazma yetkisi ayrıca doğrulanmalı; dosya tek başına bu yetkiyi vermez. Kurallar PR'ın hedef branch'indeki CODEOWNERS'tan okunacağından hazırlık main'e birleşmeden yeni sahiplik kuralları main PR'larında etkin sayılmaz. `.github/pull_request_template.md` insan incelemesini yönlendirir; kendi başına merge engellemez.
CODEOWNERS uygulama sahibini değil karşı geliştirici incelemesini yönlendirir: Ege alanında Yasir, Yasir alanında Ege. İnsan görev sahipliği Team-Ownership'tedir. Roller değişirse eşleme de PR ile güncellenir. CODEOWNERS incelemesini zorunlu tutma kararı, iki hesabın hakları ve akış test edildikten sonra verilir.

## Bozuk birleşim / geri dönüş
`main` bozulursa yeni özellik birleşimini durdurun. Son çalışan commit'i ve sorunu belgeleyin. Kullanıcının onayıyla hatalı görev commit'ini geri alan ayrı revert PR hazırlayın; paylaşılan main'e reset/force push yapmayın. Revert de güncel main üzerinde derlenip ilgili akışla test edilir; bağımlı görevler varsa körlemesine geri alınmaz. GitHub'a gönderilmemiş dosyalar ve ignore edilen sanat kaynakları GitHub yedeğinde yoktur; kaynak arşivini ayrıca koruyun.

## Pratik günlük akış
Göreve başlamadan mevcut PR/görevleri kontrol et → güncel main'den onaylı branch → küçük değişiklik → test → commit onayı → yetkili push/PR → diğer geliştirici incelemesi → güncel birleşim testi → yetkili merge. Oyun sonunu bekleyerek büyük branch biriktirme. Bir görev branch'i birleşince sonraki görev için tekrar kullanma.

## Yasir'in başlaması
Hazırlık commit/push/merge edildikten sonra güncel main'i al; README'deki Unity sürümünü kullan; Git LFS pull ve yerel Git kurulumunu çalıştır; Foundation kontrolünü geçir; görev dosyasını oku; ilk görev branch'ini açmak için onay al. Ege'nin bilgisayarındaki yerel uncommitted dosyalar sana aktarılmış sayılmaz.
