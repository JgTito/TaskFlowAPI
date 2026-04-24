using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace TaskFlowAPI.Models;

public partial class Tarea
{
    public int IdTarea { get; set; }

    public int? IdTareaPadre { get; set; }

    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public DateOnly FechaLimite { get; set; }

    public DateOnly? FechaTerminoReal { get; set; }

    public int IdEstadoTarea { get; set; }

    public int IdPrioridadTarea { get; set; }
    // FK hacia AspNetUsers
    public string UserId { get; set; }

    // navegación
    public virtual IdentityUser User { get; set; }
    public virtual EstadoTarea IdEstadoTareaNavigation { get; set; } = null!;

    public virtual PrioridadTarea IdPrioridadTareaNavigation { get; set; } = null!;

    public virtual Tarea? IdTareaPadreNavigation { get; set; }

    public virtual ICollection<Tarea> InverseIdTareaPadreNavigation { get; set; } = new List<Tarea>();
}
