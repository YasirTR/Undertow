# Dış mekân sis düzeni

- Sorumlu Ege. `Yasir-birleştirme` branch’inde Day 1, Day 2, Day 3, Day 4 ve iki final sahnesi aynı `DayMapMist` prefabını kullanıyor.
- Mesafe sisi yakın alanın ayrıntısını koruyup uzaktaki binaları yumuşatıyor. Çatılarda hafif katmanlar, harita kenarında daha yoğun sis ve ufukta saydam geçiş bulunuyor.
- Prefabın collider’ı yok. Sahnelere yalnız sis ayarları ve prefab örnekleri aktarıldı.
- İzole Unity Edit Mode’da altı sahnenin sokak ve üstten renderları alındı. Yakın cepheler ve Day 1 rota işaretleri görsel kontrolde okunuyordu. Kanıt `Artifacts/BlockoutValidation/Artifacts/DayMapMist`. Play Mode, PC build ve performans ölçümü yapılmadı.

## Arka bina sıraları

- Day 1–4 ve iki finalde `DayMapBackdrop` prefabı kullanılıyor. Kuzey ve güney sınırının gerisinde mevcut altı apartman modelinden toplam 26 bina var. Daha uzaktaki iki sıra ve cadde sonları birleşik düşük detaylı bina geometrisiyle doluyor. Arka bina sıraları sisin içinde kademeli olarak kayboluyor.
- Arka plan prefabında collider ve oyun bileşeni yok. Uzak kütleler ve arka zemin iki birleşik mesh. Yakın arka binalar gölge üretmiyor.
- Unity Edit Mode’da altı sahne açıldı, materyal ve prefab kontrolleri geçti, sokak ve arka bölge görüntüleri alındı (`Artifacts/BlockoutValidation/Artifacts/DayMapBackdrop`). PC build ve performans ölçümü yapılmadı.
