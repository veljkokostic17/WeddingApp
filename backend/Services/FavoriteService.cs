using backend.Data;
using backend.Dtos.Favorite;
using backend.Interfaces;
using backend.Mappers;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;
        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<FavoriteDto>> GetAllAsync(string userId)
        {

            var favorites = await _context.Favorites
                .Include(f => f.Vendor).ThenInclude(v => v.Photos.OrderBy(p => p.SortOrder))
                .Include(f => f.Vendor).ThenInclude(v => v.Category)
                .Where(f => f.UserId == userId)
                .AsNoTracking()
                .ToListAsync();

            var favoriteDtos = favorites.Select(f => f.ToFavoriteDto());

            return favoriteDtos.ToList();
        }
        public async Task<FavoriteDto?> AddAsync(string userId, int vendorId)
        {
            var alreadyFavorited = await _context.Favorites.AnyAsync(f => f.UserId == userId && f.VendorId == vendorId);

            if (alreadyFavorited)
            {
                return null;
            }

            var favoriteModel = new Favorite
            {
                UserId = userId,
                VendorId = vendorId,
            };

            _context.Favorites.Add(favoriteModel);
            await _context.SaveChangesAsync();

            var created = await _context.Favorites
                .Include(f => f.Vendor).ThenInclude(v => v.Photos.OrderBy(p => p.SortOrder))
                .Include(f => f.Vendor).ThenInclude(v => v.Category)
                .FirstOrDefaultAsync(f => f.Id == favoriteModel.Id);

            return created!.ToFavoriteDto();
        }


        public async Task<bool> RemoveAsync(string userId, int vendorId)
        {


            var favoriteModel = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.VendorId == vendorId);

            if (favoriteModel == null)
            {
                return false;
            }


            _context.Favorites.Remove(favoriteModel);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<FavoriteDto?> ChosenWeddingVendorSelectAsync(string userId, int vendorId)
        {
            var vendor = await _context.Vendors
                .Include(v => v.Photos.OrderBy(p => p.SortOrder))
                .Include(v => v.Category)
                .FirstOrDefaultAsync(v => v.Id == vendorId);

            if (vendor == null)
            {
                return null;
            }

            var target = await _context.Favorites
                       .FirstOrDefaultAsync(f => f.UserId == userId && f.VendorId == vendorId);

            if (target == null)
            {
                target = new Favorite { UserId = userId, VendorId = vendorId };
                _context.Favorites.Add(target);
            }



            var siblings = await _context.Favorites
                .Where(f => f.UserId == userId
                            && f.Vendor.CategoryId == vendor.CategoryId
                            && f.VendorId != vendorId)
                .ToListAsync();


            foreach (var fav in siblings)
            {
                fav.IsChosen = false;
            }

            target.IsChosen = true;

            await _context.SaveChangesAsync();

            return target.ToFavoriteDto();
        }


    }
}