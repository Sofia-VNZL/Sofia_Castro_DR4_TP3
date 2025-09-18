using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class CityDetailsModel : PageModel
    {

        private readonly ICityService _cityService;
        private readonly IPropertyService _propertyService; //agregado que fiz do exercicio 11 para deixar ordenado
        public CityDetailsModel(ICityService cityService, IPropertyService propertyService)
        {
            _cityService = cityService;
            _propertyService = propertyService;

        }

        [BindProperty(SupportsGet = true)]
        public string Name { get; set; } = null!;

        public City? City { get; set; }


        public async Task OnGetAsync()  
        {
            City = await _cityService.GetByNameAsync(Name);
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _propertyService.DeleteAsync(id);

            return RedirectToPage(new { name = City?.Name });
        }


    }
}
