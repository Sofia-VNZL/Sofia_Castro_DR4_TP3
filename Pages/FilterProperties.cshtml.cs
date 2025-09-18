using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages
{
    public class FilterPropertiesModel : PageModel
    {
        private readonly PropertyService _propertyService;

        public FilterPropertiesModel(PropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        public List<Property> Properties { get; set; }

        public async Task OnGetAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName)
        {
            Properties = await _propertyService.GetFilteredAsync(minPrice, maxPrice, cityName, propertyName);
        }
    }

}
