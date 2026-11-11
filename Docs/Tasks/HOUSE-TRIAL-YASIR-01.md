# HOUSE-TRIAL-YASIR-01 — Day1 yeni ev denemesi

- Sorumlu Yasir; inceleyen Ege. Tek Day1 sahne düzenleyicisi Codex/Yasir.
- Branch codex/yasir-gunler-binalar; HEAD 4e13cec241dfafec088abd0f416ad70a81a2f768. Kullanıcı mevcut branch'te devam etmeyi açıkça onayladı.
- Kapsam yalnız Day1'e Models/EV/ev.fbx modelini deneme görseli olarak ekleme; mevcut oynanabilir ev/etkileşimler ve diğer günler korunacak. Kaynak blend dosyası kullanılmayacak/taşınmayacak.
- Başlangıçtaki dört gün sahne değişikliği, Art/Skybox ve ApplyEgeSkyboxToDays ile SKY-YASIR-02 kaydı önceki skybox görevidir; korunur. EV klasörü kullanıcı tarafından eklenmiş/untracked; script/paket/executable yok. FBX yaklaşık 23MB, blend yaklaşık 22MB ve üç PNG doku vardır.
- Planlanan görev dosyaları: yalnız Day1 sahnesi, yerel HouseTrial Editor aracı/metası, gerekirse ayrı deneme materyalleri/prefabı ve bu görev kaydı. Kaynak model/importer GUID'leri korunacak; önce teknik/görsel kontrol yapılacak.
- Durum: Model ve boş yer incelemesi. Commit/push yetkisi yok.

## Model incelemesi ve uygulama — 10.11.2026
- Durum: Commit onayı bekliyor.
- FBX incelemesinde 171 MeshFilter, 4861 vertex, 3536 triangle, yaklaşık .42m en büyük boyut ve boş doku bağlantıları bulundu. Birlikte gelen MonoBehaviour Unity'nin UniversalAdditionalLightData bileşenidir; modelde kaynak bir ışık vardı.
- FBX'in kendi materyal/doku bağlantıları salt okunur binary düğüm/Connections incelemesiyle doğrulandı: House_part01_mat ve .001 -> House_texture_01_00; lambert16 çeşitleri -> House_texture_02_00; lambert14 -> Plants_textures_01_00. Dosyadaki eski TGA yolları yerine kullanıcı klasöründeki karşılık PNG'ler kullanıldı.
- Art/HouseTrial altında üç ayrı URP Lit materyali oluşturuldu. Bitki atlası alpha clip/.35 cutoff ve çift yüzlü çizimle bağlandı. Kaynak materyal, FBX/blend/importer ve kaynak GUID'leri değiştirilmedi.
- Deneme kopyasından kaynak ışığı/UniversalAdditionalLightData çıkarıldı; sahne ışıkları değişmedi. Yeni bir görev, kapı, tüketim veya hikâye davranışı eklenmedi.
- Prefabs/DayOneHouseTrial.prefab oluşturuldu; kök DayOne_EV_HouseTrial, görsel altında Visual. Kaynak model yaklaşık 24.034 kat uniform ölçeklendi, önü sokağa çevrildi. Son bounds boyutu 10 x 4.56 x 7.50m.
- Day1 sahnesinde boş alan testinden geçen (0,0,-15) konumuna yerleştirildi. Mevcut görünür renderer ve etkin collider sınırlarına .5m paylı alan kontrolünde kesişme yok. Önceki yollara/rota nesnelerine dokunulmadı. Bir adet basit BoxCollider eklendi; ağır mesh collider kullanılmadı. Bu dış görünüm denemesidir; içeri girme/kapı etkileşimi henüz bağlanmadı.
- Day1'in düzenleme öncesi kopyası Artifacts/HouseTrial/BeforeDay1.unity. Edit Mode'a dönüldüğünde deneme kökü seçildi ve Scene View odaklandı; kullanıcı Hierarchy'de seçip F ile de bulabilir.

