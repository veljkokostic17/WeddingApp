using backend.Data;
using backend.Dtos.Vendor;
using backend.Interfaces;

namespace backend.Services
{
    public class VendorService : IVendorService
    {
        private readonly ApplicationDbContext _context;
        public VendorService(ApplicationDbContext context)
        {
            _context = context;
        }
        public Task<List<VendorDto>> GetAllAsync(int? categoryId)
        {
            throw new NotImplementedException();
        }
        public Task<List<VendorListItemDto>> GetListAsync(int? categoryId)
        {
            throw new NotImplementedException();
        }

        public Task<VendorDto?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();

        }

        public Task<VendorDto> CreateAsync(CreateVendorDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<VendorDto?> UpdateAsync(UpdateVendorDto dto, int id)
        {
            throw new NotImplementedException();
        }
        public Task<VendorDto?> PatchAsync(PatchVendorDto dto, int id)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }


        public Task<VendorPhotoDto?> AddPhotoAsync(CreateVendorPhotoDto dto, int vendorId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeletePhotoAsync(int photoId)
        {
            throw new NotImplementedException();
        }

        public Task<VendorUnavailableDateDto?> AddUnavailableDateAsync(CreateVendorUnavailableDateDto dto, int vendorId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteUnavailableDateAsync(int dateId)
        {
            throw new NotImplementedException();
        }

    }
}