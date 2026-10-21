# MIRROR-01 — Yasir sahnesi ayna prototipi

- Sorumlu: Yasir
- İnceleyen: Ege
- Durum: İlk yansıma ve tüketim koşulu görüldü; karakter kamerasına geçişin Play kontrolü bekliyor
- Branch: `Yasir-1.hafta_görevleri` (kullanıcının isteğiyle `codex/yasir-mirror-prototype` branch'inden yeniden adlandırıldı)
- Kapsam: Yasir sandbox sahnesinde geçici küp üzerinde yansıma ve koşullu ayna etkileşimi.
- Dosyalar: `Assets/_Undertow/Scripts/Mirror/PlanarMirrorPrototype.cs`, `Assets/_Undertow/Scripts/Mirror/MirrorDayInteractionPrototype.cs`, `Assets/_Undertow/Scripts/Progression/PrototypeDayProgression.cs`, `Assets/_Undertow/Scenes/Yasir.unity` ve yeni klasör/script metaları.
- Dokunulmayacak: Ege blockout sahnesi, paketler ve mevcut görev sistemleri.
- Açık sınır: Gün sayacı yalnız bu sandbox oturumunda yaşar; oyun evresi, kayıt, sahne geçişi ve yalnız aynadaki bozulma henüz bağlanmadı. Genel etkileşim sistemi Ege'nin alanıdır.

## Yapılanlar

- RenderTexture kullanan, kamerayı yüzey düzlemine göre yansıtan `PlanarMirrorPrototype` bileşeni eklendi.
- Yasir sahnesine geçici `MirrorCube_Prototype` eklendi.
- Küpün materyali prototip bileşeni tarafından çalışma zamanında yansıma dokusuyla besleniyor.
- Yansıma kamerası, kaynak kameranın ayna düzlemine göre sanal karşılığında her karede güncelleniyor. URP tek kamera render isteği kullanılıyor.
- Test küpü ayna önüne, ana kamera aynayı gören konuma alındı. Aynanın kendisi render isteği sırasında gizleniyor; diğer aynı katman nesneleri korunuyor.
- Hatalı ters yüz çizimi kaldırıldı; tek yüzlü Plane de yansımaya katılıyor.
- Yasir sahnesindeki aynaya BoxCollider ve `MirrorDayInteractionPrototype` eklendi. Ana kamera aynaya bakarken ve menzildeyken E etkileşir.
- `PrototypeDayProgression` tüketim koşulu ve gün sayacının tek sahibidir. Gerçek tüketim sistemi ileride `MarkDrugConsumed()` çağırabilir; sandbox'ta C tuşu yalnız test içindir.
- Tüketimden önce E günü değiştirmez. Başarılı etkileşimde ekran kararır, gün bir kez artar, tüketim bilgisi sıfırlanır ve ekran açılır. Tekrar E basışı aynı geçişi çoğaltmaz.
- Aynanın yansıma ve merkezden bakış etkileşimi, Yasir sahnesine eklenen `Player_Blockout_FirstPerson/Main Camera` bileşenine bağlandı. Önceki sabit kamera sahnede korunup devre dışı bırakıldı; böylece yalnız karakter kamerası ve ses dinleyicisi etkin.

## Kontroller

- PASS: Unity 6000.3.9f1 Editor Play/Game görünümünde ayna içinde test küpü ve Plane gözle görüldü (21.10.2026). Yeni C# derleme hatası görülmedi.
- PASS: Yeni scriptler Unity'ye import edildi; sahnede Progression bileşeni ve Play/Game görünümünde Gün 1 test satırı görüldü.
- KISMİ: Önceki Play oturumunun Unity Editor günlüğünde tüketim sonrası gün 2 ve gün 3 kayıtları ile tüketim koşulu yokken engelleme kaydı görüldü. Fade'in görsel akışı ve yeni karakter kamerası bağlantısı henüz Play'de doğrulanmadı.
- PASS: Sahne metninde karakter Camera bileşeni bir kez tanımlı, iki ayna bileşeni de ona bağlı; eski kameraya kaynak referansı ve yinelenen sahne fileID'si yok.
- PASS: `git diff --check`.
- PASS: Foundation kontrolü, bundled Python 3.12.14 ve Git yolu ile çalıştırıldı. `python -B -m unittest discover -s Tools/tests -v`: 13 test geçti. Unity derlemesi/Play testi yapılmadı.
- Bilinen ayrı sorun: Unity alt çubuğunda Burst önbellek DLL yükleme hatası görünüyor; ayna davranışı doğrulamasını engellemedi.
- Yapılmadı: Küp yerine gerçek ayna modelinin pivot/normal yönü doğrulaması.
- Yapılmadı: performans ve farklı PC testi.

## Sonraki adım

Unity Game görünümünde karakter kamerasıyla aynaya dönüp önce E (gün 1 kalmalı), sonra C ve E (kararma/açılma ve gün 2), sonra tekrar E (gün 2 kalmalı) dene. Ayna kadrajı ve menzili dışındayken E'nin etki etmediğini, karakter hareket ettikçe yansımanın perspektifinin güncellendiğini kontrol et. Sonra gerçek tüketim davranışını `MarkDrugConsumed()` çağrısına bağla. Gerçek ayna modelinde yüzey normalini ve hedef PC performansını ayrıca doğrula.
