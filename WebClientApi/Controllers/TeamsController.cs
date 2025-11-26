using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Text.Json;

public class TeamsController : Controller
{
    private string _url = "http://localhost:5295/";

    [HttpGet]
    public IActionResult UniquePayments()
    {
        string token = HttpContext.Session.GetString("token") ?? "";
        string rol = HttpContext.Session.GetString("userType") ?? "";

        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "User");

        if (rol != "Manager")
        {
            ViewBag.mensaje = "No tenés permisos para realizar esta acción.";
            return View(new List<EquipoDto>());
        }

        return View(new List<EquipoDto>());
    }

    [HttpPost]
    public IActionResult UniquePayments(decimal amount)
    {
        try
        {
            string token = HttpContext.Session.GetString("token") ?? "";
            string rol = HttpContext.Session.GetString("userType") ?? "";

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "User");

            if (rol != "Manager")
                throw new Exception("No tenés permisos para esta acción.");

            var client = new RestClient(_url);

            // ACÁ VA LA RUTA CORRECTA QUE ME MOSTRASTE
            var request = new RestRequest($"/api/v1/Teams/unique-payments-over/{amount}", Method.Get);

            request.AddHeader("Authorization", "Bearer " + token);

            var response = client.Execute(request);

            if (!response.IsSuccessful)
                throw new Exception("Error al obtener los equipos.");

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var data = JsonSerializer.Deserialize<List<EquipoDto>>(response.Content, jsonOptions);

            return View("UniquePayments", data);
        }
        catch (Exception ex)
        {
            ViewBag.mensaje = "Hubo un error: " + ex.Message;
            return View("UniquePayments", new List<EquipoDto>());
        }
    }
}