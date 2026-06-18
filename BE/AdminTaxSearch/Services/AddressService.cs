
using AdminTaxSearch.Data;
using AdminTaxSearch.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AdminTaxSearch.Services
{
    public interface IAddressService
    {
        Task<string?> ConvertAddressAsync(string oldAddress);
    }

    public class AddressService : IAddressService
    {
        private readonly AppDbContext _context;

        public AddressService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string?> ConvertAddressAsync(string oldAddress)
        {
            if (string.IsNullOrWhiteSpace(oldAddress))
                return null;

            // Tìm kiếm tương đối dựa trên chuỗi địa chỉ
            var mapping = await _context.WardMappings
                .FirstOrDefaultAsync(w => 
                    (string.IsNullOrEmpty(w.OldWardName) || oldAddress.Contains(w.OldWardName)) &&
                    oldAddress.Contains(w.OldDistrictName!) &&
                    oldAddress.Contains(w.OldProvinceName!));

            if (mapping == null)
                return null;

            return $"{mapping.NewWardName}, {mapping.NewProvinceName}";
        }
    }
}
