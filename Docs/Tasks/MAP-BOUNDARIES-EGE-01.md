# MAP-BOUNDARIES-EGE-01 — Hastane kapısı ve sokak sınırları

- Ege. Kullanıcı seçimiyle aktif `Cutscene+yasir-birleştirme3` branch’inde uygulandı.
- Kapsam Day 1–4, Day 2 sokak ara sahnesi ve Day 4’ün iki final sahnesi. Toplam yedi sahne.
- Hastane girişinde ölçüsüne oturan, buzlu cam görünümlü kapalı çift kanat ve tek çarpışma hacmi var.
- Ana sokağın iki ucunda ve ara sokak sonunda projedeki dokulu beton bariyer modeli kullanıldı. Çevrede dört kenara 44 modüler tel örgü yerleştirildi. Eski kapanış görselleri devre dışı, yol uçlarındaki mevcut çarpışmalar kullanılıyor. Çevre çarpışmaları örgü yüksekliğine ayarlandı.
- Sahne düzenlemeleri yalnız ilgili nesnelere aktarıldı. RenderSettings, ilerleme ve kamera referansları mevcut halleriyle korundu.
- İzole Unity’de yedi sahne yeniden açılıp kapının dokuz noktasında ve üç yol kapanışında çarpışma, dört kenar ve 44 çit parçası denetlendi.
- Unity Play Mode’da Day 4 QTE başarısından hastane sinematiğine geçiş, kapalı girişin yüklendiği ve finalden ana menüye dönüş doğrulandı. Ön izlemeler `Artifacts/HospitalClosedEntrance.png`, `Artifacts/StreetBarrierEast.png` ve `Artifacts/StreetBarrierWest.png`. PC build alınmadı.
