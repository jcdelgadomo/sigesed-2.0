using System;
using System.Collections.Generic;

namespace SIGESED.Core.DTOs.Especialidades
{
    // ==========================================
    // DTO para lectura (GET)
    // ==========================================
    public class EspecialidadReadDTO
    {
        public int Id { get; set; }
        public string Clave { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }

        // Opcional: lista de nombres de grupos asociados
        public ICollection<string>? Grupos { get; set; }
    }

    // ==========================================
    // DTO para creación (POST)
    // ==========================================
    public class EspecialidadCreateDTO
    {
        public required string Clave { get; set; }
        public required string Nombre { get; set; }
    }

    // ==========================================
    // DTO para actualización (PUT)
    // ==========================================
    public class EspecialidadUpdateDTO
    {
        public required int Id { get; set; }
        public required string Clave { get; set; }
        public required string Nombre { get; set; }
    }
}