# GDD-INT-YASIR-01 — GDD etkileşimlerini Yasir koşullarına bağlama

- Sorumlu: Yasir. İnceleyen ve Ege sahnesinin sahibi: Ege.
- Durum: Kod ve sahne bağlantısı hazır; yeni Play kontrolü geçti, Ege'nin eski Play testi güncelleme/inceleme bekliyor.
- Branch ve başlangıç HEAD: `codex/yasir-gdd-interaction-integration`, `a6a74e2`. Kullanıcı ayrı branch/çalışma alanını onayladı (29.10.2026).
- Sahne: `Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity`. Bu görevde tek düzenleyici bu ayrı worktree'dir; Ege'nin sahne sahipliği ve incelemesi korunur.
- Değişen alan: `Scripts/Progression` (izole Editor Play kontrolü dahil) ve GDD etkileşim sahnesi. `Scripts/Interaction`, oyuncu kodu, prefablar ve ortak sistem sözleşmesi değiştirilmedi.
- Bağımlılık: [INT-01](INT-01.md) `InteractionTarget.completed(id, action)` ve `SetAvailable(bool)` sözleşmesi. Yasir'in önceki `PrototypeDayProgression` durum sahibi/gün geçişi yaklaşımı kullanıldı.

## Başlangıç durumu

Asıl `yasir-2` checkout'unda kullanıcıya ait staged `.vsconfig`, `Mobile_RPAsset.asset`, Yasir sahnesinde çatışma işaretleri, `SceneTemplateSettings.json` silinmesi ve `archive.zip` vardı. Bunlar taşınmadı veya değiştirilmedi. Ayrı worktree temiz `a6a74e2` commit'inden açıldı. Bu commit'te Yasir'in önceki progression scriptleri bulunmadığından gerekli gün durumu scripti aynı GUID ile bu branch'e eklendi.

## Yapılanlar

- `PrototypeDayProgression` gün/tüketim durumunu tutar; C yalnız sandbox test tüketimidir ve menü/duraklatmada çalışmaz.
- `GddInteractionConditionsPrototype` Ege'nin E etkileşimine abone olur; ayrı E raycast'i eklemez. `requiredDay` ve oyuncunun seçilen merkez çevresindeki küresel `areaRadius` mesafesi birlikte sağlanır. Tek seferlik tetikleme ve Inspector `onTriggered` sonuç alanı vardır.
- Ayna: gün 1 + yatak odası alanı + tüketim; `Used` sonrası kararma/açılma ile bir kez gün 2'ye geçer.
- Mücevher: gün 2 + eşya çevresi. Yatak: gün 2 + yatak odası alanı. Fotoğraf, belge, arama notu ve iki dolap arama noktası: gün 3 + yatak odası alanı. Kapı/çekmece/dolap temel davranışı Ege kodunda değişmeden kalır.
- Mevcut `requiredContainer` kuralı, hedefleme menzili ve görüş engeli Ege sisteminde korunur. Kural dışı etkileşimlere yeni hikâye sonucu eklenmedi.

## Kontroller

- PASS: Sahne metninde 8 koşul hedefi var, hepsinin fileID'si tanımlı; yinelenen fileID yok.
- PASS: Foundation kontrolü ve `python -B -m unittest discover -s Tools/tests -v` (13/13).
- PASS: İzole worktree'de Unity 6000.3.9f1 batch derlemesi; `Artifacts/GddIntegrationCompile.log` içinde başarılı çıkış, Assembly-CSharp içinde iki progression türü bulundu.
- PASS: Ege'nin eski Edit Mode kontrolü `Artifacts/GddIntegrationEditChecks.log` içinde `INTERACTION_EDIT_CHECKS_PASS`.
- BEKLENEN REGRESYON: Ege'nin eski Play kontrolü, fotoğrafın ilk günden kullanılabilir olduğunu varsaydığı için `Photo unavailable after opening` hatası verdi (`Artifacts/GddIntegrationPlayChecks.log`). Ege'nin test kodu değiştirilmedi.
- PASS: Yeni Yasir Play kontrolü `Artifacts/GddIntegrationConditionsPlay.log` içinde `GDD_INTEGRATION_PLAY_CHECKS_PASS`: tüketim öncesi/alan dışı ayna engeli, alan içinde açılma, tek gün geçişi, gün 2 mücevher ve gün 3 arama kapısı.
- BİLİNEN AYRI HATA: Unity SearchDatabase `ArgumentOutOfRangeException` bu Play koşusunda da göründü; test başarı kaydını engellemedi. Elle görsel fade, HUD ve oyuncu yürüyüş testi yapılmadı.

## Bilinen sınırlar ve sonraki adım

- Alan kontrolü gerçek oda collider'ı değil, yatak odası merkezindeki 4 m küresel yarıçaptır; bu prototip koşuludur.
- Gün 2'den 3'e geçiş bilinçli olarak bağlanmadı: gün bitişi ve evre 2 koşulları tasarım kararı bekliyor. Gün 3 arama kuralları Inspector'dan gün 3 verilerek test edilebilir; kalıcı kayıt yok.
- `onTriggered` olayları varsayılan olarak boş; eşya/kapı kendi yerel Ege davranışını zaten gerçekleştirir. Görev sonuçları ileride bağlanacaktır.
- Play'de tüketim yokken/alan dışındayken ayna engeli, tüketim sonrası tek fade/gün artışı, gün 1 mücevher engeli, gün 2 mücevher toplama ve gün 3 arama koşulları doğrulanmalı. Ege'nin Play testi yeni gün koşuluna göre güncellenecekse Ege koordinasyonu gerekir. Ege sahnesi değiştiği için Ege incelemesi ve aynı sahnede eşzamanlı çalışma koordinasyonu gerekir. Commit, push ve merge yapılmadı.
