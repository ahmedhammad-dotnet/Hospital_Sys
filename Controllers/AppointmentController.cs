using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using The_End.Data;
using The_End.Models;
using The_End.Repository.IRepository;
using The_End.Utility;

namespace The_End.Controllers
{
    [Authorize(Roles = $"{SD.adminRole},{SD.DoctorRole}")]
    public class AppointmentController : Controller
    {
        //ApplicationDbContext dbContext = new ApplicationDbContext();
        private IDoctorRepository doctorRepository;

        IAppointmentRepository appointmentRepository;
        public AppointmentController(IAppointmentRepository appointmentRepository , IDoctorRepository doctorRepository)
        {
            this.appointmentRepository = appointmentRepository;
            this.doctorRepository = doctorRepository;   
            
        }
        public IActionResult Index(string? search = null)
        {
            var appointments = appointmentRepository.GetAll([e => e.Doctor]);
            if (search != null && search.Length > 0)
            {
                search = search.TrimStart();
                search = search.TrimEnd();
                appointments = appointments.Where(e => e.PatientName.Contains(search) || e.PhoneNumber.Contains(search));
            }

            if (appointments.Any())
            {
                return View(appointments.ToList());
            }
            //ViewBag.TotalAppointments = appointments.Count;
            return RedirectToAction("Error", "Home");
        }
        public IActionResult Create()
        {
       //     ViewBag.DoctorId = new SelectList(_context.Doctors, "Id", "Name");

            ViewBag.doctors = new SelectList(doctorRepository.GetAll(), "Id", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {

            appointmentRepository.Add(appointment);
            appointmentRepository.Save();
            TempData["Success"] = "The reservation has been added successfully";
            return RedirectToAction("Index", "Home");

        }
        public IActionResult Edit(int id)
        {
            var appointment = appointmentRepository.GetOne([e=>e.Id == id]);
            if (appointment == null)
                return NotFound();

            ViewBag.Doctors = new SelectList(doctorRepository.GetAll(), "Id", "Name", appointment.DoctorId);
            return View(appointment);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                appointmentRepository.Edit(appointment);
                appointmentRepository.Save();
                TempData["Success"] = "Your reservation has been modified successfully";
                return RedirectToAction("Index");
            }
            return View(appointment);


        }
        public IActionResult Delete(int id)
        {
            var appointment = appointmentRepository.GetOne([e=>e.Id==id]);
            if (appointment == null)
                return NotFound();
            appointmentRepository.Delete(appointment);
            appointmentRepository.Save();

            TempData["Success"] = "Your reservation has been successfully deleted";

            return RedirectToAction("Index");
        }



    }
}
