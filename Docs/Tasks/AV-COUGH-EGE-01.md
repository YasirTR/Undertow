# AV-COUGH-EGE-01 — Sigara sonrası öksürük

- Ege. Kullanıcı seçimiyle aktif `Cutscene+yasir-birleştirme3` branch’inde uygulandı.
- Kullanıcının 2,456 saniyelik MP3 kaydı, aynı dosya içeriğiyle `Assets/_Undertow/Resources/SmokingCough.mp3` altında.
- Day 1 açılışı ve evdeki kullanım, Day 2 ayna ve Day 3 kullanımı aynı sigara animasyonu sonu tetikleyicisini kullanır. Parkta dört karakter nefes verdikten sonra kendi konumlarından öksürür.
- Ses mevcut Efekt Sesleri ve genel ses ayarına bağlı. Park ve Day 3 kararma sonrası sahne yüklemeden önce öksürüğün bitmesini bekler.
- Değişiklikler `SmokingCough.cs`, `PowderUseGesture.cs`, `DayTwoStreetSequence.cs`, `DayThreeFlow.cs`, ses dosyası ve ilgili Unity meta dosyalarında.
- İzole Unity Play Mode testi Day 1 açılışını ve tekrarlanan kullanımı, Day 2 aynasını, parktaki dört karakteri, Day 3 kararmasından Day 4’e geçişi ve Efekt Sesleri sıfıra indirildiğinde öksürüğün sustuğunu doğruladı.
- Foundation kontrolü ve 13 Python testi geçti. PC build ve kulakla ses miksajı kontrolü yapılmadı.
