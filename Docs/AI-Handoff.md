# Modelden bağımsız AI çalışma ve devir düzeni

AGENTS.md ortak kural kaynağıdır. CLAUDE.md yalnız bu dosyayı içe aktarır; iki ayrı davranış listesi tutulmaz. Başka araç AGENTS.md'yi otomatik okumuyorsa kullanıcı başlangıç mesajında açıkça okutmalıdır. Hiçbir modelin bu kuralları eksiksiz uygulayacağı garanti değildir; Git incelemesi ve testler gereklidir.

## Yeni AI oturumu başlangıç mesajı

> Bu klasör Undertow Unity deposudur. Önce AGENTS.md, README.md, Docs/Design-Decisions.md, Docs/Team-Ownership.md ve ilgili Docs/Tasks görev dosyasını oku. Yalnız inceleme ile başla: gerçek depo kökünü, aktif branch'i, HEAD'i, mevcut değişiklikleri, görev sahibini ve bloklayan kararları bildir. Benim görevim: [ID], geliştirici: [Ege/Yasir]. Başka geliştiricinin dosyalarını değiştirme. Yeni görevse branch açmadan sor; devam eden görevse görev kaydıyla eşleşmesini doğrula. Test sonucu olmadan tamamlandı deme; commit için onayımı bekle.

Araç depo dosyalarını okuyamıyorsa ilgili belgeler ve güncel diff kullanıcı tarafından bağlam olarak verilir. Erişimi olmayan AI'nın “dosyayı düzelttim/test ettim” demesi kabul edilmez. Önerdiği kod gerçek branch'te incelenip test edilmeden uygulanmış sayılmaz.

## Devam eden işi başka AI'ya devretme
1. İlk AI'nın dosya yazması ve komutları tamamlanır; aynı checkout'ta iki aktif yazıcı olmaz.
2. Görev kaydı güncellenir: branch, HEAD, yerel dosyalar, test kanıtı, açık hata, sıradaki işlem, izinler. Mevcut konuşma hafızasına güvenilmez.
3. Aynı bilgisayarda yeni AI güncel disk/diff'i tekrar okur; önceki AI'nın özetini doğrular.
4. Başka bilgisayara geçiliyorsa onaylı commit + push gerekir. Commit edilmemiş dosyalar GitHub'da görünmez; geçmiş konuşmayı aktarmak dosyaları aktarmak değildir.
5. Devir aynı görevse yeni branch şart değildir. Yeni görevse yeniden branch onayı gerekir. Önceki görevdeki commit/push yetkisi yeni göreve taşınmaz.
6. Model/araç adı yalnız izlenebilirlik içindir; daha güçlü model olduğu varsayımıyla inceleme atlanmaz. Özel bellekte kalan tasarım kararı, ekip karar belgesinin yerine geçmez.

## İki geliştiricinin eşzamanlı çalışması
- Herkes kendi klonunda; aynı makinede paralel iş gerekiyorsa ayrı worktree/klon ve ayrı Unity proje dizini.
- Başlamadan diğer kişinin açık PR/görev ve sahne sahipliğini kontrol edin. Görev dosyaları görünür ortak kayıt sağlar; dağıtık kilit değildir.
- Aynı sahne/prefab gerekiyorsa görevleri sıraya koyun veya bir taraf test sahnesinde çalışsın. Ayrı branch çakışmayı önlemez.
- Çakışan ortak arayüz gerekiyorsa önce küçük sözleşme görevi birleşir, sonra iki taraf güncel main'i alır. Bir taraf diğerinin henüz birleşmemiş API'sini tahmin etmez.
- Yarısı yapılmış işi tamamlanmış gibi main'e sokmayın. Tek iş çok büyüdüyse bağımsız test edilebilir dilimlere ayırın.

Claude Code uyumluluk kaynağı: https://code.claude.com/docs/en/memory (CLAUDE.md @import). Claude/diğer AI programı burada kurulmadı veya çalıştırılmadı; yalnız ortak proje giriş dosyası hazırlandı.
