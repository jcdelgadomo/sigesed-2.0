// CicloEscolarReadDTO.cs
namespace SIGESED.Core.DTOs.CicloEscolar
{
    public class CicloEscolarReadDTO
    {
        public string Id { get; set; } = null!;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaCierre { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}

// CicloEscolarCreateDTO.cs
namespace SIGESED.Core.DTOs.CicloEscolar
{
    public class CicloEscolarCreateDTO
    {
        public string Id { get; set; } = null!;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaCierre { get; set; }
        public bool Activo { get; set; }
    }
}

// CicloEscolarUpdateDTO.cs
namespace SIGESED.Core.DTOs.CicloEscolar
{
    public class CicloEscolarUpdateDTO
    {
        public string Id { get; set; } = null!;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaCierre { get; set; }
        public bool Activo { get; set; }
    }
}