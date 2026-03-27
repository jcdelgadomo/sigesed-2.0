namespace SIGESED.Core.Entities
{
    public class alumno
    {
        public string id { get; set; } = null!;

        public string a_paterno { get; set; } = null!;

        public string a_materno { get; set; } = null!;

        public string nombres { get; set; } = null!;

        public string? telefono { get; set; }

        public string? correo { get; set; }

        public int plantel_id { get; set; }

        public int grupo_id { get; set; }

        public bool activo { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // navegación

        public plantel? plantel { get; set; }

        public grupo? grupo { get; set; }
    }
}