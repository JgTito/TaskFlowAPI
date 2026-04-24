using System;
using System.Collections.Generic;

namespace TaskFlowAPI.Models;

public partial class PrioridadTarea
{
    public int IdPrioridadTarea { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
