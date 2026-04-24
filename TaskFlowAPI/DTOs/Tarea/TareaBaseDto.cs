using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs.Tarea
{
    public class TareaBaseDto
    {
        public int? IdTareaPadre { get; set; }

        [Required]
        public string Nombre { get; set; } = null!;
        [Required]
        public string Descripcion { get; set; } = null!;
        [Required]
        public DateOnly FechaLimite { get; set; }

        public DateOnly? FechaTerminoReal { get; set; }
        public string? UserId { get; set; }
        [Required]
        public int IdEstadoTarea { get; set; }
        [Required]
        public int IdPrioridadTarea { get; set; }
    }
}
