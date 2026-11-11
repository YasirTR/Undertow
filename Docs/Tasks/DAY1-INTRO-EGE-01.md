# DAY1-INTRO-EGE-01 — Day 1 açılışı ve ayrı ayar girişleri

- Ege. Kullanıcı seçimiyle aktif `Cutscene+yasir-birleştirme3` branch’inde uygulandı.
- Ana menüde Oyna, Day 1'i yükler. Sahne açılışı kararma, kısa kamera paraziti ve karanlık ön planda birinci şahıs sigara hareketini gösterir. Kamera karardıktan sonra normal sahne görüntüsü ve oyuncu kontrolü geri gelir.
- Açılış mevcut sigara hareketini, dumanı, sesi ve RetroCameraLook efektini kullanır. Kamera geçici olarak ön planı çizer. Açılış sırasında hareket ve etkileşim kapalıdır. Parazit mevcut görsel efekt yoğunluğu ayarına bağlıdır.
- Ana menüde Ses Ayarları ve Görüntü Ayarları ayrı butonlarla kendi panellerini açar. Bu butonlardan girildiğinde Geri ana menüye döner. Ayarlar panelinden açılan alt panellerin Geri yolu Ayarlar panelidir.
- Unity Play Mode doğrulaması geçti. Menüden Oyna, karanlık elde sigara modeli, duman, parazit, giriş boyunca kilitli kontrol ve sonrasında kontrolün geri verilmesi doğrulandı. Açılış görüntüsü `Artifacts/DayOneIntro.png`.
- Menü regresyonu geçti. Ayrı paneller, Geri, ses tercihlerinin korunması, duraklatma, ana menüye dönüş ve Day 1’i yeniden başlatma doğrulandı. Foundation ve 13 Python testi geçti. PC build alınmadı.