## Doğrulama
- PASS: açık Unity Editor 6000.3.9f1 üzerinden oluşturma/kayıt; ikinci Editor/batch açılmadı.
- PASS: 423 mevcut korumalı collider/Rigidbody/ışık/kamera/MonoBehaviour/animator/AudioSource bileşeni EditorJson karşılaştırmasında aynı kaldı. Yeni modelde kaynak ışık/kamera/script yok; tek BoxCollider var. Apply.txt kanıtı.
- PASS: Play kontrolü 31 frame'de tamamlandı. Deneme aktif, tüm materyaller doku ve desteklenen shader içeriyor; sokaktaki 49 bina korunuyor. PlayChecks.txt kanıtı.
- PASS: Artifacts/HouseTrial/InDay1.png gerçek runtime görseli incelendi; çatı, cephe ve sundurma dokuları görünüyor. Sağdaki mevcut apartman kamera görüşünün bir kısmını kaplıyor; modelin yerleşim alanına taşma yok.
- PASS: day2/day3/day4 SHA256 hashleri görev öncesiyle aynı; bu dosyaların working tree farkları önceki skybox görevinden kalır. ProjectSettings/EditorBuildSettings farkı yok.
- Foundation ve python -B -m unittest discover -s Tools/tests -v: YAPILAMADI, Python çalıştırılabilir dosyası bulunamadı.
- PC build, tam gün akışı, ev içi dolaşım/kapı etkileşimi ve performans profili: YAPILMADI. Ev sadece deneme objesi olarak eklendi.

## Teslim / devir
Commit/push yapılmadı. Mevcut skybox görevinin dört sahne farkları ve assetleri korunuyor; bu görevle izinsiz birleştirilip stage edilmez. Day1 aynı dosyada iki görevin değişikliğini içerir; commit onayında sahne hunk'ları veya birleşik kapsam açıkça değerlendirilmelidir. Kaynak blend dosyası kullanılmadı; FBX ve üç PNG görev bağımlılıklarıdır. Sonraki adım kullanıcının Day1 deneme modelini görsel olarak değerlendirmesi ve commit kararıdır.

## İçeriden görünmeyen duvarlar — aynı görevin devamı, 10.11.2026
- Kullanıcı dışarıdan görünen duvarların içeriden görünmediğini bildirdi. House01/House02 materyallerinde _Cull=2 (Back) doğrulandı.
- Dar düzeltme: yalnız göreve ait iki duvar materyalinde _Cull=0 (Render Face Both). Plants materyali zaten çift taraflıydı. Kaynak FBX, geometri, sahne/prefab ve collision değişmedi. HouseMaterial kurulum fonksiyonu da yeniden oluşturmalarda Both kullanacak şekilde güncellendi.
- Editor kontrolünde aynı prefab kopyası içinde, göz hizasında sabit kameradan eski Back ayarı kontrollü olarak tekrar üretildi ve ardından Both görüntüsü alındı. İlk kamera denemesinde collider bounds pozisyonu physics ile eşitlenmemişti; Physics.SyncTransforms eklendi, eski karşılaştırma görüntüleri doğru iç açıyla yeniden üretildi.
- PASS: Inside_Before.png duvarların arkasından dışarıyı gösteriyor; Inside_After.png aynı açıdan iç yüzleri/kapı boşluğunu gösteriyor. İki görüntü görsel olarak karşılaştırıldı. Outside_After.png ile dış görünüm de incelendi. Kontrol sırasında yalnız geçici önizleme ambient'i kullanıldı ve geri yüklendi; kaynak sahneye kaydedilmedi.
- PASS: iki duvar materyali için 2 -> 0 ve doku/shader geçerliliği, tüm 171 renderer yüzeyinin çift taraflı materyal kullanması doğrulandı. Kanıt Artifacts/HouseTrial/Backfaces.txt.
- PASS: düzeltme öncesi/sonrası dört gün sahnesi ve DayOneHouseTrial.prefab SHA256 hashleri aynı. Kullanıcının mevcut sahne düzenlemelerine dokunulmadı.
- Bu görünürlük düzeltmesi mevcut dış duvar dokusunu içeriden de çizer. Ayrı iç duvar kaplaması/oda geometrisi, kapı hareketi veya içeri yürüme collider düzeni bu adımda eklenmedi.
- Yeni Play Mode veya PC build testi yapılmadı; iç/dış görünüm gerçek Unity Editor Camera.Render ile doğrulandı. Foundation ve Python unittest tekrar denendi, Python bulunmadığından çalıştırılamadı.
- Commit/push yapılmadı; kullanıcı onayı beklenecek.
