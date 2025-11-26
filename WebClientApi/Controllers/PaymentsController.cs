using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Text.Json;
using WebCliente.Models.Dtos.Payments;
using System.IdentityModel.Tokens.Jwt;

namespace WebCliente.Controllers
{
    public class PaymentsController : Controller
    {
        private string _url = "http://localhost:5295/"; // TU WEBAPI

        public IActionResult Index()
        {
            try
            {
                string token = HttpContext.Session.GetString("token") ?? "";
                string userIdString = HttpContext.Session.GetString("userId") ?? "";

                if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userIdString))
                {
                    return RedirectToAction("Login", "User");
                }

                int userId = int.Parse(userIdString);

                var client = new RestClient(_url);
                var request = new RestRequest($"/api/v1/Payments/user/{userId}", Method.Get);

                request.AddHeader("Authorization", "Bearer " + token);

                RestResponse response = client.Execute(request);

                if (!response.IsSuccessful)
                    throw new Exception("Error al obtener los pagos");

                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                List<PaymentDtoListado>? data =
                    JsonSerializer.Deserialize<List<PaymentDtoListado>>(response.Content, jsonOptions);

                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = "Hubo un error: " + ex.Message;
                return View(new List<PaymentDtoListado>());
            }
        }





   

        [HttpGet]
        public IActionResult Create()
        {
            // vista limpia
            return View(new PaymentCreateDto());
        }

        [HttpPost]
        public IActionResult Create(PaymentCreateDto dto)
        {
            try
            {
                string token = HttpContext.Session.GetString("token") ?? "";
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "User");

                // ============================================
                // NORMALIZACIÓN DE FECHAS
                // ============================================

                // limpiar strings vacíos que vienen del formulario
                dto.PaymentDate = NormalizeDate(Request.Form["PaymentDate"]);
                dto.DateForm = NormalizeDate(Request.Form["DateForm"]);
                dto.DateTill = NormalizeDate(Request.Form["DateTill"]);

                // Validación según tipo
                if (dto.Discriminator == "Unico")
                {
                    if (dto.PaymentDate == null)
                        throw new Exception("Debe ingresar la fecha de pago.");

                    if (!dto.ReceiptId.HasValue || dto.ReceiptId <= 0)
                        throw new Exception("Debe ingresar un número de recibo válido.");

                    dto.DateForm = null;
                    dto.DateTill = null;
                }
                else if (dto.Discriminator == "Recurrente")
                {
                    if (dto.DateForm == null || dto.DateTill == null)
                        throw new Exception("Debe ingresar 'Fecha desde' y 'Fecha hasta'.");

                    dto.PaymentDate = null;
                    dto.ReceiptId = null;
                }
                else
                {
                    throw new Exception("Debe seleccionar un tipo de pago válido.");
                }

                // ============================================
                // ARMAR REQUEST
                // ============================================
                var client = new RestClient(_url);
                var request = new RestRequest("/api/v1/Payments/payment", Method.Post);

                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");

                var body = JsonSerializer.Serialize(dto, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                request.AddStringBody(body, DataFormat.Json);

                var response = client.Execute(request);

                if (!response.IsSuccessful)
                {
                    ViewBag.mensaje = "Error API: " + response.Content;
                    return View(dto);
                }

                ViewBag.mensaje = "Pago registrado correctamente.";
                return View(new PaymentCreateDto());
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = ex.Message;
                return View(dto);
            }
        }


        // ----------------------------------------------------
        // Helper para convertir "" → null o parsear DateTime
        // ----------------------------------------------------
        private DateTime? NormalizeDate(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            if (DateTime.TryParse(raw, out var fecha))
                return DateTime.SpecifyKind(fecha, DateTimeKind.Utc);

            return null;
        }
    }





}
    

