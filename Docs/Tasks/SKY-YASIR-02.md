# SKY-YASIR-02 — Ege skybox'ının bina branch'ine aktarılması

- Sorumlu Yasir; inceleyen Ege. Tek day1–4 sahne düzenleyicisi Codex/Yasir.
- Hedef branch codex/yasir-gunler-binalar; başlangıç HEAD 4e13cec. Kullanıcı bu hedef branch'e aktarımı açıkça istedi; yeni branch açılmayacak.
- Kaynak origin/codex/ege-skybox, güncel fetch sonrası 5f4cae3. Kaynağın SKY-01 görev kaydı okundu; önceden kullanıcı onaylı görselin shader/materyali alınır, yeni AI görseli üretilmez.
- Başlangıç hedef working tree temizdi; bina yerleşimleri 4e13cec ile mevcut.
- Yalnız Art/Skybox klasör metası ve UndertowOvercast.mat/.png, UndertowSky.shader, ilgili metalar git restore --source --worktree ile GUID korunarak aktarıldı. Index'e stage edilmedi. Kaynak Editor araçları BuildMapFix bağımlılığı taşıdığı için alınmaz; harita/Fix sahnesi ve diğer commitler merge/cherry-pick edilmez.
- Uygulama kapsamı: day1, day2, day3, day4 RenderSettings.skybox bağlantısı; gerekirse oyuncu kameralarında Skybox clear flag. Binalar, ışık ve ambient/fog, efektler, etkileşim ve gün akışı korunacak. Final sahneleri değişmeyecek.
- Yeni yerel Editor uygulama/kontrol aracı ve bu görev kaydı görev kapsamındadır. Commit/push yetkisi yok.
- Durum: Aktarılan assetlerin Unity importu ve sahne bağlantısı bekleniyor.

## Uygulama ve doğrulama — 10.11.2026
- Durum: Commit onayı bekliyor.
- Aktarılan PNG gerçek LFS içeriğiyle alındı (1770083 byte); SHA256 kaynak branch'in LFS oid değeriyle birebir eşleşti. Materyal, doku, shader ve metaların kaynak GUID'leri korundu.
- Yeni yerel Editor aracı ApplyEgeSkyboxToDays.cs ile dört gün açık Unity 6000.3.9f1 üzerinden kaydedildi. Kaynak InstallUndertowSkybox/BuildMapFix araçları alınmadı. Başlangıç sahne kopyaları Artifacts/EgeSkyboxDays/Before içindedir.
- Git sahne diff'i her gün için yalnız m_SkyboxMaterial GUID değişimi içerir; toplam 4 satır ekleme/4 satır çıkarma. Kamera clear flag zaten Skybox olduğundan kamera alanı değişmedi.
- PASS: sahne düzenleme öncesi/sonrası 3201/3238/3287/3273 korumalı bileşenin EditorJson verisi aynı. Ambient/fog/reflection ayarları aynı. Kanıt Artifacts/EgeSkyboxDays/Apply.txt.
- PASS: dört gerçek sahneyi sırayla yükleyen Play kontrolü 121 frame'de tamamlandı; her gün ana kamera Skybox çiziyor, materyal/doku/Shader geçerli, ShaderUtil hata yok. Sunum evresi Search'e geçip geri döndüğünde skybox aynı kalıyor. Her gün 49 bina korunuyor. Kanıt PlayChecks.txt.
- PASS: Day1_Street.png ve Day1_Sky.png görsel olarak incelendi; kaynak bulutlu gökyüzü render alıyor, pembe/eksik shader görülmedi. Diğer günler için de Street/Sky görüntüleri üretildi.
- PASS: ProjectSettings.asset ve EditorBuildSettings.asset görev farkı yok. Harita/Fix/final sahneleri ve oyun runtime kodu değişmedi; merge/cherry-pick yapılmadı.
- Foundation ve python -B -m unittest discover -s Tools/tests -v: YAPILAMADI; Python çalıştırılabilir dosyası bulunamadı. Bağımsız PC build ve tam hikâye/QTE/final regresyonu yapılmadı.
- Kullanılan gökyüzü kaynak SKY-01'deki özel yarımküre shader yaklaşımını aynen korur; fiziksel HDRI veya yeni ortam ışığı bake'i değildir. Işık/bake verisi yeniden üretilmedi.

## Teslim / devir
Commit ve push yapılmadı, yetkisi yok. Stage edilmemiş dosyalar: aktarılan skybox asset/meta dosyaları, dört gün sahnesi, yerel Editor aracı/metası ve bu görev kaydı. Sonraki adım kullanıcı commit onayı. Hedef branch codex/yasir-gunler-binalar üzerinde kalındı; önce açık olan Day1 sahnesine dönüldü.
