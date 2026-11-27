using backend.Dtos.Vendor;

namespace backend.Interfaces
{
    public interface IVendorService
    {
        Task<List<VendorDto>> GetAllAsync(int? categoryId);
        Task<List<VendorListItemDto>> GetListAsync(int? categoryId);
        Task<VendorDto?> GetByIdAsync(int id);
        Task<VendorDto> CreateAsync(CreateVendorDto dto);
        Task<VendorDto?> UpdateAsync(UpdateVendorDto dto, int id);
        Task<VendorDto?> PatchAsync(PatchVendorDto dto, int id);
        Task<bool> DeleteAsync(int id);
        Task<VendorPhotoDto?> AddPhotoAsync(CreateVendorPhotoDto dto, int vendorId);
        Task<bool> DeletePhotoAsync(int photoId);
        Task<VendorUnavailableDateDto?> AddUnavailableDateAsync(CreateVendorUnavailableDateDto dto, int vendorId);
        Task<bool> DeleteUnavailableDateAsync(int dateId);
    }
}