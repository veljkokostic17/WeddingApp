using backend.Dtos.Favorite;

namespace backend.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<FavoriteDto>> GetAllAsync(string userId);
        Task<FavoriteDto?> AddAsync(string userId, int vendorId);
        Task<bool> RemoveAsync(string userId, int vendorId);
        Task<FavoriteDto?> ChosenWeddingVendorSelectAsync(string userId, int vendorId);

    }
}