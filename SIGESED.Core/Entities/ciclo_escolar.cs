namespace SIGESED.Core.Entities
{
    public class ciclo_escolar
    {
        public string id { get; set; } = null!;

        public DateTime fecha_inicio { get; set; }

        public DateTime? fecha_cierre { get; set; }

        public bool activo { get; set; }

        public DateTime fecha_creacion { get; set; }

        public DateTime fecha_modificacion { get; set; }
    }
}