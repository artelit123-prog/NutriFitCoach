using ClosedXML.Excel;
using NutriFitCoach.BLL;
using NutriFitCoach.Models;

namespace NutriFitCoach.Services
{
    /// <summary>
    /// Експорт тижневого плану в Excel (бібліотека ClosedXML). Чотири аркуші:
    /// 1) Клієнт  2) Раціон  3) Тренування  4) Підсумки.
    /// Підсумки рахуються ФОРМУЛАМИ Excel (SUBTOTAL, SUMIF), а не просто числами.
    /// </summary>
    public static class ExcelExportService
    {
        private static readonly XLColor HeaderColor = XLColor.FromHtml("#2ECC71");
        private static readonly XLColor TotalColor = XLColor.FromHtml("#E8F8EF");
        private const string DateFormat = "dd.MM.yyyy";

        public static void ExportWeeklyPlan(string filePath, Client client, List<DayPlan> days)
        {
            using var workbook = new XLWorkbook();

            FillClientSheet(workbook.Worksheets.Add("Клієнт"), client, days);
            FillMealsSheet(workbook.Worksheets.Add("Раціон"), days);
            FillWorkoutsSheet(workbook.Worksheets.Add("Тренування"), days);
            FillSummarySheet(workbook.Worksheets.Add("Підсумки"), client, days);

            workbook.SaveAs(filePath);
        }

