using _20251900152_IvánMachado_WebApiPacientes.Entities;

namespace _20251900152_IvánMachado_WebApiPacientes.Domain
{
    public class PacientesDomainService
    {
        public string ValidarPaciente(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                return "El nombre no puede estar vacío";

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad)
                || paciente.NumeroIdentidad.Length != 13)
                return "La identidad debe tener 13 caracteres sin guiones";

            if (string.IsNullOrWhiteSpace(paciente.Telefono)
                || paciente.Telefono.Length < 8)
                return "El teléfono debe tener mínimo 8 dígitos";

            if (paciente.FechaNacimiento > DateTime.Now)
                return "La fecha no puede ser mayor a la actual";

            return "";
        }
    }
}
