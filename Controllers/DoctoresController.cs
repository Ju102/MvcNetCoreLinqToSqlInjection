using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MvcNetCoreLinqToSqlInjection.Models;
using MvcNetCoreLinqToSqlInjection.Repositories;

namespace MvcNetCoreLinqToSqlInjection.Controllers
{
    public class DoctoresController : Controller
    {
        // private RepositoryDoctoresSQLServer repo;
        private IRepositoryDoctores repo;

        // Recibimos nuestro repositorio
        public DoctoresController(IRepositoryDoctores repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            List<Doctor> doctores = this.repo.GetDoctores();
            return View(doctores);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Doctor doc)
        {
            await this.repo.CreateDoctorAsync(
                doc.IdDoctor,
                doc.Apellido,
                doc.Especialidad,
                doc.Salario,
                doc.IdDoctor
            );

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int iddoctor)
        {
            await this.repo.DeleteDoctorById(iddoctor);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int iddoctor)
        {
            Doctor doctor = this.repo.GetDoctorById(iddoctor);
            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int iddoctor,
            int idhospital,
            string apellido,
            string especialidad,
            int salario
        )
        {
            await this.repo.EditDoctorById(idhospital, iddoctor, apellido, especialidad, salario);
            return RedirectToAction("Index");
        }

        public IActionResult Buscador()
        {
            List<Doctor> doctores = this.repo.GetDoctores();
            return View(doctores);
        }

        [HttpPost]
        public IActionResult Buscador(string search)
        {
            List<Doctor> doctores = this.repo.GetDoctoresByEspecialidad(search);
            return View(doctores);
        }
    }
}
