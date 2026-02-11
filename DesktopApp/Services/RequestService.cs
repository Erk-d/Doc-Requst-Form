using DesktopApp.Data;
using DesktopApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DesktopApp.Services
{
    public class RequestService
    {
        private readonly AppDbContext _context;

        public RequestService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveRequestAsync(RequestModel request)
        {
            _context.Requests.Add(request);
            await _context.SaveChangesAsync();
            return request.Id;
        }

        public async Task<int> UpdateRequestAsync(RequestModel request)
        {
            _context.Requests.Update(request);
            await _context.SaveChangesAsync();
            return request.Id;
        }

        public async Task<string> GetNextEwrNumberAsync()
        {
            // Fetch all EWR numbers to memory to parse (simplest approach for LocalDB text columns)
            // Ideally we'd store EWR as int or use computed column, but parsing works for now.
            var ewrNumbers = await _context.Requests
                                           .Where(r => r.RequestType == "EWR" && !string.IsNullOrEmpty(r.EwrNumber))
                                           .Select(r => r.EwrNumber)
                                           .ToListAsync();

            int maxEwr = 5490; // Default start previous to 5491
            
            foreach (var numStr in ewrNumbers)
            {
                if (int.TryParse(numStr, out int num))
                {
                    if (num > maxEwr) maxEwr = num;
                }
            }

            return (maxEwr + 1).ToString();
        }

        public async Task<List<RequestModel>> GetAllRequestsAsync()
        {
            return await _context.Requests.OrderByDescending(r => r.RequestDate).ToListAsync();
        }
    }
}
