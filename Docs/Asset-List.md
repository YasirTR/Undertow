# Varlık envanteri ve teslimler

Kaynak GDD sayfa 14–19 ve öğretmen geri bildirimi. Listeler kapsam havuzudur; her obje zorunlu üretim değildir. Üretim öncesi tek varlık = tek kayıt ve tek sorumlu. Satenay/Nihal çakışan atamaları onaylanmış kabul edilmez. AI aracı seçilmedi.

## Kayıt şablonu
`ID | ad | mekân/evre | üretici | entegrasyon sahibi | kaynak/araç/sürüm | kullanım hakkı | format | texture/rig/animasyon | alınabilir mi | toz izi mi | bütçe | durum | doğrulama`
Başlangıç durumu: Planlandı / Karar bekliyor. Sonraki durumlar: Üretimde → Karantina → İncelendi → Oyuna entegre → Test edildi. Kaynak/lisans bilinmiyorsa onaylı sayılmaz.

## Karakterler ve animasyon ihtiyacı
| ID | Varlık | İhtiyaç | Durum |
|---|---|---|---|
| CH-PLAYER | Ana karakter | Aynada 4 görünüm; kamera kararına bağlı görünür vücut/rig | Üretici ve kamera bekliyor |
| CH-MOTHER | Anne | TV izleme/oturma, ayakta durma, başı masada oturma; baş takibine uygun rig | Üretici bekliyor |
| CH-DEALER | Satıcı | Idle ve konuşma/alışveriş ihtiyacı | Hareket listesi bekliyor |
| CH-FRIENDS | Arkadaşlar | Sayı, tekrar kullanılabilir model ve görünürlük | Kapsam bekliyor |
| AN-PLAYER | Ana karakter hareketleri | Yataktan kalkma, ayna pozu, arama, sürünme, hastanede baş çevirme adayları | Bu liste “kesin 4” değildir; kamera sonrası isim/sayı onayı |

Her animasyon: hangi rig, loop mu, root motion mu, yaklaşık süre, giriş/çıkış pozu, hangi evre ve kontrol kodu. Ana karakterin yoğun bozulması model/materyal ile ayna shader etkisi olarak ayrı değerlendirilir.

## GDD obje havuzu
- **Oda:** yatak, komodin, gardırop, çalışma masası, eski sandalye, pencere/perde, ampul, kalorifer, halı, kapı, poster, şişe/çakmak/ilaç kutusu/lamba/kitap, kirli sepeti/çamaşır, ayakkabı, çanta, raf, ayna.
- **Salon:** koltuk, orta sehpa, TV/TV sehpası, lambader, yemek masası/sandalyeler, pencere/perde, kitaplık, saat, biblo/kitap/sigara paketi/içecek kutusu, kapılar, kalorifer, halı, saksı, priz/anahtar, ampul.
- **Sokak:** asfalt/kaldırım, binalar, çit, ağaç, sokak lambası, elektrik direği/kablolar, uydu, çöp konteyneri, araba, palet, apartman kapısı, tabela, lastik, poster, çöp/boru/karton.
- **Park (karar bekliyor):** çimen/yürüme zemini, ağaç/çalı, lamba, bank, çöp kutusu, salıncak/kaydırak/oyun kulesi, zincirli çit, duvar, çöp/top/izmarit.
- **Hastane:** yatak, monitör, tekerlekli sehpa, serum/askı, koltuk, kapı, pencere, poster, tavan lambası, fayans, duvar materyali, çöp kutusu, sürahi/bardak/ilaç şişesi/rapor. Final kuşu ayrı varlık.
- **Akışın ek gereksinimleri:** mücevher, kahvaltı/ekmek, eski fotoğraf, okul başarı belgeleri, arama kalıntısı (D13), toz izi dokuları/decalleri.

## Etkileşim ve iz matrisi
| Obje | Etkileşim | Alınabilir | İz | Karar |
|---|---|---|---|---|
| Mücevher | Toplama | Evet, GDD | Temiz toz izi | Yüzey/decal üretilecek |
| Sonraki evrelerde eksilen salon eşyaları | Evreyle görünürlük | Liste kesin değil | GDD'de var | Hangi eşya ve hangi yüzey tek tek atanacak |
| Çekmece/dolap | Aç/kapa/ara | Hayır | Gerekmez | Pivot/collider/animasyon |
| Fotoğraf/belgeler | Aramada ortaya çıkma/kenara atma | Envanter belirsiz | Belirtilmemiş | Kontrollü hareket prototipi |
| Kapı/ayna/yatak | İşleve özel | Hayır | Gerekmez | Kimlik ve etkileşim noktası |

## Ses ve sunum varlıkları
İlk kullanım müziği ve bozulmuş varyantı; nefes, kulak çınlaması, saat, ayak sesi, kapı/çekmece/obje, çevre, diyalog/annenin yardım çağrısı, hastane/kuş ihtiyacı. Her ses için kaynak URL'si veya AI üretim kaydı, lisans, attribution ve loop bilgisi tutulacak. Volume profilleri, ayna shader/RT, fade, UI ikon/metinleri, toz izleri ve ışık ayarları ayrı teslimlerdir.
