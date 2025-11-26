using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Text.Json;

public class UserController : Controller
{
    private string _url = "http://localhost:5295/";

    [HttpGet]
    public IActionResult ResetPassword()
    {
        string token = HttpContext.Session.GetString("token") ?? "";
        string rol = HttpContext.Session.GetString("userType") ?? "";

        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "User");

        if (rol != "Administrator")
        {
            ViewBag.mensaje = "No tenés permisos para realizar esta acción.";
            return View(new ResetPasswordResponseDto());
        }

        return View(new ResetPasswordResponseDto());
    }

    [HttpPost]
    public IActionResult ResetPassword(int id)
    {
        try
        {
            string token = HttpContext.Session.GetString("token") ?? "";
            string rol = HttpContext.Session.GetString("userType") ?? "";

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "User");

            if (rol != "Administrator")
                throw new Exception("No tenés permisos para resetear contraseñas.");

            var client = new RestClient(_url);
            var request = new RestRequest($"/api/v1/Users/reset-password/{id}", Method.Put);
            request.AddHeader("Authorization", "Bearer " + token);

            var response = client.Execute(request);

            if (!response.IsSuccessful)
                throw new Exception("Error al resetear contraseña.");

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var data = JsonSerializer.Deserialize<ResetPasswordResponseDto>(response.Content, jsonOptions);

            return View("ResetPassword", data);
        }
        catch (Exception ex)
        {
            ViewBag.mensaje = "Hubo un error: " + ex.Message;
            return View("ResetPassword", new ResetPasswordResponseDto());
        }
    }
}