# Üretim planı

Haftalar GDD'nin göreli takvimidir, kesin teslim tarihi değildir. Kapsam/kapasite ekipçe onaylanmalı. Aynı haftadaki işler bağımlılık sırasıyla yürür. Sorumlu sütunu uygulama sahibidir; model üreticileri ayrı kaydedilir.

| ID | Hedef zaman | İş | Sorumlu | Bağımlılık | Kabul ölçütü |
|---|---|---|---|---|---|
| SETUP-001 | Hazırlık | Belgeler, Git/AI kuralları, hazırlık branch'i | Ege | Kullanıcı yetkisi | Kaynaklar korunur, kontrol geçer; commit ayrıca onaylanır |
| PLAN-01 | Geliştirme öncesi | D04–D20 açık kararları önceliklendir | Ege | Yasir ile tasarım incelemesi | Bloklayan kararlar kayıtlı; her assetin bir sahibi |
| LAYOUT-01 | 2 | Sokak/ev blockout; park kararına göre alan | Ege | Kamera, park, PC kontrol kararı | Rota, kapı genişliği, kamera ve etkileşim mesafesi denenir |
| PLAYER-01 | 2 | Hareket/kamera/etkileşim temeli | Ege | Kamera kararı | Kendi sahnesinde yürür, bakar, bir objeyle etkileşir |
| FLOW-01 | 2 | Görev/evre/olay temeli | Yasir | Sözleşme incelemesi | Görev sıralı ilerler, yinelenen olay çift geçiş yapmaz |
| BOOT-01 | 2 | Oyun başlangıcı, sahne geçişi ve yeni oyun sıfırlaması | Yasir | FLOW-01, D11/D16 | Tek durum sahibi; sahne tekrarında eski görev/dinleyici kalmaz |
| DOOR-01 | 2 | İlk evre için oda kapısı ve kilit temeli | Ege | PLAYER-01 | Kapı kapatılır/kilitlenir; görev olayı yalnız bir kez gönderilir |
| NPC-00 | 2 | Geçici satıcı etkileşimi | Yasir | PLAYER-01, FLOW-01 | Animasyon beklemeden konuşma/alım önkoşulu ilk evreyi açar |
| HUD-00 | 2 | Geçici görev metni ve etkileşim bildirimi | Ege | FLOW-01 | İlk evrede oyuncu bir sonraki amacı görebilir |
| MIRROR-01 | 2 | Normal ayna + yalnız yansıma bozulması prototipi | Yasir | Kamera, model ihtiyacı | Kamera/karakter doğru görünür; bozulma ekranın kalanına yayılmaz |
| FX-01 | 2 | URP mevcut ayar kontrolü, Volume geçiş denemesi | Ege | Kamera | Normal/efektli görünüm arasında kontrollü geçiş |
| SLICE-01 | 2 sonu hedef | Satıcıdan ilk aynaya tek evre | Yasir | LAYOUT-01, PLAYER-01, FLOW-01, BOOT-01, DOOR-01, NPC-00, HUD-00, MIRROR-01, FX-01 | Geçici varlıklarla ilk evre baştan sona oynanır; önkoşullar bitmeden tamamlandı sayılmaz |
| INT-01 | 3 | Kapı temelini genişletme, çekmece/highlight/bilgilendirme | Ege | PLAYER-01, DOOR-01 | Kilit/aç/kapa ve menzil durumları doğru; ilk evre bozulmaz |
| INT-02 | 3 | Toplama ve toz izi | Ege | Eşya listesi, INT-01 | Toplanan eşya tekrar alınmaz; doğru iz görünür |
| NPC-01 | 3 | Satıcı, anne durumları, baş takibi | Yasir | Animasyon/rig teslimi, D12 | Evreye uygun poz; kafa sınırları doğal; görev engeli doğru |
| SEARCH-01 | 3 | Arama/fotoğraf/belge/nesne dökülmesi | Ege | D13, INT-01 | Kontrollü reset; objeler takılıp akışı engellemez |
| FX-02 | 3 | Tüm evre profilleri | Ege | FX-01, FLOW-01 | Her evre doğru profili alır; normal başlangıç ayrı |
| CAM-01 | 3 | Kamera sallanması ve azaltma bağlantısı | Ege | PLAYER-01, D17 | Ekran profilinden bağımsız; düşük yoğunlukta QTE/görev okunur; Cinemachine kararı ayrı paket incelemesiyle |
| PHASE-02 | 3 | İkinci evre, kahvaltı, mücevher ve kaçış akışı | Yasir | SLICE-01, INT-02, NPC-01, D12 | Görünme sonucu ve evre bitişi karara uygun; sıra atlanamaz |
| PHASE-03 | 3 | Üçüncü evre, eksilen ev, arama, kapı/ayna/blackout | Yasir | PHASE-02, SEARCH-01, D13 | Arama sonucu ile sonraki kullanım tutarlı; dördüncü evreye tek geçiş |
| AUDIO-01 | En geç 3 | Müzik/ses kaynağı, lisans, dönüşüm prototipi | Ege | Ses listesi | İlk/bozulmuş müzik ve temel çevre sesleri hazır |
| END-01 | 3 kaba / 4 ince | QTE, iki final, hastane geçişi | Yasir | D14, FLOW-01; tam entegrasyon PHASE-03 sonrası | İzole QTE prototipi erken; bütün oyundan iki son da geçici görsellerle erişilebilir |
| UI-01 | 3–4 | Menü, duraklatma, ses ve efekt azaltma | Ege | Girdi ve QTE kararları | Pause/input doğru; düşük efektle oyun tamamlanabilir |
| ART-01 | 2–4 | Karakter, varyasyon ve animasyon teslimleri | Yasir (entegrasyon) | D04/D07/D09, üretici ataması | AI-Asset-Pipeline kontrolleri geçer |
| ART-02 | 2–4 | Çevre modeli + doku + materyal | Yasir (entegrasyon) | Liste ve üretici ataması | Her asset Unity'de doğru ölçek/materyalle açılır |
| DRESS-01 | 4 | Layout giydirme | Yasir | Blockout birleşti, ART-02 | Collider/etkileşim/rota korunur |
| LIGHT-01 | 4 | Evre ışıkları ve ince görsel ayar | Ege | DRESS-01 sahne teslimi | Hedefler okunur; gölge/ayna/efekt maliyeti ölçülür |
| AUDIO-02 | 4 | Ses entegrasyonu ve miks | Ege | AUDIO-01, evre akışı | Geçişler, ses ayarı, pause davranışı doğru |
| QA-01 | Her görev / 5 | Regresyon, performans, son build | Yasir | Tüm akış; Ege kendi alanını düzeltir | İki final, menüler ve hedef PC build kontrolü |

