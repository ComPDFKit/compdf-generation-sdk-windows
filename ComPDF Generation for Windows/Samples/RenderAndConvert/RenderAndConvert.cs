using System;
using System.IO;
using ComPDF.PDFGeneration;

/// <summary>
/// Template rendering and HTML to PDF conversion in one step with <c>CHtmlConverter.RenderAndConvertToPdf</c>:
/// fills an HTML template with JSON data and writes the PDF. See the RenderTemplate sample for the template syntax.
/// Every input form (strings, streams, FileInfo, paths) can be used with or without <see cref="CConverterProperties"/>;
/// the examples show one of each.
/// </summary>
class RenderAndConvertExamples
{
    private static readonly string TemplatePath = SampleHelper.Input("template_1.html");

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Combined Render and Convert Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Render template strings to a PDF stream", Example1_RenderStringsToStream);
        SampleHelper.Run("Example 2: Render template streams to a PDF stream", Example2_RenderStreamsToStream);
        SampleHelper.Run("Example 3: Render template files given as FileInfo", Example3_RenderFileInfos);
        SampleHelper.Run("Example 4: Render template files given as paths, with default settings", Example4_RenderPathsWithDefaults);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Creates the conversion settings used by the examples: A4, and a base URI so that the images referenced by the
    /// template (images/logo.png, images/invoice.png) are found.
    /// </summary>
    static CConverterProperties CreateProperties()
    {
        CConverterProperties properties = new CConverterProperties();
        properties.SetBaseUri(Path.GetDirectoryName(TemplatePath) + Path.DirectorySeparatorChar);
        properties.SetPageSize(new CSize { Width = 595, Height = 842 });
        return properties;
    }

    /// <summary>
    /// Example 1: Render a template string with a JSON string and write the PDF to a stream.
    /// </summary>
    static bool Example1_RenderStringsToStream()
    {
        // Method: RenderAndConvertToPdf(string htmlContent, string jsonContent, Stream pdfStream, CConverterProperties properties)
        string htmlTemplate = File.ReadAllText(TemplatePath);
        string jsonData = File.ReadAllText(SampleHelper.Input("json/data5.json"));
        string pdfPath = SampleHelper.Output("RenderAndConvert_1_string.pdf");

        using (CConverterProperties properties = CreateProperties())
        using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create))
        {
            CErrorCode result = CHtmlConverter.RenderAndConvertToPdf(htmlTemplate, jsonData, pdfStream, properties);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                Console.WriteLine($"  Render and convert failed, error code: {result}");
                return false;
            }
        }

        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>
    /// Example 2: Read the template and the data from streams and write the PDF to a stream.
    /// </summary>
    static bool Example2_RenderStreamsToStream()
    {
        // Method: RenderAndConvertToPdf(Stream htmlStream, Stream jsonStream, Stream pdfStream, CConverterProperties properties)
        string pdfPath = SampleHelper.Output("RenderAndConvert_2_stream.pdf");

        using (CConverterProperties properties = CreateProperties())
        using (FileStream htmlStream = new FileStream(TemplatePath, FileMode.Open, FileAccess.Read))
        using (FileStream jsonStream = new FileStream(SampleHelper.Input("json/data7.json"), FileMode.Open, FileAccess.Read))
        using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create))
        {
            CErrorCode result = CHtmlConverter.RenderAndConvertToPdf(htmlStream, jsonStream, pdfStream, properties);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                Console.WriteLine($"  Render and convert failed, error code: {result}");
                return false;
            }
        }

        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>
    /// Example 3: Render files given as <see cref="FileInfo"/>. The PDF file is replaced only when the conversion
    /// succeeds.
    /// </summary>
    static bool Example3_RenderFileInfos()
    {
        // Method: RenderAndConvertToPdf(FileInfo htmlFile, FileInfo jsonFile, FileInfo pdfFile, CConverterProperties properties)
        FileInfo htmlFile = new FileInfo(TemplatePath);
        FileInfo jsonFile = new FileInfo(SampleHelper.Input("json/data9.json"));
        FileInfo pdfFile = new FileInfo(SampleHelper.Output("RenderAndConvert_3_fileinfo.pdf"));

        using (CConverterProperties properties = CreateProperties())
        {
            CErrorCode result = CHtmlConverter.RenderAndConvertToPdf(htmlFile, jsonFile, pdfFile, properties);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                Console.WriteLine($"  Render and convert failed, error code: {result}");
                return false;
            }
        }

        Console.WriteLine($"  PDF saved as {pdfFile.FullName}");
        return true;
    }

    /// <summary>
    /// Example 4: Render files given as paths with the default settings. Relative resources are resolved against
    /// the template's directory.
    /// </summary>
    static bool Example4_RenderPathsWithDefaults()
    {
        // Method: RenderAndConvertToPdf(string htmlPath, string jsonPath, string pdfPath)
        string pdfPath = SampleHelper.Output("RenderAndConvert_4_path.pdf");

        CErrorCode result = CHtmlConverter.RenderAndConvertToPdf(TemplatePath, SampleHelper.Input("json/data11.json"), pdfPath);
        if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        {
            Console.WriteLine($"  Render and convert failed, error code: {result}");
            return false;
        }

        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }
}
