using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using TaskFlowAPI.DTOs;
using TaskFlowAPI.DTOs.Estado;
using TaskFlowAPI.Models;
using TaskFlowAPI.Utilidades;

namespace TaskFlowAPI.Controllers
{
    [Route("api/EstadoTarea")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class EstadoTareaController : ControllerBase
    {
        private readonly TaskFlowContext context;
        private readonly IMapper mapper;

        public EstadoTareaController(TaskFlowContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }
        [HttpGet]
        public async Task<List<EstadoTareaDto>> Get([FromQuery] PaginacionDTO paginacionDTO)
        {

            var queryable = context.EstadoTareas.AsQueryable();
            await HttpContext.InsertarParametrosPaginacionEnCabecera(queryable);
            var estadosTarea = await queryable
                .Paginar(paginacionDTO)
                .ProjectTo<EstadoTareaDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            return estadosTarea;
        }
        [HttpGet("ObtenerTodos")]
        public async Task<List<EstadoTareaDto>> Get()
        {
            var estadosTarea = await context.EstadoTareas
                .ProjectTo<EstadoTareaDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            return estadosTarea;
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EstadoTareaDto>> Get(int id)
        {
            var estadoTarea = await context.EstadoTareas
                .Where(x => x.IdEstadoTarea == id)
                .ProjectTo<EstadoTareaDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (estadoTarea == null)
            {
                return NotFound();
            }

            return Ok(estadoTarea);
        }
        [HttpPost]
        public async Task<ActionResult<EstadoTareaDto>> Post(EstadoTareaDto dto)
        {
            var estadoTarea = mapper.Map<EstadoTarea>(dto);

            context.EstadoTareas.Add(estadoTarea);
            await context.SaveChangesAsync();

            var estadoTareaDto = mapper.Map<EstadoTareaDto>(estadoTarea);

            return CreatedAtAction(nameof(Get), new { id = estadoTarea.IdEstadoTarea }, estadoTareaDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id,EstadoTareaDto dto)
        {

            var estadoTareaExiste = await context.EstadoTareas
                .AnyAsync(x => x.IdEstadoTarea == id);

            if (!estadoTareaExiste)
            {
                return NotFound();
            }

            var estadoTarea = mapper.Map<EstadoTarea>(dto);

            estadoTarea.IdEstadoTarea = id;
            context.EstadoTareas.Update(estadoTarea);
            await context.SaveChangesAsync();

            var estadoTareaDto = mapper.Map<EstadoTareaDto>(estadoTarea);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {

            var estadoTarea = await context.EstadoTareas
                .FirstOrDefaultAsync(x => x.IdEstadoTarea == id);

            if (estadoTarea == null)
            {
                return NotFound();
            }

            context.EstadoTareas.Remove(estadoTarea);
            await context.SaveChangesAsync();

            return NoContent();
        }

    }
}
