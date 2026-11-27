using backend.Data;
using backend.Dtos.Favorite;
using backend.Interfaces;

namespace backend.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;
        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }
        public Task<List<FavoriteDto>> GetAllAsync(string userId)
        {
            throw new NotImplementedException();
        }
        public Task<FavoriteDto?> AddAsync(string userId, int vendorId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RemoveAsync(string userId, int vendorId)
        {
            throw new NotImplementedException();
        }
        public Task<FavoriteDto?> ChosenWeddingVendorSelectAsync(string userId, int vendorId)
        {
            throw new NotImplementedException();
        }


    }
}