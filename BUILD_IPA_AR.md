# بناء ملف DARENA06.ipa عبر السحابة (بدون Mac)

## الإصلاحات التي تمت في المشروع
- إضافة خط عربي كامل `Assets/Resources/ArabicFont.ttf` (DejaVu Sans Bold — يغطي 125/125 من أشكال الحروف العربية المتصلة) وربطه داخل `HUD.cs` حتى لا يظهر النص العربي كمربعات فارغة على iPhone.
- إضافة آلية حماية في `World.cs` و `Setup.cs` لاختيار Shader مناسب (`URP/Lit` أو `Standard`) تلقائياً لتجنب المواد الوردية في البناء الأولي.
- تحديث `Assets/link.xml` للحفاظ على مكونات الفيزياء والصوت والكاميرا والخطوط تحت `IL2CPP`.
- إضافة `Assets/Editor/BuildIOS.cs` للتصدير التلقائي لمشروع Xcode بإعدادات iOS (ARM64 / IL2CPP / LandscapeLeft / iOS 13+).
- إضافة `Packages/manifest.json` و `ProjectSettings/ProjectVersion.txt` (Unity `2022.3.45f1`) مع الاعتماد على Legacy Input Manager حتى لا يحدث خطأ عند لمس الشاشة.
- إضافة ملف GitHub Actions جاهز: `.github/workflows/build-ios.yml`.

## خطوات استخراج ملف DARENA06.ipa
1. ارفع محتويات هذا المجلد إلى مستودع GitHub خاص بك (أو اربط إضافة GitHub هنا وسأرفعه لك تلقائياً).
2. أضف أسرار ترخيص Unity المجاني (Personal) داخل إعدادات المستودع:  
   `Settings > Secrets and variables > Actions > New repository secret`
   - `UNITY_LICENSE` (محتوى ملف `.ulf` من Unity)
   - `UNITY_EMAIL`
   - `UNITY_PASSWORD`
3. شغّل Workflow باسم **Build DARENA06 iOS IPA** من تبويب **Actions**.
4. بعد الانتهاء، حمّل الملف الجاهز **`DARENA06-IPA`** (`DARENA06.ipa`) من قسم Artifacts.
5. ثبّت الـ `.ipa` غير الموقّع على iPhone باستخدام **AltStore** أو **Sideloadly** (أو وقّعه بشهادة Apple Developer الخاصة بك).
