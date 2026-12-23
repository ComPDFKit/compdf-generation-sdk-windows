![ComPDF Solutions](Images/ComPDF-Comprehensive%20PDF%20Solutions.png)

[English](README.md) | [繁體中文](README_TW.md) | [简体中文](README_CN.md)

# ComPDF Generation SDK for Windows

作为 KDAN 生态的一部分，[ComPDF Generation SDK for Windows](https://www.compdf.com/zh-cn/windows?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn) 让你可以在基于 .NET Framework 的 Windows 桌面和服务端应用中生成 PDF 文档，支持 HTML、带 JSON 数据的 HTML 模板、邮件文件（EML / MSG）以及程序化文档布局。

> - 如果你觉得 ComPDF Generation SDK for Windows 有帮助，欢迎在 GitHub 上给我们一个 ⭐ **Star**，这能帮助我们成长和改进！
> - 有问题或想法？欢迎通过 [Issues](https://github.com/ComPDFKit/compdf-generation-sdk-windows/issues) 告诉我们。

本仓库包含 SDK 库文件、NuGet 包、API 参考手册，以及 17 个可直接运行的示例项目（`ComPDF Generation for Windows/Samples/`）。

如果使用 .NET Core 2.1、.NET 5 及以上版本，或需要部署到 Linux，请使用 [ComPDF Generation SDK for .NET](https://github.com/ComPDFKit/compdf-generation-sdk-netcore)。

<p align="center">
  <a href="#为什么选择-compdf-generation-sdk-for-windows">为什么选择 ComPDF Generation SDK for Windows</a> •
  <a href="#功能特性">功能特性</a> •
  <a href="#环境要求">环境要求</a> •
  <a href="#安装">安装</a> •
  <a href="#初始化">初始化</a> •
  <a href="#基本用法">基本用法</a> •
  <a href="#运行示例项目">运行示例项目</a> •
  <a href="#免费试用与授权">免费试用与授权</a> •
  <a href="#支持">支持</a> •
  <a href="#更新日志">更新日志</a> •
  <a href="#授权">授权</a>
</p>

## 为什么选择 ComPDF Generation SDK for Windows

- **商业授权，无 AGPL 合规负担**：构建闭源应用和企业解决方案，无需承担 AGPL 源码披露义务。
- **HTML 模板与 JSON 数据生成**：使用结构化 JSON 数据填充 HTML 模板，生成个性化发票、报告等业务文档，无需在应用中自行拼接 HTML。
- **一个 SDK 完成生成与处理**：将 PDF 生成与 ComPDFKit 的合并、页面组织、水印、加密、压缩和文档信息管理等功能结合，生成后无需再引入其他供应商。
- **适用于不同工作流的生成方式**：支持从 HTML、带 JSON 数据的 HTML 模板、邮件文件（EML / MSG）生成 PDF，也可通过程序化布局 API 创建文档，并灵活设置页面尺寸、页边距、字体、页眉、页脚和页码。
- **支持本地生成，提供 30 天免费试用**：文档在你自己的进程中本地生成，支持 x86 和 x64。在自己的应用中评估真实的生成效果后，再选择合适的商业授权。

## 功能特性

### HTML 与模板生成

- 将 HTML 字符串、文件或流转换为 PDF 文档。
- 使用 JSON 数据动态填充 HTML 模板，并渲染为 PDF。
- 配置页面尺寸、页边距、基础 URI 和字体。
- 添加独立的 HTML 页眉和页脚，自动填充页码、总页数、标题和日期，并可选择跳过封面页。
- 根据标题生成 PDF 书签，并可通过回调加载图片、样式表和字体。
- 使用自定义字体和系统字体。

### 邮件转 PDF

- 将 EML 和 Outlook MSG 邮件文件转换为 PDF。
- 在生成的文档中包含邮件头、正文内容和附件列表。
- 将邮件导出为 HTML，并读取正文资源和附件。
- 为邮件输出自定义页面尺寸、页边距、页眉和页脚。

### 布局生成

- 通过代码构建包含文本、段落、表格、列表、图片、链接、脚注等元素的 PDF 文档。
- 控制块级和行内布局、分页与分节，以及绝对定位。
- 应用可复用样式、外边距、内边距、边框、圆角、背景和字体。
- 自动分页并重新排版内容，包括跨页重复的表头和表尾。
- 将 HTML 片段与通过代码创建的元素一起排版。
- 直接保存到文件或流，或导出为 `CPDFDocument` 以便进一步处理。

### 坐标绘制

- 在 PDF 页面的指定坐标位置放置布局元素和文字。
- 使用随附的 ComPDFKit PDF SDK 画布 API 绘制文本、图片、路径、渐变和链接。

## 环境要求

- Windows 10 或 11
- .NET Framework 4.5 及以上版本
- 目标平台：`x86` 或 `x64`（请明确指定，不要使用 `AnyCPU`）
- Visual Studio 2022 及以上版本
- 与目标平台对应的 [Microsoft Visual C++ Redistributable](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) 2015–2022

## 安装

在 Visual Studio 的程序包管理器控制台中执行：

```powershell
Install-Package ComPDF_Generation.NetFramework -Version 2.0.0
```

NuGet 会同时安装 [`ComPDFKit.NetFramework`](https://www.nuget.org/packages/ComPDFKit.NetFramework) 3.4.0 或以上版本，即提供许可证校验和 PDF 处理能力的 ComPDFKit PDF SDK。原生库会自动复制到输出目录。

如果不使用 NuGet，请引用 `ComPDF Generation for Windows/Lib` 中的 `ComPDFGeneration.dll` 和 `ComPDFKit.NET.dll`，将对应平台的 `CPDFGenerationNative.dll` 复制到程序所在目录，并将 `ComPDFKitNative.dll` 复制到该目录的 `x64` 或 `x86` 子文件夹。

## 初始化

在调用任何生成接口前，先完成一次 SDK 初始化。请将 License 文件 `license_key_windows.xml` 添加到项目，并设置为复制到输出目录：

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration;
using ComPDFKit.NativeMethod;

if (!CPDFGeneration.LoadNativeLibrary() || !CPDFSDKVerifier.LoadNativeLibrary())
    throw new InvalidOperationException("Cannot load the native libraries.");

string licensePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "license_key_windows.xml");
LicenseErrorCode code = CPDFSDKVerifier.LicenseVerify(licensePath);
if (code != LicenseErrorCode.E_LICENSE_SUCCESS)
    throw new InvalidOperationException("License verification failed: " + code);
```

License 是为应用程序 ID 签发的，应用程序 ID 即你的应用的程序集名称。前往 [ComPDF Portal](https://www.compdf.com/zh-cn/compdf-portal/signin?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn) 注册账号并生成 30 天试用 License。

## 基本用法

> **注意：** PDF 生成属于 CPU/IO 密集型操作，在带界面的应用中请使用后台线程调用。

### 1. HTML 转 PDF

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration;

string html = "<html><body><h1>Hello ComPDF</h1><p>Generated from HTML.</p></body></html>";

using (CConverterProperties properties = new CConverterProperties())
using (FileStream output = File.Create("html.pdf"))
{
    properties.SetPageSize(new CSize { Width = 595, Height = 842 });  // A4, in points
    properties.SetPageMargins(new CPageMargins { Top = 32, Right = 32, Bottom = 32, Left = 32 });  // CSS pixels

    CErrorCode result = CHtmlConverter.ConvertToPdf(html, output, properties);
    if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        Console.WriteLine("Conversion failed: " + result);
}
```

### 2. HTML 模板 + JSON 转 PDF

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration;

string templateHtml = "<html><body><h1>Invoice #{{ invoice_no }}</h1><p>Customer: {{ customer }}</p></body></html>";
string jsonData = "{\"invoice_no\": \"INV-2026-001\", \"customer\": \"ComPDF Inc.\"}";

using (FileStream output = File.Create("invoice.pdf"))
{
    CErrorCode result = CHtmlConverter.RenderAndConvertToPdf(templateHtml, jsonData, output);
    if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        Console.WriteLine("Conversion failed: " + result);
}
```

### 3. 邮件文件（EML / MSG）转 PDF

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration.EmailToPdf;

CEmailOptions options = new CEmailOptions
{
    Flags = CEmailFlags.EMAIL_INCLUDE_HEADERS | CEmailFlags.EMAIL_INCLUDE_ATTACHMENT_LIST
};

// EMAIL_FORMAT_AUTO detects whether the file is EML or MSG
using (FileStream input = File.OpenRead("message.eml"))
using (FileStream output = File.Create("email.pdf"))
using (CEmailResult result = CEmailConverter.ConvertToPdf(
    input, output, CEmailFormat.EMAIL_FORMAT_AUTO, options))
{
    CEmailStatus status = result.GetStatus();
    if (status != CEmailStatus.EMAIL_SUCCESS && status != CEmailStatus.EMAIL_SUCCESS_WITH_WARNINGS)
        Console.WriteLine("Conversion failed: " + status);
}
```

### 4. 程序化文档布局转 PDF

```csharp
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

using (CPdfWriter writer = new CPdfWriter("report.pdf"))
using (CDocument document = new CDocument(writer, CPageSize.A4))
{
    document.SetMargins(36, 36, 36, 36);
    document.SetFontSize(11).SetFontColor(new CDeviceRgb(30, 41, 59));

    document.Add(new CParagraph("Quarterly Report")
        .SetFontSize(18)
        .SetFontColor(new CDeviceRgb(26, 86, 219))
        .SimulateBold()
        .SetMarginBottom(12));

    document.Add(new CDiv()
        .SetBackgroundColor(new CDeviceRgb(248, 250, 252))
        .SetBorder(new CSolidBorder(new CDeviceRgb(203, 213, 225), 0.8f))
        .SetBorderRadius(new CBorderRadius(6))
        .SetPaddings(10, 12, 10, 12)
        .SetMarginBottom(12)
        .Add(new CParagraph("Built programmatically with the ComPDF Layout API.")));

    CTable table = new CTable(CUnitValue.CreatePercentArray(new float[] { 40, 60 })).UseAllAvailableWidth();
    table.AddHeaderCell(new CCell().Add(new CParagraph("Item").SimulateBold()));
    table.AddHeaderCell(new CCell().Add(new CParagraph("Status").SimulateBold()));
    table.AddCell("HTML / Email / Layout");
    table.AddCell("Ready");
    document.Add(table);

    document.Close();  // lays out the content and writes the PDF
}
```

### 5. 坐标定位生成 PDF

PDF 坐标系以点（point，`1 pt = 1/72 英寸`）为单位，原点 `(0, 0)` 位于页面左下角。

```csharp
using System;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

using (CPdfWriter writer = new CPdfWriter("positioned.pdf"))
using (CDocument document = new CDocument(writer, CPageSize.A4))
{
    // Place a block at fixed coordinates (page 1, left = 72pt, bottom = 700pt, width = 220pt)
    document.Add(new CDiv()
        .SetFixedPosition(1, 72, 700, 220)
        .SetBorder(new CSolidBorder(new CDeviceRgb(203, 213, 225), 0.8f))
        .SetPaddings(8, 10, 8, 10)
        .Add(new CParagraph("Invoice #INV-2026-001").SimulateBold())
        .Add(new CParagraph("Date: 2026-12-22")));

    // Draw aligned text at exact coordinates (e.g. centered diagonal watermark)
    CParagraph watermark = new CParagraph("CONFIDENTIAL")
        .SetFontSize(36)
        .SetFontColor(new CDeviceRgb(203, 213, 225))
        .SimulateBold();
    document.ShowTextAligned(watermark, 297.5f, 421, 1,
        CTextAlignment.CENTER, CVerticalAlignment.MIDDLE, (float)(35 * Math.PI / 180));

    document.Close();
}
```

### 6. 使用 PDF SDK 处理生成结果

将生成的文档导出为 `CPDFDocument`，即可使用 ComPDFKit PDF SDK 进行合并、加水印、加密或编辑，无需保存中间文件。HTML 和邮件也可以通过 `ConvertToCPDFDocument` 以同样方式导出。

```csharp
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDFKit.PDFDocument;

// Without a CPdfWriter, the document can be exported as a CPDFDocument
using (CDocument layout = new CDocument(CPageSize.A4))
{
    layout.Add(new CParagraph("Ready for further processing"));

    CPDFDocument document = layout.ToCPDFDocument();
    try
    {
        CPDFInfo info = document.GetInfo();
        info.Title = "Quarterly Report";
        document.SetInfo(info);
        document.WriteToFilePath("processed.pdf");
    }
    finally
    {
        document.Release();
    }
}
```

## 运行示例项目

1. 克隆本仓库：
   
   ```bash
   git clone https://github.com/ComPDFKit/compdf-generation-sdk-windows.git
   cd compdf-generation-sdk-windows
   ```

2. 将 License 文件放置到 `ComPDF Generation for Windows/Samples/license_key_windows.xml`。所有示例的程序集名称都是 `Samples_ComPDFKit`，License 需要为该应用程序 ID 签发。

3. 使用 **Visual Studio** 打开 `ComPDF Generation for Windows/Samples/Samples.sln`，选择 `x64` 或 `x86` 平台，将任一示例设为启动项目并运行。

生成的 PDF 保存在可执行文件所在目录的 `Output` 文件夹中。

## 免费试用与授权

ComPDF Generation SDK for Windows 提供 **30 天免费试用**，方便你在自己的应用中评估其 PDF 生成能力。

开始使用：

1. [注册账号](https://www.compdf.com/zh-cn/compdf-portal/signin?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn)，获取免费 License 并完成配置。
   ![ComPDF 获取试用 License](Images/ComPDF-Get-Trial-License.png)
2. 适合个人试用、功能验证和工作流测试。
3. 如需企业部署或商业合作，请联系[销售团队](https://www.compdf.com/zh-cn/contact-sales?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn)。

这降低了使用门槛，让你更容易在决定是否深入业务使用之前，测试真实的 PDF 生成效果。

## 支持

ComPDF 拥有专业的研发团队，提供完善的技术文档和开发指南，并在你反馈问题时快速响应。

- 详细文档请访问[开发文档](https://www.compdf.com/zh-cn/guides/pdf-sdk/windows/overview?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn)页面。
- [.NET 平台的 PDF 生成指南](https://www.compdf.com/zh-cn/guides/pdf-sdk/dotnet-core/pdf-generation?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn)使用同一套 C# API，同样适用于本 SDK。
- API 参考手册请查看本仓库中的 [`api_reference_windows.chm`](./ComPDF%20Generation%20for%20Windows/api_reference_windows.chm)。
- 如需技术支持，请联系[技术支持](https://www.compdf.com/zh-cn/support?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn)。
- 如需定制部署或获取准确报价，请联系我们的[销售团队](https://www.compdf.com/zh-cn/contact-sales?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_cn)。

## 更新日志

通过[更新日志](./ComPDF%20Generation%20for%20Windows/release_notes.txt)了解最新改进。

## 授权

SDK 授权与第三方声明：[`legal.txt`](./ComPDF%20Generation%20for%20Windows/legal.txt)
