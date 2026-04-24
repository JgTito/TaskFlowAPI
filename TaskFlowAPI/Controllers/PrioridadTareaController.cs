using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.DTOs;
using TaskFlowAPI.DTOs.Prioridad;
using TaskFlowAPI.Models;
using TaskFlowAPI.Utilidades;

namespace TaskFlowAPI.Controllers
{
    [Route("api/PrioridadTarea")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PrioridadTareaController : ControllerBase
    {
        private readonly TaskFlowContext context;
        private readonly IMapper mapper;

        public PrioridadTareaController(TaskFlowContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<List<PrioridadTareaDto>> Get([FromQuery] PaginacionDTO paginacionDTO)
        {
            var queryable = context.PrioridadTareas.AsQueryable();
            await HttpContext.InsertarParametrosPaginacionEnCabecera(queryable);
            var prioridadTareas = await queryable
                .Paginar(paginacionDTO)
                .ProjectTo<PrioridadTareaDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            return prioridadTareas;
        }

        [HttpGet("ObtenerTodas")]
        public async Task<List<PrioridadTareaDto>> Get()
        {
            var prioridadTareas = await context.PrioridadTareas
                .ProjectTo<PrioridadTareaDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            return prioridadTareas;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PrioridadTareaDto>> Get(int id)
        {
            var prioridadTarea = await context.PrioridadTareas
                .Where(x => x.IdPrioridadTarea == id)
                .ProjectTo<PrioridadTareaDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (prioridadTarea == null)
            {
                return NotFound();
            }

            return Ok(prioridadTarea);
        }

        [HttpPost]
        public async Task<ActionResult<PrioridadTareaDto>> Post(PrioridadTareaDto dto)
        {
            var prioridadTarea = mapper.Map<PrioridadTarea>(dto);

            context.PrioridadTareas.Add(prioridadTarea);
            await context.SaveChangesAsync();

            var prioridadTareaDto = mapper.Map<PrioridadTareaDto>(prioridadTarea);

            return CreatedAtAction(nameof(Get), new { id = prioridadTarea.IdPrioridadTarea }, prioridadTareaDto);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, PrioridadTareaDto dto)
        {

            var prioridadTareaExiste = await context.PrioridadTareas
                .AnyAsync(x => x.IdPrioridadTarea == id);

            if (!prioridadTareaExiste)
            {
                return NotFound();
            }

            var prioridadTarea = mapper.Map<PrioridadTarea>(dto);

            prioridadTarea.IdPrioridadTarea = id;
            context.PrioridadTareas.Update(prioridadTarea);
            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {

            var prioridadTarea = await context.PrioridadTareas
                .FirstOrDefaultAsync(x => x.IdPrioridadTarea == id);

            if (prioridadTarea == null)
            {
                return NotFound();
            }
           
            context.PrioridadTareas.Remove(prioridadTarea);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
