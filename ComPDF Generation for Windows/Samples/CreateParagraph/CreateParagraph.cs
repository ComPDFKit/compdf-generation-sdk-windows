using System;
using ComPDF.PDFGeneration;
using ComPDFKit.PDFDocument;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

namespace CreateParagraph
{
    class CreateParagraphExamples
    {
        static int Main(string[] args)
        {
            if (!SampleHelper.InitializeLibrary())
                return 1;

            Console.WriteLine("Create Paragraph Examples");
            Console.WriteLine("=================================");
            Console.WriteLine();

            CreateParagraphExamples examples = new CreateParagraphExamples();
            SampleHelper.Run("Example 1: Paragraph formatting", examples.CreateParagraph);
            SampleHelper.Run("Example 2: Paragraph exported to CPDFDocument", examples.CreateParagraphToCPDFDocument);

            return SampleHelper.Finish();
        }

        /// <summary>
        /// Test creating a paragraph with various text formatting options. 
        /// </summary>
        public void CreateParagraph()
        {
            using (var writer = new CPdfWriter(SampleHelper.Output("CreateParagraph.pdf")))
            using (var document = new CDocument(writer, CPageSize.A4))
            {
                document.Add(new CParagraph("Paragraph Formatting Demo")
                    .SetFontSize(24)
                    .SimulateBold()
                    .SetFontColor(new CDeviceRgb(0, 51, 102))
                    .SetTextAlignment(CTextAlignment.CENTER)
                    .SetMarginBottom(20));

                // Text runs with their own style inside one paragraph
                document.Add(new CParagraph()
                    .SetFontSize(12)
                    .SetMultipliedLeading(1.5f)
                    .SetFirstLineIndent(24)
                    .SetTextAlignment(CTextAlignment.JUSTIFIED)
                    .Add(new CText("This is a normal text. "))
                    .Add(new CText("This is bold text. ").SimulateBold())
                    .Add(new CText("This is italic text. ").SimulateItalic())
                    .Add(new CText("This is colored text.").SetFontColor(CColorConstants.RED)));

                // Subscript and superscript with text rise
                document.Add(new CParagraph()
                    .SetFontSize(14)
                    .Add(new CText("H"))
                    .Add(new CText("2").SetFontSize(9).SetTextRise(-3))
                    .Add(new CText("O and E=mc"))
                    .Add(new CText("2").SetFontSize(9).SetTextRise(6)));

                // A highlighted box
                document.Add(new CParagraph("Highlighted paragraph with a background, a border and rounded corners.")
                    .SetBackgroundColor(new CDeviceRgb(255, 250, 205))
                    .SetBorder(new CSolidBorder(new CDeviceRgb(218, 165, 32), 1))
                    .SetBorderRadius(new CBorderRadius(6))
                    .SetPadding(10)
                    .SetMarginTop(20));

                document.Close();
                Console.WriteLine($"  PDF saved as {SampleHelper.Output("CreateParagraph.pdf")}");
            }
        }

        /// <summary>
        /// Create a layout document without a file writer and hand it off directly to PDF SDK Core.
        /// </summary>
        public void CreateParagraphToCPDFDocument()
        {
            using (var document = new CDocument(CPageSize.A4))
            {
                document.Add(new CParagraph("In-Memory Layout to CPDFDocument Demo")
                    .SetFontSize(20)
                    .SimulateBold()
                    .SetFontColor(new CDeviceRgb(0, 51, 102))
                    .SetMarginBottom(12));

                document.Add(new CParagraph(
                    "This document was composed with CDocument(CPageSize.A4) and handed off directly to CPDFDocument without an intermediate file."));

                CPDFDocument pdfDocument = document.ToCPDFDocument();
                try
                {
                    Console.WriteLine($"  CPDFDocument created in memory ({pdfDocument.PageCount} page(s))");
                    if (pdfDocument.WriteToFilePath(SampleHelper.Output("CreateParagraph_core.pdf")))
                    {
                        Console.WriteLine($"  PDF saved as {SampleHelper.Output("CreateParagraph_core.pdf")}");
                    }
                }
                finally
                {
                    pdfDocument.Release();
                }
            }
        }
    }
}
