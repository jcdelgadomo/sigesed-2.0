namespace SIGESED.Core.Entities
{
    public class plantel
    {
        public int id { get; set; }

        public string nombre { get; set; } = null!;

        public string? direccion { get; set; }

        public string? telefono { get; set; }

        public bool activo { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // navegación
        public ICollection<grupo>? grupos { get; set; }

        public ICollection<alumno>? alumnos { get; set; }
    }
}