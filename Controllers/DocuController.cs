using docuServiceCards.Models;
using docuServiceCards.Services;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
namespace docuServiceCards.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocuController : ControllerBase
    {
        private readonly DocuGenerator _documentService;

        public DocuController(DocuGenerator documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateDocuments([FromBody] DocuData request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.CriminalCaseNumber))
                    return BadRequest("Номер уголовного дела не может быть пустым");

                byte[] doc1 = await new DocuGenerator().GenerateF1(request);
                byte[] doc11 = await new DocuGenerator().GenerateF11(request);
                byte[] doc2 = await new DocuGenerator().GenerateF2(request);
                byte[] doc3 = await new DocuGenerator().GenerateF3(request);
                byte[] doc4 = await new DocuGenerator().GenerateF4(request);
                byte[] doc5 = await new DocuGenerator().GenerateF5(request);

                using var memoryStream = new MemoryStream();
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
                {
                    var entry1 = archive.CreateEntry("F1.docx");
                    using (var s1 = entry1.Open())
                        s1.Write(doc1, 0, doc1.Length);

                    var entry11 = archive.CreateEntry("F1.1.docx");
                    using (var s11 = entry11.Open())
                        s11.Write(doc11, 0, doc11.Length);

                    var entry2 = archive.CreateEntry("F2.docx");
                    using (var s2 = entry2.Open())
                        s2.Write(doc2, 0, doc2.Length);

                    var entry3 = archive.CreateEntry("F3.docx");
                    using (var s3 = entry3.Open())
                        s3.Write(doc3, 0, doc3.Length);

                    var entry4 = archive.CreateEntry("F4.docx");
                    using (var s4 = entry4.Open())
                        s4.Write(doc4, 0, doc4.Length);

                    var entry5 = archive.CreateEntry("F5.docx");
                    using (var s5 = entry5.Open())
                        s5.Write(doc5, 0, doc5.Length);
                }

                memoryStream.Position = 0;

                return File(memoryStream.ToArray(), "application/zip", "documents.zip");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        //[HttpGet("templates")]
        //public IActionResult GetAvailableTemplates()
        //{
        //    var templates = new List<object>
        //    {
        //        new { id = "application", name = "Заявление" },
        //        new { id = "contract", name = "Договор" },
        //        new { id = "protocol", name = "Протокол" },
        //        new { id = "notification", name = "Уведомление" }
        //    };

        //    return Ok(templates);
        //}
    }
}
