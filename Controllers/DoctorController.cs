using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_End.Data;
using The_End.Repository.IRepository;
using The_End.Utility;

namespace The_End.Controllers
{
    [Authorize(Roles = $"{SD.adminRole},{SD.AppointmentRole}")]
    public class DoctorController : Controller
    {
        //ApplicationDbContext dbContext=new ApplicationDbContext();

        IDoctorRepository doctorRepository;
        public DoctorController(IDoctorRepository doctorRepository)
        {
            this.doctorRepository = doctorRepository;
        }
        public IActionResult Index()
        {
            var doctors = doctorRepository.GetAll();
            return View(doctors);
        }
        public IActionResult Details(int id)
        {
            var doctor = doctorRepository.GetOne([e=>e.Id==id]);
            if (doctor == null)
            {
                return View("NotFound");
            }
            return View(doctor);
        }
    }
}
