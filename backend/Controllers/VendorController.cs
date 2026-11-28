using backend.Data;
using backend.Dtos.Vendor;
using backend.Helpers;
using backend.Interfaces;
using backend.Mappers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorController : ControllerBase
    {

        private readonly IVendorService _vendorService;
        private readonly ICategoryService _categoryService;

        public VendorController(IVendorService vendorService, ICategoryService categoryService)
        {
            _vendorService = vendorService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? categoryId)
        {

            var vendors = await _vendorService.GetAllAsync(categoryId);

            return Ok(vendors);
        }


        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] int? categoryId)
        {
            var vendors = await _vendorService.GetListAsync(categoryId);

            return Ok(vendors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var vendor = await _vendorService.GetByIdAsync(id);

            if (vendor == null)
            {
                return NotFound();
            }

            return Ok(vendor);

        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVendorDto vendorDto)
        {
            var categoryExists = await _categoryService.ExistsAsync(vendorDto.CategoryId);

            if (!categoryExists)
            {
                return BadRequest("Category does not exist.");
            }

            var vendor = await _vendorService.CreateAsync(vendorDto);

            return CreatedAtAction(nameof(GetById), new { id = vendor.Id }, vendor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateVendorDto updateDto)
        {

            var categoryExists = await _categoryService.ExistsAsync(updateDto.CategoryId);

            if (!categoryExists)
            {
                return BadRequest("Category does not exist.");
            }


            var vendor = await _vendorService.UpdateAsync(updateDto, id);

            if (vendor == null)
            {
                return NotFound();
            }

            return Ok(vendor);
        }


        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] PatchVendorDto patchDto)
        {
            if (patchDto.CategoryId != null)
            {

                var categoryExists = await _categoryService.ExistsAsync(patchDto.CategoryId.Value);

                if (!categoryExists)
                {
                    return BadRequest("Category does not exist.");
                }
            }

            var vendor = await _vendorService.PatchAsync(patchDto, id);
            if (vendor == null)
            {
                return NotFound();
            }


            return Ok(vendor);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _vendorService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();

        }

        //PHOTO REGULATION 
        [HttpPost("{vendorId}/photos")]

        public async Task<IActionResult> AddPhoto([FromRoute] int vendorId, [FromBody] CreateVendorPhotoDto photoDto)
        {
            var vendor = await _vendorService.AddPhotoAsync(photoDto, vendorId);

            if (vendor == null)
            {
                return NotFound("Vendor does not exist");
            }

            return CreatedAtAction(nameof(GetById), new { id = vendorId }, vendor);
        }

        [HttpDelete("{vendorId}/photos/{photoId}")]
        public async Task<IActionResult> DeletePhoto([FromRoute] int photoId)
        {
            var deleted = await _vendorService.DeletePhotoAsync(photoId);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
        // UNAVAILABLE DATES REGULATION\
        [HttpPost("{vendorId}/dates")]
        public async Task<IActionResult> AddUnavailableDate([FromRoute] int vendorId, [FromBody] CreateVendorUnavailableDateDto dateDto)
        {

            var vendorDate = await _vendorService.AddUnavailableDateAsync(dateDto, vendorId);
            if (vendorDate == null)
            {
                return NotFound("Vendor does not exist");
            }

            return CreatedAtAction(nameof(GetById), new { id = vendorId }, vendorDate);
        }

        [HttpDelete("{vendorId}/dates/{dateId}")]
        public async Task<IActionResult> DeleteUnavailableDate([FromRoute] int dateId)
        {
            var deleted = await _vendorService.DeleteUnavailableDateAsync(dateId);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}