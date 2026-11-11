# DAY1-LOCK-GLOW-YASIR-01 — Kullanım öncesi kapı kilidi ve belirgin kapı parlaması

- Sorumlu / tek sahne düzenleyicisi Yasir/Codex; inceleyen Ege. Kullanıcı mevcut `de4` branch'inde devam edilmesini istedi. HEAD `77c79d25c65fdcb12f83e988ed0988ba8ed942da`.
- Durum: Devam ediyor. Önceki AUDIO-DAYS-DOORS-YASIR-01 değişiklikleri, kullanıcı materyali ve Day2_StreetCutscenes/day2/day3 sahne değişiklikleri korunur; commit edilmez.
- Kapsam: yalnız Gün 1 kullanımına kapalı+kilitli oda kapısı önkoşulu; kapı türündeki etkileşim parlamasına daha parlak/geniş kenar. Diğer nesnelerin halo rengi, ortak materyal/shader, Volume ve kapı kullanılabilirlik kuralları korunur.
- Dosyalar: Scripts/Progression/DrugUseOnInteraction.cs; Scripts/Presentation/InteractionObjectGlow.cs ve InteractionAvailabilityGlow.cs; Editor/DayOneDoorLockSetup.cs ve metası; day 1.unity; bu görev kaydı.
- Ortak sözleşme: kilit önkoşulunun sahibi progression DrugUseOnInteraction'dır. Opsiyonel requiredLockedDoor atanmadığı sahnelerde eski davranış sürer. Etkileşim genel katmanına hikâye kararı eklenmez. Kullanım tamamlanma anında koşul yeniden doğrulanır.
- Beklenen: oda kapısı açık/hareketli veya kapalı-kilitsiz ise kullanım yok; kapatıp F ile kilitleyince tek kullanım; kilidi açınca kullanım tekrar engellenir. Gün 1 F istemi görünür olmalı. Kilitli kapı F ile açılabilir kalır.
- Kapı görseli: yalnız Door RGB 2.2 kat, kenar genişliği 1.4 kat, dış katman alfa .35 (.20 yerine); hem yerel hem fallback halo yolu. Nesnenin asıl materyali değişmez.

## Kontroller / teslim
Uygulama ve Unity testleri bekleniyor. Commit/push yetkisi yok.

## Commit teslim kaydı
- Kullanıcı “hepsini commit at” diyerek kalan tüm yerel değişikliklerin dahil edilmesini açıkça onayladı. Push/merge onayı yok.
- Gün 1 oda kapısı requiredLockedDoor alanına bağlandı, F istemi açıldı; kapı açık/hareketli/kapalı-kilitsiz ise paket unavailable, Closed/Locked/Unlocked olaylarında durum yenilenir ve tüketim callback'i koşulu tekrar doğrular. Tek kullanımda target unavailable yapılır. Halo değişikliği iki render yolunda yalnız Door türüne uygulanır.
- PASS: Unity derlemesi; açık/hareketli/kapalı-kilitsiz kullanım reddi, doğrudan Used olayıyla koşulun aşılamaması, F kilidinin kullanımı açması ve F ile kilit açmanın bunu geri alması. Artifacts/DayOneDoorLock/PlayChecks.txt ilk aşama kanıtıdır.
- YAPILMADI: bu görevin son kilitli-tek-kullanım ve görsel testi, fiziksel Escape ile durdurulan UI çalışması sonrası tamamlanmadı. Hazırlanan test sonradan ses testiyle aynı anda çalışmaması için iptal edildi. Tamamlandı olarak raporlanmıyor. Tam hikâye/build testi yapılmadı.
- PASS: Foundation ve 13 Python regresyon testi. Son dört-gün kapı/ses regresyonu yerleşim sonrası 23:53:02'de geçti; bu sonuç eksik tüketim/görsel testinin yerine geçmez.
- Mevcut kullanıcının MAT_PerimeterWire.mat, UndertowMenu.prefab, Day2_StreetCutscenes ve diğer sahne farkları açık toplu commit onayıyla dahil edilir. Genel diff-check Unity boş serialized alanlarında trailing-whitespace bildirir; C# kontrolü temizdir. Önbellek/Artifacts çıktıları dahil edilmez.
