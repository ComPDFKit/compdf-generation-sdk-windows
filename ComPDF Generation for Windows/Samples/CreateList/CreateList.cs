using System;
using System.Collections.Generic;
using ComPDF.PDFGeneration;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

namespace CreateList
{
    class CreateListExamples
    {
        static int Main(string[] args)
        {
            if (!SampleHelper.InitializeLibrary())
                return 1;

            Console.WriteLine("Create List Examples");
            Console.WriteLine("=================================");
            Console.WriteLine();

            CreateListExamples examples = new CreateListExamples();
            SampleHelper.Run("Example 1: List types and nesting", examples.CreateList);

            return SampleHelper.Finish();
        }

        /// <summary>
        /// Test creating ordered and unordered lists with various styles.
        /// </summary>
        public void CreateList()
        {
            using (var writer = new CPdfWriter(SampleHelper.Output("CreateList.pdf")))
            using (var document = new CDocument(writer, CPageSize.A4))
            {
                document.Add(new CParagraph("List Formatting Demo").SetFontSize(24).SimulateBold()
                    .SetTextAlignment(CTextAlignment.CENTER).SetMarginBottom(20));

                document.Add(Subtitle("1. Unordered List (default symbol):"));
                document.Add(Items(new CList(), "Apple", "Banana", "Orange"));

                document.Add(Subtitle("2. Unordered List (custom symbol):"));
                document.Add(Items(new CList().SetListSymbol("\u2022 "), "Red", "Green", "Blue"));

                document.Add(Subtitle("3. Ordered List (Decimal):"));
                document.Add(Items(new CList(CListNumberingType.DECIMAL),
                    "Preheat the oven", "Mix the ingredients", "Bake for 30 minutes"));

                document.Add(Subtitle("4. Ordered List (Upper Roman):"));
                document.Add(Items(new CList(CListNumberingType.ROMAN_UPPER), "Introduction", "Methods", "Results"));

                document.Add(Subtitle("5. Ordered List (lower letters from c, in parentheses):"));
                document.Add(Items(new CList(CListNumberingType.ENGLISH_LOWER)
                    .SetItemStartIndex(3).SetPreSymbolText("(").SetPostSymbolText(")"), "Option C", "Option D"));

                document.Add(Subtitle("6. Nested List:"));
                var nested = Items(new CList(CListNumberingType.ENGLISH_LOWER), "Second Level Item 1", "Second Level Item 2");
                var item1 = new CListItem("First Level Item 1");
                item1.Add(nested);
                document.Add(new CList(CListNumberingType.DECIMAL).Add(item1).Add("First Level Item 2"));

                document.Add(Subtitle("7. Custom Symbol and Indent:"));
                document.Add(Items(new CList().SetListSymbol("\u2713 ").SetSymbolIndent(20)
                    .SetFontColor(new CDeviceRgb(0, 128, 0)), "Task completed", "Code reviewed"));

                document.Close();
                Console.WriteLine($"  PDF saved as {SampleHelper.Output("CreateList.pdf")}");
            }
        }

        private static CParagraph Subtitle(string text)
        {
            return new CParagraph(text).SetFontSize(14).SimulateBold().SetMarginTop(15).SetMarginBottom(5);
        }

        private static CList Items(CList list, params string[] items)
        {
            foreach (string item in items) list.Add(item);
            return list;
        }
    }
}
