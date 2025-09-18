using CityBreaks.Web.Models;

namespace CityBreaks.Web.Services
{
    public interface ICityService
    {
        ///Exercicio 7
        Task<List<City>> GetAllAsync();

        ///exercicio 8
        Task<City?> GetByNameAsync(string name);

    }
}
