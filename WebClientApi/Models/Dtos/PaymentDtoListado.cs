namespace WebCliente.Models.Dtos.Payments
{
    public class PaymentDtoListado
    {
        public int id { get; set; }
        public string paymentMethod { get; set; }
        public string expenseType { get; set; }
        public string description { get; set; }
        public decimal amount { get; set; }   // ← CORREGIDO
        public string paymentType { get; set; }
    }
}