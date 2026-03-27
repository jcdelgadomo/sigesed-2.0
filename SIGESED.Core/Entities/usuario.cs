namespace SIGESED.Core.Entities
{
    public class usuario
    {
        public int id { get; set; }

        public string nombre { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string password_hash { get; set; } = string.Empty;

        public bool activo { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // Relaciones
        public ICollection<usuario_rol>? usuario_roles { get; set; }
    }
}