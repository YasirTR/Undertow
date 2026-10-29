# Undertow

PC için, bağımlılık sürecini dört oynanış evresi ve iki final üzerinden anlatan oyun projesi. Geliştiriciler: Ege Demir ve Yasir Sakallı. GDD'deki görsel ekip: Satenay Akcan ve Nihal Alkış. AI model üretiminde nihai varlık sahipliği ayrıca onaylanacaktır.

## Açılış
1. Bu depoyu ayrı bir yerel klasöre klonla; başka geliştiriciyle aynı çalışma klasörünü paylaşma.
2. Git LFS kurulu olmalı. Depoda `git lfs install --local`, ardından `git lfs pull` çalıştır.
3. Unity Hub ile **bu klasörü** aç: Assets, Packages ve ProjectSettings yan yana olmalı.
4. Editor: **6000.3.9f1**. URP manifest sürümü: **17.3.0**. Sürümleri bireysel olarak değiştirme.
5. Menü başlangıç sahnesi `Assets/_Undertow/Scenes/Game/MainMenu.unity`. Oyna, Ege'nin `GddInteractionBlockout` prototipini açar; ESC duraklatır. Build Settings sırası menü, prototip, eski SampleScene şeklindedir. Menü düzenleme ve test bilgileri: [UI-01](Docs/Tasks/UI-01.md).
6. İlk geliştirme öncesi [AI kurallarını](AGENTS.md) ve [çalışma düzenini](Docs/Collaboration.md) oku.

## Belgeler
- [Ege ve Yasir görev/sahiplik düzeni](Docs/Team-Ownership.md)
- [Tasarım kararları ve açık sorular](Docs/Design-Decisions.md)
- [Oyun özeti ve kaynaklar](Docs/Game-Design.md)
- [Öğretmen geri bildirimi takibi](Docs/Teacher-Feedback.md)
- [Aşamalı üretim planı](Docs/Production-Plan.md)
- [Sistem bağlantıları](Docs/System-Contracts.md)
- [Varlık listesi](Docs/Asset-List.md) ve [AI model teslim süreci](Docs/AI-Asset-Pipeline.md)
- [Kontroller](Docs/Test-Checklist.md) ve [görev şablonu](Docs/Tasks/TEMPLATE.md)
- [Farklı AI araçlarına devir](Docs/AI-Handoff.md)
- [İkinci inceleme ve kalan riskler](Docs/Foundation-Audit.md)
- [Hazırlık görevi / yapılanlar](Docs/Tasks/SETUP-001.md)
- [Orijinal GDD](Docs/References/Undertow-GDD.pdf) ve [aranabilir metin dökümü](Docs/References/GDD-Extracted.md)

## Kontrol komutu
PowerShell'de depo kökünden: `./Tools/Check-Foundation.ps1`

Bu kontrol belge, Git/Unity ayarı ve dosya düzenini denetler; oyunu derlemez. Unity ve oynanış kontrolleri ayrıca yapılır. Remote branch açılmış olsa bile yerel belgeler commit/push edilmeden Yasir'e ulaşmaz.

Python 3.12+ gerekir; PATH'te yoksa `./Tools/Check-Foundation.ps1 -PythonPath '<python executable>'` kullan. Kontrol aracının kendi regresyon testleri: `python -B -m unittest discover -s Tools/tests -v`.

AI aracında çalışma klasörü olarak bu README'nin bulunduğu gerçek Git kökünü seç; bir üstteki aynı adlı klasörü seçmek kuralların otomatik yüklenmesini engelleyebilir. Claude Code için CLAUDE.md aynı AGENTS.md kurallarını içe aktarır. Diğer araçlarda AI-Handoff başlangıç mesajını kullan.
