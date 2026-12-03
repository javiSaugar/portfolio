using System.Text;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Controllers;

public class HomeController(IProjectService projects, IContactService contact) : Controller
{
    private const string BaseUrl = "https://javisaugar.com";

    [HttpGet("")]
    public IActionResult Index() =>
        View(new HomeViewModel(projects.GetAll(), projects.GetFeatured()));

    [HttpPost("contact"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactForm form)
    {
        // Honeypot: si el campo oculto viene relleno, es un bot. Respondemos como si todo fuera bien.
        if (!string.IsNullOrEmpty(form.Website))
        {
            TempData["ContactStatus"] = "ok";
            return Redirect("/#contacto");
        }

        if (!ModelState.IsValid)
        {
            TempData["ContactStatus"] = "invalid";
            TempData["ContactError"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? "Revisa los datos del formulario.";
            return Redirect("/#contacto");
        }

        var sent = await contact.SendAsync(form);
        TempData["ContactStatus"] = sent ? "ok" : "error";
        return Redirect("/#contacto");
    }

    [HttpGet("sitemap.xml")]
    public ContentResult Sitemap()
    {
        var paths = new List<string> { "/" };
        paths.AddRange(projects.GetAll().Where(p => p.Case is not null).Select(p => $"/projects/{p.Slug}"));

        var xml = new StringBuilder();
        xml.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        xml.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
        foreach (var path in paths)
            xml.AppendLine($"  <url><loc>{BaseUrl}{path}</loc></url>");
        xml.AppendLine("</urlset>");

        return Content(xml.ToString(), "application/xml", Encoding.UTF8);
    }

    [Route("error")]
    public IActionResult Error(int? code) => View(code ?? 500);
}
