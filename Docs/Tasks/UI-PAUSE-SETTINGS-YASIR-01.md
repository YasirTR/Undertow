# UI-PAUSE-SETTINGS-YASIR-01 — Duraklatma Ayarlar butonu

- Sorumlu Yasir/Codex; inceleyen Ege. Kullanıcı mevcut `codex/yasir-oyun-ici-yazilar` branch'inde devam edilmesini istedi. Başlangıç HEAD 3b83b94; temiz çalışma ağacı.
- Kapsam: MenuController.cs, ilgili Editor doğrulaması/metası, bu kayıt. Sahne/prefab düzenleyicisi yok; kalıcı sahne/prefab değişmez.
- Mevcut prefab ve sahne kopyalarında pause panelindeki eski buton tek OpenDisplay callback'i içeriyor. MenuController Awake yalnız bu düğmenin çalışma zamanı bağlantısını OpenSettings yapar ve metnini Ayarlar olarak ayarlar. Pause dışındaki Görüntü Ayarları, butonlar ve diğer callback'ler korunur.
- Beklenen: pause -> Ayarlar -> Ses/Görüntü -> geri -> Ayarlar -> geri -> pause; oyun bu akışta duraklatılmış kalır, Resume ile devam eder.
- Durum: uygulama ve test sürüyor. Commit/push onayı yok.
