# ROAD-YASIR-01 — Yol ve kaldırım hizalama

- Tarih: 01.11.2026. Sorumlu ve tek sahne düzenleyicisi: Yasir; inceleyen: Ege.
- Branch: codex/yasir-giydirme-models. Başlangıç HEAD: 6b3b794a87b4c7bea73feb2b2d37b22cea6c8a48.
- Kullanıcı mevcut branch ve açık Unity worktree'sinde devam edilmesini onayladı.
- Sahne: Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity.
- Kapsam: Kullanıcının bina yerleşimi korunarak yol/kaldırım hizası ve bağlantılarının düzeltilmesi. Ege sahnesi, görev akışı ve paketler kapsam dışı.
- Durum: İnceleme sürüyor. Önceden izlenmeyen sokak/yol ve sokak/kaldırım model kaynakları kullanıcı çalışmasıdır.

## Uygulama ve doğrulama

- Durum: Unity'de uygulandı ve kaydedildi; manuel yürüyüş/build bekliyor.
- Değişen dosyalar: hedef sahne; Editor/YasirRoadAlignment.cs ve Unity'nin ürettiği metası; bu görev kaydı.
- Dokuz görsel kaldırım parçası oluşturuldu. Kuzeyde yeni cephelerin önündeki taşma giderildi; park/hastane bağlantıları korundu. Güneyde bina önlerine kadar kaldırım tamamlandı; satıcı ara sokak ağzı açık bırakıldı. Doğu/batı uzak kaldırımlar bina sıraları boyunca uzatıldı.
- Ana asfalt ve iki mevcut uzak yol devamı aynı mevcut materyali kullanır. Yeni yol/kaldırım FBX kaynakları içe aktarılmadı veya sahneye bağlanmadı.
- Kullanıcının binaları ve sahnedeki kaydedilmemiş mevcut düzenlemeleri başlangıç yedeğiyle korundu. Sahne Unity'de kaydedildiği için prefab override/serialization farkları da Git diff'inde bulunabilir.
- PASS: Açık Unity 6000.3.9f1 Editor'ünde araç derlendi ve çalıştı; ROAD_ALIGNMENT_PASS ve ROAD_MATERIAL_ALIGNMENT_PASS.
- PASS: 310 collider/MonoBehaviour serialized durumu ve 295 bina Transform'u uygulama öncesiyle aynı. Yeni collider yok. 315 yol zemin örneği ve ev/satıcı/park/hastane bağlantılarında 6 zemin kontrolü geçti.
- PASS: Foundation ve 13/13 Python regresyon testi, paketlenmiş Python yorumlayıcısıyla çalıştırıldı. PATH'teki python Windows Store kısayolu olduğu için ilk deneme çalışmadı.
- Önizlemeler: Artifacts/RoadAlignment/After-Clear.png ve Center-Clear.png gözle incelendi. Önizlemede sis geçici kapatılıp geri açıldı; sahnenin atmosferi değiştirilmedi.
- Yedek: Artifacts/RoadAlignment/Before.unity. Sayısal kanıt: Artifacts/RoadAlignment/Validation.txt.
- Sınır: Yeni yüzeyler görseldir. Uzak sokaklar oynanabilir alan olarak açılmadı; mevcut sınır/kapama collider'ları korundu. Merkezde ek görsel kaplamanın altında mevcut zemin collider'ı kullanılır; yeni yürüme fiziği üretilmedi.
- YAPILMADI: Manuel Play Mode/WASD, kapı/toplama regresyonu, PC build ve performans testi. Sonraki adım: kullanıcı sahneyi görsel olarak ve yürüyerek inceler.
- Commit/push/merge yapılmadı; commit onayı bekleniyor. Önceden izlenmeyen yol/kaldırım model klasörleri bu görevin commit kapsamına dahil değildir.
