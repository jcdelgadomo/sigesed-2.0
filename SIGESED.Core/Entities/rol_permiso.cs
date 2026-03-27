namespace SIGESED.Core.Entities
{
    public class rol_permiso
    {
        public int rol_id { get; set; }

        public int permiso_id { get; set; }

        public DateTime fecha_creacion { get; set; }

        // Relaciones
        public rol? rol { get; set; }

        public permiso? permiso { get; set; }
    }
}