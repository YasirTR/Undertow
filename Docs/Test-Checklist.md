# Doğrulama listesi

Her kontrolün sonucu PASS / FAIL / YAPILMADI / UYGULANAMAZ olarak görev kaydına yazılır. Uygulanamaz gerekçesi belirtilir. Henüz olmayan oyun testlerini başarılı işaretleme.

## Her görev
- Başlangıç Git durumu ve kullanıcı değişiklikleri kaydedildi mi?
- Diff yalnız görev kapsamını içeriyor mu; conflict marker, sır veya üretilmiş cache var mı?
- Belge/link değişimi için `Tools/Check-Foundation.ps1`.
- Kontrol aracı değiştiyse `python -B -m unittest discover -s Tools/tests -v`: geçici depolarda hata yakalama regresyonları. İşlemler gerçek deponun index'ini değiştirmez.
- Foundation: GDD içerik/pointer kimliği, görev referansları, GUID tekrarları, kod conflict işaretleri ve case-only yol çakışmalarını denetler. Missing script/serialized referansların tümünü çözmez; Unity kontrolü gerekir.
- Kod/asset değiştiyse Unity Console derleme hatasız mı, missing script/reference var mı?
- İlgili EditMode/PlayMode testleri varsa çalıştır; yoksa uygun manuel davranış kontrolünü kaydet.
- Sonuç, yapılamayan kontrol, bilinen sorun ve commit sorusu.

## Oynanış uygulanınca regresyon
1. Hareket/kamera; pause ve input tekrar açılması.
2. Etkileşim menzili/highlight, kilitli/açık/kapalı kapı; yinelenen etkileşim.
3. Mücevher yalnız bir kez alınır; doğru iz görünür; görev ilerler.
4. Satıcıdan ilk aynaya akış; önkoşul atlanamaz; evre bir kez değişir.
5. Ayna yalnız kendi görüntüsünü bozar; yeni evrede doğru karakter görünümü.
6. Anne durumları/baş sınırları ve kararlaştırılmış görünme sonucu.
7. Arama objeleri reset olur; fizik/animasyon ilerlemeyi kilitlemez.
8. Evre görsel/ses geçişi, düşük efekt ayarı, QTE metni okunurluğu.
9. QTE başarı/başarısızlık, duraklatma, iki final; hastane kamera hareketi.
10. Yeni oyun/tekrar açma eski görev/eşya/abonelik durumunu taşımıyor.
11. Model değişiminden sonra prefab bağlantısı/collider/ölçek korunuyor.

## Birleştirme / teslim
Başka değişiklik main'e geldiyse son birleşim sonrası etkilenen kontroller tekrarlanır. Hedef işletim sistemi kararı sonrası PC build açılır, iki final ve menüler denenir. FPS/çözünürlük/minimum PC D19'dan alınır. GitHub Foundation CI, Unity testinin veya build'in yerine geçmez.
