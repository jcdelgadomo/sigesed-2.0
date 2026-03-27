namespace SIGESED.Core.Entities
{
    public class grupo
    {
        public int id { get; set; }

        public string codigo_grupo { get; set; } = null!;

        public string nombre { get; set; } = null!;

        public int plantel_id { get; set; }

        public int especialidad_id { get; set; }

        public bool activo { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // navegación
        public plantel? plantel { get; set; }

        public especialidad? especialidad { get; set; }

        public ICollection<alumno>? alumnos { get; set; }
    }
}