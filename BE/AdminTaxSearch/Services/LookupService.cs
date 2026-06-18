using AdminTaxSearch.Data;
using AdminTaxSearch.Models;
using AdminTaxSearch.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace AdminTaxSearch.Services
{
    public interface ILookupService
    {
        Task<PersonInfoDto?> LookupPersonAsync(PersonLookupDto dto);
        Task<BusinessInfoDto?> LookupBusinessAsync(BusinessLookupDto dto);
        Task<WardMapping?> LookupAdministrativeAsync(string query);
    }

    public class LookupService : ILookupService
    {
        private readonly AppDbContext _db;

        public LookupService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PersonInfoDto?> LookupPersonAsync(PersonLookupDto dto)
        {
            IQueryable<PersonalInfo> query = _db.PersonalInfos;

            if (!string.IsNullOrEmpty(dto.IdNumber))
            {
                query = query.Where(p => p.Idnumber == dto.IdNumber);
            }
            else if (!string.IsNullOrEmpty(dto.TaxId))
            {
                query = query.Where(p => p.TaxId == dto.TaxId);
            }
            else
            {
                return null;
            }

            var person = await query.FirstOrDefaultAsync();

            // Fallback: Nếu tìm theo IdNumber không thấy, thử tìm theo TaxId (trường hợp user nhập MST vào ô ID)
            if (person == null && !string.IsNullOrEmpty(dto.IdNumber))
            {
                person = await _db.PersonalInfos.FirstOrDefaultAsync(p => p.TaxId == dto.IdNumber);
            }

            if (person == null) return null;

            return new PersonInfoDto
            {
                PersonId = person.PersonId,
                FullName = person.FullName,
                IdNumber = person.Idnumber,
                TaxId = person.TaxId,
                DateOfBirth = person.DateOfBirth,
                Address = person.Address,
                Occupation = person.Occupation,
                UpdateDate = person.UpdateDate
            };
        }

        public async Task<BusinessInfoDto?> LookupBusinessAsync(BusinessLookupDto dto)
        {
            if (string.IsNullOrEmpty(dto.TaxId)) return null;

            var business = await _db.BusinessInfos
                .FirstOrDefaultAsync(b => b.TaxId == dto.TaxId);

            if (business == null) return null;

            return new BusinessInfoDto
            {
                BusinessId = business.BusinessId,
                BusinessName = business.BusinessName,
                TaxId = business.TaxId,
                HeadOffice = business.HeadOffice,
                Representative = business.Representative,
                BusinessField = business.BusinessField,
                BusinessType = business.BusinessType,
                Address = business.Address,
                FoundingDate = business.FoundingDate,
                Status = business.Status
            };
        }

        public async Task<WardMapping?> LookupAdministrativeAsync(string query)
        {
            // 1. Pre-process
            string cleanQuery = query.ToLower()
                .Replace("hành chính mới là gì", "")
                .Replace("hành chính mới", "")
                .Replace("tên mới là gì", "")
                .Replace("đổi tên thành gì", "")
                .Replace("là gì", "")
                .Replace("cho biết", "")
                .Replace("tra cứu", "")
                .Trim();

            // 2. Tách chuỗi thông minh
            string ward = "", district = "", province = "";
            string processQuery = cleanQuery.Replace(",", " , ");

            if (cleanQuery.Contains(","))
            {
                var parts = cleanQuery.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                ward = parts.Length >= 1 ? parts[0] : "";
                district = parts.Length >= 2 ? parts[1] : "";
                province = parts.Length >= 3 ? parts[2] : "";
            }
            else
            {
                int provinceIndex = -1;
                string[] provinceKeys = { "tỉnh ", "thành phố ", "tp ", "tp. " };
                foreach (var key in provinceKeys)
                {
                    int idx = processQuery.LastIndexOf(key);
                    if (idx > 0)
                    {
                        provinceIndex = idx;
                        break;
                    }
                }

                if (provinceIndex != -1)
                {
                    province = processQuery.Substring(provinceIndex).Trim();
                    string leftPart = processQuery.Substring(0, provinceIndex).Trim();

                    int districtIndex = -1;
                    string[] districtKeys = { "quận ", "huyện ", "thị xã ", "tx ", "thành phố " };
                    foreach (var key in districtKeys)
                    {
                        int idx = leftPart.LastIndexOf(key);
                        if (idx >= 0)
                        {
                            districtIndex = idx;
                            break;
                        }
                    }

                    if (districtIndex != -1)
                    {
                        district = leftPart.Substring(districtIndex).Trim();
                        ward = leftPart.Substring(0, districtIndex).Trim();
                    }
                    else
                    {
                        // Không tìm thấy từ khóa quận.
                        // Kiểm tra xem phần còn lại có phải là Phường/Xã không?
                        string[] wardKeys = { "phường ", "xã ", "thị trấn " };
                        bool isWard = wardKeys.Any(k => leftPart.ToLower().StartsWith(k));

                        if (isWard)
                        {
                            ward = leftPart;
                            district = ""; // Khuyết quận
                        }
                        else
                        {
                            var subParts = leftPart.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (subParts.Length >= 2) district = leftPart;
                            else ward = leftPart;
                        }
                    }
                }
                else
                {
                    int districtIndex = -1;
                    string[] districtKeys = { "quận ", "huyện ", "thị xã ", "tx " };
                    foreach (var key in districtKeys)
                    {
                        int idx = processQuery.LastIndexOf(key);
                        if (idx >= 0)
                        {
                            districtIndex = idx;
                            break;
                        }
                    }

                    if (districtIndex != -1)
                    {
                        district = processQuery.Substring(districtIndex).Trim();
                        ward = processQuery.Substring(0, districtIndex).Trim();
                    }
                    else
                    {
                        ward = processQuery;
                    }
                }
            }

            // Helper: Xóa prefix
            string CleanPrefix(string s)
            {
                if (string.IsNullOrEmpty(s)) return "";
                s = s.ToLower();
                string[] prefixes = { "phường ", "xã ", "thị trấn ", "quận ", "huyện ", "thành phố ", "thị xã ", "tỉnh ", "tp ", "tp. ", "tx " };
                foreach (var p in prefixes)
                {
                    if (s.StartsWith(p)) 
                    {
                        s = s.Substring(p.Length).Trim();
                        break;
                    }
                }
                return s;
            }

            // Helper: Xóa dấu
            string RemoveAccents(string text)
            {
                if (string.IsNullOrEmpty(text)) return text;
                string[] arr1 = new string[] { "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",  
                "đ",  
                "é", "è", "ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ",  
                "í", "ì", "ỉ", "ĩ", "ị",  
                "ó", "ò", "ỏ", "õ", "ọ", "ô", "ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ", "ợ",  
                "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử", "ữ", "ự",  
                "ý", "ỳ", "ỷ", "ỹ", "ỵ"};  
                string[] arr2 = new string[] { "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",  
                "d",  
                "e", "e", "e", "e", "e", "e", "e", "e", "e", "e", "e",  
                "i", "i", "i", "i", "i",  
                "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o",  
                "u", "u", "u", "u", "u", "u", "u", "u", "u", "u", "u",  
                "y", "y", "y", "y", "y"};  
                for (int i = 0; i < arr1.Length; i++)  
                {  
                    text = text.Replace(arr1[i], arr2[i]);  
                    text = text.Replace(arr1[i].ToUpper(), arr2[i].ToUpper());  
                }  
                return text;  
            }

            string coreWard = RemoveAccents(CleanPrefix(ward));
            string coreDistrict = RemoveAccents(CleanPrefix(district));
            string coreProvince = RemoveAccents(CleanPrefix(province));

            if (string.IsNullOrEmpty(coreWard)) return null;

            // 3. Tìm kiếm "lỏng" (Fuzzy Search)
            var candidates = await _db.WardMappings
                .Where(w => w.OldWardName.Contains(ward) || w.OldWardName.Contains(coreWard)) 
                .Take(50)
                .ToListAsync();

            // 4. Lọc in-memory
            var match = candidates.FirstOrDefault(w => 
            {
                string dbWard = RemoveAccents(w.OldWardName.ToLower());
                string dbDistrict = RemoveAccents(w.OldDistrictName.ToLower());
                string dbProvince = RemoveAccents(w.OldProvinceName.ToLower());

                bool wardMatch = dbWard.Contains(coreWard);
                
                // Check District
                bool districtMatch = string.IsNullOrEmpty(coreDistrict) || dbDistrict.Contains(coreDistrict);

                // Check Province
                // Logic mới: Nếu Province user nhập vào KHÔNG khớp với DB Province, 
                // THÌ kiểm tra xem nó có khớp với DB District không (trường hợp "TP Cao Lãnh" bị nhận nhầm là Tỉnh)
                bool provinceMatch = string.IsNullOrEmpty(coreProvince) || dbProvince.Contains(coreProvince);

                if (!provinceMatch && string.IsNullOrEmpty(coreDistrict))
                {
                    // Fallback: User nhập "Phường X TP Y", parser tưởng Y là Tỉnh, nhưng thực ra Y là Quận/TP thuộc tỉnh
                    if (dbDistrict.Contains(coreProvince))
                    {
                        provinceMatch = true;
                    }
                }

                return wardMatch && districtMatch && provinceMatch;
            });

            return match;
        }
    }
}