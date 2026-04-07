using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using PdfSharpCore.Drawing;
using System.Diagnostics;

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

var outputDocument = new PdfDocument();

var outputDirectory = AppContext.BaseDirectory;
var fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
var outputPath = Path.Combine(outputDirectory, $"{fileNameWithoutExt}_A6.pdf");

// --- tweak these ---
var outerMargin = 10.0; // trims original page edges
var innerMargin = 0.0;  // spacing inside each A6 tile
// --------------------

for (var pageIndex = 0; pageIndex < inputDocument.PageCount; pageIndex++)
{
    var sourcePage = inputDocument.Pages[pageIndex];

    var width = sourcePage.Width;
    var height = sourcePage.Height;

    // usable area after removing outer margin
    var usableX = outerMargin;
    var usableY = outerMargin;
    var usableWidth = width - outerMargin * 2;
    var usableHeight = height - outerMargin * 2;

    var halfWidth = usableWidth / 2;
    var halfHeight = usableHeight / 2;

    var regions = new[]
    {
        (x: usableX, y: usableY),
        (x: usableX + halfWidth, y: usableY),
        (x: usableX, y: usableY + halfHeight),
        (x: usableX + halfWidth, y: usableY + halfHeight),
    };

    foreach (var r in regions)
    {
        var newPage = outputDocument.AddPage(sourcePage);

        var rect = new PdfRectangle(
            new XPoint(r.x + innerMargin, r.y + innerMargin),
            new XSize(
                halfWidth - innerMargin * 2,
                halfHeight - innerMargin * 2
            )
        );

        newPage.TrimBox = rect;
        newPage.CropBox = rect;
    }
}

outputDocument.Save(outputPath);

Console.WriteLine($"Created: {outputPath}");

Process.Start(new ProcessStartInfo
{
    FileName = outputPath,
    UseShellExecute = true
});

Console.WriteLine("Done.");