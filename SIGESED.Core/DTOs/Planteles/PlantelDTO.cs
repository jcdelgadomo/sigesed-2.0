using System;
using System.Collections.Generic;

namespace SIGESED.Core.DTOs.Planteles
{
    // DTO para lectura de plantel
    public class PlantelReadDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }

        // Opcional: solo nombres de grupos y alumnos relacionados
        public List<string>? Grupos { get; set; }
        public List<string>? Alumnos { get; set; }
    }

    // DTO para creación de plantel
    public class PlantelCreateDTO
    {
        public string Nombre { get; set; } = null!;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public bool Activo { get; set; } = true;
    }

    // DTO para actualización de plantel
    public class PlantelUpdateDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public bool Activo { get; set; }
    }
}