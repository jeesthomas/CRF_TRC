using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Crf_Track.Models;
using Crf_Track.Data;

public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            ViewBag.TotalCRFs = await _context.CRF_ADDCRFs.CountAsync();

            ViewBag.ApprovedCRFs = await _context.CRF_ADDCRFs
                .Where(c => c.CrfCeoStatus == "Approved")
                .CountAsync();

           
            ViewBag.RejectedCRFs = await _context.CRF_ADDCRFs
                .Where(c => c.CrfCeoStatus == "Rejected")
                .CountAsync();

            ViewBag.PendingCRFs = await _context.CRF_ADDCRFs
                .Where(c => string.IsNullOrEmpty(c.CrfCeoStatus))
                .CountAsync();

            ViewBag.CompletedCRFs = await _context.CRF_ADDCRFs
                .Where(c => c.CrfDevStatus == "Completed")
                .CountAsync();

            return View();
        }
        catch (Exception ex)
        {
            ViewBag.ErrorMessage = "Error retrieving dashboard data: " + ex.Message;
            return View();
        }
    }
}

