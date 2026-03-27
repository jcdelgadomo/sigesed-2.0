namespace SIGESED.Core.Entities
{
    public class rol
    {
        public int id { get; set; }

        public string nombre { get; set; } = string.Empty;

        public string? descripcion { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // Relaciones futuras
        public ICollection<usuario_rol>? usuario_roles { get; set; }

        public ICollection<rol_permiso>? rol_permisos { get; set; }
    }
}