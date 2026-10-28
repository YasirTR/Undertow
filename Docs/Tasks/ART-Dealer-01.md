# ART-Dealer-01 — Torbacı görselini yerleştirme

- Tarih: 29.10.2026. Sahne/entegrasyon sorumlusu: Ege. İnceleyen: Yasir.
- Branch: `codex/ege-interaction-foundation`. Kullanıcı tüm NPC modelleri gelene kadar yeni branch açılmamasını ve torbacının şimdi yerleştirilmesini açıkça istedi.
- Sahne: `Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity`.
- Kaynak: Kullanıcının önceden Models/torbacı içine koyduğu torbaci.fbx ve dört PNG. Klasörde ayrıca torbacı.blend bulunur; sahne FBX kullanır. Dosya adları Meshy_AI_Streetwise_Shadow_20261028 olarak etiketli; üretici hesabı/lisans belgesi verilmedi, yayın hakkı doğrulandığı iddia edilmez.
- Dosya incelemesinde model/doku/metalar dışında script, executable veya paket bulunmadı. Kaynaklar zaten Assets içindeydi; GUID/yollar korunarak izole Unity kopyasında kontrol edildi. Bu görev için başka AI servisine dosya gönderilmedi.

## Yapılanlar

- Mevcut Dealer_Placeholder kökü, konumu ve collider'ı korundu. Eski Visual pasifleştirildi; yeni Visual_Model prefab örneği eklendi.
- CHR_Dealer.prefab: model görseli, 1,80 m boy; taban y=0, merkez x=8 / z=-13. Yüzü +Z, ara sokak girişine dönük. Orijinal FBX geometrisi değiştirilmedi.
- MAT_Dealer: URP/Lit; renk dokusu sRGB, normal dokusu Normal Map, metal ve roughness verileri linear. Texture import üst sınırı 2048.
- TEX_Dealer_MetallicSmoothness: kırmızı kanal metallic, alfa 1-roughness. URP smoothness haritası doğrudan roughness bağlanarak ters yorumlanmadı.
- Kaynak FBX: 2.204 vertex, 2.216 triangle, 0 SkinnedMeshRenderer, 0 animasyon klibi. Model T pozunda; rig, idle animasyon, diyalog veya NPC davranışı bu görevde eklenmedi.
- Tekrar kullanım aracı: Editor/InstallDealerModel.cs. Mevcut sahnede ikinci kurulum yapmayı reddeder; normal düzenleme prefab üzerinden yapılır. Önizleme ışığı/kameraları yalnız test renderında kullanıldı, sahneye kaydedilmedi.

## Kontroller

- İzole kopya: Artifacts/BlockoutValidation. Kullanıcının açık Unity editöründe ikinci batch oturumu başlatılmadı.
- Unity kurulum/derleme çıkış 0; DEALER_VALID: boy, taban hizası, URP shader ve üç materyal doku bağlantısı başarılı; 15 etkileşim hedefi referans kontrolü başarılı.
- Ön ve arka render görsel olarak incelendi: dosya dokuları görünür, pembe/eksik materyal yok, ayaklar zeminde, giriş yönünde yüz görülüyor. Kanıt: Artifacts/BlockoutValidation/Artifacts/DealerPreview/Dealer-1.png ve Dealer--1.png. Bu görüntüler kontrol ışığıyla alınmıştır; nihai atmosfer görüntüsü değildir.
- Foundation ve 13 regresyon başarılı. İlk Foundation denemesi yeni Editor scriptinin metası henüz oluşmadan yapıldığı için eksik meta bildirdi; Unity'nin oluşturduğu meta aktarılınca geçti.
- Play Mode regresyonu: Artifacts/DealerPlay.log içinde INTERACTION_PLAY_CHECKS_PASS; mevcut etkileşimler başarılı. Önceden görülen UnityEditor.Search.SearchDatabase ArgumentOutOfRangeException yine kaydedildi; etkileşim testleri tamamlandı. Elle dolaşma, animasyon ve PC build testi yapılmadı.

## Teslim sınırı

GddBlockout.unity ve Yasir sahnesi değiştirilmedi. Önceden bulunan Mobile_RPAsset, .idea ve SceneTemplateSettings değişiklikleri bu göreve dahil edilmedi. Models kaynakları önceden untracked idi; yeni materyal/prefab ve texture import ayarları bu göreve aittir. Commit/push yapılmadı; önceki etkileşim görevinin commit onayı bu yeni göreve taşınmaz.

Sonraki adım: kullanıcı yerleşimi kontrol eder; commit onayı sorulur. NPC animasyonu için skinlenmiş rig ve uygun idle klibi gerekir; T pozu animasyon tamamlandı diye sunulmaz.


29.10.2026 teslim güncellemesi: Kullanıcı ev düzenlemesiyle birlikte mevcut sahne/branch üzerindeki tüm bekleyen işler için commit onayı verdi. LAYOUT-Home-02 ile birlikte teslim edilir; bu görevde push/merge onayı verilmedi.
