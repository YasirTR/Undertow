# LAYOUT-Home-02 — Evi genişletme, kapı ve anne pozunu düzeltme

- Tarih: 29.10.2026. Sorumlu ve tek sahne düzenleyicisi: Ege. İnceleyen: Yasir.
- Branch: codex/ege-interaction-foundation. Başlangıç commit'i: 57409ef24855352335f0cd4ed91a234f3f14ba3a.
- Kullanıcı mevcut sahne/branch üzerinde tüm düzenlemeleri ve commit'i açıkça istedi. Aynı sahnedeki bekleyen torbacı ve kamera işleri teslimin parçasıdır. Yeni branch, push veya merge istenmedi.
- Sahne: Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity. GddBlockout.unity ve Yasir sahnesi değiştirilmedi.
- Kaynak: Kullanıcının iki ekran görüntüsü; mevcut GDD ev/TV/anne ve arama düzeni. Hikâye, görev sırası veya karakter sayısı değişmedi.

## Son yerleşim

- Salon 5×6 m'den 6×7 m'ye, yatak odası 3.5×4.5 m'den 4×5 m'ye genişledi. Tavan açıklığı 2.7 m korundu. Duvar, zemin, tavan ve pencere parçaları yeni sınırlara uyarlandı.
- Mobilyalar insan ölçeğinde kaldı; masa/ayakları/tabaklar/sandalyeler birlikte taşındı. Yatak/yastık/örtü, dolap kapakları/içerikleri ve çekmeceler aynı şekilde birlikte taşındı.
- Mücevher ile toz anchor'ı, ayna ile çerçeveleri ve gözlem noktaları yeni yerlerine birlikte taşındı. Etkileşim kimlikleri korunur.
- Giriş ve oda kapısı 1×2.1 m duvar açıklıklarında kalır. Kanatlar .99×2.08 m, taban 1 cm; menteşe ve kanat merkezleri hizalandı. İki yüze kulp eklendi. Açılma/kilitleme kodu değiştirilmedi.
- Koltuk oturma yüzeyi 42 cm'ye indirildi; sırtlık ve kolçaklar düzeltildi. Anne blokout'u pelvis, uyluk, diz/baldır, ayak, boyun ve kollarla oturur hâle getirildi; tabanlar y=0. Yüzü TV'ye dönük. Bu bir statik yer tutucudur, anne modeli/rig/animasyonu değildir.
- Anne TV poz anchor'ı yeni poza eşitlendi; ayakta ve masada poz noktaları yeni mobilya düzenine taşındı.
- Torbacı modeli ve Camera_DarkTrial korunur. Önizlemede yalnız kontrol için kamera efekti geçici kapatıldı; kaydedilmiş sahnede Weight=0.85 aktiftir.
- Editor/ExpandHomeLayout.cs tek seferlik Unity düzenleme aracı; HomeLayout_v6 varsa yeniden uygulamayı reddeder. Eski sahne üreticileriyle bu sahneyi yeniden üretmeyin.

## Kontroller

- Ayrı Artifacts/BlockoutValidation kopyasında Unity derlemesi ve düzenleme çıkış 0.
- Artifacts/HomeLayout.log: HOME_LAYOUT_V6_PASS; **96** zemin desteği / oyuncu kapsülü örneği; giriş, oda, masa, mücevher, çekmece ve dolap yaklaşımı. Kapılar açılarak geçiş, sonra kapanma kontrol edildi.
- Anne ayaklarının zeminde olduğu sayısal olarak doğrulandı; torbacının 1.80 m boy/material bağlantıları ve 15 etkileşim hedefi doğrulandı.
- Artifacts/BlockoutValidation/Artifacts/HomeLayoutPreview: Mother.png, Door.png ve Room.png gözle incelendi. Anne oturur, ayaklar zeminde; oda yerleşimi ve kapı kanadı/kulp görülebilir.
- Foundation regresyonları 13/13 başarılı. Artifacts/HomeLayoutPlay.log içinde INTERACTION_PLAY_CHECKS_PASS: aç/kapat/kilitle, arama içeriğine erişim, menzil/duvar kontrolü, toleranslı hedefleme, tek toplama ve oyuncu engeli regresyonları başarılı. Daha önceki UnityEditor.Search.SearchDatabase indeks hatası yeniden kayda geçti; testler tamamlandı.
- Elle klavye/fare dolaşma ve PC build yapılmadı. Gerçek anne modeli ve animasyonu bu görevde üretilmedi.

## Commit kapsamı / devir

Kullanıcının onayıyla ev düzenlemesi, bekleyen torbacı görseli ve kamera denemesi aynı teslimde commit edilir. Torbacı kaynak FBX/Blender/PNG dosyaları ve metaları, üretilmiş materyal/prefab/packed texture, kamera profili, bu üç işe ait Editor araçları ve görev kayıtları dahil edilir. Önceden var olan Mobile_RPAsset, .idea, Yasir sahnesi ve SceneTemplateSettings dahil edilmez.

Sonraki AI bu dosya ile ART-Dealer-01 ve FX-Camera-Trial kayıtlarını okumalı; sahnede aynı anda ikinci bir düzenleyici çalıştırmamalıdır. Commit onayı alındı, tekrar sorulmaz. Push/merge yetkisi bu görevde verilmedi.
