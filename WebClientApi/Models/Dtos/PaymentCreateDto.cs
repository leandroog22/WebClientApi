
    public class PaymentCreateDto
    {
        // Método de pago: "Credito" o "Efectivo"
        public string PaymentMethod { get; set; }

        // Tipo de gasto: "Auto", "Comida", etc.
        public string ExpenseType { get; set; }

        // Descripción del pago
        public string Description { get; set; }

        // "Unico" o "Recurrente"
        public string Discriminator { get; set; }

        // Monto del pago
        public double Amount { get; set; }

        // Solo para pagos recurrentes
        public DateTime? DateForm { get; set; }
        public DateTime? DateTill { get; set; }

        // Solo para pagos únicos
        public DateTime? PaymentDate { get; set; }
        public int? ReceiptId { get; set; }
    }