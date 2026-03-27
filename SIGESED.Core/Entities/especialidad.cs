namespace SIGESED.Core.Entities
{
    public class especialidad
    {
        public int id { get; set; }

        public string clave { get; set; } = null!;

        public string nombre { get; set; } = null!;

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }

        // navegación
        public ICollection<grupo>? grupos { get; set; }
    }
}