# Ege / Yasir — kim neyi yapar?

Bu temel dağılım GDD iş planından türetilmiştir. Yeni işlerin sahipliği görev açılırken doğrulanır. “Sorumlu” tek kişidir; inceleyen diğer geliştiricidir. Model üretimi atamaları ekip onayı bekler.

GitHub hesapları: Ege `@egedemmir` (kullanıcı doğruladı), Yasir `@YasirTR` (depo sahibi). CODEOWNERS dosyası eklendi; yazma yetkisi ve main korumasının yerine geçmez.

| Alan | Sorumlu | İnceleyen | Planlanan dosya alanı |
|---|---|---|---|
| Layout/blockout, oyuncu, kamera | Ege | Yasir | Scenes/Sandbox/Ege, Scripts/Player |
| Etkileşim, kapı, çekmece, toplama, toz izi | Ege | Yasir | Scripts/Interaction, ilgili prefablar |
| UI, efekt yoğunluğu, Volume, ses uygulaması | Ege | Yasir | Scripts/UI, Scripts/Presentation |
| Işıklandırma | Ege (yeni plan) | Yasir | Işık/profil varlıkları; ana sahne sahipliğiyle koordineli |
| Görev, evre, olay akışı | Yasir | Ege | Scripts/Progression, Data |
| Anne/satıcı davranışı ve animasyon bağlama | Yasir | Ege | Scripts/NPC, ilgili prefablar |
| Ayna davranışı ve yalnız ayna efekti | Yasir | Ege | Scripts/Mirror, aynaya ait render varlıkları |
| QTE, finaller, hastane akışı | Yasir | Ege | Scripts/Endings |
| Layout giydirme ve ana akış bütünleştirme | Yasir | Ege | Scenes/Game; Ege'nin blockout tesliminden sonra |
| Core/sözleşme/paket/proje ayarı | Görevi alan kişi | Diğer geliştirici | Değişiklik önceden görevde belirtilir |

Yollar planlanan `Assets/_Undertow/` köküne göredir. Hazırlık aşamasında oyun klasörleri/sahneleri oluşturulmadı; ilk ilgili görevde Unity ve meta dosyalarıyla birlikte oluşturulacak.

## Sahne ve prefab çalışma kaydı
Her görev dosyasına düzenlenecek sahne/prefab ve tek düzenleyicisi yazılır. Önce açık PR'lar ve görev kayıtları kontrol edilir. Bu kayıt gerçek dosya kilidi değildir; iki kişinin eşzamanlı başlaması engellenmez, ekip teyidi gerekir.

- Blockout sırasında ana layout düzenleyicisi: Ege.
- Giydirme sırasında, blockout birleştirildikten sonra: Yasir.
- Her geliştirici kendi test sahnesini kullanır; ortak sahneyi eşzamanlı değiştirmez.
- Giydirme ile ışıklandırma aynı sahnede ise ardışık görev yapılır.

## Görsel üretim
GDD'de Satenay/Nihal'e aynı karakter ve sokak işleri tekrar atanmış. Bu atamalar onaylı görev kabul edilmez. AI üretimi dahil her modelin bir teslim sorumlusu Asset-List'e yazılacak. Öneri: Satenay anne/satıcı + salon/hastane; Nihal ana karakter/varyasyonlar + oda. Sokak, park ve arkadaşlar kapsam kararı sonrası obje bazında atanacak. Ege/Yasir'in asset entegrasyon sorumluluğu model üretim sahipliğinden ayrıdır.

## Yapılanları nasıl göreceğiz?
Her iş `Docs/Tasks/<ID>.md` içinde tutulur: sahibi, branch'i, dosyalar, yapılanlar, testler, durum. Şablon TEMPLATE.md'dir. Başlangıç kaydı SETUP-001.md'dir. Ortak devasa günlük yerine görev bazlı dosya kullanılır; böylece Ege ve Yasir aynı günlük satırlarında çakışmaz.
