# Sistem bağlantıları — uygulama öncesi sözleşme taslağı

Bu belge mimari sınırları kurar; aşağıdaki adlar henüz C# API değildir. İlk ortak altyapı görevinde Ege/Yasir kesin imzaları birlikte gözden geçirecek. Şimdiden büyük framework, DI paketi veya global event bus kurulmaz.

28.10.2026: Etkileşim prototipinin gerçek API'si ve sabit nesne kimlikleri [INT-01 görev kaydında](Tasks/INT-01.md) tanımlandı. `InteractionTarget.completed(id, action)` ve `InformationArea.entered(id, action)` uygulanmıştır. Aşağıdaki diğer olay adları taslak olarak kalır; progression entegrasyonu henüz yapılmadı.

| Üreten | Bildirdiği bilgi | Dinleyen | Kural |
|---|---|---|---|
| Etkileşim | InteractionCompleted: kalıcı nesne kimliği + eylem | Görev akışı | Tek başarılı etkileşime tek bildirim; highlight görev ilerletmez |
| Toplama | ItemCollected: eşya kimliği | Görev / çevre görünümü | Aynı eşya ikinci kez toplanamaz; toz izi kontrollü açılır |
| Görev | ObjectiveChanged: görev kimliği + durum | UI | UI görev koşuluna karar vermez |
| Evre | PhaseChanged: önceki/yeni evre | Görsel, ses, NPC, çevre | Geçişe tek sistem karar verir; tetikleyici kendi başına sahne yüklemez |
| Ayna | MirrorObserved: ayna kimliği | Görev/evre | Her bakış evre bitirmez; aktif görev ve evre önkoşulu gerekir |
| QTE | QteResolved: başarı/başarısızlık | Final akışı | Tek sonuç; sürenin duraklatmada nasıl davranacağı açıkça belirlenir |
| Ayarlar | EffectIntensityChanged / ses değerleri | Kamera, ekran efektleri, ses | Düşük efekt modunda görev/QTE bilgisi korunur |

## Durum ve yaşam döngüsü
29.10.2026 UI-01: `Undertow.UI.MenuController.BlocksGameplay` açık menü/yükleme sırasında oyuncu girişini engeller. Duraklatma `Time.timeScale=0` ve `AudioListener.pause=true` kullanır; gelecekteki unscaled-time QTE/görev kodu ayrıca bu bayrağı kontrol etmelidir. `MenuSettings.Changed` parametresiz olaydır; dinleyenler `Master`, `Music`, `Effects`, `VisualEffects` değerlerini okur. `SettingsAudioSource` müzik/efekt kanal seviyesini AudioSource'a uygular; genel ses AudioListener üzerinden uygulanır. Görsel konfor mevcut Volume'ların çalışma zamanı kopyalarında uygulanır; sonradan oluşturulan Volume veya kamera sallanması henüz bu adaptöre bağlı değildir. Ayrıntılar: [UI-01](Tasks/UI-01.md).

- Evre, alınan eşya ve tamamlanan görev durumunun tek sahibi progression katmanıdır; diğer bileşenler kendi çelişkili kopyalarını tutmaz.
- İşlem tekrar çağrıldığında çift eşya, çift gün geçişi veya çift final üretmemeli.
- Subscribe/unsubscribe yaşam döngüsü simetrik olmalı; sahne yeniden açılınca eski dinleyici kalmamalı.
- Nesne adını durum kimliği olarak kullanma. Kimlikler veri kaydında sabit ve benzersiz olmalı.
- Yeni oyun, yeniden sahne açma ve evre tekrarında hangi durumun sıfırlandığını test et. Disk kayıt sistemi kapsamı henüz açık.
- UI, sunum ve ayna render kodu görev sisteminin iç alanlarına doğrudan yazmaz.
- Sözleşme değişikliğinde üreten/dinleyen dosyalar ve test sahneleri görev kaydına eklenir.

## Prefab düzeni önerisi
Etkileşim kökü: kimlik, davranış, collider ve referanslar. Altında Visual: değiştirilebilir mesh/materyal/animasyon. InteractionPoint ve DustTrace gibi bağlantılar sabit kalır. AI model yenilenirken yalnız görsel çocuk değiştirilir; GUID ve etkileşim kökü korunur. Rig değişirse animasyon bağlantıları yeniden doğrulanır.

## Oyun klasörleri (ilk ilgili görevde Unity ile oluşturulacak)
`Assets/_Undertow/{Scenes/Game,Scenes/Sandbox/Ege,Scenes/Sandbox/Yasir,Scripts/Core,Scripts/Player,Scripts/Interaction,Scripts/Progression,Scripts/NPC,Scripts/Mirror,Scripts/Presentation,Scripts/UI,Scripts/Endings,Prefabs,Data,Art/Incoming,Art/Approved,Audio}`

Sahneleri tek seferde parçalama/additive mimari kurma zorunluluğu yok. Önce bir evre ve küçük test sahneleriyle bağlantılar doğrulanır. Assembly definition ve otomatik oyun testleri ilgili kod oluşunca eklenir.
