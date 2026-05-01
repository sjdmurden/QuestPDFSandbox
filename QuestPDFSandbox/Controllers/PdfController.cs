using Microsoft.AspNetCore.Mvc;
using QuestPDFSandbox.Services;

namespace QuestPdfSandbox.Controllers
{
    public class PdfController : Controller
    {
        private readonly PdfService _pdfService = new PdfService();

        public IActionResult Preview()
        {
            var pdfBytes = _pdfService.GeneratePdf();

            return File(pdfBytes, "application/pdf");
        }
    }
}