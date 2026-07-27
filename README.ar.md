<div dir="rtl">

# مبدّل حسابات أنتيجرافيتي

أداة مفتوحة المصدر لنظام ويندوز تتيح إضافة عدة حسابات مرة واحدة والتبديل بينها
لاحقًا دون تكرار تسجيل الخروج والدخول يدويًا.

![معاينة واجهة مبدّل حسابات أنتيجرافيتي](interface-preview.svg)

## المزايا

- واجهة عربية وإنجليزية مع اكتشاف لغة ويندوز تلقائيًا
- التبديل بين الحسابات المحفوظة بضغطة واحدة
- مشاركة ملفات المشاريع والمحادثات المحلية بين الحسابات
- حماية بيانات الحسابات بواسطة نظام حماية ويندوز
- نسخة محمولة مع خيار التثبيت المحلي وإنشاء الاختصارات
- لا إعلانات ولا تتبع ولا عمليات تعمل في الخلفية

## التنزيل

نزّل أحدث حزمة محمولة من
[صفحة الإصدارات](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest).

## التثبيت بواسطة بور شيل

</div>

```powershell
$url = "https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable-v1.1.1.zip"
$zip = Join-Path $env:TEMP "AntigravityAccountSwitcher.zip"
$folder = Join-Path $env:USERPROFILE "Downloads\AntigravityAccountSwitcher"
Invoke-WebRequest -Uri $url -OutFile $zip
Expand-Archive -LiteralPath $zip -DestinationPath $folder -Force
Start-Process (Join-Path $folder "AntigravityAccountSwitcher.exe")
```

<div dir="rtl">

## الاستخدام الأول

1. افتح المبدّل وثبّته محليًا عند الحاجة
2. اضغط «إضافة حساب جديد» واختر اسمًا مختصرًا
3. أكمل تسجيل الدخول داخل أنتيجرافيتي
4. ارجع إلى رسالة المبدّل بعد ظهور البريد الصحيح واضغط موافق
5. اختر الحساب واضغط «تشغيل الحساب المحدد» أو استخدم اختصاره

يمكن تغيير اللغة في أي وقت من الزر أعلى النافذة، ويتذكر البرنامج الاختيار.

## الخصوصية والأمان

- لا يصدر البرنامج بيانات الاعتماد بنص مكشوف
- يحمي ويندوز بيانات الحسابات لكل مستخدم وكمبيوتر
- لا تنتقل الحسابات مع البرنامج أو الفلاشة
- لا يحذف البرنامج ملفات المشاريع أو المحادثات
- يجب على كل مستخدم إضافة حساباته مرة واحدة على كل كمبيوتر

## البناء من المصدر

</div>

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```

<div dir="rtl">

## إخلاء المسؤولية

هذه أداة مجتمعية مستقلة وغير تابعة لجوجل أو مدعومة منها.

## الرخصة

منشورة بموجب [رخصة إم آي تي](LICENSE).

</div>
