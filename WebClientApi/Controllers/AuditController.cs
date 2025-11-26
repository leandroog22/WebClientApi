using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Text.Json;

public class AuditController : Controller
{
    private string _url = "http://localhost:5295/";

    [HttpGet]
    public IActionResult ExpenseAudit()
    {
        // Mostrar el formulario vacío
        return View();
    }

    [HttpPost]
    public IActionResult ExpenseAudit(int id)
    {
        try
        {
            string token = HttpContext.Session.GetString("token") ?? "";
            string rol = HttpContext.Session.GetString("userType") ?? "";

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "User");

            if (rol != "Administrator")
            {
                ViewBag.mensaje = "No tenés permisos para ver auditorías.";
                return View(new List<AuditExpenseDto>());
            }

            var client = new RestClient(_url);
            var request = new RestRequest($"/api/v1/Audit/expense/{id}", Method.Get);

            request.AddHeader("Authorization", "Bearer " + token);

            var response = client.Execute(request);

            if (!response.IsSuccessful)
                throw new Exception("Error API: " + response.Content);

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            List<AuditExpenseDto>? audits =
                JsonSerializer.Deserialize<List<AuditExpenseDto>>(response.Content, jsonOptions);

            return View(audits);
        }
        catch (Exception ex)
        {
            ViewBag.mensaje = ex.Message;
            return View(new List<AuditExpenseDto>());
        }
    }
}