# PHASES-01 — GDD dört evre sahne taslakları

- Sorumlu: Yasir; inceleyen: Ege. Tarih: 02.11.2026.
- Durum: Dört sahne üretildi; görev/evre geçişleri bağlanmadı.
- Branch ve başlangıç HEAD: `codex/yasir-qte-giydirme`, `c9ab00cb3f523d4544c85d99c8e5749ff817a719`.
- Branch yetkisi: Kullanıcı aynı branch'te devam edilmesini açıkça istedi.
- Kaynak: GDD sayfa 6–10; D11 dört evreyi aday alır ama hikâye özetiyle uzlaştırma bekler. D13 arama sonucunu, D14 QTE değerlerini açık bırakır; bu görev bunları karara bağlamaz.
- Tek sahne düzenleyicisi: Yasir. Kopyalama kaynağı mevcut `Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity` sahnesidir. Kaynak sahne düzenlenmedi.
- Çıktılar: `Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity`, `Phase02_Withdrawal.unity`, `Phase03_Search.unity`, `Phase04_AskForHelp.unity` ve metaları. Dört sahne Build Settings'e eklendi.
- Her çıktı güncel giydirme ortamı, oyuncu/etkileşim bileşenleri, QTE bileşeni ve kaynakta zaten bulunan kullanıcı değişikliklerini taşır. Yalnız oyuncu başlangıcı GDD akışına göre ayrıldı: Evre 1 sokak `(-18, 0.1, 7)`; Evre 2 yatak odası `(-15, 0.1, -14)`; Evre 3 yatak odası `(-16, 0.1, -14)`; Evre 4 yatak odası `(-15, 0.1, -15)`. Her sahnede başlangıç yerini belirten `PHASE_*` kökü bulunur.
- Editor aracı: `Assets/_Undertow/Editor/BuildGddPhaseScenes.cs` ve Unity meta dosyası. Tekrar üretim, önceki denemeden kaldığı doğrulanan dört blockout taslağını denetler ve giydirme sahnesinden yeniler; başka bir sahne hedeflenmez.
- Başlangıç kullanıcı diff'i: `Yasir Giydiirme.unity` içinde yol Visual Y konumu ve QTE bileşeni eklenmişti. Bu fark korunmuştur; kaynak sahne commit'e alınmayacak.
- Kapsam sınırı: Sahne kopyaları GDD bölümlerinin oynanış hedefleri/ilerlemesi, evreye özgü görsel-ses durumu, anne davranışı, arama sonucu veya QTE sonuç geçişlerini uygulamaz. QTE bileşeni yalnız kaynak sahneden kopyalanmıştır.

## Kontroller

- PASS: Unity 6000.3.9f1 açık Desktop projesindeki Progression menü aracıyla dört sahneyi giydirme sahnesinden kaydetti. `Editor.log`: `UNDERTOW_GDD_PHASE_SCENES_FROM_YASIR_DRESSING_PASS count=4` ve her sahne başlangıç konumu.
- PASS: Editor aracı derlendi; Unity menüsünde `Rebuild phase scenes from Yasir dressing` göründü.
- PASS: Dört sahne yaklaşık 1.5 MB; her birinde giydirme içeriği, oyuncu, QTE bileşeni ve kaynak sahnedeki iki kullanıcı değişikliği mevcut. Build Settings dört sahne yolunu içeriyor.
- PASS: Kaynak `Yasir Giydiirme.unity` diff'i işlem öncesi ve sonrasında korundu.
- YAPILMADI: Unity Play Mode, her sahnede görsel/yürüyüş doğrulaması ve PC build.
- YAPILAMADI: `Tools/Check-Foundation.ps1`; makinede Python yorumlayıcısı bulunmadı, Windows Store Python kısayolu başlatılamadı.
- YAPILAMADI: Python unittest regresyonları; aynı nedenle Python çalıştırılamadı.

## Teslim

- Commit onayı: Kullanıcı aynı iş için “commit et” dedi; yalnız bu görev dosyaları stage edilir. Kaynak giydirme sahnesindeki kullanıcı diff'i hariç tutulur. Push/merge yetkisi yok.
- Sonraki adım: GDD hedeflerini progression akışına bağlama ayrı bir kapsamdır; D11, D13 ve D14 kararları bekliyor.
