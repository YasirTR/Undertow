# Öğretmen geri bildirimi — gereksinim takibi

Kaynak: Ege'nin bu sohbette paylaştığı geri dönüş e-postası. Aşağıdaki içerik anlamı korunarak maddeleştirilmiştir; e-posta dosyası teslim edilmedi. Teknik çözümler öneridir, henüz uygulanmadı.

| ID | Geri bildirim | Karşılık / teslim | Takip |
|---|---|---|---|
| H01 | Satenay/Nihal karakter ve sokak işleri çakışıyor | Tek asset/tek teslim sorumlusu; AI üretiminde de geçerli | Team-Ownership, Asset-List |
| H02 | 3 karakter ile arkadaş grubu tutarsız | Toplam karakter sayısı | D07 |
| H03 | Aynadaki dört görünüm eksik | Normal/ilk kullanım/solgun-mor/yoğun bozulma varyasyonları | ART-01 |
| H04 | Anne TV/ayakta takip/başı masada animasyonları | Ayrı animasyon varlıkları + baş takibi kodu/rig bağlantısı | NPC-01 |
| H05 | “Ana karakter animasyonu (4)” belirsiz | İsim, sahne, süre/loop, rig, kabul koşulu listesi | D09 |
| H06 | Kamera erken netleşmeli | Ayna/tam vücut/hastane ihtiyacına göre karar | D04 |
| H07 | Park oynanmıyorsa gereksiz üretim | Tut/çıkar kararı, sonra kapsam | D10 |
| H08 | Doku/materyal/ışık görevleri yok | Ayrı üretim ve entegrasyon işleri | ART-02, LIGHT-01 |
| H09 | Ses son haftaya kalmamalı, kaynak belirtilmeli | En geç 3. hafta seçim/prototip + kaynak/lisans kaydı | AUDIO-01 |
| H10 | Toz izi eşyaları/decal işleri tanımsız | Toplanabilir ve evreyle eksilen eşya listesi; boş alan izi | INT-02 |
| H11 | Arama fizik/animasyon maliyeti eksik | Kontrollü prototip, objeler/animasyonlar, reset/performans | SEARCH-01 |
| H12 | Post-processing tek 4. hafta işi olamaz | URP mevcut; 2. hafta Volume, 3. hafta profiller, 4. hafta ince ayar | FX-01, FX-02 |
| H13 | Evre bazlı görünüm önerileri | Aşağıdaki profil taslağı | FX-02 |
| H14 | Kamera sallanması post-processing değil | Kamera hareketi katmanı; Cinemachine Noise önerisi, paket henüz yok | CAM-01 |
| H15 | Ayna bozulması global olmamalı | Yalnız ayna görüntüsü/shader denemesi; render texture yöntemi aday | MIRROR-01 |
| H16 | Yoğun efektler rahatsız edebilir | Ayarda azaltma; QTE okunurluğu; düşük efektle bitirilebilirlik | UI-01 |

## Öğretmenin görsel profil önerileri
- Evre 1 ilk kullanım sonrası: pembe LUT veya color grading, yüksek saturation, bloom, hafif chromatic aberration. Başlangıçtaki normal görünüm ayrı tutulmalı.
- Evre 2: düşük saturation, film grain, vignette.
- Evre 3: lens distortion, chromatic aberration, depth of field ile bulanıklık; nefesle nabız gibi vignette.
- Evre 4: ağır vignette, desaturation, fade/blackout.
- Hastane: yüksek exposure ve beyaz bloom.
- Ayna shader'ı sadece yansımayı etkiler. Kamera sallanması ayrı sistemdir. Efektlerin yoğunluğu bir arada test edilir; bu öneriler zorunlu yüksek değerler değildir.

Bu maddelerin belgeye aktarılması tamamlandı; oynanış, asset ve efekt uygulamaları henüz başlamadı. H01–H16'nın uygulama kapanışı ilgili görev testinden sonra yazılacak.
