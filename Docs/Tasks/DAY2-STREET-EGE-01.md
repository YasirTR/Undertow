# DAY2-STREET-EGE-01 — Satıcı ve park sekansı

- Sorumlu Ege, inceleyen Yasir. Branch `codex/ege-day2-street-cutscenes`, başlangıç `4ba57bb`.
- Akış: Day 2 ev çıkışı ve kararma → ayrı sokak sahnesi → oyuncu ışıklı rotayı yürür ve satıcıya E ile etkileşir → dış kamerada paket ve ödeme el değiştirir → kararma → parkta ana karakter ve üç arkadaşın sigara hareketi ve dumanı → kararma → Day 3 uyanışı.
- Yeni sahne `Assets/_Undertow/Scenes/Sandbox/Ege/Day2_StreetCutscenes.unity`. Day 2 ev sahnesinde hedef bu sahnedir. İki dış kamera planı aynı Camera bileşenini ve sahnedeki ayrı konum işaretlerini kullanır.
- `DayTwoStreetSequence` var olan Humanoid rig'lerinde kolları pozlar. Paket, ödeme ve sigara görselleri sahneye özel geçici geometridir. Park dumanı mevcut PowderSmoke shader'ını kullanır. Çekim sırasında oyuncu kontrolü devre dışıdır ve duraklatma menüsü akışı durdurur.
- Day 2 ev, Day 2 sokak ve Day 3 oyuncusuna Day 1'deki yürüyüş klibi bağlandı. Day 3'ün mevcut PowderUseGesture bağlantısı korundu. Day 1 dosyasındaki elde yapılmış yerel değişiklik bu göreve ait değildir.
- Commit ve push için Ege'nin onayı bekleniyor.

## Doğrulama

- Unity 6000.3.9f1 izole Play Mode koşusu geçti. Evde ayna, kahvaltı, mücevher ve çıkış tetiklerinden başlayan test, ev kapısının kapanmasıyla sokak sahnesinin yüklendiğini doğruladı. Sokak rotasının çizgisi oluştu, bel hizasındaki segment taramasında engel görülmedi, satıcının gövdesine nişan alındı ve etkileşim ikinci kez tetiklenmedi.
- Dış kamera Display 1'e çıktı ve oyuncu kontrolü çekim boyunca kapalıydı. İki kamera planı render edilip incelendi. Parkta dört sigara görseli ve duman parçacıkları doğrulandı. Day 3 uyanışı, ardından kullanım durumunda mevcut PowderUseGesture tetiklenmesi doğrulandı.
- Foundation ve 13 Python testi geçti. Test koşusunda yürüyüş kliplerinin sahnelere bağlı olduğu denetlendi. Baştan sona manuel klavye turu, işitsel denetim ve PC build yapılmadı. İzole editörde mevcut Unity Search indeksleme istisnası görüldü.
- Yerel test kanıtı `Artifacts/DayTwoStreetDelivery.log`, `Artifacts/DayTwoTrade.png` ve `Artifacts/DayTwoPark.png`.

## Tek elle alışveriş ve zemin revizyonu

- Aktif Day 1 satıcısının `Untitled.fbx` modeli, Humanoid rig'i, Animator Controller'ı ve `MAT_Dealer` materyali iki Day 2 sahnesine aktarıldı. Etkileşim kökü yerinde tutuldu. Modelin boyu Day 2 kadrajına ve el değişimine göre ayarlandı.
- Her iki karakter sadece sağ elini kullanır. Oyuncu önce parayı verir. Eller çekildikten sonra satıcı paketi uzatır. Sol kollara sekans tarafından poz uygulanmaz.
- Sokak rotası asfalt ve kaldırımın görsel mesh'lerinden ölçülen yüzey yüksekliğine göre güncellendi. İşaretler 17 noktayla yüzeyden yaklaşık 5,5 cm yukarıda tutulur.
- Unity Play Mode'da Day 1 satıcı rig'i, nişan alma, önce ödeme ve sonra paket, park geçişi ve Day 3 uyanışı doğrulandı. Rota ve el değişimi render kareleri incelendi. Yerel kayıt `Artifacts/DayTwoRevisionPlay.log`.

## Day 1 ana haritası ve ayna elleri

- Day 2 sokak sahnesindeki Day 1 ana harita kopyası `Day1_MainMap` altında. Day 1 kaynak sahnesinden yollar, binalar, park, ev, sis ve çevre dekoru alındı. Day 2 satıcı, park çekimi, kontrol ve geçiş nesneleri ayrı tutuldu. Day 1 kaynak sahnesindeki yerel kullanıcı değişikliği commit kapsamının dışında.
- Sokak rotası yeni haritanın asfalt ve kaldırım yüzeylerine göre tekrar ölçüldü.
- Day 2 ayna animasyonunda birinci şahıs eli ve aynaya yansıyan gövde farklı kamera katmanlarından çizilir. Dünya modelinin katmanı animasyon tamamlandığında veya kesildiğinde geri yüklenir.
- Son Play Mode koşusunda ayna kamera maskeleri, Day 1 ana harita nesneleri, satıcı etkileşimi, iki tek elli aktarım, park ve Day 3 uyanışı doğrulandı. Sokak, satıcı ve park kadrajları render edilip incelendi. Yerel kayıt `Artifacts/DayTwoMainMapPlay.log`.
