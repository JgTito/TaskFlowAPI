using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TaskFlowAPI.DTOs;
using TaskFlowAPI.DTOs.Tarea;
using TaskFlowAPI.Models;
using TaskFlowAPI.Servicios;
using TaskFlowAPI.Utilidades;

namespace TaskFlowAPI.Controllers
{
    [Route("api/Tareas")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class TareasController : ControllerBase
    {
        private readonly TaskFlowContext context;
        private readonly IMapper mapper;
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IValidadorTarea validadorTarea;

        public TareasController(TaskFlowContext context,IMapper mapper,IServicioUsuarios servicioUsuarios, IValidadorTarea validadorTarea)
        {
            this.context = context;
            this.mapper = mapper;
            this.servicioUsuarios = servicioUsuarios;
            this.validadorTarea = validadorTarea;
        }

        [HttpGet]
        public async Task<List<TareaInfoDto>> Get([FromQuery] PaginacionDTO paginacionDTO,
                                                  [FromQuery] TareaFiltroDTO filtro)
        {
            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();

            IQueryable<Tarea> query = context.Tareas.AsQueryable();


            // Ordenar
            if (!string.IsNullOrWhiteSpace(filtro.OrdenarPor))
            {
                query = filtro.OrdenarPor switch
                {
                    "Nombre" => filtro.direccionOrden == "desc" 
                        ? query.OrderByDescending(x => x.Nombre)
                        : query.OrderBy(x => x.Nombre),

                    "FechaLimite" => filtro.direccionOrden == "desc"
                        ? query.OrderByDescending(x => x.FechaLimite)
                        : query.OrderBy(x => x.FechaLimite),

                    "IdEstadoTarea" => filtro.direccionOrden == "desc"
                        ? query.OrderByDescending(x => x.IdEstadoTarea)
                        : query.OrderBy(x => x.IdEstadoTarea),

                    "IdPrioridadTarea" => filtro.direccionOrden == "desc"
                        ? query.OrderByDescending(x => x.IdPrioridadTarea)
                        : query.OrderBy(x => x.IdPrioridadTarea),

                    _ => query
                };
            }


            //Filtrar
            if (!string.IsNullOrEmpty(filtro.Nombre))
            {
               query = query.Where(x => x.Nombre.Contains(filtro.Nombre));
            }

            if (filtro.IdEstadoTarea.HasValue && filtro.IdEstadoTarea != 0)
            {
                query = query.Where(x => x.IdEstadoTarea == filtro.IdEstadoTarea);
            }

            if (filtro.IdPrioridadTarea.HasValue && filtro.IdPrioridadTarea != 0)
            {
                query = query.Where(x => x.IdPrioridadTarea == filtro.IdPrioridadTarea);
            }

            var queryable = query.Where(x=> x.UserId == usuarioId).AsQueryable();
            await HttpContext.InsertarParametrosPaginacionEnCabecera(queryable);
            var tareas = await queryable
                .Paginar(paginacionDTO)
                .ProjectTo<TareaInfoDto>(mapper.ConfigurationProvider)
                .ToListAsync();
            return tareas;
        }

        [HttpGet("ObtenerTodas")]
        public async Task<List<TareaPadreInfoDto>> Get([FromQuery] string query)
        {
            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();

            var queryable = context.Tareas
                .Where(x => x.UserId == usuarioId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                queryable = queryable.Where(x => x.Nombre.Contains(query));
            }

            var tareas = await queryable
                .ProjectTo<TareaPadreInfoDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            return tareas;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TareaInfoDto>> Get(int id)
        {

            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();

            var tarea = await context.Tareas
            .Include(x => x.IdTareaPadreNavigation)
            .Include(x => x.InverseIdTareaPadreNavigation)
            .FirstOrDefaultAsync(x => x.IdTarea == id && x.UserId ==usuarioId);

            if (tarea == null)
            {
                return NotFound();
            }

            var dto = mapper.Map<TareaInfoDto>(tarea);
            return Ok(dto);
        }
        [HttpPost]
        public async Task<IActionResult> CrearTarea([FromBody] TareaCreateDto dto)
        {

            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();
            
            var tarea = mapper.Map<Tarea>(dto);

            var errores = await validadorTarea.ValidarTarea(dto);

            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            tarea.UserId = usuarioId;
            context.Add(tarea);
            await context.SaveChangesAsync();

            var tareaDto = mapper.Map<TareaInfoDto>(tarea);

            return CreatedAtAction(nameof(Get), new { id = tarea.IdTarea }, tareaDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, TareaEditDto dto)
        {
            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();
            var tareaExiste = await context.Tareas
                .AnyAsync(x => x.IdTarea == id && x.UserId ==usuarioId);

            if (!tareaExiste)
            {
                return NotFound();
            }

            var tarea = mapper.Map<Tarea>(dto);

            var errores = await validadorTarea.ValidarTarea(dto,id);

            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }


            tarea.IdTarea = id;
            context.Tareas.Update(tarea);
            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuarioId = await servicioUsuarios.ObtenerUsuarioId();

            var tarea = await context.Tareas
                .FirstOrDefaultAsync(x => x.IdTarea == id && x.UserId == usuarioId);

            if (tarea == null)
            {
                return NotFound();
            }

            var errores = await validadorTarea.ValidarEliminacionTarea(id);

            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            context.Tareas.Remove(tarea);
            await context.SaveChangesAsync();

            return NoContent();
        }


    }
}
