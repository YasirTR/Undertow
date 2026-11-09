# SKY-01 — Undertow onaylı gökyüzü

- Sorumlu / Fix sahnesi düzenleyicisi: Ege. Tarih: 10.11.2026.
- Branch: codex/ege-skybox, başlangıç edab037. Kullanıcı yeni branch ve skybox uygulamasını onayladı; commit/push henüz onaylanmadı.
- Yeni varlıklar: Assets/_Undertow/Art/Skybox; InstallUndertowSkybox ve UndertowSkyboxChecks editör araçları. Değişen sahne yalnız Scenes/Sandbox/Ege/Fix.unity.
- Diğer model/meta, MainMenu taşıma, ışık verisi ve Build Settings değişiklikleri başlangıçtan beri kullanıcıya aittir ve korunur.

## Tasarım ve uygulama

Kaynak: kullanıcı tarafından onaylanan, built-in image_gen ile üretilmiş exec-06aa82c0-65c4-473a-b86c-6d170762d5c5.png. Projeye UndertowOvercast.png olarak kopyalandı. Tasarım: kirli mavi-gri alçak bulutlar, örtülü ay, az miktarda mor ve amber şehir parlaması. Yeni görsel üretilmedi.

Kaynak görsel tam küresel HDRI değildir. Özel skybox shader'ı resmi üst yarımküreye eşler; boylam kenarlarını simetrik karıştırır, tepeyi sakin renge yumuşatır ve ufuk altını tek renk sis tonuna geçirir. Bu yöntem görseli HDRI ışık ölçümüne dönüştürmez. Parlaklık 1.15, yön 35 derece; Inspector'dan değiştirilebilir. Ana kamera Skybox clear flag kullanır. Mevcut iç mekân ışıkları, efekt profilleri ve ışık bake verileri yeniden üretilmedi. Ana menü/sahne yükleme hedefleri değiştirilmedi.

Shader ve materyal yalnız Fix'e atanır; ortak pipeline/paket ayarı değişmez. Kaynak panorama, shader, materyal ve metalar birlikte teslim edilmelidir. Başlangıç sahne yedeği Artifacts/SkyboxBackup altındadır.

## Doğrulama

Unity 6000.3.9f1, ayrı Artifacts/BlockoutValidation projesi. SkyboxInstall.log exit 0 / SKYBOX_INSTALL_PASS. Street/Sky/Seam görüntüleri incelendi. Play Mode kamera, materyal/texture referansı, shader desteği, mipmap/clamp ayarları ve görsel evre geçişinde skybox korunmasını denetler. Sonuç aşağıya kaydedilir. PC build ve uzun manuel oynanış yapılmadı.

PASS: SkyboxPlay.log exit 0 / SKYBOX_PLAY_PASS. Oyuncu kamerası, shader desteği, doku ayarları ve efekt evre değişiminde skybox korunması doğrulandı. Foundation 41 belge/meta/GUID ve 13 regresyon testi geçti. Önceden mevcut SearchDatabase indeksleme istisnası ayrıca sürüyor. Test edilmiş Fix sahnesi ve tüm skybox varlıkları metalarıyla aktarıldı; kaynak Fix için eşzamanlı değişiklik hash kontrolü geçti. Commit/push yapılmadı.

10.11.2026: Kullanıcı skybox branch'inin commit ve push edilmesini açıkça onayladı. Paylaşım öncesi Fix sahnesinin test kopyasıyla SHA256 eşleşmesi doğrulandı; yalnız SKY-01 kapsamındaki dosyalar stage edilir. Diğer kullanıcı değişiklikleri kapsam dışıdır.
