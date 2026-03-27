using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models;
using MyWebStore.Repositories.StatisticRepo;

namespace MyWebStore.Controllers;

/// <summary>
/// The StatisticsController is responsible for handling requests related to statistical data about products and orders in the web store. 
/// It retrieves data such as top-selling products, least-selling products, and recent orders to provide insights into sales performance. 
/// The controller uses an IStatisticsRepository to access the necessary data from the database and passes it to the view for display.
/// </summary>
/*public class StatisticsController : Controller
{
    private readonly IStatisticsRepository _statisticsRepository;

    public StatisticsController(IStatisticsRepository statisticsRepository)
    {
        _statisticsRepository = statisticsRepository;
    }

    // The Index action method retrieves statistical data about top-selling products, least-selling products, and recent orders from the last month.
    public async Task<IActionResult> Index(int currentPage = 1)
    {
        currentPage = Math.Max(currentPage, 1);

        int totalPages = await _statisticsRepository.TotalPagesCountAsync();

        if (totalPages > 0 && currentPage > totalPages)
        {
            currentPage = totalPages;
        }

        StatisticsViewModel statisticViewModel = new()
        {
            TopSellingProducts = await _statisticsRepository.GetTopSellingProductsAsync(),
            LeastSellingProducts = await _statisticsRepository.GetLeastSellingProductsAsync(),
            LastMonthOrders = await _statisticsRepository.GetLastMonthOrdersAsync(currentPage),
            TotalPages = totalPages,
            CurrentPage = currentPage
        };

        return View(statisticViewModel);
    }
}*/
