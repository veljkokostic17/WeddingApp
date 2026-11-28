using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using backend.Data;
using backend.Interfaces;
using backend.Mappers;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FavoriteController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;
        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorites = await _favoriteService.GetAllAsync(userId!);



            return Ok(favorites);
        }

        [HttpPost("{vendorId}")]
        public async Task<IActionResult> Add([FromRoute] int vendorId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var created = await _favoriteService.AddAsync(userId!, vendorId);
            if (created == null)
            {
                return BadRequest("Vendor is already in favorites");
            }


            return CreatedAtAction(nameof(GetAll), created);
        }

        [HttpDelete("{vendorId}")]
        public async Task<IActionResult> Remove([FromRoute] int vendorId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var deleted = await _favoriteService.RemoveAsync(userId!, vendorId);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{vendorId}/choose")]
        public async Task<IActionResult> ChosenWeddingVendorSelect([FromRoute] int vendorId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var vendor = await _favoriteService.ChosenWeddingVendorSelectAsync(userId!, vendorId);

            if (vendor == null)
            {
                return NotFound("Vendor does not exist");
            }


            return Ok(vendor);
        }
    }
}
