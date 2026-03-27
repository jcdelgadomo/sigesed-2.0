namespace SIGESED.Core.Entities
{
    public class permiso
    {
        public int id { get; set; }

        public string nombre { get; set; } = string.Empty;

        public string? descripcion { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        public int? modulo_id { get; set; }

        // Relación
        public modulo? modulo { get; set; }

        // Relación futura
        public ICollection<rol_permiso>? rol_permisos { get; set; }
    }
}