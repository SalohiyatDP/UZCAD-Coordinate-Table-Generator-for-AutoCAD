# UZCAD Coordinate Table Generator for AutoCAD

AutoCAD uchun professional kadastr plagini. Tanlangan polyline yoki ketma-ket
bosilgan nuqtalardan **O'zbekiston Davlat Kadastri** standartiga mos
koordinatalar jadvalini avtomatik chizadi.

## Imkoniyatlar

- Polyline / LWPOLYLINE tanlash yoki nuqtalarni qo'lda bosish (ENTER bilan tugatish).
- Vertexlarni avtomatik raqamlash (doira ichida raqam — `POINT_NUMBER` qatlami).
- Har bir nuqtaning X, Y koordinatasini olish (0.001 aniqlikda).
- Qo'shni nuqtalar orasidagi masofalarni hisoblash (0.001 m aniqlikda).
- Yopiq polygon: oxirgi nuqtadan birinchisigacha masofa ham hisoblanadi.
- Kadastr formatidagi jadvalni tahrirlanadigan obyektlar (Line + MText) bilan chizish.
- Yer maydoni (ga va kv.m) hamda chegara uzunligini jadval ostiga yozish.
- Barcha o'lchamlar konfiguratsiya qilinadigan (`TableSettings`), MVVM sozlamalar oynasi.

## Buyruqlar

| Buyruq | Vazifasi |
|--------|----------|
| `KADTABLE` | Koordinatalar jadvalini yaratish |
| `KADSETTINGS` | Jadval sozlamalari oynasini ochish |


## Ishlash tartibi (`KADTABLE`)

1. Buyruq satriga `KADTABLE` yoziladi.
2. Mavjud polyline tanlanadi **yoki** ENTER bosilib nuqtalar ketma-ket bosiladi.
3. Vertexlar avtomatik raqamlanadi (1, 2, 3, ...).
4. Har bir vertex koordinatasi olinadi va masofalar hisoblanadi.
5. Jadval joylashuvi (yuqori-chap burchak) ko'rsatiladi.
6. Jadval, nuqta belgilari, maydon va perimetr avtomatik chiziladi.

## Jadval formati

```
+----------+------------------------------+
|          |       Geoma'lumotlar         |
+----------+----------+----------+--------+
| Nuqta    | Uzunligi |    X     |   Y    |
| tartib   |   (m)    |          |        |
| raqami   |          |          |        |
+----------+----------+----------+--------+
| 1        |          | 471254...| 46231..|
|          | 15.254   |          |        |
| 2        |          | 471268...| 46230..|
|          | 11.324   |          |        |
| ...      |          |          |        |
| 1        |          | 471254...| 46231..|
+----------+----------+----------+--------+
```

Har bir nuqta uchun bitta qator (raqam + X + Y), uning ostida esa keyingi
nuqtagacha bo'lgan masofa qatori (faqat "Uzunligi") joylashadi. Oxirgi qator
polygonni yopish uchun birinchi nuqtani takrorlaydi.


## Qatlamlar (layers)

Plagin quyidagi qatlamlarni avtomatik yaratadi (agar mavjud bo'lmasa):

- `POINT_NUMBER` — nuqta raqamlari va doiralari
- `TABLE` — jadval konteyneri
- `TABLE_TEXT` — jadval matni
- `TABLE_BORDER` — jadval chiziqlari

## Loyiha tuzilishi

```
src/UZCAD.CoordinateTable/
├── Commands/                 KADTABLE va KADSETTINGS buyruqlari
├── Models/                   SurveyPoint, PolygonGeometry, CoordinateTableRow, RowKind
├── Services/
│   ├── Abstractions/         Servis interfeyslari (DIP)
│   ├── GeometryService.cs    masofa, perimetr, maydon (Shoelace)
│   ├── PolylineService.cs    polyline tanlash / nuqta kiritish
│   ├── LayerService.cs       qatlamlarni yaratish
│   ├── TextService.cs        matn uslubi va MText
│   ├── NumberingService.cs   raqamli doira belgilari
│   └── TableService.cs       jadvalni chizish
├── Settings/                 TableSettings (o'lchamlar), LayerNames
├── ViewModels/               MVVM: ViewModelBase, RelayCommand, TableSettingsViewModel
├── Views/                    TableSettingsWindow (WPF)
├── Utilities/                UnitConverter, TransactionExtensions
├── PluginEntry.cs            IExtensionApplication
└── ServiceFactory.cs         composition root
```

Arxitektura SOLID prinsiplariga amal qiladi: har bir servis o'z interfeysiga ega,
bog'liqliklar konstruktor orqali uzatiladi, geometrik hisob-kitoblar AutoCAD
bazasidan ajratilgan (testlash oson).


## Build qilish (Windows + AutoCAD + Visual Studio)

> **Eslatma:** plagin faqat Windows'da, o'rnatilgan AutoCAD bilan ishlaydi.
> Quyidagi qadamlar ishlab chiquvchi kompyuterida bajariladi.

1. Repozitoriyani klon qiling va `UZCAD.CoordinateTable.sln` ni Visual Studio'da oching.
2. NuGet orqali **AutoCAD.NET** paketi versiyasini o'z AutoCAD versiyangizga moslang
   (`.csproj` ichida izoh bor). Masalan:
   - AutoCAD 2025 → `25.x`
   - AutoCAD 2023/2024 → `24.x`
   - AutoCAD 2020 → `23.x`
3. Loyihani **Release** rejimida build qiling → `UZCAD.CoordinateTable.dll` hosil bo'ladi.

## AutoCAD'ga yuklash

1. AutoCAD'da `NETLOAD` buyrug'ini yozing.
2. Build natijasidagi `UZCAD.CoordinateTable.dll` ni tanlang.
3. `KADTABLE` buyrug'i bilan ishlatishni boshlang.

Avtomatik yuklash uchun DLL'ni AutoCAD `bundle` papkasiga joylashtirish yoki
`acad.lsp` orqali yuklash mumkin.

## Xatolik xabarlari

- `Polyline closed emas.` — tanlangan polyline yopiq emas.
- `Polygon hosil bo'lmaydi.` — vertexlar soni 3 tadan kam.

## Keyingi rivojlanish (UZCAD Tools)

Plaginni kengaytirish mumkin: `KADAREA` (maydon/perimetr), `KADEXPORT`
(Excel/Word eksport), `KADIMPORT` (Excel'dan polygon), `KADPLAN` (to'liq
kadastr rejasi). Modulli arxitektura buni osonlashtiradi.

## Litsenziya

Ichki/tashkilot ehtiyojlari uchun. Litsenziya shartlarini loyiha egasi belgilaydi.
