namespace PayrollAPI.API.Models
{
    public class Nomina
    {
        public int Id { get; set; }

        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; }

        public int DiasTrabajados { get; set; }
        public decimal SalarioDiario { get; set; }

        public decimal TotalPago { get; set; }
    }
}