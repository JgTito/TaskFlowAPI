namespace TaskFlowAPI.DTOs.Tarea
{
    public class TareaSubTareaDto
    {
        public int IdTarea { get; set; }
        public int? IdTareaPadre { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateOnly FechaLimite { get; set; }
        public DateOnly? FechaTerminoReal { get; set; }
        public string EstadoNombre { get; set; } = null!;
        public string PrioridadNombre { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public int IdEstadoTarea { get; set; }
        public int IdPrioridadTarea { get; set; }
    }
}
