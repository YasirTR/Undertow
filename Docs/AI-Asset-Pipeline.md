# AI ile üretilen model ve sesleri oyuna alma

Amaç: bir model değiştiğinde çalışan oyun bağlantılarını bozmamak. Bu hazırlık herhangi bir AI servisinde üretim, ücret veya dosya yükleme başlatmaz.

1. **İstek kartı:** Asset ID, tek üretici, kullanım yeri, referans, stil, yaklaşık fiziksel ölçü, hareketli parçalar/pivot, rig/animasyon, hedef bütçe ve kullanım hakkı. Kamera ve karakter kararları kapanmadan pahalı karakter üretimine geçme.
2. **Kaynak kaydı:** Araç adı/sürümü, tarih, prompt/referans, çıktı sürümü, lisans/attribution. Hesap şifresi/API anahtarı kaydetme. Üçüncü taraf referansların kullanım koşullarını da kaydet.
3. **Karantina:** İlk ilgili görevde Unity'nin Assets klasörü DIŞINDA, ignore edilen `IncomingAssets/<AssetID>/` oluştur. İndirilen arşiv/paketin dosya listesini incele; bilinmeyen script, Editor eklentisi, executable veya paket bağımlılığını otomatik içe aktarma. Orijinal kaynak dosyaları ayrıca sanat arşivinde saklanır; konumunu kayda yaz. Ignore edilen karantina Git yedeği değildir.
4. **Teknik inceleme:** Ölçek/eksen/pivot, normals, topology, polygon sayısı, UV, materyal sayısı, eksik texture, texture boyutu, URP uyumu, rig/kemikler ve animasyon klipleri. PC hedefi sınırsız bütçe demek değildir; bütçeler D19 sonrası sabitlenir.
5. **Unity test sahnesi:** İncelenen gerekli model/doku dosyalarını Unity ile `Assets/_Undertow/Art/Incoming/<AssetID>/` alanına al; bu alan karantina değil içe aktarma test alanıdır. Ölçek, ışık, pembe/eksik materyal, collider, animasyon, görünürlük ve performansı dene. Etkileşimli objenin pivotu/hareket alanı doğru olmalı. Onaylı teslimde kullanılan dosyalar LFS ile izlenir.
6. **Onaylı prefab:** İnceleme sonrası Unity ile `Art/Approved` alanına meta/GUID korunarak taşı. Etkileşim kökü sabit kalır; mesh/material Visual çocuğunda bulunur. Render mesh'i otomatik ağır collider yapma.
7. **Oyuna entegrasyon:** Sahne sahibinin görevinde bağla. Eski modele referans, kırık rig, yanlış boyut, kapı yolu ve ışık maliyetini kontrol et. Varyant aynı objenin yeni GUID'li rastgele kopyasıyla değiştirilmez.
8. **Teslim:** Asset kaydı + kaynak/lisans + test sonucu + göreve özel diff. Kullanıcıdan commit onayı. Başarısız çıktı Approved sayılmaz.

## Adlandırma
Öneri: `CHR_Player`, `ENV_Bedroom`, `PROP_Jewelry`, `MAT_Jewelry`, `TEX_Jewelry_BaseColor`, `AN_Mother_TVIdle`, `SFX_DoorClose`. Kimlik kaydı dosya adından bağımsız ve sabit olmalı. İçe aktarılan pakette script varsa çalıştırmadan içeriğini incele; modele ihtiyaç var diye üçüncü taraf kodu otomatik kabul etme.

## Yenileme testi
Bir modelin v2'sini almak şu kontrolleri gerektirir: etkileşim kimliği aynı, collider doğru, kayıtlı referanslar sağlam, toz izi konumu aynı, animasyon bağlantıları çalışıyor, sahne akışı ve performans hedefi korunuyor. Büyük format değişimi ayrı görevdir.
