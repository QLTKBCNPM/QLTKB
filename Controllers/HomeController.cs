
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLTKB.Models;
using QLTKB.Data;

namespace QLTKB.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly QLTKBContext _context;

    public HomeController(
        ILogger<HomeController> logger,
        QLTKBContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TongHocPhan = await _context.HocPhan.CountAsync();
        ViewBag.TongGiangVien = await _context.GiangVien.CountAsync();
        ViewBag.TongLopHocPhan = await _context.LopHocPhan.CountAsync();
        ViewBag.TongPhongHoc = await _context.PhongHoc.CountAsync();
        ViewBag.TongSinhVien = await _context.SinhVien.CountAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
