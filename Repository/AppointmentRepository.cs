using Microsoft.EntityFrameworkCore;
using The_End.Data;
using The_End.Repository.IRepository;
using The_End.Models;

namespace The_End.Repository
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        private readonly ApplicationDbContext dbcontext;
        public AppointmentRepository(ApplicationDbContext dbcontext) : base(dbcontext)
        {
            this.dbcontext = dbcontext;
        }
    }
}
