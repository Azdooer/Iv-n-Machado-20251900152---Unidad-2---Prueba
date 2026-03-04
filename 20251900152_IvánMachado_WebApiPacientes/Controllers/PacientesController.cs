using _20251900152_IvánMachado_WebApiPacientes.Entities;
using _20251900152_IvánMachado_WebApiPacientes.Feature.Pacientes;
using Microsoft.AspNetCore.Mvc;

namespace _20251900152_IvánMachado_WebApiPacientes.Controllers
{
    [Route("api/PacienteController")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacientesAppService pacientesAppService;
        public PacientesController(PacientesAppService pacientesAppService)
        {
            this.pacientesAppService = pacientesAppService;
        }
        // Endpoint para agregar una nueva pelicula (C = Create
        [HttpPost]
        [Route("AgregarPaciente")]
        public IActionResult GuadarPaciente([FromBody] Paciente paciente)
        {
            List<Paciente> pacientes= pacientesAppService.GuadarPaciente(paciente);
            return Ok(pacientes);
        }
        // Endpoint para listar todos los pacientes (R = Read)
        [HttpGet("ListarPacientes")]
        public IActionResult ObtenerPacientes()
        {
            List<Paciente> pacientes = pacientesAppService.ObtenerPaciente();
            return Ok(pacientes);
        }

        // Endpoint para actualizar una pelicula existente (U = Update)
        [HttpPut]
        [Route("ActualizarPaciente")]
        public IActionResult ActualizarPaciente([FromBody] Paciente paciente)
        {
            List<Paciente> pacientes = pacientesAppService.ActualizarPaciente(paciente);
            return Ok(pacientes);
        }

        [HttpDelete("EliminarPaciente/{id}")]
        public IActionResult EliminarPaciente(int id)
        {
            var pacientes = pacientesAppService.EliminarPaciente(id);
            return Ok(pacientes);
        }
    }
}
