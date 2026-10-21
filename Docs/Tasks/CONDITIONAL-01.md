# CONDITIONAL-01 — Yasir sahnesi gün ve konum koşullu olay prototipi

- Sorumlu: Yasir
- İnceleyen: Ege
- Durum: Unity Play kontrolü bekliyor
- Branch ve başlangıç HEAD: Başlangıçta `codex/yasir-mirror-prototype`, `8672720`; kullanıcı isteğiyle `Yasir-1.hafta_görevleri` olarak yeniden adlandırıldı.
- Branch tercihi: Kullanıcı mevcut branch'ten devam edilmesini açıkça istedi (21.10.2026).
- Kapsam: Yasir sandbox sahnesinde bir nesnenin E etkileşimini gün ve oyuncu konumuyla sınırlamak.
- Değişen dosyalar: `Assets/_Undertow/Scripts/Progression/ConditionalEventPrototype.cs`, metası ve `Assets/_Undertow/Scenes/Yasir.unity`.
- Sahne düzenleyicisi: Yasir sahnesi; Ege blockout sahnesi/prefabları değiştirilmedi.
- Sınır: Bu, Ege'nin genel etkileşim sisteminin yerine geçmez. Ortak API, görev/evre ve kalıcı kayıt kararı verilmedi. Olay sonucu Inspector'daki `On Triggered` bağlantısıyla seçilir.

## Başlangıç durumu

Ayna prototipi ve karakter kamerası bağlantıları aynı branch'te commit edilmemiş durumdaydı. Kullanıcıya ait `Mobile_RPAsset.asset`, `.vsconfig` ve `SceneTemplateSettings.json` değişikliklerine dokunulmadı.

## Yapılanlar

- `ConditionalEventPrototype`: Kamera merkezinden nesnenin collider'ına E ile bakış, `requiredDay` eşitliği ve oyuncu kökünün `areaCenter` çevresindeki yarıçapta olması birlikte gerekir.
- Koşul sağlanırsa `UnityEvent onTriggered` bir kez çağrılır; varsayılan tek seferlik koruma ve Console kaydı vardır. `TryTrigger()` daha sonra ortak etkileşim sistemi tarafından çağrılabilir.
- Yasir sahnesindeki test `Cube` nesnesine örnek bağlandı: gün 1, küp merkezi çevresinde 2,5 m yarıçap, karakterin kamerası ve oyuncu kökü. `On Triggered` henüz boş; istenen eylem Inspector'dan bağlanmalıdır.

## Kontroller

- PASS: Foundation kontrolü (bundled Python 3.12.14 ve Git yolu ile).
- PASS: `python -B -m unittest discover -s Tools/tests -v`, 13 test.
- PASS: Sahne metninde yeni bileşen ve kamera referansı birer kez var; yinelenen fileID yok.
- YAPILMADI: Unity kapalı olduğu için yeni C# derlemesi, Console ve Play davranışı denenmedi.

## Teslim ve sonraki adım

Unity'de test küpüne bakıp E bas: gün 1'de alan içindeyken Console'da koşullu olay kaydı olmalı; alan dışında veya gün 2'de olmamalı. Ardından `On Triggered` alanına örneğin bir GameObject'in `SetActive` eylemi bağlanıp sonuç doğrulanmalı. Olay koşulunun kalıcı kimliği/tekrar açılış davranışı ve Ege'nin etkileşim sistemiyle entegrasyon ayrıca koordine edilmeli. Kullanıcı commit ve branch yeniden adlandırma onayı verdi; push/merge yapılmadı.
