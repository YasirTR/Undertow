# Hazırlık incelemesi — 19.10.2026

Kapsam: mevcut hazırlık görevinin devamı; GDD'nin sayfa numaralı metni, önceki görsel inceleme, öğretmenin H01–H16 geri bildirimi, iş planı, Git/AI kuralları ve kontrol araçları karşılaştırıldı. Kaynak PDF değiştirilmedi. Bu kayıt oyun sistemlerinin uygulandığı veya hatasızlık garantisi verildiği anlamına gelmez.

## Bulunan ve giderilen eksikler
| Bulgu | Düzeltme | Doğrulama |
|---|---|---|
| Farklı AI'larda bağlam ve yetki kaybı | Tek AGENTS.md kaynağı, CLAUDE.md import, AI-Handoff ve görev devir alanları | Import/dosya/link kontrolü; Claude uygulaması çalıştırılmadı |
| İlk evre kapı/satıcı/HUD hazır olmadan planlanmış | DOOR-01, NPC-00, HUD-00 ve açık SLICE-01 önkoşulları | Plan elle GDD evre 1 ile karşılaştırıldı |
| Kamera sallanması CAM-01 referansı karşılıksız | CAM-01 eklendi | Geri bildirim görev ID kontrolü |
| Evre 2/3 ve başlangıç entegrasyonu örtük | BOOT-01, PHASE-02/03 görevleri ve kabul ölçütleri | Akış/bağımlılık incelemesi |
| Karantina Assets içinde ve Unity hemen import edebilir | Assets dışında ignore edilen IncomingAssets; inceleme sonrası Unity test alanı | Belgeler ve gitignore kontrolü |
| Kontrol yalnız belge/metanın varlığını denetliyordu | Kopya/geçersiz GUID, code conflict, dosya adı case çakışması, GDD kimliği, görev referansı kontrolü | İzole regresyon testleri |
| CODEOWNERS yazarın kendi alanına yönleniyordu | İnceleme karşı geliştiriciye yönlendirildi; görev sahibi Team-Ownership'te | Dosya eşleme incelemesi |
| Commit/push/merge ayrımı ve model devri yeterince belirgin değil | Handoff, birleşim sonrası test, rollback ve GitHub kapıları | Collaboration güncellendi |

## GDD kapsam eşlemesi
- Sayfa 4–10 hikaye/4 oynanış evresi/iki final: Game-Design + FLOW/SLICE/PHASE/END. 3 aşama–4 evre ve iki Son 1 kaynak tutarsızlıkları değiştirilmedi; karar kaydı açık.
- Sayfa 11 mekanikler: PLAYER/DOOR/INT/SEARCH/MIRROR. Ayna bakışının her seferinde gün bitirmemesi sözleşmede açık.
- Sayfa 12–13 layout: LAYOUT/DRESS; park kapsamı D10; kamera D04.
- Sayfa 14–19 karakter/objeler: Asset-List + ART; arkadaş sayısı, animasyon adları ve üretici atamaları açık. Model üretimi başlamadı.
- Sayfa 20 UI: HUD/UI; ses + öğretmen etkisiyle görsel azaltma. PC işletim sistemi, girdi ve dil kararları açık.
- Sayfa 21 atmosfer: FX/CAM/AUDIO/LIGHT; ilk normal görünüm ile ilk kullanım profili ayrılıyor; ayna efekti global değil.
- Sayfa 22–30 görsel referanslar ve flowchart: orijinal PDF korunuyor; metin dökümü görsellerin yerine geçmez.
- Sayfa 31 iş planı: Production-Plan revize öneri; her işin tek geliştirici sorumlusu var, artist/AI üreticisi atamaları onay bekliyor. Takvim garanti değil; önce küçük çalışan teslim.

## Teknik sınırlar / kapanmamış işler
1. GitHub main ve hazırlık branch'i hâlâ başlangıç commit'inde; hazırlık dosyaları commit/push edilmedi. Başka bilgisayarda hazır sayılmaz.
2. Kimliksiz GitHub API okuması 404 verdi. Bu, repo yok veya koruma kapalı kanıtı değildir. Git remote erişimi çalışıyor; admin/yazma hakları ve branch protection doğrulanamadı. Koruma etkinleştirildi denemez.
3. Workflow'un çağırdığı Python kontrolleri yerelde test edildi; GitHub Actions henüz çalışmadı. Zorunlu check ancak sunucuda oluşup doğru adı doğrulandıktan sonra seçilmeli.
4. Unity derlemesi/Play Mode/PC build çalıştırılmadı; oyun kodu/sahnesi değişmedi. İlk oyun tesliminde Unity testi, ilk build tesliminde ayrı hedef PC testi şart.
5. Claude/diğer AI kurulmadı; yönerge dosyası hazırlamak modelin uyduğunu kanıtlamaz. Oturum başında kuralları özetleyip kapsamı doğrulaması istenir.
6. Kamera, hedef OS, arkadaş/park kapsamı ve diğer açık kararlar kullanıcıya aittir. İnceleme bunları otomatik onaylamadı.
7. Önceden kalan üç Unity değişikliği bu görevden ayrı tutuluyor. Yeni bir branch'e geçmeden sahipleriyle sonuçlandırılmalı.

## Kabul kapıları
- Hazırlık teslimi: yerel kontroller + kullanıcı commit onayı; sonra ayrı push/PR/merge yetkisi.
- Ortak başlangıç: hazırlık main'e birleşmiş, Yasir güncellemiş ve kendi kurulum kontrolünü geçmiş.
- İlk oyun görevi: ilgili tasarım kararları kapalı, görev/sahne sahibi belli, yeni branch onaylı.
- Birleştirme: diğer geliştirici incelemesi, güncel main ile uyum, değişikliğe uygun test. Unity testinin yokluğu Foundation PASS ile örtülemez.

## Resmi teknik kaynaklar
- Claude ortak kural importu: https://code.claude.com/docs/en/memory
- GitHub PR/approval/status ve güncel branch koruması: https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches

İnceleme sonuçlarının komut kanıtları SETUP-001 görev kaydında tutulur.
