namespace PayrollAPI.API.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }

        public int AreaId { get; set; }
        public Area Area { get; set; }
    }
}