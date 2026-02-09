using System.Data;
using MvcNetCoreLinqToSqlInjection.Models;
using Oracle.ManagedDataAccess.Client;

#region STORED_PROCEDURES
// CREATE OR REPLACE PROCEDURE SP_DELETE_DOCTOR
// (p_iddoctor DOCTOR.DOCTOR_NO%TYPE)
// AS
// BEGIN
//    delete from DOCTOR where DOCTOR_NO = p_iddoctor;
// commit;
// END;
#endregion

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public class RepositoryDoctoresOracle : IRepositoryDoctores
    {
        private DataTable tablaDoctores;
        private OracleConnection cn;
        private OracleCommand com;

        public RepositoryDoctoresOracle()
        {
            string connectionString =
                @"Data Source=LOCALHOST:1521/FREEPDB1; Persist Security Info=true;User Id=SYSTEM;Password=oracle ";
            this.cn = new OracleConnection(connectionString);
            this.com = new OracleCommand();
            this.com.Connection = this.cn;

            string sql = " select * from DOCTOR";
            this.tablaDoctores = new DataTable();
            OracleDataAdapter adapter = new OracleDataAdapter(sql, this.cn);
            adapter.Fill(this.tablaDoctores);
        }

        public List<Doctor> GetDoctores()
        {
            var consulta = from datos in this.tablaDoctores.AsEnumerable() select datos;

            List<Doctor> doctores = new List<Doctor>();

            foreach (var row in consulta)
            {
                Doctor doctor = new Doctor()
                {
                    IdDoctor = row.Field<int>("DOCTOR_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Especialidad = row.Field<string>("ESPECIALIDAD"),
                    Salario = row.Field<int>("SALARIO"),
                    IdHospital = row.Field<int>("HOSPITAL_COD"),
                };

                doctores.Add(doctor);
            }

            return doctores;
        }

        public Doctor GetDoctorById(int idDoctor)
        {
            var consulta =
                from datos in this.tablaDoctores.AsEnumerable()
                where datos.Field<int>("DOCTOR_NO") == idDoctor
                select datos;

            var row = consulta.First();

            Doctor doctor = new Doctor()
            {
                IdDoctor = row.Field<int>("DOCTOR_NO"),
                IdHospital = row.Field<int>("HOSPITAL_COD"),
                Apellido = row.Field<string>("APELLIDO"),
                Especialidad = row.Field<string>("ESPECIALIDAD"),
                Salario = row.Field<int>("SALARIO"),
            };

            return doctor;
        }

        public async Task CreateDoctorAsync(
            int idDoctor,
            string apellido,
            string especialidad,
            int salario,
            int idHospital
        )
        {
            // En Oracle, los parámetros se añaden con : y no con @
            string sql =
                "insert into DOCTOR values(:idhospital, :iddoctor, :apellido, :especialidad, :salario)";

            // Cambia la forma de añadir parámetros
            OracleParameter paramIdHospital = new OracleParameter(":idhospital", idHospital);
            OracleParameter paramIdDoctor = new OracleParameter(":iddoctor", idDoctor);
            OracleParameter paramApellido = new OracleParameter(":apellido", apellido);
            OracleParameter paramEspecialidad = new OracleParameter(":especialidad", especialidad);
            OracleParameter paramSalario = new OracleParameter(":salario", salario);

            this.com.Parameters.Add(paramIdHospital);
            this.com.Parameters.Add(paramIdDoctor);
            this.com.Parameters.Add(paramApellido);
            this.com.Parameters.Add(paramEspecialidad);
            this.com.Parameters.Add(paramSalario);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }

        public async Task DeleteDoctorById(int idDoctor)
        {
            string sql = "SP_DELETE_DOCTOR";

            OracleParameter paramIdDoctor = new OracleParameter(":p_iddoctor", idDoctor);
            this.com.Parameters.Add(paramIdDoctor);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }

        public async Task EditDoctorById(
            int idHospital,
            int idDoctor,
            string apellido,
            string especialidad,
            int salario
        )
        {
            string sql = "SP_MODIFICAR_DOCTOR";

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            OracleParameter paramIdHospital = new OracleParameter(":p_idhospital", idHospital);
            OracleParameter paramIdDoctor = new OracleParameter(":p_iddoctor", idDoctor);
            OracleParameter paramApellido = new OracleParameter(":p_apellido", apellido);
            OracleParameter paramEspecialidad = new OracleParameter(
                ":p_especialidad",
                especialidad
            );
            OracleParameter paramSalario = new OracleParameter(":p_salario", salario);

            this.com.Parameters.Add(paramIdHospital);
            this.com.Parameters.Add(paramIdDoctor);
            this.com.Parameters.Add(paramApellido);
            this.com.Parameters.Add(paramEspecialidad);
            this.com.Parameters.Add(paramSalario);

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }

        public List<Doctor> GetDoctoresByEspecialidad(string especialidad)
        {
            var consulta =
                from datos in this.tablaDoctores.AsEnumerable()
                where
                    datos.Field<string>("ESPECIALIDAD").ToUpper().StartsWith(especialidad.ToUpper())
                select datos;

            List<Doctor> doctores = new List<Doctor>();

            foreach (var row in consulta)
            {
                Doctor doctor = new Doctor()
                {
                    IdDoctor = row.Field<int>("DOCTOR_NO"),
                    IdHospital = row.Field<int>("HOSPITAL_COD"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Especialidad = row.Field<string>("ESPECIALIDAD"),
                    Salario = row.Field<int>("SALARIO"),
                };

                doctores.Add(doctor);
            }

            return doctores;
        }
    }
}
