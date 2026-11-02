# END-01 — QTE ve iki sonuç sahnesi prototipi

- Sorumlu: Yasir; inceleyen: Ege. Tarih: 02.11.2026.
- Branch: `codex/yasir-qte-finaller`; başlangıç HEAD: `a6a74e2c9fe68855b6844565a99ac86c9d1a50f3`. Kullanıcı branch açılmasını açıkça onayladı.
- Durum: Uygulandı; commit onayı ve oyun akışına bağlama bekliyor.
- Kapsam: `Scripts/Endings/PrototypeQte.cs`, `PrototypeEndingScreen.cs`, `Editor/BuildQtePrototype.cs`, `QtePlayChecks.cs` ve metaları; `Scenes/Game/QtePrototype.unity`, `EndingHospital.unity`, `EndingDeath.unity` ve metaları; `ProjectSettings/EditorBuildSettings.asset`.
- Tek sahne düzenleyicisi: Yasir. Mevcut Ege/Yasir sandbox sahneleri değiştirilmedi. `.vsconfig` ve `archive.zip` kullanıcı dosyalarıdır, korunur.
- Kaynak: GDD sayfa 10, D14/D15, System-Contracts QteResolved taslağı. Başarı hastane, başarısızlık boş sandalye/ölüm sonucu. Bu sahneler geçici sunumdur; final sinematiği değildir.
- QTE sahnesinde Space 8 kez, 6 saniye içinde basılır. Tuş, basış sayısı, süre, sonuç sahne yolları Inspector'dan değiştirilebilir; değerler D14 tasarım kararı sayılmaz. Tek çözüm ve tek sahne yükleme koruması vardır. Pause menüsü açıkken giriş/süre işlemez; sayaç unscaled time kullanır.
- QTE kendi sonucu için `Resolved(bool)` olayını bir kez üretir; dinleyen görev/evre yönetimi eklenmedi. Prototipte sonuç doğrudan ilgili sahneyi yükler. Sonuç ekranında Enter ana menüye döner.
- PASS: Unity 6000.3.9f1 batch derlemesi ve üç sahnenin Unity üzerinden oluşturulması (`Artifacts/QteBuild.log`, `QTE_PROTOTYPE_CREATED`).
- PASS: Play Mode testinde başarı `EndingHospital`, başarısızlık `EndingDeath` sahnesini yükledi; iki olay sonucu doğrulandı (`Artifacts/QtePlay3.log`, `QTE_PLAY_CHECKS_PASS`). İlk test kontrolünün Play geçişindeki callback kaybı düzeltildi; bu ürün hatası değildi.
- YAPILMADI: Fiziksel klavye ile süre dolumu, pause ile etkileşim, paketlenmiş PC build, hastane kamera hareketi ve ana oyun akışına tetikleyici bağlama. QTE sahnesi Build Settings'e eklendi ve doğrudan açılarak denenebilir.
- Sonraki adım: D14 değerleri belirlendikten sonra 4. evreye QTE başlangıcı bağlanır; final sahneleri gerçek sahneleme ile geliştirilir. Commit/push/merge yapılmadı.
- PASS: Foundation kontrolü ve `git diff --check`. Python regresyonları ilk denemede sandbox geçici dizini erişim hatası verdi; görev içindeki `Artifacts/Temp` kullanılarak tekrar çalıştırıldı ve 13/13 geçti.
- 02.11.2026 kullanıcı “yayınla branchi” diyerek bu görevde commit ve remote branch yayını istedi. Yalnız QTE dosyaları stage edilir; `.vsconfig` ve `archive.zip` kapsam dışıdır.
