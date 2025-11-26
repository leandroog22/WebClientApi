using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Text.Json;
using WebCliente.Models;

namespace WebCliente.Controllers
{
    public class UserController : Controller
    {
        private string _url = "http://localhost:5295/";

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UsuarioDto usuario)
        {
            try
            {
                var client = new RestClient(_url);
                var request = new RestRequest("/api/v1/Auth/login/", Method.Post);

                request.AddHeader("Content-Type", "application/json");

                // Enviar datos del usuario (email + password)
                var body = JsonSerializer.Serialize(usuario,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                request.AddStringBody(body, DataFormat.Json);

                var response = client.Execute(request);

                if (!response.IsSuccessful)
                    throw new Exception("Datos inválidos");

                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                AuthResponse? data = JsonSerializer.Deserialize<AuthResponse>(response.Content, jsonOptions);

                if (data == null)
                    throw new Exception("Respuesta inválida de la API");

                if (string.IsNullOrEmpty(data.Token))
                    throw new Exception("Token vacío o inválido");

                // Guardar token en sesión
                HttpContext.Session.SetString("token", data.Token);

                // EXTRA: Decodificar token para obtener userId (lo tuyo ya estaba ok)
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(data.Token);

                var userId = jwt.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
                var rol = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;

                if (string.IsNullOrEmpty(userId))
                    throw new Exception("No se pudo obtener userId desde token");

                if (string.IsNullOrEmpty(rol))
                    throw new Exception("No se pudo obtener rol desde token");

                // Guardamos userId y rol en sesión
                HttpContext.Session.SetString("userId", userId);
                HttpContext.Session.SetString("userType", rol);

                // Redirección según rol
                return rol switch
                {
                    "Administrator" => RedirectToAction("Index", "Home"),
                    "Manager" => RedirectToAction("Index", "Home"),
                    "Employee" => RedirectToAction("Index", "Home"),
                    _ => RedirectToAction("Index", "Home")
                };
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = ex.Message;
                return View("Login");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "User");
        }
    }
}