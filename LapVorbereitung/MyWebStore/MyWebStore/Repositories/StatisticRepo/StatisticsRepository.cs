/*using Microsoft.EntityFrameworkCore;
using MyWebStore.Models;

namespace MyWebStore.Repositories.StatisticRepo;
/// <summary>
/// The StatisticsRepository class provides methods to retrieve statistical data about product sales and recent orders from the database. 
/// The repository uses Entity Framework Core to query the database and return results in the form of ProductSales and RecentOrder view models. 
/// </summary>
public class StatisticsRepository : IStatisticsRepository
{
	private readonly AppDbContext _context;
	private readonly ILogger<StatisticsRepository> _logger;
	private const int LastMonthOrdersPageSize = 10;
	private const int RecentOrdersMonthsRange = 1;//if you want to change the range of recent orders, you can adjust this constant to the desired number. In this case it is 1 month.
	//DateTime fourWeeksAgo = DateTime.UtcNow.AddDays(-28); // Calculate the date four weeks ago from the current date
	public StatisticsRepository(AppDbContext context, ILogger<StatisticsRepository> logger)
	{
		_context = context;
		_logger = logger;
	}

    // Retrieves top 5 selling products based on total sold quantity.
	public async Task<List<ProductSales>> GetTopSellingProductsAsync()
	{
		try
		{
			return await _context.OrderDetails
				.AsNoTracking()
				.Include(detail => detail.Product)
				.GroupBy(detail => detail.Product.Name)
				.Select(group => new ProductSales
				{
					ProductName = group.Key,
					TotalSoldQuantity = group.Sum(item => item.Quantity),
					OrderCount = group.Select(item => item.OrderId).Distinct().Count()
				})
				.OrderByDescending(item => item.TotalSoldQuantity)
				.ThenBy(item => item.ProductName)
				.Take(5)
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving top selling products.");
			throw;
		}
	}

    // Retrieves least 5 selling products based on total sold quantity.
	public async Task<List<ProductSales>> GetLeastSellingProductsAsync()
	{
		try
		{
			return await _context.OrderDetails
				.AsNoTracking()
				.Include(detail => detail.Product)
				.GroupBy(detail => detail.Product.Name)
				.Select(group => new ProductSales
				{
					ProductName = group.Key,
					TotalSoldQuantity = group.Sum(item => item.Quantity),
					OrderCount = group.Select(item => item.OrderId).Distinct().Count()
				})
				.OrderBy(item => item.TotalSoldQuantity)
				.ThenBy(item => item.ProductName)
				.Take(5)
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving least selling products.");
			throw;
		}
	}

    // Retrieves recent orders from the last month, including order ID, date, user ID, and total amount.
	public async Task<List<RecentOrder>> GetLastMonthOrdersAsync(int currentPage = 1)
	{
		try
		{
			DateTime oneMonthAgo = DateTime.UtcNow.AddMonths(-RecentOrdersMonthsRange);
            //DateTime fourWeeksAgo = DateTime.UtcNow.AddDays(-28); // Calculate the date four weeks ago from the current date

			int totalPages = await TotalPagesCountAsync();
			if (totalPages == 0)
			{
				return new List<RecentOrder>();
			}

			currentPage = Math.Max(currentPage, 1);
			if (currentPage > totalPages)
			{
				currentPage = totalPages;
			}

			return await _context.Orders
				.AsNoTracking()
				.Where(order => order.OrderDate >= oneMonthAgo)
				.OrderByDescending(order => order.OrderDate)
				.Skip((currentPage - 1) * LastMonthOrdersPageSize)
				.Take(LastMonthOrdersPageSize)
				.Select(order => new RecentOrder
				{
					OrderId = order.Id,
					OrderDate = order.OrderDate,
					UserId = order.UserId,
					Total = order.Total
				})
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving last month orders.");
			throw;
		}
	}

	// Calculates the total number of pages for recent orders based on the total count of orders in the last month and the defined page size.
	public async Task<int> TotalPagesCountAsync()
	{
		DateTime oneMonthAgo = DateTime.UtcNow.AddMonths(-RecentOrdersMonthsRange);
		try
		{
			int totalOrderCount = await _context.Orders
				.AsNoTracking()
				.Where(order => order.OrderDate >= oneMonthAgo)
				.CountAsync();

			return (int)Math.Ceiling(totalOrderCount / (double)LastMonthOrdersPageSize);
		}
		catch(Exception ex)
		{
			_logger.LogError(ex, "An error occurred while calculating last month orders page count.");
			throw;
		}
	}
}*/