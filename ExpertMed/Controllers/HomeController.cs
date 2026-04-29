using System.Diagnostics;
using ExpertMed.Models;
using Microsoft.AspNetCore.Mvc;
using iTextSharp.text.pdf;

namespace ExpertMed.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        // POST: /Home/GuardarConsentimiento
        [HttpPost]
        public IActionResult GuardarConsentimiento([FromBody] ConsentimientoInformadoPdfDto model)
        {
            if (model == null)
                return BadRequest("No se recibieron datos.");

            // TODO: persistir en base de datos según la lógica de tu proyecto
            // Ejemplo: _context.Consentimientos.Add(...); _context.SaveChanges();

            return Ok(new { mensaje = "Consentimiento guardado correctamente." });
        }

        // POST: /Home/ImprimirConsentimiento
        [HttpPost]
        public IActionResult ImprimirConsentimiento([FromBody] ConsentimientoInformadoPdfDto model)
        {
            if (model == null)
                return BadRequest("No se recibieron datos.");

            string plantillaPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "plantillas",
                "CONSENTIMIENTO_INFORMADO.pdf"
            );

            if (!System.IO.File.Exists(plantillaPath))
                return NotFound("No se encontró la plantilla PDF.");

            using var outputStream = new MemoryStream();
            using var pdfReader = new PdfReader(plantillaPath);
            using var pdfStamper = new PdfStamper(pdfReader, outputStream);

            AcroFields f = pdfStamper.AcroFields;

            void Set(string campo, string? valor)
            {
                try { f.SetField(campo, valor ?? string.Empty); }
                catch { /* campo inexistente en plantilla — se ignora */ }
            }

            // ?? C: Consentimiento principal — SIEMPRE ????????????????????
            Set("txt_fecha", model.Fecha);
            Set("txt_hora", model.Hora);
            Set("txt_nombre_paciente", model.NombrePaciente);
            Set("txt_cedula_paciente", model.CedulaPaciente);
            Set("txt_nombre_profesional", model.NombreProfesional);
            Set("txt_nombre_representante_paciente", model.Representante);
            Set("txt_cedula_representante_paciente", model.CedulaRepresentante);
            Set("txt_parentesco_representante_paciente", model.Parentesco);

            // ?? D: Negativa — solo si el usuario activó la sección ????????
            if (model.IncluirNegativa)
            {
                Set("txt_fecha_negativa", model.FechaNegativa);
                Set("txt_nombre_paciente_negativa", model.NombrePacienteNegativa);
                Set("txt_cedula_paciente_negativa", model.CedulaPacienteNegativa);
                Set("txt_nombre_profesional_negativa", model.NombreProfesionalNegativa);
                Set("txt_nombre_representante_paciente_negativa", model.RepresentanteNegativa);
                Set("txt_cedula_representante_paciente_negativa", model.CedulaRepresentanteNegativa);
                Set("txt_parentesco_representante_paciente_negativa", model.ParentescoNegativa);
                Set("txt_nombre_testigo_negativa", model.NombreTestigoNegativa);
                Set("txt_cedula_testigo_negativa", model.CedulaTestigoNegativa);
            }
            // Si NO aplica ? campos quedan vacíos en el PDF

            // ?? E: Revocatoria — solo si el usuario activó la sección ?????
            if (model.IncluirRevocatoria)
            {
                Set("txt_nombre_paciente_revocatoria", model.NombrePacienteRevocatoria);
                Set("txt_cedula_paciente_revocatoria", model.CedulaPacienteRevocatoria);
                Set("txt_nombre_profesional_revocatoria", model.NombreProfesionalRevocatoria);
                Set("txt_nombre_representante_paciente_revocatoria", model.RepresentanteRevocatoria);
                Set("txt_cedula_representante_paciente_revocatoria", model.CedulaRepresentanteRevocatoria);
                Set("txt_parentesco_representante_paciente_revocatoria", model.ParentescoRevocatoria);
            }
            // Si NO aplica ? campos quedan vacíos en el PDF

            pdfStamper.FormFlattening = true;
            pdfStamper.Close();
            pdfReader.Close();

            return File(
                outputStream.ToArray(),
                "application/pdf",
                "CONSENTIMIENTO_INFORMADO_COMPLETADO.pdf"
            );
        }
    }
}