using System;
using ComPDF.PDFGeneration;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

namespace CreateTable
{
    class CreateTableExamples
    {
        static int Main(string[] args)
        {
            if (!SampleHelper.InitializeLibrary())
                return 1;

            Console.WriteLine("Create Table Examples");
            Console.WriteLine("=================================");
            Console.WriteLine();

            CreateTableExamples examples = new CreateTableExamples();
            SampleHelper.Run("Example 1: Table with header, spans and styling", examples.CreateTable);

            return SampleHelper.Finish();
        }

        /// <summary>
        /// Test creating a table with headers, footers, and styled cells.
        /// </summary>
        public void CreateTable()
        {
            using (var writer = new CPdfWriter(SampleHelper.Output("CreateTable.pdf")))
            using (var document = new CDocument(writer, CPageSize.A4.Rotate()))
            {
                document.SetMargins(50, 50, 50, 50);

                document.Add(new CParagraph("Employee Information Table")
                    .SetFontSize(18)
                    .SimulateBold()
                    .SetTextAlignment(CTextAlignment.CENTER)
                    .SetMarginBottom(20));

                // Four columns sharing 600pt; the table is centered on the page
                var table = new CTable(new float[] { 80, 200, 170, 150 })
                    .SetHorizontalAlignment(CHorizontalAlignment.CENTER)
                    .SetBorderCollapse(CBorderCollapsePropertyValue.COLLAPSE)
                    .SetBorder(new CSolidBorder(CColorConstants.BLACK, 1));

                CColor headerColor = new CDeviceRgb(70, 130, 180);  // Steel blue
                foreach (string header in new[] { "ID", "Name", "Department", "Salary" })
                {
                    table.AddHeaderCell(new CCell()
                        .Add(new CParagraph(header).SetFontColor(CColorConstants.WHITE).SimulateBold().SetFontSize(12))
                        .SetPadding(8)
                        .SetBackgroundColor(headerColor)
                        .SetTextAlignment(CTextAlignment.CENTER)
                        .SetBorder(new CSolidBorder(CColorConstants.WHITE, 1)));
                }

                string[,] data = {
                    { "001", "John Smith", "Engineering", "$75,000" },
                    { "002", "Mary Johnson", "Marketing", "$65,000" },
                    { "003", "Robert Brown", "Sales", "$60,000" },
                    { "004", "Patricia Davis", "HR", "$55,000" },
                    { "005", "Michael Wilson", "Engineering", "$80,000" }
                };

                for (int row = 0; row < data.GetLength(0); row++)
                {
                    // Alternate row colors
                    CColor rowColor = row % 2 == 0 ? new CDeviceRgb(240, 248, 255) : CColorConstants.WHITE;
                    for (int col = 0; col < data.GetLength(1); col++)
                    {
                        table.AddCell(new CCell()
                            .Add(new CParagraph(data[row, col]).SetFontSize(11))
                            .SetPadding(6)
                            .SetBackgroundColor(rowColor)
                            .SetBorder(new CSolidBorder(new CDeviceRgb(200, 200, 200), 0.5f))
                            .SetTextAlignment(col == 3 ? CTextAlignment.RIGHT : CTextAlignment.LEFT));
                    }
                }

                CColor footerColor = new CDeviceRgb(211, 211, 211);
                table.AddFooterCell(new CCell(1, 3)
                    .Add(new CParagraph("Total Employees:").SimulateBold().SetFontSize(11))
                    .SetPadding(8)
                    .SetBackgroundColor(footerColor)
                    .SetTextAlignment(CTextAlignment.RIGHT));
                table.AddFooterCell(new CCell()
                    .Add(new CParagraph("5").SimulateBold().SetFontSize(11))
                    .SetPadding(8)
                    .SetBackgroundColor(footerColor)
                    .SetTextAlignment(CTextAlignment.CENTER));

                table.SetCaption(new CDiv()
                    .Add(new CParagraph("Table 1: Employee Data as of 2026")
                        .SetFontSize(10)
                        .SimulateItalic()
                        .SetFontColor(new CDeviceRgb(100, 100, 100)))
                    .SetMarginTop(10)
                    .SetTextAlignment(CTextAlignment.CENTER), CCaptionSide.BOTTOM);

                document.Add(table);
                document.Close();
                Console.WriteLine($"  PDF saved as {SampleHelper.Output("CreateTable.pdf")}");
            }
        }
    }
}
