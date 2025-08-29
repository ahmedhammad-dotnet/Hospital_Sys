using Microsoft.EntityFrameworkCore;
using The_End.Data;
using The_End.Models;
using The_End.Repository.IRepository;

namespace The_End.Repository
{
    public class DoctorRepository : Repository<Doctor>,IDoctorRepository
    {
        private readonly ApplicationDbContext dbcontext;
        public DoctorRepository(ApplicationDbContext dbcontext) : base(dbcontext)
        {
            this.dbcontext = dbcontext;
        }
    }
}