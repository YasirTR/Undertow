# Tasarım kararları

Kaynak sırası: kullanıcının açık kararı > onaylı karar kaydı > GDD referansı. Öğretmen önerileri aşağıda izlenir; teknik çözümün varlığı uygulandığı anlamına gelmez.

| ID | Konu | Durum | Karar / sonraki adım |
|---|---|---|---|
| D01 | Platform | Onaylandı, 19.10.2026 | PC. Mobil hedeflenmiyor. Mevcut Mobile_RPAsset bu nedenle otomatik silinmez. |
| D02 | Editor / pipeline | Mevcut temel korundu | Unity 6000.3.9f1, URP 17.3.0; sürüm değişimi ayrı görev. |
| D03 | Git akışı | Kullanıcının isteğiyle kuruldu | Görev bazlı branch; yeni görevde branch sorusu, testten sonra commit sorusu. |
| D04 | Kamera | Onaylandı, 20.10.2026 | Ege birinci şahıs (karakterin gözünden) seçti. Ayna için görünür karakter modeli ve hastane kamera hareketleri ayrıca üretilecek. |
| D05 | PC işletim sistemi | Karar bekliyor | Windows öneri; macOS/Linux desteği ayrıca kararlaştırılacak. Build modülü henüz değiştirilmedi. |
| D06 | Kontroller | Öneri | Klavye/fare temel alınacak; gamepad ve yeniden tuş atama kapsamı açık. |
| D07 | Karakterler | Karar bekliyor | Ana karakter, anne, satıcı; arkadaş grubu kaç kişi ve görünür mü? Toplam sayı kesin değil. |
| D08 | Ana karakter görünümleri | GDD gereksinimi; yöntem öneri | Normal, ilk kullanım sonrası, solgun/morarmış, yoğun bozulmuş. Aynı model + materyal/poz varyasyonları değerlendirilecek. |
| D09 | Animasyon sayısı | Karar bekliyor | GDD'deki “4” yeterli değil; kamera sonrası animasyon isimleri ve adetleri onaylanacak. |
| D10 | Park | Karar bekliyor | GDD haritası/obje listesinde var; hikaye sokak diyor. Açılışta kullanılacak mı? Karara kadar üretim yok. |
| D11 | Evre sayısı | Uzlaştırma bekliyor | Oynanış sayfaları 4 evre; hikaye özeti 3 aşama diyor. Teknik plan 4 evreyi aday alır. |
| D12 | Anneye görünme | Karar bekliyor | Yakalanma sonucu, görüş koşulu, tekrar deneme ve görev etkisi tanımlanmalı. |
| D13 | Evre 3 madde arama | Karar bekliyor | Hiç bulamama veya kalıntı bulma seçeneklerinden hangisi? Sonraki kullanım sahnesiyle tutarlı olmalı. |
| D14 | QTE | Karar bekliyor | Tuşlar, süre, tekrar sayısı, başarısızlık eşiği ve erişilebilir alternatif. |
| D15 | Finaller | GDD gereksinimi | İki final; belgede ikisi de Son 1 yazıyor. Plan kimlikleri EndingDeath ve EndingHospital (öneri). |
| D16 | Kayıt/checkpoint | Karar bekliyor | Yeni oyun, yeniden deneme ve kayıt kapsamı belirlenmeli. |
| D17 | Görsel konfor | Öğretmen gereksinimi planlandı | Kamera sallanması ve ekran efektleri azaltılabilir; önemli hedef/QTE bilgisi kaybolmamalı. Varsayılanlar prototipte test edilecek. |
| D18 | AI varlık aracı | Kullanıcı AI üretimini belirtti | Araç, kullanım hakları, kaynak formatı ve ekip teslim sahipliği açık. Hiçbir ücretli hizmet veya yükleme başlatılmadı. |
| D19 | Performans | Karar bekliyor | Minimum PC, çözünürlük, FPS hedefi, model/doku bütçesi belirlenmeli. |
| D20 | Oyun dili | Karar bekliyor | GDD'deki TR/EN karışık görev metinleri tek dil listesine dönüştürülecek. |

Karar değiştiğinde tarih, karar veren kişi, gerekçe ve etkilenen görevler aynı satıra veya altına eklenir. Açık kararlar AI tarafından sessizce kapatılmaz.
