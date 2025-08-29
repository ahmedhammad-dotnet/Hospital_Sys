using The_End.Data;
using The_End.Models;
using The_End.Repository.IRepository;

namespace The_End.Repository
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        private readonly ApplicationDbContext dbcontext;
        public CartRepository(ApplicationDbContext dbcontext) : base(dbcontext)
        {
            this.dbcontext = dbcontext;
        }
    }
}
