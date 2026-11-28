using backend.Data;
using backend.Dtos.Vendor;
using backend.Helpers;
using backend.Interfaces;
using backend.Mappers;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class VendorService : IVendorService
    {
        private readonly ApplicationDbContext _context;
        public VendorService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<VendorDto>> GetAllAsync(int? categoryId)
        {
            var query = _context.Vendors.AsNoTracking().WithDetails().Where(v => v.IsActive);

            if (categoryId.HasValue)
                query = query.Where(v => v.CategoryId == categoryId.Value);

            var vendors = await query.ToListAsync();

            return vendors.Select(v => v.ToVendorDto()).ToList();
        }
        public async Task<List<VendorListItemDto>> GetListAsync(int? categoryId)
        {
            var query = _context.Vendors
               .AsNoTracking()
               .Include(v => v.Photos.OrderBy(p => p.SortOrder))
               .Where(v => v.IsActive);

            if (categoryId.HasValue)
                query = query.Where(v => v.CategoryId == categoryId.Value);

            var vendors = await query.ToListAsync();

            return vendors.Select(v => v.ToVendorListItemDto()).ToList();
        }

        public async Task<VendorDto?> GetByIdAsync(int id)
        {
            var vendor = await _context.Vendors.AsNoTracking().WithDetails().Where(v => v.IsActive).FirstOrDefaultAsync(v => v.Id == id);

            if (vendor == null)
            {
                return null;
            }
            else
            {
                return vendor.ToVendorDto();
            }

        }

        public async Task<VendorDto> CreateAsync(CreateVendorDto vendorDto)
        {

            var vendorModel = vendorDto.ToVendorFromCreateDTO();
            _context.Vendors.Add(vendorModel);
            await _context.SaveChangesAsync();

            var created = await _context.Vendors
                .WithDetails()
                .FirstOrDefaultAsync(v => v.Id == vendorModel.Id);

            return created!.ToVendorDto();
        }

        public async Task<VendorDto?> UpdateAsync(UpdateVendorDto updateDto, int id)
        {
            var vendorModel = await _context.Vendors.FirstOrDefaultAsync(u => u.Id == id);

            if (vendorModel == null)
            {
                return null;
            }

            vendorModel.Name = updateDto.Name;
            vendorModel.Description = updateDto.Description;
            vendorModel.Address = updateDto.Address;
            vendorModel.Phone = updateDto.Phone;
            vendorModel.Email = updateDto.Email;
            vendorModel.InstagramUrl = updateDto.InstagramUrl;
            vendorModel.CategoryId = updateDto.CategoryId;
            vendorModel.IsActive = updateDto.IsActive;
            vendorModel.Capacity = updateDto.Capacity;
            vendorModel.TableSize = updateDto.TableSize;
            vendorModel.Offerings = updateDto.Offerings;

            await _context.SaveChangesAsync();

            var created = await _context.Vendors
               .WithDetails()
               .FirstOrDefaultAsync(v => v.Id == vendorModel.Id);

            return created!.ToVendorDto();
        }
        public async Task<VendorDto?> PatchAsync(PatchVendorDto patchDto, int id)
        {
            var vendorModel = await _context.Vendors.FirstOrDefaultAsync(u => u.Id == id);

            if (vendorModel == null)
            {
                return null;
            }


            if (patchDto.Name != null) vendorModel.Name = patchDto.Name;
            if (patchDto.Description != null) vendorModel.Description = patchDto.Description;
            if (patchDto.Address != null) vendorModel.Address = patchDto.Address;
            if (patchDto.Phone != null) vendorModel.Phone = patchDto.Phone;
            if (patchDto.Email != null) vendorModel.Email = patchDto.Email;
            if (patchDto.InstagramUrl != null) vendorModel.InstagramUrl = patchDto.InstagramUrl;
            if (patchDto.CategoryId != null) vendorModel.CategoryId = patchDto.CategoryId.Value;
            if (patchDto.IsActive != null) vendorModel.IsActive = patchDto.IsActive.Value;
            if (patchDto.Capacity != null) vendorModel.Capacity = patchDto.Capacity.Value;
            if (patchDto.TableSize != null) vendorModel.TableSize = patchDto.TableSize;
            if (patchDto.Offerings != null) vendorModel.Offerings = patchDto.Offerings;

            await _context.SaveChangesAsync();

            var updated = await _context.Vendors
                .WithDetails()
                .FirstOrDefaultAsync(v => v.Id == vendorModel.Id);

            return updated!.ToVendorDto();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var vendorModel = await _context.Vendors.FirstOrDefaultAsync(u => u.Id == id);

            if (vendorModel == null)
            {
                return false;
            }

            _context.Vendors.Remove(vendorModel);
            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<VendorPhotoDto?> AddPhotoAsync(CreateVendorPhotoDto photoDto, int vendorId)
        {
            var vendorExists = await _context.Vendors.AnyAsync(u => u.Id == vendorId);
            if (!vendorExists)
            {
                return null;
            }

            var photoModel = photoDto.ToVendorPhotoFromCreateDto(vendorId);
            _context.Photos.Add(photoModel);
            await _context.SaveChangesAsync();

            return photoModel.ToVendorPhotoDto();
        }

        public async Task<bool> DeletePhotoAsync(int photoId)
        {
            var photoModel = await _context.Photos.FirstOrDefaultAsync(p => p.Id == photoId);

            if (photoModel == null)
            {
                return false;
            }

            _context.Photos.Remove(photoModel);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<VendorUnavailableDateDto?> AddUnavailableDateAsync(CreateVendorUnavailableDateDto dateDto, int vendorId)
        {
            var vendor = await _context.Vendors.AnyAsync(u => u.Id == vendorId);
            if (!vendor)
            {
                return null;
            }

            var dateModel = dateDto.ToVendorUnavailableDateFromCreateDto(vendorId);
            _context.VendorUnavailableDates.Add(dateModel);
            await _context.SaveChangesAsync();


            return dateModel.ToVendorUnavailableDateDto();
        }

        public async Task<bool> DeleteUnavailableDateAsync(int dateId)
        {
            var dateModel = await _context.VendorUnavailableDates.FirstOrDefaultAsync(v => v.Id == dateId);

            if (dateModel == null)
            {
                return false;
            }

            _context.VendorUnavailableDates.Remove(dateModel);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
