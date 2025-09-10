using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.Models;
using HospitalManagement.Services;

namespace HospitalManagement.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly INotificationService _notificationService;

    public HomeController(ILogger<HomeController> logger, INotificationService notificationService)
    {
        _logger = logger;
        _notificationService = notificationService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Analytics()
    {
        return View();
    }

    public IActionResult Reports()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> RefreshDashboardStats()
    {
        try
        {
            await _notificationService.UpdateDashboardStatsAsync();
            return Json(new { success = true, message = "Dashboard stats updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating dashboard stats");
            return Json(new { success = false, message = "Error updating dashboard stats" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SendTestNotification()
    {
        try
        {
            await _notificationService.BroadcastNotificationAsync(
                "Test Notification",
                "This is a test notification to demonstrate real-time functionality.",
                "info",
                "medium"
            );
            return Json(new { success = true, message = "Test notification sent" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending test notification");
            return Json(new { success = false, message = "Error sending test notification" });
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
