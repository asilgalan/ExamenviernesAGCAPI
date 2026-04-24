using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExamenviernesAGCAPI.Models;

namespace ExamenviernesAGCAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {

        public readonly IWebHostEnvironment webHostEnvironment;

        public TestingFilesController(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;

        }

        [HttpGet]
        public IActionResult ObtenerImagenes()
        {
            string carpeta = Path.Combine(webHostEnvironment.WebRootPath, "uploads");

            if (!Directory.Exists(carpeta))
            {
                return Ok(Array.Empty<FileInfo>());
            }

            var archivos = Directory.GetFiles(carpeta)
                .Select(archivo => Path.GetFileName(archivo))
                .Select(nombreArchivo => new FilesInfo
                {
                    FileName = nombreArchivo,
                    UrlPath = $"{Request.Scheme}://{Request.Host}/uploads/{nombreArchivo}"
                })
                .ToList();

            return Ok(archivos);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubirImagen([FromForm] IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return BadRequest("No se envió ningún archivo");

            // Ruta carpeta uploads
            string carpeta = Path.Combine(webHostEnvironment.WebRootPath, "uploads");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            // Nombre único
            string nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(archivo.FileName);

            string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            var respuesta = new FilesInfo
            {
                FileName = nombreArchivo,
                UrlPath = $"{Request.Scheme}://{Request.Host}/uploads/{nombreArchivo}"
            };

            return Ok(respuesta);
        }
    }
}
