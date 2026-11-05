# LIGHT-GUIDANCE-YASIR-01 — Görünür rota ve koşullu obje parlaması

- Sorumlu: Yasir; inceleyen: Ege. Branch: `codex/4-hafta-gorevler`, başlangıç HEAD `ac42e8e`.
- Kullanıcı mevcut branch'te ışık çalışmasını ve ardından aynı görsel yönlendirmenin etkileşimli objelere eklenmesini istedi.
- Tek sahne düzenleyicisi: Bu görev için Codex/Yasir; hedef `Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity`. Diğer sahne/prefablar düzenlenmedi. Kullanıcının mevcut materyal, animasyon, sahne ve script değişiklikleri korundu.

## Uygulanan

- `Phase01_DealerVisibleRoute`: park başlangıcından ana sokağa, ardından torbacının önüne uzanan, düzenlenebilir RoutePoints ve katmanlı sıcak ışık izi. Önceki `Phase01_DealerLightGuidance` grubu silinmeden devre dışı bırakıldı. Kullanıcının sonraki rota genişliği/renk/yerleşim ayarları korundu.
- `Phase01_InteractionGlow`: mevcut InteractionTarget nesnelerinin koşullarını izleyen tek sunum bileşeni. Kullanıcı tercihi: yalnız etkileşilebilir olduğunda objenin çevresi parlasın.
- Parlama Available, Collected, aktiflik, hareket ve RequiredContainer durumlarını okur. Kilitli kapı F ile açılabiliyorsa kullanılabilir kabul edilir. Etkin, trigger olmayan Collider gerekir. Görselin kapalı Renderer'ı çizilmez.
- Parlama bakışa/mesafeye ayrıca bağlanmaz; progression alan/gün koşulu hedefi kapatırsa efekt kapanır. Opaque duvarların arkasından görünmez. Kaynak materyal/collider ve etkileşim olayları değiştirilmez.
- Statik mesh ile skinned model desteklenir; skin için geçici mesh kullanılır. Shader ve materyal referansı sahneye bağlıdır. Yeni sonradan instantiate edilen InteractionTarget nesneleri bu ilk sürümde otomatik taranmaz; controller yeniden etkinleştirilince taranır.
- Etkileşim API'si değiştirilmedi; Presentation yalnız hazır olup olmadığını okur. Ege incelemesine sunulacak sunum değişikliğidir; başka kişiye mesaj gönderilmedi.

## Dosyalar

- `Scripts/Presentation/VisibleLightRoute.cs`, `InteractionAvailabilityGlow.cs` ve metaları.
- `Art/LightGuidance/SoftLightRoute.shader`, `DealerLightRoute.mat`, `InteractionHalo.shader`, `InteractionHalo.mat` ve metaları.
- `Editor/BuildPhase01VisibleLightRoute.cs`, `InspectPhase01LightRoute.cs`, `InstallInteractionAvailabilityGlow.cs` ve metaları.
- Phase01 sahnesi ve bu görev kaydı.

## Kontroller

- PASS: Yeni C# kodu açık Unity 6000.3.9f1 Editor'da derlendi; kurulum menüsü çalıştı, shader hatası kontrolü geçti ve `UNDERTOW_INTERACTION_GLOW_INSTALLED` kaydı üretildi.
- PASS: Rota Editor üzerinden oluşturulup kaydedildi; kullanıcı yol görünümünü beğendiğini doğruladı.
- Play görsel kontrolü devam ediyor; sonuç aşağıda güncellenecek.
- YAPILAMADI: Foundation ve `python -B -m unittest discover -s Tools/tests -v`. Her ikisi de Python bulunamadığı için test başlamadan sonlandı; Windows Store alias'ı gerçek Python değil.
- Daha önceden mevcut GameObjectInspector MissingReferenceException/SerializedObject hatası domain reload sonrasında görüldü; bu görevin shader veya runtime koduna ait olmadığı stack trace üzerinden kontrol edildi.
- PC build yapılmadı. Commit/push/merge yapılmadı.

## Torbacı düzeltmesi — doğrudan obje bileşeni

- Kullanıcı torbacıda efekt göremediğini bildirdi. Önceki genel yönetici yalnız Play Mode'da çizim yapıyordu; Editor sahne görünümünde efekt yoktu. Kullanıcı ekranında Edit Mode olduğu doğrulandı.
- `InteractionObjectGlow` doğrudan `street.dealer` hedefindeki torbacıya eklendi; materyal ve target Inspector referansları kaydedildi. ExecuteAlways ile Edit Mode önizlemesi var; skinned modelin animasyonu aynı bones/rootBone üzerinden takip edilir. Kaynak model materyali değiştirilmez.
- Genel yönetici doğrudan parlama bileşeni bulunan hedefi atlar; iki kez çizim oluşmaz. İki halo Renderer'ı geçicidir (HideAndDontSave); sahne asset'ine kopya model yazılmaz.
- PASS: Unity derlemesi ve kurulum komutu: `UNDERTOW_DEALER_OBJECT_GLOW_ATTACHED sources=1 ready=True`.
- PASS: Editor'da torbacının çevresinde parlama görüldü. InteractionTarget.Available kapatılınca efekt kayboldu, tekrar açılınca geri geldi. Available başlangıçtaki true durumuna geri getirildi ve sahne kaydedildi.
- Yeni dosyalar: `Scripts/Presentation/InteractionObjectGlow.cs`, `Editor/InstallDealerObjectGlow.cs` ve Unity metaları. Genel yöneticiye yalnız bu bileşene sahip hedefi atlama kontrolü eklendi.
- Play kontrolü henüz tamamlanmadı. Foundation ve Python unittest yeniden denendi; Python bulunamadığı için çalışamadı. Commit/push yapılmadı.
