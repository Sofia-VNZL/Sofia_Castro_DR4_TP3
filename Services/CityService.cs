using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class CityService : ICityService
    {
        ///exercicio 7
        private readonly CityBreaksContext _context;

        public CityService(CityBreaksContext context)
        {

            _context = context;   
        }

        public async Task<List<City>> GetAllAsync()
        {
             
            return await _context.Cities

                .Include(c => c.Country)
                .Include(c => c.Properties)
                .ToListAsync();
        }

        ///exercicio 8
        public async Task<City?> GetByNameAsync(string name)
        {

            return await _context.Cities

                .Include(c => c.Properties.Where(p => p.DeletedAt == null))// + exercicio 11
                .Include(c => c.Country)
                .Include(c => c.Properties)
                .FirstOrDefaultAsync(c => EF.Functions.Collate(c.Name, "NOCASE") == name);
        }
    }
}
