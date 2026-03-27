namespace SIGESED.Core.Entities
{
    public class modulo
    {
        public int id { get; set; }

        public string nombre { get; set; } = string.Empty;

        public string? descripcion { get; set; }

        public bool activo { get; set; } = true;

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // Relaciones
        public ICollection<permiso>? permisos { get; set; }
    }
}