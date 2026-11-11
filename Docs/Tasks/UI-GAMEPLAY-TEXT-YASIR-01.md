# UI-GAMEPLAY-TEXT-YASIR-01 — Oyun açıklamalarını gizleme

- Sorumlu Yasir/Codex; inceleyen Ege. Kullanıcı `codex/yasir-oyun-ici-yazilar` branch açılmasını onayladı. Başlangıç HEAD a92323fbad09c2b4839c25b8cb164490c8705f7e; çalışma ağacı temiz.
- Kapsam: PlayerInteractor açıklama kutusu ve E/F yanındaki eylem sözcükleri; Label_ adlı blockout TextMesh açıklamaları; prototip QTE/final açıklamaları; Week4Sandbox başlangıç görünürlüğü. Menü/butonlar, E/F göstergeleri, QTE tuş/sayaçları ve hikâye final alıntısı korunur.
- Efekt paneli silinmez: mevcut serialize edilmiş showHelp değerinden bağımsız Awake'te kapalı başlar, mevcut F10 toggle ile açılıp kapanır. Efekt hotkey davranışı korunur.
- Dosyalar: Scripts/Interaction/PlayerInteractor.cs; Scripts/Presentation/Week4/Week4Sandbox.cs; Scripts/Presentation/GameplayTextVisibility.cs ve metası; Scripts/Endings/PrototypeEndingScreen.cs ve PrototypeQte.cs; ilgili Editor test aracı ve metası; bu görev kaydı. Sahne/prefab/material düzenleme yok.
- Çalışma zamanı sahne yükleme hook'u yalnız Label_ isimli TextMesh renderer'larını kapatır; GameObject/mesaj/hikâye verisi silmez. Aynı sahne yeniden yüklendiğinde tekrar uygulanır; menü UI.Text öğeleri etkilenmez.
- Kontroller ve teslim: sürüyor; commit/push yetkisi yok.

## Sonuç — 12.11.2026
- Uygulandı: PlayerInteractor mesaj kutusu ve E/F yanındaki Etkileşim/Kilitle/Kilidi aç sözcükleri çizilmez. DrawKey E/F çizimi korunur; kompakt modda kilitli ama F ile açılabilir kapıda F göstergesi kaybolmaz. Etkileşim/mesaj/hikâye verisi silinmedi, yalnız sunum kaldırıldı.
- Label_ önekli TextMesh renderer'ları her sahne yüklemesinde çalışma zamanında kapatılır. UI.Text, Button, Slider, menü prefabları ve sahneler değiştirilmedi. Gerçek finalin hikâye alıntısı korunur; prototip finalin açıklaması çizilmez, ENTER kalır. Prototip QTE açıklama cümleleri yerine tuş ve sayısal süre/ilerleme korunur.
- Week4Sandbox Awake showHelp=false; F10 mevcut InputSystem yolu üzerinden ToggleHelp çağırır. Panel ve efekt fonksiyonları korunur, serialize edilmiş eski true başlangıcı aşılır.
- PASS: açık Unity 6000.3.9f1 runtime/Editor derlemesi ve gerçek Play Mode testi: MainMenu + dört gün (5 sahne), gün başına 9 blockout açıklama etiketi gizli, menü/butonlar ve dolu metinleri mevcut, efekt paneli kapalı başlıyor. Gün 1 ToggleHelp iki çağrıda açılıp kapanıyor. Artifacts/GameplayTextChecks/Result.txt.
- İlk test aracında Key sabitiyle enum adı çakışması derleme hatası giderildi. Sanal F10 enjeksiyonu odak dışında açılmayı doğrulayamadı; SyntheticKeyTestError.txt eski denemedir. Son test doğrudan F10'un çağırdığı ToggleHelp yolunu doğrular; fiziksel F10 tuş basışı yapılmadı/doğrulanmadı. Başarılı fiziksel tuş testi olarak raporlanmaz.
- PASS: Foundation, 13 Python unittest ve git diff --check. Kontroller bundled Python 3.12 ile yapıldı; Windows sandbox geçici Git depoları için normal izin kullanıldı.
- Statik kontrol: E/F DrawKey çağrıları ve etkileşim girdi yolu duruyor; MenuController/menü/buton asset diff'i yok. E/F'nin tüm nesnelerde ekran görüntülü görsel testi, prototip QTE/final ekranlarının görsel testi ve tam hikâye/build testi yapılmadı.
- Durum: uygulandı; commit onayı bekleniyor. Sahne/prefab/material değişikliği yok; commit/push yapılmadı.
- Kullanıcı “at comit” diyerek bu görevin commit edilmesini onayladı. Son commit öncesi Foundation ve diff-check tekrar geçti. Push/merge yetkisi yok.
