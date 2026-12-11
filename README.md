# NutriFit Coach — курсовий проєкт (C# Windows Forms + MySQL/XAMPP)

CRM для тренера з харчування та фітнесу: клієнти, калькулятор БОБ/БЖВ, база продуктів,
конструктор раціону, тренування, щоденник прогресу з графіком і фото «До/Після»,
тижневий план з експортом в Excel.

> Проєкт написано без можливості скомпілювати (у середовищі, де його створено, немає .NET/Windows).
> Код звірено автоматично (обробники ↔ дизайнер, дужки), але першу збірку робіть у Visual Studio;
> якщо з'явиться помилка — надішліть текст з вікна **Error List**.

---

## 1. Що встановити

| Програма | Примітка |
|---|---|
| **Visual Studio 2022** (Community) | у інсталяторі — навантаження **«.NET desktop development»** |
| **.NET 8 SDK** | ставиться разом із VS 17.8+ |
| **XAMPP** | потрібні компоненти **Apache**, **MySQL**, **phpMyAdmin** |

NuGet-пакети вже прописані в `NutriFitCoach.csproj` і завантажаться автоматично при першій збірці
(потрібен інтернет): `MySqlConnector`, `ClosedXML`, `System.Configuration.ConfigurationManager`,
`WinForms.DataVisualization` (компонент Chart для .NET 8).

---

## 2. Запуск з нуля (5 кроків)

1. **XAMPP Control Panel** → **Start** біля **Apache** і **MySQL** (обидва рядки стануть зеленими).
2. Браузер → **http://localhost/phpmyadmin** → вкладка **Імпорт** → **Оберіть файл**
   `NutriFitCoach/Database/NutriFitDB.sql` → **Виконати**.
   Ліворуч з'явиться база **nutrifitdb** з 8 таблицями.
3. Відкрийте **`NutriFitCoach.sln`** у Visual Studio, дочекайтеся відновлення пакетів.
4. **Build → Rebuild Solution** — в **Error List** має бути 0 помилок.
5. **F5**. У вікні входу: логін **`trainer`**, пароль **`trainer123`**
   (або створіть свій обліковий запис через «Реєстрація»).

> Повторний імпорт SQL-файлу **видаляє базу й створює її заново** з демо-даними.
> Дати демо-даних рахуються від дня імпорту, тому графік і «найближчі тренування» завжди заповнені.

**Якщо MySQL не стартує** — порт 3306 зайнятий іншим MySQL. Зупиніть його (Служби Windows)
або змініть порт у XAMPP (`Config → my.ini`) і в `App.config`.
**Якщо у root є пароль** — впишіть його в `App.config` після `Password=`.

---

## 3. Структура проєкту

```
NutriFitCoach/
├── NutriFitCoach.sln
├── README.md
└── NutriFitCoach/
    ├── Program.cs              точка входу → LoginForm
    ├── App.config              рядок підключення до MySQL
    ├── Models/        (10)     класи-дані: Client, Food, MealItem, Exercise, WorkoutItem,
    │                           ProgressRecord, ClientPhoto, User, DayPlan, DashboardStats
    ├── DAL/           (10)     доступ до БД: DatabaseConnection, DbHelper + 8 репозиторіїв
    ├── BLL/            (6)     логіка: CalorieCalculator, NutritionCalculator, ProgressStatistics,
    │                           WeeklyPlanBuilder, PasswordHasher, Validator
    ├── Services/       (2)     ExcelExportService (ClosedXML), PhotoStorageService
    ├── Helpers/        (4)     AppTheme, AppSettings, Session, UiHelper
    ├── Forms/                  LoginForm, MainForm (+ .Designer.cs)
    │   └── Pages/      (9)     розділи меню як UserControl (+ .Designer.cs)
    └── Database/
        └── NutriFitDB.sql      8 таблиць, 63 продукти, 25 вправ, демо-тренер і 3 клієнти
```

**Правило архітектури:** форма (PL) → BLL (розрахунки, перевірки) → DAL (SQL) → MySQL.
Форми не містять жодного SQL-запиту.

---

## 4. Розділи програми

| Меню | Що вміє | Основні компоненти Toolbox |
|---|---|---|
| Головна панель | 4 картки-лічильники, останні записи прогресу, найближчі тренування | Panel, Label, DataGridView |
| Клієнти | додати / змінити / видалити, пошук, фільтр за статтю | DataGridView, TextBox, NumericUpDown, ComboBox, DateTimePicker, RichTextBox, ErrorProvider |
| Калькулятор БОБ | Міффлін — Сан Жеор або Харріс — Бенедикт, 5 рівнів активності, 3 цілі, БЖВ у % → г, збереження норми клієнту | ComboBox, NumericUpDown, Button |
| Продукти | CRUD, пошук, фільтр за категорією, сортування, харчова цінність | DataGridView, ComboBox |
| Конструктор раціону | клієнт + дата → продукти по 5 прийомах їжі, підсумки КБЖВ з кольором і ProgressBar | ComboBox, DateTimePicker, ProgressBar |
| Тренування | вправи на будь-яку дату (будь-який день тижня), підходи / повторення / хвилини, нові вправи в каталог | ComboBox, NumericUpDown |
| Щоденник прогресу | вага й 4 заміри, графік за 7/30/90 днів або весь час, фото «До/Після» | TabControl, Chart, PictureBox (Zoom), OpenFileDialog |
| Тижневий план і Excel | план Пн–Нд з меню та вправами, експорт у .xlsx (4 аркуші з формулами) | DataGridView, RichTextBox, SaveFileDialog, CheckBox |
| Налаштування | перевірка БД, папка для Excel, папка фото | FolderBrowserDialog, Button |

Також: **RadioButton** і **CheckBox** — у вікні входу, **Timer** — годинник у шапці, **ToolTip** — підказки на кнопках.

---

## 5. Як відкрити й змінити форму в дизайнері

Подвійний клік по `Forms/Pages/ClientsPage.cs` → відкриється **дизайнер**. Будь-який елемент
можна виділити й змінити у вікні **Properties** (F4). Подвійний клік по кнопці відкриває її
обробник `..._Click` у коді.

Компонент **Chart** у Toolbox може не з'явитися сам. Тоді: ПКМ по Toolbox → **Choose Items… → Browse** →
`%USERPROFILE%\.nuget\packages\winforms.datavisualization\<версія>\lib\net8.0-windows\System.Windows.Forms.DataVisualization.dll`.
На роботу програми це не впливає — лише на відображення в дизайнері.

---

## 6. Що спрощено порівняно з повним ТЗ (і чому)

- **8 таблиць замість 13.** Окремі таблиці Meals/MealPlans/WeeklyPlans/Workouts/BodyMeasurements
  дублювали б дані: прийом їжі й дата зберігаються прямо в `MealItems`, тренування — в `WorkoutItems`,
  заміри — в `ProgressRecords`, а тижневий план збирається з цих таблиць «на льоту».
- **«Тижневі плани» і «Звіти та Excel»** об'єднано в один розділ — експорт робиться саме з тижневого плану.
- **Картка клієнта** — одна панель праворуч від таблиці, а не окреме вікно з вкладками;
  харчування, тренування й прогрес клієнта відкриваються у своїх розділах вибором клієнта.
- Ціль «схуднення» з дефіцитом калорій **свідомо не реалізовано** (вимога ТЗ про безпечні рекомендації).