        // ---------- Аркуш 1: загальна інформація ----------
        private static void FillClientSheet(IXLWorksheet ws, Client c, List<DayPlan> days)
        {
            Title(ws, "Індивідуальний тижневий план — NutriFit Coach", 2);

            var rows = new (string Label, XLCellValue Value)[]
            {
                ("Клієнт", c.FullName),
                ("Вік", (double)c.Age),
                ("Стать", c.Gender),
                ("Зріст, см", (double)c.HeightCm),
                ("Поточна вага, кг", (double)c.CurrentWeight),
                ("Цільова вага, кг", (double)c.TargetWeight),
                ("Орієнтовна норма, ккал", c.DailyCalories.HasValue ? (XLCellValue)(double)c.DailyCalories.Value : "не розрахована"),
                ("Білки / Жири / Вуглеводи, г",
                    c.DailyCalories.HasValue ? $"{c.ProteinG} / {c.FatG} / {c.CarbsG}" : "—"),
                ("Тиждень з", days.First().Date),
                ("по", days.Last().Date),
                ("Дата формування", DateTime.Today)
            };

            for (int i = 0; i < rows.Length; i++)
            {
                ws.Cell(i + 3, 1).Value = rows[i].Label;
                ws.Cell(i + 3, 1).Style.Font.Bold = true;
                ws.Cell(i + 3, 2).Value = rows[i].Value;
                ws.Cell(i + 3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                if (rows[i].Value.IsDateTime) ws.Cell(i + 3, 2).Style.NumberFormat.Format = DateFormat;
            }

            Borders(ws.Range(3, 1, rows.Length + 2, 2));
            ws.Cell(rows.Length + 4, 1).Value =
                "Розрахунки є орієнтовними навчально-інформаційними оцінками, а не медичними призначеннями.";
            ws.Cell(rows.Length + 4, 1).Style.Font.Italic = true;
            ws.Column(1).Width = 32;
            ws.Column(2).Width = 30;
        }

        // ---------- Аркуш 2: раціон ----------
        private static void FillMealsSheet(IXLWorksheet ws, List<DayPlan> days)
        {
            Title(ws, "Тижневий раціон", 9);
            string[] headers = { "Дата", "День", "Прийом їжі", "Продукт", "Грами", "Ккал", "Білки, г", "Жири, г", "Вуглеводи, г" };
            Header(ws, 3, headers);

            int row = 4;
            int firstDataRow = row;
            foreach (var day in days)
            {
                int dayStart = row;
                if (day.Meals.Count == 0)
                {
                    ws.Cell(row, 1).Value = day.Date;
                    ws.Cell(row, 2).Value = day.DayName;
                    ws.Cell(row, 4).Value = "— раціон не складено —";
                    row++;
                }
                foreach (var m in day.Meals)
                {
                    ws.Cell(row, 1).Value = m.MealDate;
                    ws.Cell(row, 2).Value = day.DayName;
                    ws.Cell(row, 3).Value = m.MealType;
                    ws.Cell(row, 4).Value = m.FoodName;
                    ws.Cell(row, 5).Value = (double)m.Grams;
                    ws.Cell(row, 6).Value = (double)m.Calories;
                    ws.Cell(row, 7).Value = (double)m.Protein;
                    ws.Cell(row, 8).Value = (double)m.Fat;
                    ws.Cell(row, 9).Value = (double)m.Carbs;
                    row++;
                }

                // Підсумок дня: SUBTOTAL(9, ...) = сума, яку SUBTOTAL тижня не врахує повторно
                ws.Cell(row, 4).Value = $"Разом за {day.DayName.ToLower()}";
                for (int col = 6; col <= 9; col++)
                {
                    string letter = XLHelper.GetColumnLetterFromNumber(col);
                    ws.Cell(row, col).FormulaA1 = $"SUBTOTAL(9,{letter}{dayStart}:{letter}{row - 1})";
                }
                ws.Range(row, 1, row, 9).Style.Font.Bold = true;
                ws.Range(row, 1, row, 9).Style.Fill.BackgroundColor = TotalColor;
                row++;
            }

            // Загальний підсумок за тиждень (SUBTOTAL ігнорує проміжні SUBTOTAL — подвійного рахунку немає)
            ws.Cell(row, 4).Value = "РАЗОМ ЗА ТИЖДЕНЬ";
            for (int col = 6; col <= 9; col++)
            {
                string letter = XLHelper.GetColumnLetterFromNumber(col);
                ws.Cell(row, col).FormulaA1 = $"SUBTOTAL(9,{letter}{firstDataRow}:{letter}{row - 1})";
            }
            var totalRow = ws.Range(row, 1, row, 9);
            totalRow.Style.Font.Bold = true;
            totalRow.Style.Fill.BackgroundColor = HeaderColor;
            totalRow.Style.Font.FontColor = XLColor.White;

            ws.Range(firstDataRow, 1, row, 1).Style.NumberFormat.Format = DateFormat;
            ws.Range(firstDataRow, 5, row, 9).Style.NumberFormat.Format = "0.0";
            Borders(ws.Range(3, 1, row, 9));
            Finish(ws);
        }

        // ---------- Аркуш 3: тренування ----------
        private static void FillWorkoutsSheet(IXLWorksheet ws, List<DayPlan> days)
        {
            Title(ws, "Тренувальний план", 8);
            string[] headers = { "Дата", "День", "Вправа", "Група м'язів", "Підходи", "Повторення", "Тривалість, хв", "Примітки тренера" };
            Header(ws, 3, headers);

            int row = 4;
            foreach (var day in days)
            {
                if (day.Exercises.Count == 0)
                {
                    ws.Cell(row, 1).Value = day.Date;
                    ws.Cell(row, 2).Value = day.DayName;
                    ws.Cell(row, 3).Value = "Відпочинок";
                    ws.Range(row, 1, row, 8).Style.Font.FontColor = XLColor.Gray;
                    row++;
                    continue;
                }
                foreach (var w in day.Exercises)
                {
                    ws.Cell(row, 1).Value = w.WorkoutDate;
                    ws.Cell(row, 2).Value = day.DayName;
                    ws.Cell(row, 3).Value = w.ExerciseName;
                    ws.Cell(row, 4).Value = w.MuscleGroup;
                    ws.Cell(row, 5).Value = (double)w.Sets;
                    ws.Cell(row, 6).Value = (double)w.Reps;
                    if (w.DurationMin > 0) ws.Cell(row, 7).Value = (double)w.DurationMin;
                    ws.Cell(row, 8).Value = w.Notes ?? "";
                    row++;
                }
            }

            ws.Range(4, 1, row - 1, 1).Style.NumberFormat.Format = DateFormat;
            Borders(ws.Range(3, 1, row - 1, 8));
            Finish(ws);
        }

        // ---------- Аркуш 4: підсумкова статистика (формули посилаються на інші аркуші) ----------
        private static void FillSummarySheet(IXLWorksheet ws, Client c, List<DayPlan> days)
        {
            Title(ws, "Підсумкова статистика тижня", 8);
            string[] headers = { "Дата", "День", "Ккал", "Білки, г", "Жири, г", "Вуглеводи, г", "% від норми", "Кількість вправ" };
            Header(ws, 3, headers);

            ws.Cell(1, 10).Value = "Норма, ккал:";
            ws.Cell(1, 11).Value = (double)(c.DailyCalories ?? 0);
            ws.Cell(1, 10).Style.Font.Bold = true;

            int row = 4;
            foreach (var day in days)
            {
                ws.Cell(row, 1).Value = day.Date;
                ws.Cell(row, 2).Value = day.DayName;

                // SUMIF: сума колонки аркуша «Раціон», де дата = дата цього рядка
                string[] mealCols = { "F", "G", "H", "I" };
                for (int i = 0; i < mealCols.Length; i++)
                    ws.Cell(row, 3 + i).FormulaA1 = $"SUMIF('Раціон'!$A:$A,$A{row},'Раціон'!{mealCols[i]}:{mealCols[i]})";

                ws.Cell(row, 7).FormulaA1 = $"IF($K$1>0,C{row}/$K$1,\"—\")";
                ws.Cell(row, 8).FormulaA1 = $"COUNTIFS('Тренування'!$A:$A,$A{row},'Тренування'!$C:$C,\"<>Відпочинок\")";
                row++;
            }

            // Загальні підсумки за тиждень
            ws.Cell(row, 2).Value = "Разом за тиждень";
            for (int col = 3; col <= 6; col++)
            {
                string l = XLHelper.GetColumnLetterFromNumber(col);
                ws.Cell(row, col).FormulaA1 = $"SUM({l}4:{l}{row - 1})";
            }
            ws.Cell(row, 8).FormulaA1 = $"SUM(H4:H{row - 1})";
            ws.Cell(row + 1, 2).Value = "Середнє за день";
            for (int col = 3; col <= 6; col++)
            {
                string l = XLHelper.GetColumnLetterFromNumber(col);
                ws.Cell(row + 1, col).FormulaA1 = $"AVERAGE({l}4:{l}{row - 1})";
            }

            var totals = ws.Range(row, 1, row + 1, 8);
            totals.Style.Font.Bold = true;
            totals.Style.Fill.BackgroundColor = TotalColor;

            ws.Range(4, 1, row - 1, 1).Style.NumberFormat.Format = DateFormat;
            ws.Range(4, 3, row + 1, 6).Style.NumberFormat.Format = "0.0";
            ws.Range(4, 7, row - 1, 7).Style.NumberFormat.Format = "0%";
            Borders(ws.Range(3, 1, row + 1, 8));
            Finish(ws);
        }

        // ---------- Оформлення ----------
        private static void Title(IXLWorksheet ws, string text, int columns)
        {
            ws.Cell(1, 1).Value = text;
            ws.Range(1, 1, 1, columns).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromHtml("#1E8449");
        }

        private static void Header(IXLWorksheet ws, int row, string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(row, i + 1).Value = headers[i];

            var range = ws.Range(row, 1, row, headers.Length);
            range.Style.Font.Bold = true;
            range.Style.Font.FontColor = XLColor.White;
            range.Style.Fill.BackgroundColor = HeaderColor;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        private static void Borders(IXLRange range)
        {
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        private static void Finish(IXLWorksheet ws)
        {
            ws.Columns().AdjustToContents();   // автоматична ширина колонок
            ws.SheetView.FreezeRows(3);        // заголовки таблиці завжди видно
        }
    }
}
