# Day 1 evde Powder kullanım animasyonu

- Sorumlu Ege. `codex/ege-powder-animation-test` üzerinde Day 1 oyuncusu ve evdeki `home.drug.use` etkileşimi düzenlendi.
- Başarılı paket kullanımı, mevcut tüketim kaydından sonra oyuncudaki `PowderUseGesture` bileşenini tetikler. Sağ kol, mevcut Animator pozu üzerine kodla yaklaşık 1.08 saniye boyunca katmanlanır. Animator Controller varlıkları ve satıcı olayı kendi akışlarını kullanır.
- Unity Play Mode testinde ev paketinin gerçek etkileşim metodu çağrıldı. Tüketim kaydı, paketin kapanması, elin hedefe yaklaşması ve temel poza dönmesi doğrulandı. Tam hikaye ve PC build çalıştırılmadı.
- İlk kamera kontrolünde karakterin kendi eli görünmediği için birinci şahıs testine basit kamera eli ve kolu eklendi. Bu görseller yalnız animasyon boyunca açık. Foundation ve 13 test geçti.

## El modeli, nefes ve duman

- İlk şahısta karakter modelinden ayrılan ve kendi dokusunu kullanan el görünür. Hareket süresi 1.57 saniye; el bileğinin dönüşü ve kısa bekleme nefesle eşlendi.
- `powder-breath.wav` bu prototip için sentezlenen çekiş ve nefes verme sesidir. Mevcut efekt sesi seviyesini kullanır.
- Nefes verme sırasında altı yumuşak parçacık yükselerek dağılıyor. Duman dünya uzayında ve yaklaşık bir saniye içinde sönüyor. Evdeki Powder bağlantısı kullanılıyor.
- Day 1 sahnesinde el, ses ve shader varlıkları bileşene bağlı. Unity Play Mode testinde el hareketi, sesin başlaması ve duman parçacıkları doğrulandı. Tam hikaye ve PC build çalıştırılmadı.

## Kullanıcının ses kaydı ve hareket ayarı

- `sigara içme.mp3` doğrudan `powder-use-inhale.mp3` olarak içe alındı ve Day 1’de evdeki kullanım hareketine bağlandı. Unity, kaydı 1.78 saniye ve mono olarak yükledi.
- El, ağza kavis çizerek yaklaşıyor. Bilek yükselirken dönüyor ve el biraz daha uzun süre görünür kalıyor. El geri inerken 12 duman parçacığı çıkıyor. Parçacıklar yukarı çıkarken büyüyor ve sönüyor.
- Unity Play Mode testi ses kaydının oynadığını, elin kalkıp geri indiğini ve dumanın evde görünür olduğunu doğruladı (`Artifacts/PowderUserAudio.log`). PC build alınmadı.

## Day 3 entegrasyonu

- Bu sürümde tüketim Day 1 ve Day 3 akışlarında bulunuyor. Day 3’te paketi aramadan sonra toplamak yalnız kilitleme adımını açıyor. Kapıyı kilitleyip aynayı kullandıktan sonraki tüketim, Day 1 ile aynı el, MP3 ve dumanı oynatıyor.
- Day 3 kararması el hareketi tamamlanınca başlıyor ve mevcut Day 4 geçişini kullanıyor. Day 2 ve Day 4 akışlarında Powder tüketim adımı bulunmuyor.
- İzole Unity Play Mode kontrolü arama sonu durumundan başlayıp gerçek toplama, kilit, ayna ve kullanım etkileşimlerini çalıştırdı. Toplamada efektin başlamadığı, tüketimde MP3 ve duman, hareket bitmeden ekranın kararmadığı ve Day 4’ün yüklendiği doğrulandı (`Artifacts/DayThreePowder.log`). Tam arama akışı ve PC build çalıştırılmadı.
