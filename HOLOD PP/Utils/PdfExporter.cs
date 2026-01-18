using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Utils
{
    public class PdfExporter
    {
        public static void ExportReportToPdf(DataTable dataTable, string reportType, string fileName)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PDF файлы|*.pdf";
                saveDialog.FileName = fileName;
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToPdfFile(saveDialog.FileName, dataTable, reportType);
                        MessageBox.Show($"Отчет успешно экспортирован в файл:\n{saveDialog.FileName}", 
                            "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private static void ExportToPdfFile(string fileName, DataTable dataTable, string reportType)
        {
            // Проверяем, не открыт ли файл другим процессом
            if (File.Exists(fileName))
            {
                try
                {
                    File.Delete(fileName);
                }
                catch (IOException)
                {
                    // Файл используется, создаем новый с уникальным именем
                    var directory = Path.GetDirectoryName(fileName);
                    var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                    var extension = Path.GetExtension(fileName);
                    var counter = 1;
                    do
                    {
                        fileName = Path.Combine(directory, $"{nameWithoutExt}_{counter}{extension}");
                        counter++;
                    } while (File.Exists(fileName) && counter < 100);
                }
            }

            // Создаем настоящий PDF через PrintDocument и виртуальный принтер
            CreatePdfUsingPrintDocument(fileName, dataTable, reportType);
        }

        private static void CreatePdfUsingPrintDocument(string fileName, DataTable dataTable, string reportType)
        {
            try
            {
                // Создаем PrintDocument
                using (var printDoc = new PrintDocument())
                {
                    // Находим виртуальный принтер PDF (Microsoft Print to PDF)
                    string pdfPrinterName = null;
                    foreach (string printer in PrinterSettings.InstalledPrinters)
                    {
                        string printerLower = printer.ToLower();
                        if (printerLower.Contains("microsoft print to pdf") || 
                            printerLower.Contains("adobe pdf") || 
                            printerLower.Contains("pdf"))
                        {
                            pdfPrinterName = printer;
                            break;
                        }
                    }

                    // Если не нашли виртуальный принтер PDF, создаем HTML как альтернативу
                    if (string.IsNullOrEmpty(pdfPrinterName))
                    {
                        var htmlFileName = Path.ChangeExtension(fileName, ".html");
                        CreateHtmlReport(htmlFileName, dataTable, reportType);
                        throw new Exception($"Виртуальный принтер PDF не найден. Создан HTML файл: {htmlFileName}\n\nДля создания PDF:\n1. Откройте HTML файл в браузере\n2. Нажмите Ctrl+P (Печать)\n3. Выберите 'Сохранить как PDF'");
                    }

                    printDoc.PrinterSettings.PrinterName = pdfPrinterName;
                    printDoc.PrinterSettings.PrintToFile = true;
                    printDoc.PrinterSettings.PrintFileName = fileName;
                    printDoc.DocumentName = Path.GetFileNameWithoutExtension(fileName);

                    // Настройки страницы
                    printDoc.DefaultPageSettings.Landscape = false;
                    printDoc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                    printDoc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169); // A4 в сотых долях дюйма

                    // Сохраняем данные для использования в обработчике печати
                    var printData = new PrintData { DataTable = dataTable, ReportType = reportType };
                    int currentRow = 0; // Текущая строка для печати
                    bool isFirstPage = true;
                    
                    printDoc.PrintPage += (sender, e) =>
                    {
                        PrintReportPage(e, printData.DataTable, printData.ReportType, ref currentRow, ref isFirstPage);
                    };

                    // Печатаем в файл (без показа диалога)
                    printDoc.Print();
                }
            }
            catch (Exception ex)
            {
                // Если не удалось использовать принтер, создаем HTML файл как альтернативу
                var htmlFileName = Path.ChangeExtension(fileName, ".html");
                CreateHtmlReport(htmlFileName, dataTable, reportType);
                throw new Exception($"Не удалось создать PDF файл. Создан HTML файл: {htmlFileName}\n\nДля создания PDF откройте HTML файл в браузере и используйте 'Печать' -> 'Сохранить как PDF'.\n\nОшибка: {ex.Message}");
            }
        }

        private static void PrintReportPageDataOnly(PrintPageEventArgs e, DataTable dataTable, ref int currentPage, ref int rowsPerPage)
        {
            var graphics = e.Graphics;
            var font = new Font("Times New Roman", 10);
            float yPos = e.MarginBounds.Top;
            float leftMargin = e.MarginBounds.Left;
            float colWidth = (e.MarginBounds.Width - 20) / dataTable.Columns.Count;
            float rowHeight = 20;

            // Печатаем только данные (без заголовка)
            int startRow = rowsPerPage;
            for (int i = startRow; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];
                float xPos = leftMargin;
                foreach (var item in row.ItemArray)
                {
                    graphics.DrawRectangle(Pens.Black, xPos, yPos, colWidth, rowHeight);
                    graphics.DrawString(item?.ToString() ?? "", font, Brushes.Black,
                        new RectangleF(xPos + 2, yPos, colWidth - 2, rowHeight),
                        new StringFormat { Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter });
                    xPos += colWidth;
                }
                yPos += rowHeight;
                rowsPerPage++;

                if (yPos + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = rowsPerPage < dataTable.Rows.Count;
                    currentPage++;
                    return;
                }
            }

            e.HasMorePages = false;
        }

        private class PrintData
        {
            public DataTable DataTable { get; set; }
            public string ReportType { get; set; }
        }

        private static void CreateHtmlReport(string fileName, DataTable dataTable, string reportType)
        {
            var htmlContent = GenerateHtmlReport(dataTable, reportType);
            File.WriteAllText(fileName, htmlContent, Encoding.UTF8);
        }

        private static string GenerateHtmlReport(DataTable dataTable, string reportType)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset=\"UTF-8\">");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: 'Times New Roman', serif; margin: 20px; }");
            sb.AppendLine("h1 { text-align: center; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            sb.AppendLine("th, td { border: 1px solid #000; padding: 8px; text-align: left; }");
            sb.AppendLine("th { background-color: #4a5568; color: white; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine($"<h1>{GetReportTitle(reportType)}</h1>");
            sb.AppendLine($"<p>Дата: {DateTime.Now:dd.MM.yyyy}</p>");
            sb.AppendLine("<table>");
            sb.AppendLine("<tr>");
            foreach (DataColumn col in dataTable.Columns)
            {
                sb.AppendLine($"<th>{col.ColumnName}</th>");
            }
            sb.AppendLine("</tr>");
            foreach (DataRow row in dataTable.Rows)
            {
                sb.AppendLine("<tr>");
                foreach (var item in row.ItemArray)
                {
                    sb.AppendLine($"<td>{item}</td>");
                }
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
            return sb.ToString();
        }

        private static string GetReportTitle(string reportType)
        {
            switch (reportType)
            {
                case "Список всех сотрудников":
                    return "СПИСОК СОТРУДНИКОВ ОРГАНИЗАЦИИ";
                case "Статистика по кадровым приказам":
                    return "СТАТИСТИКА ПО КАДРОВЫМ ПРИКАЗАМ";
                case "График отпусков":
                    return "ГРАФИК ТРУДОВЫХ ОТПУСКОВ";
                case "Сотрудники с высокой зарплатой":
                    return "СПИСОК СОТРУДНИКОВ С ВЫСОКОЙ ЗАРПЛАТОЙ";
                default:
                    return "ОТЧЕТ";
            }
        }

        private static void PrintReportPage(PrintPageEventArgs e, DataTable dataTable, string reportType, ref int currentRow, ref bool isFirstPage)
        {
            var graphics = e.Graphics;
            var font = new Font("Times New Roman", 10);
            var boldFont = new Font("Times New Roman", 10, FontStyle.Bold);
            var headerFont = new Font("Times New Roman", 12, FontStyle.Bold);
            var smallFont = new Font("Times New Roman", 8);
            
            float yPos = e.MarginBounds.Top;
            float leftMargin = e.MarginBounds.Left;
            float rightMargin = e.MarginBounds.Right;
            float pageWidth = e.MarginBounds.Width;

            // Заголовок документа в официальном формате (только на первой странице)
            if (isFirstPage)
            {
                // Верхний правый угол - информация о форме
                string formInfo = "Унифицированная форма";
                float formInfoWidth = graphics.MeasureString(formInfo, smallFont).Width;
                graphics.DrawString(formInfo, smallFont, Brushes.Black, rightMargin - formInfoWidth, yPos);
                yPos += 15;
                
                string approvalInfo = "Утверждена постановлением Госкомстата России";
                float approvalWidth = graphics.MeasureString(approvalInfo, smallFont).Width;
                graphics.DrawString(approvalInfo, smallFont, Brushes.Black, rightMargin - approvalWidth, yPos);
                yPos += 15;

                // Основной заголовок документа
                string title = GetReportTitle(reportType);
                float titleWidth = graphics.MeasureString(title, headerFont).Width;
                graphics.DrawString(title, headerFont, Brushes.Black, 
                    leftMargin + (pageWidth - titleWidth) / 2, yPos);
                yPos += 30;

                // Рамка для номера документа и даты
                float boxWidth = 100;
                float boxHeight = 20;
                float boxY = yPos - 5;
                
                // Номер документа
                graphics.DrawRectangle(Pens.Black, leftMargin, boxY, boxWidth, boxHeight);
                graphics.DrawString("Номер документа", smallFont, Brushes.Black, leftMargin + 2, boxY - 12);
                string docNumber = DateTime.Now.ToString("yyyyMMddHHmmss").Substring(8);
                StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                graphics.DrawString(docNumber, font, Brushes.Black, 
                    new RectangleF(leftMargin, boxY, boxWidth, boxHeight), centerFormat);
                
                // Дата составления
                float dateBoxX = leftMargin + boxWidth + 20;
                graphics.DrawRectangle(Pens.Black, dateBoxX, boxY, boxWidth, boxHeight);
                graphics.DrawString("Дата составления", smallFont, Brushes.Black, dateBoxX + 2, boxY - 12);
                string docDate = DateTime.Now.ToString("dd.MM.yyyy");
                graphics.DrawString(docDate, font, Brushes.Black, 
                    new RectangleF(dateBoxX, boxY, boxWidth, boxHeight), centerFormat);
                
                yPos += 40;

                // Информация о периоде отчета
                graphics.DrawString($"Период формирования отчета: {DateTime.Now:dd.MM.yyyy г.}", font, Brushes.Black, leftMargin, yPos);
                yPos += 20;
                graphics.DrawString($"Время формирования: {DateTime.Now:HH:mm}", font, Brushes.Black, leftMargin, yPos);
                yPos += 25;

                // Линия-разделитель
                graphics.DrawLine(new Pen(Color.Black, 1), leftMargin, yPos, rightMargin, yPos);
                yPos += 15;

                // Заголовки таблицы в официальном стиле
                float colWidth = (pageWidth - 20) / dataTable.Columns.Count;
                float rowHeight = 25;
                float headerY = yPos;

                // Рисуем рамку заголовка таблицы
                graphics.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), leftMargin, headerY, pageWidth, rowHeight);
                graphics.DrawRectangle(Pens.Black, leftMargin, headerY, pageWidth, rowHeight);

                float xPos = leftMargin;
                foreach (DataColumn column in dataTable.Columns)
                {
                    // Вертикальные линии между колонками
                    if (xPos > leftMargin)
                    {
                        graphics.DrawLine(Pens.Black, xPos, headerY, xPos, headerY + rowHeight);
                    }
                    
                    // Текст заголовка
                    graphics.DrawString(column.ColumnName, boldFont, Brushes.Black, 
                        new RectangleF(xPos + 3, headerY + 3, colWidth - 6, rowHeight - 6), 
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                    xPos += colWidth;
                }
                yPos += rowHeight;
                isFirstPage = false;
            }

            // Данные таблицы в официальном стиле
            float dataRowHeight = 22;
            for (int i = currentRow; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];
                float rowY = yPos;
                float colWidth = (pageWidth - 20) / dataTable.Columns.Count;
                
                // Рисуем рамку строки
                graphics.DrawRectangle(Pens.Black, leftMargin, rowY, pageWidth, dataRowHeight);
                
                float xPos = leftMargin;
                int colIndex = 0;
                foreach (var item in row.ItemArray)
                {
                    // Вертикальные линии между колонками
                    if (xPos > leftMargin)
                    {
                        graphics.DrawLine(Pens.Black, xPos, rowY, xPos, rowY + dataRowHeight);
                    }
                    
                    // Текст ячейки
                    string cellText = item?.ToString() ?? "";
                    graphics.DrawString(cellText, font, Brushes.Black, 
                        new RectangleF(xPos + 3, rowY + 2, colWidth - 6, dataRowHeight - 4), 
                        new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter });
                    xPos += colWidth;
                    colIndex++;
                }
                yPos += dataRowHeight;
                currentRow++;

                // Проверяем, помещается ли еще одна строка
                if (yPos + dataRowHeight > e.MarginBounds.Bottom - 80)
                {
                    e.HasMorePages = currentRow < dataTable.Rows.Count;
                    return;
                }
            }

            // Подвал документа в официальном формате (только на последней странице)
            yPos += 20;
            
            // Линия-разделитель перед подвалом
            graphics.DrawLine(new Pen(Color.Black, 1), leftMargin, yPos, rightMargin, yPos);
            yPos += 15;

            // Итоговая информация
            graphics.DrawString($"Всего записей: {dataTable.Rows.Count}", boldFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            // Место для подписей
            float signatureY = e.MarginBounds.Bottom - 50;
            float signatureWidth = 200;
            
            // Подпись ответственного лица
            graphics.DrawLine(new Pen(Color.Black, 1), leftMargin, signatureY, leftMargin + signatureWidth, signatureY);
            graphics.DrawString("Ответственное лицо", smallFont, Brushes.Black, leftMargin, signatureY - 12);
            graphics.DrawString("(должность)", smallFont, Brushes.Black, leftMargin, signatureY + 5);
            
            float signature2X = leftMargin + signatureWidth + 50;
            graphics.DrawLine(new Pen(Color.Black, 1), signature2X, signatureY, signature2X + signatureWidth, signatureY);
            graphics.DrawString("(подпись)", smallFont, Brushes.Black, signature2X, signatureY + 5);
            
            float signature3X = signature2X + signatureWidth + 50;
            graphics.DrawLine(new Pen(Color.Black, 1), signature3X, signatureY, signature3X + 150, signatureY);
            graphics.DrawString("(расшифровка подписи)", smallFont, Brushes.Black, signature3X, signatureY + 5);

            e.HasMorePages = false;
        }
    }
}
