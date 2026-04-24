using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.DTOs;
using TaskFlowAPI.DTOs.Tarea;
using TaskFlowAPI.Enums;
using TaskFlowAPI.Models;

namespace TaskFlowAPI.Servicios
{
    public class ValidadorTarea : IValidadorTarea
    {
        private readonly TaskFlowContext context;
        private readonly IServicioUsuarios servicioUsuarios;

        public ValidadorTarea(TaskFlowContext context, IServicioUsuarios servicioUsuarios)
        {
            this.context = context;
            this.servicioUsuarios = servicioUsuarios;
        }
        public async Task<List<string>> ValidarEliminacionTarea(int idTarea)
        {
            var errores = new List<string>();

            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();

            var tareaExiste = await context.Tareas
                .AnyAsync(x => x.IdTarea == idTarea && x.UserId == usuarioId);

            if (!tareaExiste)
            {
                errores.Add("La tarea no existe o no pertenece al usuario autenticado.");
                return errores;
            }

            var idsSubtareas = await ObtenerTodasLasSubtareas(idTarea);

            if (idsSubtareas.Any())
            {
                errores.Add("No se puede eliminar una tarea que tiene subtareas asociadas.");
            }

            return errores;
        }
        public async Task<List<string>> ValidarTarea(TareaBaseDto dto, int? idTareaActual = null)
        {
            var errores = new List<string>();

            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();

            var existeEstado = await context.EstadoTareas
                .AnyAsync(x => x.IdEstadoTarea == dto.IdEstadoTarea);

            if (!existeEstado)
            {
                errores.Add("El estado de tarea no existe.");
            }

            var existePrioridad = await context.PrioridadTareas
                .AnyAsync(x => x.IdPrioridadTarea == dto.IdPrioridadTarea);

            if (!existePrioridad)
            {
                errores.Add("La prioridad de tarea no existe.");
            }

            if (dto.IdTareaPadre.HasValue)
            {
                var tareaPadre = await context.Tareas.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.IdTarea == dto.IdTareaPadre.Value);

                if (tareaPadre == null)
                {
                    errores.Add("La tarea padre no existe.");
                }
                else
                {
                    if (idTareaActual.HasValue && tareaPadre.IdTarea == idTareaActual.Value)
                    {
                        errores.Add("Una tarea no puede ser hija de sí misma.");
                    }

                    if (tareaPadre.UserId != usuarioId)
                    {
                        errores.Add("La tarea padre no pertenece al usuario autenticado.");
                    }

                    if (idTareaActual.HasValue)
                    {
                        var generaCiclo = await GeneraCiclo(
                            idTareaActual.Value,
                            dto.IdTareaPadre.Value
                        );

                        if (generaCiclo)
                        {
                            errores.Add("No se puede asignar como tarea padre una tarea que depende de la tarea actual.");
                        }
                    }
                }
            }

            var estadoEsTerminada = dto.IdEstadoTarea == (int)EnumEstadosTarea.Terminada;

            if (!estadoEsTerminada && dto.FechaTerminoReal.HasValue)
            {
                errores.Add("Solo una tarea terminada puede tener fecha de término real.");
            }

            if (estadoEsTerminada && !dto.FechaTerminoReal.HasValue)
            {
                errores.Add("Una tarea terminada debe tener fecha de término real.");
            }

            if (dto.FechaTerminoReal.HasValue && dto.FechaTerminoReal.Value < dto.FechaLimite)
            {
                errores.Add("La fecha de término real no puede ser menor que la fecha límite.");
            }

            if (idTareaActual.HasValue)
            {
                var estaMarcandoComoTerminada = dto.IdEstadoTarea == (int)EnumEstadosTarea.Terminada;

                if (estaMarcandoComoTerminada)
                {
                    var idsSubtareas = await ObtenerTodasLasSubtareas(idTareaActual.Value);

                    if (idsSubtareas.Any())
                    {
                        var hayPendientes = await context.Tareas
                            .AnyAsync(x =>
                                idsSubtareas.Contains(x.IdTarea) &&
                                x.UserId == usuarioId &&
                                x.IdEstadoTarea != (int)EnumEstadosTarea.Terminada);

                        if (hayPendientes)
                        {
                            errores.Add("No se puede marcar la tarea como terminada porque tiene subtareas pendientes.");
                        }
                    }
                }


                var tareaActual = await context.Tareas.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.IdTarea == idTareaActual.Value && x.UserId == usuarioId);

                if (tareaActual == null)
                {
                    errores.Add("La tarea no existe o no pertenece al usuario autenticado.");
                    return errores;
                }

                if (tareaActual.IdEstadoTarea == (int)EnumEstadosTarea.Terminada)
                {
                    if (dto.IdEstadoTarea != tareaActual.IdEstadoTarea)
                    {
                        errores.Add("Una tarea terminada no puede cambiar a otro estado.");
                    }

                    if (dto.FechaTerminoReal != tareaActual.FechaTerminoReal)
                    {
                        errores.Add("No se puede modificar la fecha de término de una tarea terminada.");
                    }
                }
            }

            return errores;
        }
        private async Task<bool> GeneraCiclo(int idTareaActual, int idTareaPadre)
        {
            var idPadreActual = idTareaPadre;

            while (true)
            {
                if (idPadreActual == idTareaActual)
                {
                    return true;
                }

                var tareaPadre = await context.Tareas.AsNoTracking()
                    .Where(x => x.IdTarea == idPadreActual)
                    .Select(x => new
                    {
                        x.IdTarea,
                        x.IdTareaPadre
                    })
                    .FirstOrDefaultAsync();

                if (tareaPadre == null || !tareaPadre.IdTareaPadre.HasValue)
                {
                    return false;
                }

                idPadreActual = tareaPadre.IdTareaPadre.Value;
            }
        }
        private async Task<List<int>> ObtenerTodasLasSubtareas(int idTarea)
        {
            var resultado = new List<int>();

            var hijosDirectos = await context.Tareas
                .Where(x => x.IdTareaPadre == idTarea)
                .Select(x => x.IdTarea)
                .ToListAsync();

            foreach (var hijo in hijosDirectos)
            {
                resultado.Add(hijo);

                var hijosDelHijo = await ObtenerTodasLasSubtareas(hijo);
                resultado.AddRange(hijosDelHijo);
            }

            return resultado;
        }

    }
}
