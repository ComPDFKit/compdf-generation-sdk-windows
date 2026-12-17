using System;
using System.Collections.Generic;
using System.Linq;
using ComPDF.PDFGeneration.IO.Image;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Kernel.Pdf.Canvas.Draw;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// A complete business document built with the layout API: an invoice with a logo, seller and customer
/// addresses, a line item table that repeats its header on every page, totals and page numbers.
/// </summary>
class InvoiceExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);
    private static readonly CColor Gray = new CDeviceRgb(110, 110, 110);
    private static readonly CColor Line = new CDeviceRgb(210, 218, 226);
    private static readonly CColor Stripe = new CDeviceRgb(246, 248, 251);

    /// <summary>One line of the invoice.</summary>
    sealed class Item
    {
        public string Description { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }

        public Item(string description, int quantity, decimal unitPrice)
        {
            Description = description;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Invoice Example");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Create an invoice", Example1_CreateInvoice);

        return SampleHelper.Finish();
    }

    static void Example1_CreateInvoice()
    {
        // Data that would come from the application
        List<Item> items = new List<Item>();
        string[] products = { "PDF SDK license", "PDF Generation license", "Annual maintenance", "Priority support", "Training day" };
        for (int i = 0; i < 36; i++)
        {
            items.Add(new Item($"{products[i % products.Length]} - item {i + 1:D2}", 1 + i % 4, 120m + 35m * (i % 7)));
        }
        const decimal taxRate = 0.08m;

        string pdfPath = SampleHelper.Output("Invoice.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.SetMargins(40, 40, 50, 40);
            document.SetFontSize(10);

            AddHeader(document);
            AddAddresses(document);
            decimal subtotal = AddItems(document, items);
            AddTotals(document, subtotal, taxRate);

            document.Add(new CParagraph("Payment is due within 30 days. Thank you for your business.")
                .SetFontColor(Gray)
                .SetMarginTop(24));

            // Page number line at the bottom of the last page; the total is filled in after layout
            document.Add(new CParagraph()
                .SetFontSize(8)
                .SetFontColor(Gray)
                .SetTextAlignment(CTextAlignment.RIGHT)
                .Add("Invoice INV-2026-0042, page ")
                .Add(new CDynamicField(CPageField.PageNumber))
                .Add(" of ")
                .Add(new CDynamicField(CPageField.TotalPages)));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>Logo on the left, invoice title and numbers on the right, in a borderless two-column table.</summary>
    static void AddHeader(CDocument document)
    {
        CTable header = new CTable(CUnitValue.CreatePercentArray(new float[] { 55, 45 })).UseAllAvailableWidth();
        header.AddCell(new CCell()
            .SetBorder(CBorder.NO_BORDER)
            .Add(new CImage(CImageDataFactory.Create(SampleHelper.Input("images/logo.png"))).ScaleToFit(160, 40)));
        header.AddCell(new CCell()
            .SetBorder(CBorder.NO_BORDER)
            .SetTextAlignment(CTextAlignment.RIGHT)
            .Add(new CParagraph("INVOICE").SetFontSize(24).SimulateBold().SetFontColor(Navy))
            .Add(new CParagraph("No. INV-2026-0042"))
            .Add(new CParagraph("Date: 2026-12-08"))
            .Add(new CParagraph("Due: 2027-01-07")));
        document.Add(header);
        document.Add(new CLineSeparator(new CSolidLine(1)).SetMarginTop(10).SetMarginBottom(10));
    }

    /// <summary>Seller and customer side by side.</summary>
    static void AddAddresses(CDocument document)
    {
        CTable addresses = new CTable(CUnitValue.CreatePercentArray(2)).UseAllAvailableWidth().SetMarginBottom(16);
        addresses.AddCell(Address("From", "PDF Technologies, Inc.", "123 Market Street", "San Francisco, CA 94105", "billing@compdf.com"));
        addresses.AddCell(Address("Bill to", "TechCorp Ltd.", "Alice Smith", "456 Oak Avenue, Toronto, ON", "alice.smith@techcorp.example"));
        document.Add(addresses);
    }

    static CCell Address(string label, params string[] lines)
    {
        CCell cell = new CCell().SetBorder(CBorder.NO_BORDER);
        cell.Add(new CParagraph(label.ToUpperInvariant()).SetFontSize(8).SimulateBold().SetFontColor(Gray).SetMarginBottom(2));
        cell.Add(new CParagraph(lines[0]).SimulateBold());
        foreach (string line in lines.Skip(1))
        {
            cell.Add(new CParagraph(line));
        }
        return cell;
    }

    /// <summary>The line items; the header row is repeated on every page the table continues on.</summary>
    static decimal AddItems(CDocument document, List<Item> items)
    {
        CTable table = new CTable(CUnitValue.CreatePercentArray(new float[] { 8, 52, 10, 15, 15 })).UseAllAvailableWidth();
        string[] columns = { "#", "Description", "Qty", "Unit price", "Amount" };
        for (int c = 0; c < columns.Length; c++)
        {
            table.AddHeaderCell(new CCell()
                .SetBackgroundColor(Navy)
                .SetBorder(CBorder.NO_BORDER)
                .SetPadding(6)
                .Add(new CParagraph(columns[c])
                    .SetFontColor(CColorConstants.WHITE)
                    .SimulateBold()
                    .SetTextAlignment(c >= 2 ? CTextAlignment.RIGHT : CTextAlignment.LEFT)));
        }

        decimal subtotal = 0;
        for (int i = 0; i < items.Count; i++)
        {
            Item item = items[i];
            decimal amount = item.Quantity * item.UnitPrice;
            subtotal += amount;
            CColor background = i % 2 == 1 ? Stripe : CColorConstants.WHITE;
            table.AddCell(ItemCell((i + 1).ToString(), background, CTextAlignment.LEFT));
            table.AddCell(ItemCell(item.Description, background, CTextAlignment.LEFT));
            table.AddCell(ItemCell(item.Quantity.ToString(), background, CTextAlignment.RIGHT));
            table.AddCell(ItemCell(item.UnitPrice.ToString("N2"), background, CTextAlignment.RIGHT));
            table.AddCell(ItemCell(amount.ToString("N2"), background, CTextAlignment.RIGHT));
        }
        document.Add(table);
        return subtotal;
    }

    static CCell ItemCell(string text, CColor background, CTextAlignment alignment)
    {
        return new CCell()
            .SetBackgroundColor(background)
            .SetBorder(CBorder.NO_BORDER)
            .SetBorderBottom(new CSolidBorder(Line, 0.5f))
            .SetPadding(5)
            .Add(new CParagraph(text).SetTextAlignment(alignment));
    }

    /// <summary>Subtotal, tax and total, right aligned below the items.</summary>
    static void AddTotals(CDocument document, decimal subtotal, decimal taxRate)
    {
        decimal tax = Math.Round(subtotal * taxRate, 2);
        CTable totals = new CTable(new float[] { 120, 100 })
            .SetHorizontalAlignment(CHorizontalAlignment.RIGHT)
            .SetMarginTop(10)
            .SetKeepTogether(true);
        AddTotalRow(totals, "Subtotal", subtotal.ToString("N2"), false);
        AddTotalRow(totals, $"Tax ({taxRate:P0})", tax.ToString("N2"), false);
        AddTotalRow(totals, "Total (USD)", (subtotal + tax).ToString("N2"), true);
        document.Add(totals);
    }

    static void AddTotalRow(CTable table, string label, string value, bool emphasize)
    {
        foreach (string text in new[] { label, value })
        {
            CParagraph paragraph = new CParagraph(text).SetTextAlignment(CTextAlignment.RIGHT);
            CCell cell = new CCell().SetBorder(CBorder.NO_BORDER).SetPadding(4).Add(paragraph);
            if (emphasize)
            {
                paragraph.SimulateBold().SetFontSize(12).SetFontColor(CColorConstants.WHITE);
                cell.SetBackgroundColor(Navy);
            }
            table.AddCell(cell);
        }
    }
}
