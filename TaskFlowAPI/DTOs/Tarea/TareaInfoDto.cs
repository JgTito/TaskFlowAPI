using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs.Tarea
{
    public class TareaInfoDto
    {
        public int IdTarea { get; set; }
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
        public string EstadoNombre { get; set; } = null!;
        public string PrioridadNombre { get; set; } = null!;
        public TareaPadreDto? TareaPadre { get; set; }
        public List<TareaSubTareaDto> SubTareas { get; set; } = [];
    }
}
