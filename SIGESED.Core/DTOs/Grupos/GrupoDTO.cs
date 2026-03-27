namespace SIGESED.Core.DTOs.Grupos
{
    // DTO para lectura de datos
    public class GrupoReadDTO
    {
        public int Id { get; set; }
        public string CodigoGrupo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public int PlantelId { get; set; }
        public string PlantelNombre { get; set; } = null!;
        public int EspecialidadId { get; set; }
        public string EspecialidadNombre { get; set; } = null!;
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
    }

    // DTO para crear un nuevo grupo
    public class GrupoCreateDTO
    {
        public string CodigoGrupo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public int PlantelId { get; set; }
        public int EspecialidadId { get; set; }
        public bool Activo { get; set; }
    }

    // DTO para actualizar un grupo existente
    public class GrupoUpdateDTO
    {
        public string CodigoGrupo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public int PlantelId { get; set; }
        public int EspecialidadId { get; set; }
        public bool Activo { get; set; }
    }
}