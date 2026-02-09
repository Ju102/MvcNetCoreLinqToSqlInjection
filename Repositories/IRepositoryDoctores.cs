using MvcNetCoreLinqToSqlInjection.Models;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public interface IRepositoryDoctores
    {
        List<Doctor> GetDoctores();

        Doctor GetDoctorById(int idDoctor);

        Task CreateDoctorAsync(
            int idDoctor,
            string apellido,
            string especialidad,
            int salario,
            int idHospital
        );
        Task DeleteDoctorById(int idDoctor);

        Task EditDoctorById(
            int idHospital,
            int idDoctor,
            string apellido,
            string especialidad,
            int salario
        );

        List<Doctor> GetDoctoresByEspecialidad(string search);
    }
}