## Öncelikler
Önce açık kararlar → blockout + temel bağlantı → ilk evre → tüm oyunun kaba akışı → giydirme/ince ayar. QTE ve final riski 4. haftanın sonuna bırakılmaz. Ses seçimi 5. haftaya kalmaz. Erken test başarısızsa yeni içerik yerine ilgili temel düzeltilir.

Henüz SETUP-001 dışındaki hiçbir görev başlamadı. Görev açarken TEMPLATE.md kopyalanır; branch açma onayı alınır. Satenay/Nihal'in poster/trailer işleri GDD'de 5. haftadadır; ayrı üretim sahibine atanacak, oyun geliştirici görevi sayılmaz.

## Kapasite ve paralel çalışma
2. hafta artık gerçek önkoşulları gösterir; takvim garantisi değildir. Ege'nin kamera/kapı/HUD ile Yasir'in görev/başlangıç/NPC işleri ayrı test sahnelerinde yürür. Ortak sözleşme önce netleşir. Haftaya yetişmiyorsa kozmetik işi ertele; testleri atlama. Yasir'in entegrasyon + NPC + finaller + giydirme yükü yüksek: aynı anda yalnız bir ana uygulama görevi açılır. Asset üreticisi belli olmayan işler AI tarafından otomatik Ege/Yasir'e atanmaz.
