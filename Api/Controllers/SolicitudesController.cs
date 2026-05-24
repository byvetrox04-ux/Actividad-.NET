using Api.Models;
using Api.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Api.Controllers
{
    [RoutePrefix("api/solicitudes")]

    /*Creamos los accesos que tendra nuestra API (APIRESFUL)*/
    public class SolicitudesController : ApiController
    {
        //GET api/solicitudes
        [HttpGet]
        [Route("")]

        public IHttpActionResult ObtenerTodas()
        {
            var solicitudes = SolicitudSoporteRepository.ObtenerTodas();
            return Ok(solicitudes);
        }
        //GET apisolicitudes/1
        [HttpGet]
        [Route("{id:int}", Name = "ObtenerSolicitudPorId")]

        public IHttpActionResult ObtenerPorId(int id) 
        {
            var solicitud = SolicitudSoporteRepository.ObtenerPorId(id);

            if(solicitud == null)
            {
                return NotFound();
            }
            return Ok(solicitud);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Crear([FromBody] SolicitudSoporte solicitud)
        {
            if(solicitud == null)
            {
                return BadRequest("No se reciben datos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var solicitudCreada = SolicitudSoporteRepository.Agregar(solicitud);

            return CreatedAtRoute(
                "ObtenerSolicitudPorId",
                new
                {
                    id = solicitudCreada.Id
                },
                solicitudCreada
                );
        }

        [HttpPut]
        [Route("{id:int}/estado")]

        public IHttpActionResult ActualizarEstado(int id, [FromBody] ActualizarEstadoRequest request)
        {
            if (request == null)
            {
                return BadRequest("No se recibió el estado");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var actualizado = SolicitudSoporteRepository.ActualizarEstado(id, request.Estado);

            if (!actualizado)
            {
                return NotFound();
            }

            return Ok(new
            {
                mensaje = "Estado actualizado correctamente",
                id = id,
                estado = request.Estado
            });
        }

        [HttpDelete]
        [Route("{id:int}")]

        public IHttpActionResult Eliminar(int id)
        {
            var eliminado = SolicitudSoporteRepository.Eliminar(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return Ok(new
            {
                mensaje = "Solicitud eliminada correctamente.",
                id = id
            });
        }
    }

}