namespace CityBreaks.Web.Models
{
    public class City
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CountryId { get; set; }

        //exercicio 3
        public Country Country { get; set; } = null;

        //exercicio 4
        public List<Property> Properties { get; set; } = new();
    }
}
