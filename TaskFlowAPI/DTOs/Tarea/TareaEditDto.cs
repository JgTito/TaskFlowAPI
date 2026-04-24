using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs.Tarea
{
    public class TareaEditDto : TareaBaseDto
    {
        [Required]
        public int IdTarea { get; set; }
    }
}
