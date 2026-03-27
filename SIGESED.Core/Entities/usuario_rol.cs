namespace SIGESED.Core.Entities
{
    public class usuario_rol
    {
        public int usuario_id { get; set; }

        public int rol_id { get; set; }

        public DateTime fecha_creacion { get; set; }

        // Relaciones
        public usuario? usuario { get; set; }

        public rol? rol { get; set; }
    }
}