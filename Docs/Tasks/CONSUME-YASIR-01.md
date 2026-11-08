# CONSUME-YASIR-01 — Nesne etkileşimiyle tüketim

- Sorumlu: Yasir. Branch: `codex/4-hafta-gorevler`; başlangıç HEAD: `ac42e8e`.
- Kapsam: C test girişinin kaldırılması ve mevcut E etkileşimine bağlanan tüketim bileşeni.
- Kullanıcının animasyon, materyal, sahne ve diğer script değişiklikleri korunmuştur; branch değişiminde çalışma ağacında taşınmıştır.
- Kullanıcının son yönlendirmesiyle sahne/prefab düzenlenmedi; nesne yerleşimi ve bileşen ataması Yasir tarafından yapılacak. Otomatik sahne kurulum aracı kaldırıldı.

## Kullanım

1. Paket nesnesine `DrugUseOnInteraction` ekle. `InteractionTarget` otomatik eklenir ve Action olarak yapılandırılır.
2. Nesnede veya alt modelinde uygun Collider bulunsun. Görseli etkileşim kökünün altında tut.
3. Sahnede tek aktif `PrototypeDayProgression` varsa otomatik bulunur; birden fazlaysa Inspector Progression alanına doğru bileşeni ata.
4. Oyuncunun mevcut E etkileşimi `Used` bildirince gün 1 tüketimi kaydedilir, paket kökü kapanır ve mevcut ayna tüketim önkoşulu sağlanır. Yeniden yükleme kalıcı kayıt sağlamaz.

## Dosyalar

- `Assets/_Undertow/Scripts/Progression/DrugUseOnInteraction.cs` ve meta.
- `Assets/_Undertow/Scripts/Progression/PrototypeDayProgression.cs`: C tüketim girişi ve test HUD kaldırıldı.
- Etkileşim ortak API'si değiştirilmedi; progression bileşeni `completed(id, action)` olayını dinler.

## Doğrulama

- Foundation ve Python regresyon kontrolleri aşağıda sonuçlandırılacak.
- Unity derleme/Play testi YAPILMADI: açık Editor'a Pipeline bağlantısı yok; bilgisayar denetimi kullanıcı tarafından durduruldu. İkinci Editor başlatılmadı.
- Sonraki adım: Yasir objeye bileşeni ekleyip Collider/Progression bağlantısını kontrol eder; E ile tek tüketim, C ile tüketim olmaması ve ayna kilidinin açılması Play Mode'da denenir.
- Commit/push yapılmadı.

### Son kontrol sonucu

- Foundation / Python unittest: YAPILAMADI. İki komut da sistemde gerçek Python bulunamadığı ve Windows Store alias'ına düştüğü için test başlamadan sonlandı.
- Kod diff incelemesi: C girişi kaldırıldı; tüketim yalnız mevcut etkileşim olayından çağrılıyor. Yeni script için Unity derleme ve Play testi henüz yapılmadı.
- Genel diff kontrolü mevcut kullanıcı sahnelerinde Unity YAML boşluklarını bildirdi; kullanıcı sahneleri değiştirilmedi.
