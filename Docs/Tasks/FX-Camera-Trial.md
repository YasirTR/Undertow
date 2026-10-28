# FX-Camera-Trial — Karanlık oyuncu kamerası denemesi

- Tarih: 29.10.2026. Sorumlu: Ege. Kullanıcı farklı branch açılmadan mevcut branch'te deneme istedi.
- Branch: codex/ege-interaction-foundation. Sahne: GddInteractionBlockout.unity. Önceki torbacı model yerleşimi korunur.
- Amaç: Mouthwashing'i çağrıştıran soluk, kirli ve karanlık kamera atmosferi denemesi; referans oyunun birebir shader/renk eşleşmesi iddiası yoktur.

## Ayarlama / geri alma

Hierarchy: Player_Blockout_FirstPerson > Main Camera > Camera_DarkTrial. Volume Weight varsayılan **0.85**. **0** önceki kamera görünümüne döner; objeyi kapatmak da etkiyi kaldırır. Aynı objede Profile üzerinden değerler düzenlenir. Ayrı bir ayarlar menüsü eklenmedi.

- Yeni profil: Assets/_Undertow/Art/Blockout/PlayerDarkCameraTrial.asset.
- Exposure -0.45, contrast 12, saturation -30, hafif sarı/yeşil renk filtresi; temperature -7 / tint -8.
- Neutral tonemapping, Thin1 film grain 0.26 / response 0.65, vignette 0.25 / smoothness 0.65.
- Bloom 0.08 / threshold 1.2; chromatic aberration 0.025. Kamera sallanması, DoF veya hareket bulanıklığı eklenmedi.
- Global Volume önceliği 20; kamera altındaki objede mevcut Ignore Raycast layer 2 kullanılır. Yalnız oyuncu kamerasının volumeLayerMask'ına bu bit eklendi. Proje layer listesi değiştirilmedi; aynı biti içeren başka kameralar da bu profili görebilir.
- Eski AtmosphereTrial profili, sahne ışıkları ve sis değerleri değiştirilmedi. GDD gün/evre profillerine bağlanmadı; bu yalnız sandbox görünüm denemesidir. Mirror shader yerine geçmez.
- URP post-processing sonrası çizilen E/F göstergeleri karartılmaz.

## Kontroller / teslim

İzole Unity kopyasında render ve doğrulama yapılır. İlk doğrulamada URP render başlamadan Volume stack okunması test aracında NullReferenceException verdi; render/denetim sırası düzeltildi. İlk ACES/-1.1 denemesinde ev içi gölgeleri fazla kapandığı görsel olarak görüldü; Neutral/-0.45 ve daha hafif kontrast ile revize edildi. Son sonuç teslim öncesi aşağıya kaydedilir.

Son sonuç: Unity çıkış 0, DARK_CAMERA_VALID; aktif exposure -0.3825, Weight=0 ile baseline 0 doğrulandı. Torbacı materyal/boy ve 15 etkileşim referansı kontrolleri geçti. Ev içi ve ara sokak önce/sonra görüntüleri Artifacts/BlockoutValidation/Artifacts/CameraDarkPreview içinde; revize görüntüler gözle incelendi, kapı/masa ve sokak yolu seçilebilir kaldı. Test edilen profil dosyasının hash'i ana projeye aktarılanla eşleşti.

Foundation kontrolü ve regresyonları: 13/13 başarılı. Bu değişiklikte elle oynanış ve PC build yapılmadı. Commit/push yetkisi yok; önceki görevlerden yetki taşınmadı. Önceden bulunan Mobile_RPAsset ve Yasir sahnesi bu göreve dahil değildir.


29.10.2026 teslim güncellemesi: Kullanıcı ev düzenlemesiyle birlikte mevcut sahne/branch üzerindeki tüm bekleyen işler için commit onayı verdi. LAYOUT-Home-02 ile birlikte teslim edilir; bu görevde push/merge onayı verilmedi.
