using iText.IO.Image;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;
using SkiaSharp;
using System.IO.Compression;

namespace FreeTools.Controllers
{
    public class ToolsController : Controller
    {
        public IActionResult JsonFormatter()
        {
            return View();
        }

        [HttpPost]
        public IActionResult JsonFormatter(string jsonInput)
        {
            try
            {
                var json = JsonSerializer.Serialize(
                    JsonSerializer.Deserialize<object>(jsonInput),
                    new JsonSerializerOptions { WriteIndented = true }
                );

                ViewBag.Result = json;
            }
            catch
            {
                ViewBag.Result = "Invalid JSON";
            }

            return View();
        }
        public IActionResult ImageToPdf()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ImageToPdf(List<IFormFile> imageFiles)
        {
            if (imageFiles == null || imageFiles.Count == 0)
            {
                ViewBag.Error = "Please upload at least one image";
                return View();
            }

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var pdfPath = Path.Combine(uploads, Guid.NewGuid() + ".pdf");
            var writer = new PdfWriter(pdfPath);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            foreach (var imageFile in imageFiles)
            {
                var imagePath = Path.Combine(uploads, Guid.NewGuid() + "_" + imageFile.FileName);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                ImageData imageData = ImageDataFactory.Create(imagePath);
                var image = new Image(imageData);

                pdf.AddNewPage();
                document.Add(image);

                System.IO.File.Delete(imagePath);
            }

            document.Close();

            var bytes = System.IO.File.ReadAllBytes(pdfPath);
            System.IO.File.Delete(pdfPath); 

            return File(bytes, "application/pdf", "converted.pdf");
        }
        public IActionResult CompressImage()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CompressImage(List<IFormFile> imageFiles)
        {
            if (imageFiles == null || imageFiles.Count == 0)
            {
                ViewBag.Error = "Please upload at least one image";
                return View();
            }

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var compressedFolder = Path.Combine(uploads, "compressed");
            if (!Directory.Exists(compressedFolder))
                Directory.CreateDirectory(compressedFolder);

            var compressedFiles = new List<string>();

            foreach (var file in imageFiles)
            {
                var imagePath = Path.Combine(uploads, Guid.NewGuid() + "_" + file.FileName);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                using (var input = SKBitmap.Decode(imagePath))
                using (var image = SKImage.FromBitmap(input))
                using (var output = new FileStream(Path.Combine(compressedFolder, file.FileName), FileMode.Create))
                {
                    var data = image.Encode(SKEncodedImageFormat.Jpeg, 50);
                    data.SaveTo(output);
                }

                System.IO.File.Delete(imagePath);
                compressedFiles.Add(Path.Combine(compressedFolder, file.FileName));
            }

            if (compressedFiles.Count == 1)
            {
                var fileBytes = System.IO.File.ReadAllBytes(compressedFiles[0]);
                System.IO.File.Delete(compressedFiles[0]);
                return File(fileBytes, "image/jpeg", "compressed_" + Path.GetFileName(compressedFiles[0]));
            }

            var zipPath = Path.Combine(uploads, "compressed_" + Guid.NewGuid() + ".zip");
            using (var zip = new System.IO.Compression.ZipArchive(new FileStream(zipPath, FileMode.Create), System.IO.Compression.ZipArchiveMode.Create))
            {
                foreach (var file in compressedFiles)
                {
                    zip.CreateEntryFromFile(file, Path.GetFileName(file));
                    System.IO.File.Delete(file); 
                }
            }

            var zipBytes = System.IO.File.ReadAllBytes(zipPath);
            System.IO.File.Delete(zipPath);
            return File(zipBytes, "application/zip", "compressed_images.zip");
        }
        public IActionResult TextCounter()
        {
            return View();
        }

        [HttpPost]
        public IActionResult TextCounter(string inputText)
        {
            if (string.IsNullOrWhiteSpace(inputText))
            {
                ViewBag.Error = "Please enter some text";
                return View();
            }

            var charCount = inputText.Length;
            var wordCount = inputText.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
            var lineCount = inputText.Split(new char[] { '\n' }, StringSplitOptions.None).Length;

            ViewBag.CharCount = charCount;
            ViewBag.WordCount = wordCount;
            ViewBag.LineCount = lineCount;
            ViewBag.InputText = inputText;

            return View();
        }

        public IActionResult JobApply()
        {
            return View();
        }
    }
}