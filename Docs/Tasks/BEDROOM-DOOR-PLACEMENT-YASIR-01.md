# BEDROOM-DOOR-PLACEMENT-YASIR-01 — Oda kapısını komodinden uzaklaştırma

- Sorumlu / dört sahnenin tek düzenleyicisi: Yasir/Codex; inceleyen Ege.
- Kullanıcı mevcut `de4` branch'inde devam edilmesini istedi. Başlangıç HEAD 77c79d25c65fdcb12f83e988ed0988ba8ed942da.
- Önceki ses/kilit/parlama görevleri ve materyal/UI prefabı/Ege sahnesi kullanıcı değişiklikleri korunur. Otomatik stash/reset yok. Bu görevde commit yetkisi yok.
- Kapsam: Yasir day 1–4.unity, Editor/BedroomDoorPlacement.cs ve metası, bu görev kaydı. Ortak prefab/model/materyal düzenlenmez.
- Plan: aktif home.bedroom.door etkileşim kökü ve sabit kasası dünya Z ekseninde -.95m, oda içinden sola. Bedroom_Partition sol/sağ duvar parçalarının boyları ve üst başlığı aynı açıklığa uyarlanır. DECAL_Room_Besiktas eski kapı yerine z=-10.65 alınır. Kapı collider/kol/ses/glow çocukları kökle taşınır; kimlik, hareket açısı ve callback referansları korunur.
- Kontrol: önce/sonra görüntüleri, açıklık kapsül çarpışması, dört sahnenin referansları ve kapı aç/kapat/kilitle/ses Play Mode testi. Foundation ve Python regresyonları.

## Sonuç
Uygulama sürüyor.

## Uygulama ve doğrulama — 11.11.2026
- Uygulandı: dört günde kapı kökü ve sabit kasa Z=-.95m taşındı. Yeni menteşe dünya Z yaklaşık -12.203, kapalı kanat merkezi -11.606. Bölme duvarının beş parçası yeni boşluğa göre taşındı/uzatıldı/kısaltıldı; collider aynı transformla güncellendi. Beşiktaş posteri Z=-10.65, Legend posteri Z=-12.70. Komodin ve pudra paketi yerinde bırakıldı.
- Gün 4'te aynı isimli birden fazla poster vardı; sadece eski oda poster konumundaki eşleşmeler taşındı. İlk uygulama Gün 1–3'ü kaydettikten sonra bu çoğullukta durdu; düzeltme idempotent olarak bu üç günü yeniden kaydırmadan Gün 4'ü tamamladı. FirstApplyError.txt yalnız eski denemenin kanıtıdır; son Apply.txt ve After_day1–4.png günceldir.
- PASS: Unity 6000.3.9f1 derlemesi ve dört gün sahnesinin Unity üzerinden kaydı. İlk uygulamada her açıklıkta .48m çaplı / 1.58m yüksekliğinde kapsülün statik engel kontrolü geçti; kapı kanadı/kasa ve oyuncu collider'ları bu açıklık kontrolünden hariçtir. Bu ölçüm tam oyuncu yürüyüş testi değildir.
- PASS: yeni yerleşimden sonra gerçek Play Mode testinde dört günün oda kapısında aç/kapat, F kilit, kilitli E reddi, kullanıcı açma/kilitleme sesleri, Music/Effects mute/seviye ve pause/resume; 240 ilerleyen kare. Artifacts/DayDoorAudio/PlayChecks.txt son zaman 23:53:02. Hikâye koşulları yalnız geçici test örneğinde ses/hareket kontrolüne hazırlanır; kayıtlı koşullar değişmez.
- PASS: dört sahnedeki tüm yerel fileID referansları çözümleniyor; missing script 0. Önce/sonra blok karşılaştırmasında yeni/silinmiş blok yok; yalnız konum/boyut ve prefab transform override değişiklikleri. Ses, kilit, etkileşim kimliği, hareket açısı ve olay referansları korunur. Artifacts/BedroomDoorPlacement/SceneChanges.txt.
- PASS: After_day3 ve After_day4 görselleri incelendi; kapı komodinden ayrılmış, posterler duvar üzerinde. Önce/sonra görüntüleri ve sahne yedekleri Artifacts/BedroomDoorPlacement içinde.
- PASS: Foundation kontrolü ve `python -B -m unittest discover -s Tools/tests -v`, 13 test; bundled Python 3.12 kullanıldı. Editor kodu diff whitespace kontrolü temiz. Genel sahne diff'lerinde önceki görevlerden Unity boş serialized alan trailing-whitespace bildirimleri bulunur; genel kontrol temiz sayılmaz.
- YAPILMADI: tam hikâye turu, gerçek CharacterController ile yeni açıklıktan manuel yürüyüş, PC build. Diğer iki final sahnesi istenen dört gün kapsamı dışında kaldı.
- Durum: uygulandı, commit onayı bekliyor. Commit/push yapılmadı. Sonraki adım kullanıcı yerleşimi değerlendirir; commit için yalnız bu görevin farkı önceki ses/kilit ve kullanıcı farklarıyla birlikte ayrıca gözden geçirilir.
- Kullanıcı “yapıştır” yanıtıyla bu yerleşim görevinin commit edilmesini onayladı. Dört sahnenin yalnız bu göreve ait transform/duvar prefab override farkları HEAD üzerine ayrı patch olarak hazırlandı; önceki ses/kilit/parlama ve kullanıcı farkları index dışında bırakılır. Push/merge yetkisi yok.
