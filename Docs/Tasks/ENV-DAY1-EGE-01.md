# ENV-DAY1-EGE-01 — Day 1 çevre yerleşimi

- Sorumlu: Ege. Branch: codex/ege-day1-layout-fix. Başlangıç: 173f57e; temiz çalışma ağacı.
- Düzenlenen sahne: Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity. Bu görev boyunca sahne sahibi Ege.
- Ev modeli, iç mekan, diğer günler, ortak prefablar ve oynanış kodu kapsam dışı.

## Uygulama
- Day 1'de kullanılan altı DayBuildings prefabından 19 bina: park/hastane arka silüeti, ikinci sıra parseller ve yan cepheler.
- Yeni nesneler Day1_Environment_Ege altında; görseller ve collision nesneleri ayrı adlandırıldı. Modellerin materyalleri paylaşılır, değiştirilmedi.
- Yerleşimden önce mevcut aktif katı collider sınırları kontrol edildi; dolu üç konum atlandı. Ana yol, park girişi, satıcı ara sokağı ve ev girişi korunur.
- Parkın üç çit hattındaki mevcut görseller 1.6 m yüksekliğe, eşit panel aralığına ve mevcut collider sınırına hizalandı. Collider ve görev noktaları taşınmadı.
- DayOneEnvironmentPolish yalnız bu sahne için tek seferlik editör üreticisidir. Kendiliğinden çalışmaz; var olan Day1_Environment_Ege varsa yeniden üretmeyi reddeder. Elle düzenlenen sahnede tekrar çalıştırmayın.

## Kontroller
- PASS: izole Unity 6000.3.9f1 derleme, sahneyi açma/kaydetme ve üç açıdan render incelemesi.
- PASS: bütün eski Collider/MonoBehaviour/Light/Camera/Rigidbody/Animator/AudioSource değerlerinin işlem öncesi/sonrası birebir karşılaştırması.
- PASS: House altındaki tüm bileşenler birebir aynı; yeni binalarda materyal/shader referansları geçerli.
- Kanıtlar (yerel, Git dışında): Artifacts/BlockoutValidation/Artifacts/Day1Environment/.
- Play Mode ve Foundation sonuçları aşağıda tamamlanır.
- Tam hikaye, iki final, PC build ve FPS ölçümü yapılmadı. Bina artışının performansı hedef PC'de ölçülmeli.
- Commit/push yapılmadı; testlerden sonra Ege onayı beklenir.

- PASS: Play Mode 100 kare; missing script yok; park-cadde-satıcı güzergahında 303 örnek yeni bina collider'larından açık.
- PASS: Foundation ve 13 Python testi.
- NOT RUN: tam hikaye, karakterle uçtan uca yürüme ve hedef PC performansı.
- Bilinen test ortamı sorunu: UnityEditor.Search.SearchDatabase.IndexationOnStartup içinde ArgumentOutOfRangeException kaydedildi. Oyun kodu stack'i değil; açılış/rota kontrolü tamamlandı. Console tümüyle hatasız diye değerlendirilmedi.

## Çit düzeltmesi — kullanıcı görseli sonrası
- Önceki ölçek hesabı modelin döndürülmüş yerel eksenlerini hesaba katmıyordu; yan panellerde açıklık ve yükseklik hatası yeniden üretildi.
- AlignFences yerel/dünya eksenlerini eşleştirir; tüm paneller 1.6 m yüksekliğe ve 0.10 m kalınlığa getirildi. Üç hattaki komşu panel sınırları 5 mm toleransla kesintisiz doğrulandı.
- RepairFences mevcut sahnede yalnız çit görsel transformlarını düzenler. Diğer bütün bileşenler önce/sonra karşılaştırmasında değişmedi.
- PASS: Unity derleme, sahne kaydı, FenceBefore/FenceAfter render incelemesi; Foundation ve 13 test yeniden geçti.
- Bu görsel düzeltmeden sonra Play Mode yeniden çalıştırılmadı; collider ve oynanış bileşenleri değişmedi.
- Kanıt: Artifacts/BlockoutValidation/Artifacts/Day1Environment/FenceRepair.txt ve FenceAfter.png.

## Kullanıcının elle düzenlemelerini kaydetme
- Kullanıcı isteğiyle diskteki güncel Day 1 düzenlemeleri çevre ve çit değişiklikleriyle birlikte kayda alındı. Sahne yeniden üretilmedi veya test kopyasıyla değiştirilmedi.
- Unity Play Mode açık görüldü; Play Mode kapatılmadı. Bellekteki olası kaydedilmemiş düzenlemeler bu Git kaydının kapsamında değildir.
- Son elle düzenlemeler için tam oynanış testi yapılmadı; önceki Play Mode kanıtı önceki sahne sürümüne aittir.
