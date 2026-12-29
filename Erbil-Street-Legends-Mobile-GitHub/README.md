# 📱🏎️ Erbil Street Legends: Mobile Edition (یاری ئۆتۆمبێلی هەولێر بۆ مۆبایل)

تێمپلەیتێکی تەواو و پرۆفیشناڵ بۆ دروستکردنی یاری پێشبڕکێی ئۆتۆمبێل لە شاری **هەولێر** تایبەت بە **Android & iOS** بە بەکارهێنانی **Unity (C#)** و **URP (Universal Render Pipeline)** بۆ گرافیکی بەرز و خێرایی 60-120 FPS لەسەر مۆبایل.

## 🌟 تایبەتمەندییە سەرەکییەکان (Mobile Features)
- **نەخشەی هەولێر (Optimized Erbil Open World):** قەڵای هەولێر، شەقامی ١٠٠ مەتری، پارکی سامی عەبدولڕەحمان، و ڕێگای شەقڵاوە (بە سیستەمی LOD و Occlusion Culling بۆ مۆبایل).
- **گرافیکی ناوازە و گونجاو بۆ مۆبایل (Mobile Ultra Graphics):** URP Post-Processing، ڕەنگدانەوەی ئۆتۆمبێل (Reflection Probes)، و سایەی ڕاستەقینە بەبێ گەرمبوونی مۆبایل.
- **مۆدەکانی یاریکردن (Game Modes):**
  - **Free Roam (گەڕانی ئازاد):** گەڕان بەناو هەولێردا لەگەڵ هاتوچۆ (Traffic AI).
  - **Offline Career & Stages (مەرحەلە و ئۆفلاین):** زیاتر لە ٥٠ قۆناغ و پێشبڕکێ.
  - **Online Multiplayer (ئۆنلاین):** پێشبڕکێی ڕاستەوخۆ لە ڕێگەی Photon Fusion / Netcode.
  - **Challenges (چالنجەکان):** دریفت (Drift)، خێرایی (Speed Trap)، و کات (Time Attack).
- **کۆنترۆڵی مۆبایل (Mobile Controls):** ٣ جۆر کۆنترۆڵ لە بەشی Settings (دوگمەی سەر شاشە Touch، سوکان Steering Wheel، و لارکردنەوەی مۆبایل Gyroscope/Tilt).
- **گەراج و پارە کۆکردنەوە (Garage & Economy):** کڕینی ئۆتۆمبێلی جیاواز، گۆڕینی ڕەنگ و ویڵ، و بەهێزکردنی بزوێنەر.

---

## 📁 پێکهاتەی فۆڵدەرەکان (GitHub Repository Structure)
```text
Erbil-Street-Legends-Mobile/
├── README.md
├── .gitignore
├── Documentation/
│   └── Mobile_Optimization_Guide.md
└── Assets/
    └── Scripts/
        ├── Core/
        │   └── ErbilMobileGameManager.cs   # بەڕێوەبردنی مۆدەکان، مەرحەلە، و ناوچەکانی هەولێر
        ├── Vehicle/
        │   └── MobileCarController.cs      # فیزیای ئۆتۆمبێل، Touch/Tilt/Steering، و نایترۆ
        ├── Economy/
        │   └── GarageAndEconomyManager.cs  # کۆکردنەوەی پارە، کڕینی ئۆتۆمبێل، و Save/Load
        └── UI/
            └── MobileSettingsManager.cs    # ڕێکخستنەکانی گرافیک (Low/Med/High/Ultra)، FPS، و دەنگ
```

## 🚀 چۆنیەتی کارپێکردن لە Unity
1. بەرنامەی **Unity Hub** بکەرەوە و پڕۆژەیەکی نوێی **3D (URP)** دروست بکە.
2. فۆڵدەری `Assets` بخەرە ناو پڕۆژەکەتەوە.
3. لە `File -> Build Settings` پلاتفۆرمەکە بگۆڕە بۆ **Android** یان **iOS**.
