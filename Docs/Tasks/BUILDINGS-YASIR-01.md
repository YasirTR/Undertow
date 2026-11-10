# BUILDINGS-YASIR-01 — Yeni bina modelleriyle dört gün

- Sorumlu Yasir; inceleyen Ege. Tek sahne düzenleyicisi Codex/Yasir.
- Branch: codex/yasir-gunler-binalar; başlangıç HEAD 1c86b43bd551235cb5fa900bddd0dde3309f4fab. Kullanıcı branch adını açıkça onayladı.
- Proje: C:/Users/yasir/Desktop/Undertow.
- Başlangıçta yalnız kullanıcının eklediği Models/bina klasörü ve metası untracked; mevcut tracked dosyalar temiz.
- Hedef: day 1/2/3/4 dış çevre binalarını yeni modellerle düzenleme. Oynanabilir ev içi, yollar, ışık yönlendirmesi, etkileşim kökleri/colliderlar ve gün akışı korunacak. Final sahneleri kapsam dışı.
- Kaynak: kullanıcının zaten Assets içine eklediği 5 FBX, 24 doku ve 2 materyal; klasörde script/paket/executable bulunmadı. Kaynak dosyalar taşınmaz, GUID yenilenmez. AI üretim olduğu doğrulanmadı; model/lisans kaynağı kullanıcı teslimi olarak kayıtlı, bağımsız lisans incelemesi yapılmadı.
- Planlanan ek dosyalar: göreve ait Editor kurulum/denetim aracı; gerekirse ayrı URP materyal/prefab görselleri; dört gün sahnesi; bu görev kaydı. Önce model teknik/görsel incelemesi yapılır. Paylaşılan oyun kodu değişmeyecek.
- Durum: Teknik model ve yerleşim incelemesi. Commit/push yetkisi yok.

## Teknik/görsel inceleme
- Beş kaynak FBX Unity içinde geçici önizlemeyle incelendi; sahneye kalıcı eklemeden native bounds, eksen, materyal, doku, vertex/triangle sayıları alındı. Rapor Artifacts/DayBuildings/Audit.txt.
- Models/bina/Untitled.fbx materyali dokusuz bulundu; bu kaynak kullanılmadı. Kaynak klasördeki diğer dört FBX'in dokuları bağlı/URP Lit uyumlu.
- concete building.fbx içindeki building 1, building 4, building 5 ayrı görsel varyantlara ayrıldı. PSX Apartment, PlaceHolderBulding ve binaa modeliyle altı prefab üretildi. İlk PSX/panel önizlemelerinde arka/yan yüz önde görüldü; yönleri düzeltilip yeniden görsel kontrol yapıldı.
- binaa kaynağının lambert5 yüzündeki eksik doku, kullanıcının aynı klasörde sunduğu 1(10).png atlası ile ayrı Art/DayBuildings/BalconyWall.mat üzerinden bağlandı. Kaynak materyal/importer/GUID değiştirilmedi.
- Altı görsel prefab Prefabs/DayBuildings altındadır. Collider veya MonoBehaviour içermez; yalnız mesh/material/transform katmanı. Tüm kullanılan materyaller doku içerir ve URP Lit'tir. Hazırlık raporu Prepared.txt, görseller Prepared_*.png.

## Uygulanan sahne düzeni
- Durum: Commit onayı bekliyor.
- day 1, day 2, day 3, day 4 mevcut sahneleri açık Unity 6000.3.9f1 üzerinden kaydedildi. Yeni sahne oluşturulmadı.
- Her sahnedeki Binalar grubunda 49 mevcut bina yeri korundu. Eski Renderer bileşenleri kapatıldı; objeler, colliderlar, dönüşümler ve oyun bağlantıları silinmedi.
- Yeni görseller ayrı Day_Buildings kökünde, eski ayak izlerinin içinde (kenardan 2cm payla) hizalandı; kuzey/güney sıralarında cepheler sokağa bakar. Altı varyantın sırası dört günde aynıdır. Bina yükseklikleri çeşide göre 7–12m arasında değişir.
- Toplam 196 görsel yerleştirme. Her sahnede yeni bina görselleri toplam 332582 triangle içerir; tam performans profili/FPS bütçesi ölçülmedi.
- Yollar, park, oynanabilir ev içi, ışık yönlendirmesi, skybox, kamera efektleri, gün akışı ve finaller değiştirilmedi. İlgisiz runtime/paket/proje ayarı değişikliği yok.
- Uygulamadan önce Artifacts/DayBuildings/Before/day N.unity kopyaları alındı. Sokak ve genel bakış için her gün önce/sonra PNG'leri üretildi. Day1_Before_Street, Day1_After_Street ve Day1_After_Overview görsel olarak incelendi; yol/park geçişleri açık, bina çeşitleri görünür. Görüntüler mevcut gece ışığını kullanır; kaynak modellerin dokuları eski kaplamalara göre daha karanlık görünebilir.

## Kontroller
- PASS: mevcut Editor'de derleme ve materyal/prefab kontrolleri; ikinci Unity/batch açılmadı.
- PASS: yerleşimde her yeni binanın XZ bounds'u önceki bina alanında kaldı; ek collider/script yok.
- PASS: düzenleme öncesi/sonrası EditorJson karşılaştırmasında günler için 423/435/457/449 korumalı bileşen (collider, Rigidbody, MonoBehaviour, ışık, kamera, animator, AudioSource) aynı kaldı. Kanıt Artifacts/DayBuildings/Apply.txt.
- PASS: dört gerçek sahneyi sırayla yükleyen Play kontrolü 101 frame'de tamamlandı. Her gün 49 yeni bina yüklendi, eski görseller geri açılmadı, materyal/doku/Shader ve missing script kontrolü geçti; yeni kökte collider/script yok. Kanıt PlayChecks.txt. Bu bir kısa sahne yükleme/görsel kontrolüdür; dört gün hikâyesinin tamamının oynandığı iddia edilmez.
- Foundation ve python -B -m unittest discover -s Tools/tests -v: YAPILAMADI; Python yürütülebilir dosyası bulunamadı.
- Bağımsız PC build, tam hikâye/QTE/final regresyonu ve performans profili: YAPILMADI.

## Teslim ve devir
Commit/push yapılmadı. Yeni kaynak bina klasörü başlangıçta kullanıcı tarafından eklenmişti; commit yetkisi gelirse yalnız görevle ilgili kaynak/prefab/materyal/Editor/görev kaydı ve dört sahne açıkça stage edilecek. Dokusuz ana Untitled modeli kullanılmıyor. Prefab ve sahne referansları Unity metalarıyla korunur. Sonraki adım kullanıcı görsel kontrolü ve commit onayıdır.
