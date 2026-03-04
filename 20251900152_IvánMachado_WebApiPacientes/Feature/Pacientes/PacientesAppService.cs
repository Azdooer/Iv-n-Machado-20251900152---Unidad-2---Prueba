using _20251900152_IvánMachado_WebApiPacientes.Domain;
using _20251900152_IvánMachado_WebApiPacientes.Entities;
using System.Security.Cryptography.X509Certificates;

namespace _20251900152_IvánMachado_WebApiPacientes.Feature.Pacientes
{
    public class PacientesAppService
    {
        private PacientesDomainService domainService = new PacientesDomainService();
        private List<Paciente> pacientes = new List<Paciente>();
        public PacientesAppService()
        {
            Paciente paciente1 = new Paciente();
            paciente1.Id = 1;
            paciente1.NombreCompleto = "Alina Valladares";
            paciente1.NumeroIdentidad = "0301200612398";
            paciente1.FechaNacimiento = new DateTime(2006, 04, 10);
            paciente1.Telefono = "56981124";
            paciente1.Activo = true;
            pacientes.Add(paciente1);

            Paciente paciente2 = new Paciente();
            paciente2.Id = 2;
            paciente2.NombreCompleto = "Iván Machado";
            paciente2.NumeroIdentidad = "0301200602160";
            paciente2.FechaNacimiento = new DateTime(2006, 08, 17);
            paciente2.Telefono = "32442204";
            paciente2.Activo = false;
            pacientes.Add(paciente2);

            Paciente paciente3 = new Paciente();
            paciente3.Id = 3;
            paciente3.NombreCompleto = "Jenny Santos";
            paciente3.NumeroIdentidad = "0301200612698";
            paciente3.FechaNacimiento = new DateTime(2006, 10, 20);
            paciente3.Telefono = "00211328";
            paciente3.Activo = true;
            pacientes.Add(paciente3);
        }

        // Agregar Pacientes (C = Create)
        public List<Paciente> GuadarPaciente(Paciente paciente)
        {
            string error = domainService.ValidarPaciente(paciente);

            if (!string.IsNullOrEmpty(error))
                return new List<Paciente>();

            pacientes.Add(paciente);
            return pacientes;
        }

        // Mostrar Pacientes(R = Read)
        public List<Paciente> ObtenerPaciente()
        {
            return pacientes;
        }

        // Actualizar informacion (U = Update)
        public List<Paciente> ActualizarPaciente(Paciente paciente)
        {
            Paciente? pacienteExistente =
                pacientes.Where(x => x.Id == paciente.Id).FirstOrDefault();

            // En caso de no encontrarse, retornar
            if (pacienteExistente == null)
            {
                return new List<Paciente>();
            }

            // En caso de encontrar un registro
            pacienteExistente.Id = paciente.Id;
            pacienteExistente.NombreCompleto = paciente.NombreCompleto;
            pacienteExistente.NumeroIdentidad = paciente.NumeroIdentidad;
            pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
            pacienteExistente.Telefono = paciente.Telefono;
            pacienteExistente.Activo = paciente.Activo;

            return pacientes;
        }
        public List<Paciente> EliminarPaciente(int id)
        {
            Paciente? paciente = pacientes.FirstOrDefault(x => x.Id == id);

            if (paciente == null)
                return pacientes;

            pacientes.Remove(paciente);
            return pacientes;
        }
    }
}
