# Day 1 evde Powder kullanım animasyonu

- Sorumlu Ege. `codex/ege-powder-animation-test` üzerinde Day 1 oyuncusu ve evdeki `home.drug.use` etkileşimi düzenlendi.
- Başarılı paket kullanımı, mevcut tüketim kaydından sonra oyuncudaki `PowderUseGesture` bileşenini tetikler. Sağ kol, mevcut Animator pozu üzerine kodla yaklaşık 1.08 saniye boyunca katmanlanır. Animator Controller varlıkları ve satıcı olayı kendi akışlarını kullanır.
- Unity Play Mode testinde ev paketinin gerçek etkileşim metodu çağrıldı. Tüketim kaydı, paketin kapanması, elin hedefe yaklaşması ve temel poza dönmesi doğrulandı. Tam hikaye ve PC build çalıştırılmadı.
- İlk kamera kontrolünde karakterin kendi eli görünmediği için birinci şahıs testine basit kamera eli ve kolu eklendi. Bu görseller yalnız animasyon boyunca açık. Foundation ve 13 test geçti.
