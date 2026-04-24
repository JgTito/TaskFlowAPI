namespace TaskFlowAPI.DTOs.Tarea
{
    public class TareaFiltroDTO
    {
        public string? Nombre { get; set; }
        public int? IdEstadoTarea { get; set; }
        public int? IdPrioridadTarea { get; set; }
        public string? OrdenarPor { get; set; }
        public string? direccionOrden { get; set; }
    }
}
