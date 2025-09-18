using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    
    ///exercicio 7
    private readonly ICityService _cityService;

    public List<City> Cities { get; set; } = new();
    public IndexModel(ICityService cityService, ILogger<IndexModel> logger)
    {
        _cityService = cityService;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        Cities = await _cityService.GetAllAsync();
    }
}
