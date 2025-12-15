using System.Collections.Generic;

namespace EcoRent.Models
{
    public class VehicleListViewModel
    {
        public IEnumerable<VehicleViewModel> Vehicles { get; set; } = new List<VehicleViewModel>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public string? Query { get; set; }
        public string? FuelType { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
