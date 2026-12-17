using System;
using System.IO;
using ComPDF.PDFGeneration;
using ComPDFKit.NativeMethod;

/// <summary>
/// Setup shared by all samples: loads the native libraries, verifies the license and resolves the sample files.
/// </summary>
internal static class SampleHelper
{
    /// <summary>
    /// Loads the PDF Generation and PDF SDK native libraries and verifies the PDF SDK license.
    /// Call it once, before any other API of the SDK.
    /// </summary>
    /// <returns>True if the SDK is ready to use; otherwise false.</returns>
    public static bool InitializeLibrary()
    {
        Console.WriteLine("Initializing PDF Generation Library...");

        // PDF Generation is licensed by the PDF SDK license, so both native libraries are loaded. Loading the
        // PDF SDK also records this application's name, which the license must have been issued for.
        if (!CPDFGeneration.LoadNativeLibrary() || !CPDFSDKVerifier.LoadNativeLibrary())
        {
            Console.WriteLine("Error: Failed to load native library");
            return false;
        }
        Console.WriteLine("Native library loaded successfully");

        Console.WriteLine("Verifying license...");
        string licensePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "license_key_windows.xml");
        LicenseErrorCode verifyResult = CPDFSDKVerifier.LicenseVerify(licensePath);
        if (verifyResult != LicenseErrorCode.E_LICENSE_SUCCESS)
        {
            Console.WriteLine($"Error: License verification failed - {verifyResult}");
            return false;
        }

        Console.WriteLine("License verified successfully");
        Console.WriteLine();
        return true;
    }

    /// <summary>
    /// Returns the full path of a sample input file, for example <c>Input("convert_1.html")</c> or
    /// <c>Input("images/logo.png")</c>. The files are copied from Samples/Resources/TestFile next to the executable.
    /// </summary>
    public static string Input(string relativePath)
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestFile", relativePath);
    }

    /// <summary>
    /// Returns the full path of a generated file in the Output directory next to the executable, creating the
    /// directory if needed.
    /// </summary>
    public static string Output(string fileName)
    {
        string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output");
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, fileName);
    }

    private static int failedCount;

    /// <summary>
    /// Runs one example that reports failure by an exception. A failure is reported and the remaining examples
    /// still run.
    /// </summary>
    public static void Run(string title, Action example)
    {
        Run(title, () =>
        {
            example();
            return true;
        });
    }

    /// <summary>
    /// Runs one example that returns whether it succeeded. A failure is reported and the remaining examples
    /// still run.
    /// </summary>
    public static void Run(string title, Func<bool> example)
    {
        Console.WriteLine(title);
        bool succeeded;
        try
        {
            succeeded = example();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Exception: {ex.GetType().Name}: {ex.Message}");
            succeeded = false;
        }
        if (!succeeded)
        {
            failedCount++;
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Prints the summary and returns the process exit code: 0 if every example succeeded, otherwise 1.
    /// </summary>
    public static int Finish()
    {
        Console.WriteLine($"Output directory: {Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output")}");
        if (failedCount == 0)
        {
            Console.WriteLine("All examples completed!");
            return 0;
        }
        Console.WriteLine($"{failedCount} example(s) failed.");
        return 1;
    }
}
