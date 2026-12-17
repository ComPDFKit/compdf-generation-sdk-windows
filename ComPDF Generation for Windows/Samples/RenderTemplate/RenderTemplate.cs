using System;
using System.IO;
using ComPDF.PDFGeneration;

/// <summary>
/// HTML template rendering with <see cref="CHtmlConverter"/>: fills an HTML template with JSON data and returns the
/// rendered HTML. The template uses Jinja-style syntax, for example <c>{{ firstName }}</c> for values and
/// <c>{% if compdfkit %}...{% endif %}</c> or <c>{% for item in items %}...{% endfor %}</c> for logic; see
/// TestFile/template_1.html and TestFile/json/data*.json.
/// To render and convert to PDF in one step, see the RenderAndConvert sample.
/// </summary>
class RenderTemplateExamples
{
    private static readonly string TemplatePath = SampleHelper.Input("template_1.html");

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Render HTML Template Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Render template strings", Example1_RenderTemplateStrings);
        SampleHelper.Run("Example 2: Render template streams", Example2_RenderTemplateStreams);
        SampleHelper.Run("Example 3: Render template files given as FileInfo", Example3_RenderTemplateFileInfos);
        SampleHelper.Run("Example 4: Render template files given as paths", Example4_RenderTemplatePaths);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Example 1: Render a template string with a JSON string, for example when both come from a database.
    /// </summary>
    static bool Example1_RenderTemplateStrings()
    {
        // Method: HtmlStrRenderTemplate(string htmlContent, string jsonContent, ref string renderHtmlContent)
        string htmlTemplate = File.ReadAllText(TemplatePath);
        string jsonData = File.ReadAllText(SampleHelper.Input("json/data1.json"));
        string renderedHtml = string.Empty;

        CErrorCode result = CHtmlConverter.HtmlStrRenderTemplate(htmlTemplate, jsonData, ref renderedHtml);
        if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        {
            Console.WriteLine($"  Template rendering failed, error code: {result}");
            return false;
        }

        string outputPath = SampleHelper.Output("RenderTemplate_1_string.html");
        File.WriteAllText(outputPath, renderedHtml);
        Console.WriteLine($"  Rendered HTML ({renderedHtml.Length} characters) saved as {outputPath}");
        return true;
    }

    /// <summary>
    /// Example 2: Render from streams to a stream.
    /// </summary>
    static bool Example2_RenderTemplateStreams()
    {
        // Method: HtmlRenderTemplate(Stream htmlStream, Stream jsonStream, Stream renderHtmlStream)
        string outputPath = SampleHelper.Output("RenderTemplate_2_stream.html");

        using (FileStream htmlStream = new FileStream(TemplatePath, FileMode.Open, FileAccess.Read))
        using (FileStream jsonStream = new FileStream(SampleHelper.Input("json/data2.json"), FileMode.Open, FileAccess.Read))
        using (FileStream renderHtmlStream = new FileStream(outputPath, FileMode.Create))
        {
            CErrorCode result = CHtmlConverter.HtmlRenderTemplate(htmlStream, jsonStream, renderHtmlStream);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                Console.WriteLine($"  Template rendering failed, error code: {result}");
                return false;
            }
        }

        Console.WriteLine($"  Rendered HTML saved as {outputPath}");
        return true;
    }

    /// <summary>
    /// Example 3: Render files given as <see cref="FileInfo"/>.
    /// </summary>
    static bool Example3_RenderTemplateFileInfos()
    {
        // Method: HtmlRenderTemplate(FileInfo htmlFile, FileInfo jsonFile, FileInfo renderHtmlFile)
        FileInfo htmlFile = new FileInfo(TemplatePath);
        FileInfo jsonFile = new FileInfo(SampleHelper.Input("json/data3.json"));
        FileInfo renderHtmlFile = new FileInfo(SampleHelper.Output("RenderTemplate_3_fileinfo.html"));

        CErrorCode result = CHtmlConverter.HtmlRenderTemplate(htmlFile, jsonFile, renderHtmlFile);
        if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        {
            Console.WriteLine($"  Template rendering failed, error code: {result}");
            return false;
        }

        Console.WriteLine($"  Rendered HTML saved as {renderHtmlFile.FullName}");
        return true;
    }

    /// <summary>
    /// Example 4: Render files given as paths.
    /// </summary>
    static bool Example4_RenderTemplatePaths()
    {
        // Method: HtmlRenderTemplate(string htmlPath, string jsonPath, string renderHtmlPath)
        string renderHtmlPath = SampleHelper.Output("RenderTemplate_4_path.html");

        CErrorCode result = CHtmlConverter.HtmlRenderTemplate(TemplatePath, SampleHelper.Input("json/data4.json"), renderHtmlPath);
        if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        {
            Console.WriteLine($"  Template rendering failed, error code: {result}");
            return false;
        }

        Console.WriteLine($"  Rendered HTML saved as {renderHtmlPath}");
        return true;
    }
}
