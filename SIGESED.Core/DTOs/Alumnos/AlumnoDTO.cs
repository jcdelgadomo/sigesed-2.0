namespace SIGESED.Core.DTOs.Alumnos
{
    // DTO para lectura (GET)
    public class AlumnoReadDTO
    {
        public string Id { get; set; } = null!;
        public string ApellidoPaterno { get; set; } = null!;
        public string ApellidoMaterno { get; set; } = null!;
        public string Nombres { get; set; } = null!;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public int PlantelId { get; set; }
        public string PlantelNombre { get; set; } = string.Empty;
        public int GrupoId { get; set; }
        public string GrupoNombre { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
    }

    // DTO para creación (POST)
    public class AlumnoCreateDTO
    {
        public string Id { get; set; } = null!;
        public string ApellidoPaterno { get; set; } = null!;
        public string ApellidoMaterno { get; set; } = null!;
        public string Nombres { get; set; } = null!;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public int PlantelId { get; set; }
        public int GrupoId { get; set; }
        public bool Activo { get; set; } = true;
    }

    // DTO para actualización (PUT)
    public class AlumnoUpdateDTO
    {
        public string ApellidoPaterno { get; set; } = null!;
        public string ApellidoMaterno { get; set; } = null!;
        public string Nombres { get; set; } = null!;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public int PlantelId { get; set; }
        public int GrupoId { get; set; }
        public bool Activo { get; set; }
    }
}