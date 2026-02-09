using System.Data;
using Microsoft.Data.SqlClient;
using MvcNetCoreLinqToSqlInjection.Models;

#region STORED_PROCEDURES
//  create procedure SP_DELETE_DOCTOR
//  (@iddoctor INT)
//  as
//	    delete from DOCTOR where DOCTOR_NO = @iddoctor
//  go
#endregion

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public class RepositoryDoctoresSQLServer : IRepositoryDoctores
    {
        private SqlConnection cn;
        private SqlCommand com;

        private DataTable tablaDoctores;

        public RepositoryDoctoresSQLServer()
        {
            string connectionString =
                @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;User ID=sa;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;

            string sql = "select * from DOCTOR";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, this.cn);
            this.tablaDoctores = new DataTable();
            adapter.Fill(tablaDoctores);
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
            string sql =
                "insert into DOCTOR values(@idhospital, @iddoctor, @apellido, @especialidad, @salario)";

            this.com.Parameters.AddWithValue("@idhospital", idHospital);
            this.com.Parameters.AddWithValue("@iddoctor", idDoctor);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@especialidad", especialidad);
            this.com.Parameters.AddWithValue("@salario", salario);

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

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            this.com.Parameters.AddWithValue("@iddoctor", idDoctor);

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

            this.com.Parameters.AddWithValue("@idhospital", idHospital);
            this.com.Parameters.AddWithValue("@iddoctor", idDoctor);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@especialidad", especialidad);
            this.com.Parameters.AddWithValue("@salario", salario);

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
