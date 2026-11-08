# NIGHT-YASIR-01 — Dört evrede dış ortam gece görünümü

- Sorumlu: Yasir. Branch: `codex/4-hafta-gorevler`; başlangıç HEAD `4b7940b`. Mevcut ışıklandırma çalışmasının devamı; kullanıcı aynı branch'i ve dört evrenin hepsini açıkça onayladı.
- Sahne düzenleyicisi: Codex/Yasir. Kapsam yalnız `Assets/_Undertow/Scenes/Game/Phases/` içindeki dört evre; sandbox ve prefablar düzenlenmedi.
- Başlangıçtaki kullanıcı Phase02 değişiklikleri Unity üzerinden kaydedilip korundu. Çalışma sırasında kullanıcı Assets/GettedUp.cs dosyasını da değiştirdi; bu dosyaya müdahale edilmedi.

## Yapılanlar

- Koyu lacivert gökyüzü, soğuk ve düşük şiddetli ay ışığı, gece ambient ve sis rengi. Yön ışığı 1.3 yerine 0.18 şiddetinde, yumuşak gölgeli ve yukarıdan aydınlatacak açıda.
- İç mekân/sokak lambalarının ve yol/obje parlama ayarlarının değerleri korunur. Genel ambient değişimi iç mekânın dolgu ışığını da azaltır; iç mekân lambaları bağımsız kalır.
- BlockoutAtmosphereTrial her kare gündüz rengini geri yazdığı için dört evrenin kendi fog/ambient hedefleri ve geri dönüş için tutulan renkleri geceye çevrildi. Mevcut Volume ağırlığı, postprocess profili ve pipeline ayarları değişmedi.
- Araç evreleri geçici additive açıp kaydetti; başlangıçta açık sahneleri koruyup Phase02'ye döndü. Sonradan kullanıcı başka sahneye geçtiyse tekrar zorla açılmaz.
- Editor menüsü: Undertow > Lighting > Apply night lighting to all four phases. Tek seferlik Temp istek dosyası yalnız açık bir evre sahnesi ve Edit Mode varsa import sonrası çalışır; aksi durumda reddeder. İstek uygulamada tüketildi.

## Dosyalar

- `Art/LightGuidance/NightSky.shader`, `PhaseNightSky.mat` ve Unity metaları.
- `Editor/ApplyPhaseNightLighting.cs` ve metası.
- Phase01_FirstUse, Phase02_Withdrawal, Phase03_Search, Phase04_AskForHelp sahneleri ve bu görev kaydı.

## Kontroller

- PASS: Açık Unity 6000.3.9f1 içinde C# derlemesi ve sky shader kontrolü; dört sahne Unity üzerinden kaydedildi. Artifacts/PhaseNightLighting-result.txt: her evre için PASS ve ALL_FOUR_PHASES_SAVED.
- PASS: Her sahnede ambient RGBA(0.045,0.065,0.115,1), PhaseNightSky ve bir yön ışığı. Her sahnede baked lightmaps=0; eski gündüz bake'i geceyi aydınlatmıyor.
- PASS: HEAD ile Light bileşeni karşılaştırmasında dört sahnenin her birinde yalnız yön ışığı değişmiş; tüm point/spot iç mekân ve sokak lambaları korunmuş.
- YAPILAMADI: Foundation ve Python unittest; iki komut Python bulunamadığı için başlayamadı.
- YAPILMADI: Dört evrede tam Play Mode/yürüyüş testi ve PC build. Görsel son kontrol henüz tamamlanmadı.
- Commit/push/merge yapılmadı.
- PASS: Phase01 dış ortamı Scene View üzerinden görsel olarak kontrol edildi; koyu gökyüzü, soğuk dolgu ve sıcak yönlendirme izi birlikte görünüyor. Diğer üç evrede uygulama raporu ve sahne değerleri doğrulandı; ayrı görsel/Play kontrolü yapılmadı.
- PASS: Dört sahne için git diff --check temiz.
- Ayrı mevcut hata: Son Console kaydı Assets/GettedUp.cs:21 içindeki OnStateExit NullReferenceException. Bu dosya görev sırasında kullanıcı tarafından değiştiriliyordu; gece shader/ayar koduna ait değil ve bu görevde değiştirilmedi. Editor Graphs/Inspector domain reload hataları da mevcut.
