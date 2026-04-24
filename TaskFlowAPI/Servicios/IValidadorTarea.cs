using TaskFlowAPI.DTOs;
using TaskFlowAPI.DTOs.Tarea;

namespace TaskFlowAPI.Servicios
{
    public interface IValidadorTarea
    {
        Task<List<string>> ValidarTarea(TareaBaseDto dto, int? idTareaActual = null);
        Task<List<string>> ValidarEliminacionTarea(int idTarea);
    }
}
