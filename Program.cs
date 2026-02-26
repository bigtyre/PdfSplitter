using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;

if (args.Length == 0)
{
    Console.WriteLine("Drop a PDF onto this executable.");
    return;
}

var inputPath = args[0];

if (!File.Exists(inputPath))
{
    Console.WriteLine("File not found.");
    return;
}

using var inputDocument = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);

if (inputDocument.PageCount < 2)
{
    Console.WriteLine("PDF must have at least 2 pages.");
    return;
}

var outputDirectory = AppContext.BaseDirectory;
var fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);

for (var i = 1; i < inputDocument.PageCount; i++)
{
    using var outputDocument = new PdfDocument();

    outputDocument.AddPage(inputDocument.Pages[0]);
    outputDocument.AddPage(inputDocument.Pages[i]);

    var outputPath = Path.Combine(
        outputDirectory,
        $"{fileNameWithoutExt}_Page{i}.pdf"
    );

    outputDocument.Save(outputPath);
    Console.WriteLine($"Created: {outputPath}");
}

Console.WriteLine("Done.");