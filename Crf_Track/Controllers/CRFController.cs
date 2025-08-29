using Crf_Track.Data;
using Crf_Track.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClosedXML.Excel;
using System.Text;




namespace Crf_Track.Controllers
{
    public class CRFController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CRFController> _logger;

        public CRFController(ApplicationDbContext context, ILogger<CRFController> logger)
        {
            _context = context;
            _logger = logger;
        }


        // GET: Add CRF Form
        public IActionResult Addcrf()
        {
            return View();
        }

        // POST: Add CRF
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Addcrf(CRF_ADDCRF crf)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogError(error.ErrorMessage);
                }
                return View(crf);
            }

            // Set initial statuses for approval
            crf.Status = "Pending";
            crf.CrfItcStatus = "Pending";
            crf.CrfCtoStatus = "Pending";
            crf.CrfCeoStatus = "Pending";

            _context.CRF_ADDCRFs.Add(crf);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"CRF with ID {crf.CrfId} added successfully.");
            return RedirectToAction(nameof(Status));
        }

        // GET: Status - Display all CRFs
        public async Task<IActionResult> Status()
        {
            var crfList = await _context.CRF_ADDCRFs.ToListAsync();
            return View(crfList);
        }

        // GET: CRF Details
        public async Task<IActionResult> Details(int id)
        {
            var crf = await _context.CRF_ADDCRFs.FirstOrDefaultAsync(c => c.CrfId == id);
            if (crf == null)
            {
                _logger.LogWarning($"CRF with ID {id} not found.");
                return NotFound();
            }
            return View(crf);
        }

        // GET: Approval - Display CRFs pending approval based on current user role
        public async Task<IActionResult> Approval()
        {
            var currentRole = HttpContext.Session.GetString("UserRole") ?? string.Empty;
            IQueryable<CRF_ADDCRF> query = _context.CRF_ADDCRFs;

            if (currentRole.Trim().ToUpper() == "IT COORDINATOR")
            {
                query = query.Where(c => c.CrfItcStatus != null && c.CrfItcStatus.Trim().ToUpper() == "PENDING");
            }
            else if (currentRole.Trim().ToUpper() == "CTO")
            {
                query = query.Where(c => c.CrfItcStatus != null && c.CrfItcStatus.Trim().ToUpper() == "APPROVED" &&
                                           c.CrfCtoStatus != null && c.CrfCtoStatus.Trim().ToUpper() == "PENDING");
            }
            else if (currentRole.Trim().ToUpper() == "CEO")
            {
                query = query.Where(c => c.CrfItcStatus != null && c.CrfItcStatus.Trim().ToUpper() == "APPROVED" &&
                                           c.CrfCtoStatus != null && c.CrfCtoStatus.Trim().ToUpper() == "APPROVED" &&
                                           (string.IsNullOrEmpty(c.CrfCeoStatus) || c.CrfCeoStatus.Trim().ToUpper() == "PENDING"));
            }
            else
            {
                query = Enumerable.Empty<CRF_ADDCRF>().AsQueryable();
            }

            var pendingCrfs = await query.ToListAsync();
            return View(pendingCrfs);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var currentRole = HttpContext.Session.GetString("UserRole") ?? string.Empty;
            var crf = await _context.CRF_ADDCRFs.FindAsync(id);
            if (crf != null)
            {
                if (currentRole.Trim().ToUpper() == "IT COORDINATOR" && crf.CrfItcStatus.Trim().ToUpper() == "PENDING")
                {
                    crf.CrfItcStatus = "Approved";
                    _logger.LogInformation($"CRF with ID {id} approved by IT Coordinator.");
                }
                else if (currentRole.Trim().ToUpper() == "CTO" &&
                         crf.CrfItcStatus.Trim().ToUpper() == "APPROVED" &&
                         crf.CrfCtoStatus.Trim().ToUpper() == "PENDING")
                {
                    crf.CrfCtoStatus = "Approved";
                    _logger.LogInformation($"CRF with ID {id} approved by CTO.");
                }
                else if (currentRole.Trim().ToUpper() == "CEO" &&
                         crf.CrfItcStatus.Trim().ToUpper() == "APPROVED" &&
                         crf.CrfCtoStatus.Trim().ToUpper() == "APPROVED" &&
                         (string.IsNullOrEmpty(crf.CrfCeoStatus) || crf.CrfCeoStatus.Trim().ToUpper() == "PENDING"))
                {
                    crf.CrfCeoStatus = "Approved";
                    crf.Status = "Approved"; // Final overall status
                    _logger.LogInformation($"CRF with ID {id} approved by CEO.");
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Approval");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var currentRole = HttpContext.Session.GetString("UserRole") ?? string.Empty;
            var crf = await _context.CRF_ADDCRFs.FindAsync(id);
            if (crf != null)
            {
                if (currentRole.Trim().ToUpper() == "IT COORDINATOR" && crf.CrfItcStatus.Trim().ToUpper() == "PENDING")
                {
                    crf.CrfItcStatus = "Rejected";
                    crf.Status = "Rejected";
                    _logger.LogInformation($"CRF with ID {id} rejected by IT Coordinator.");
                }
                else if (currentRole.Trim().ToUpper() == "CTO" &&
                         crf.CrfItcStatus.Trim().ToUpper() == "APPROVED" &&
                         crf.CrfCtoStatus.Trim().ToUpper() == "PENDING")
                {
                    crf.CrfCtoStatus = "Rejected";
                    crf.Status = "Rejected";
                    _logger.LogInformation($"CRF with ID {id} rejected by CTO.");
                }
                else if (currentRole.Trim().ToUpper() == "CEO" &&
                         (string.IsNullOrEmpty(crf.CrfCeoStatus) || crf.CrfCeoStatus.Trim().ToUpper() == "PENDING"))
                {
                    crf.CrfCeoStatus = "Rejected";
                    crf.Status = "Rejected";
                    _logger.LogInformation($"CRF with ID {id} rejected by CEO.");
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Approval");
        }

        [HttpPost]
        public async Task<IActionResult> SearchCrf(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return PartialView("_CrfListPartial", Enumerable.Empty<CRF_ADDCRF>());
            }
            var crfs = await _context.CRF_ADDCRFs
                .Where(c => c.CrfId.ToString().Contains(searchTerm))
                .ToListAsync();
            return PartialView("_CrfListPartial", crfs);
        }



        [HttpGet]
        public async Task<IActionResult> AssignList()
        {
            try
            {
                var currentRole = HttpContext.Session.GetString("UserRole")?.Trim().ToUpper();
                if (currentRole != "TECH LEAD")
                {
                    return RedirectToAction("Index", "Home");
                }

                var approvedCrfs = await _context.CRF_ADDCRFs
                    .Where(c => c.CrfCeoStatus == "Approved" &&
                           (string.IsNullOrEmpty(c.CrfAssignedDev) || c.CrfAssignedDev == ""))
                    .ToListAsync();

                var developers = await _context.CRF_USERLOGINs
                    .Where(u => u.EmpRole.Trim().ToUpper() == "DEVELOPER")
                    .Select(u => new SelectListItem
                    {
                        Value = u.EmpCode.ToString(),
                        Text = u.EmpName
                    })
                    .ToListAsync();

                ViewBag.Developers = developers;
                return View(approvedCrfs);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AssignList: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignDeveloper(int crfId, string developerId)
        {
            try
            {
                var crf = await _context.CRF_ADDCRFs.FindAsync(crfId);
                if (crf == null)
                {
                    return NotFound();
                }

                var developer = await _context.CRF_USERLOGINs
                    .FirstOrDefaultAsync(u => u.EmpCode.ToString() == developerId);

                if (developer == null)
                {
                    return BadRequest("Invalid developer selected");
                }

                crf.CrfAssignedDev = developer.EmpName;
                crf.CrfDevStatus = "Assigned";
                crf.Status = "In Progress";

                _context.Update(crf);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"CRF {crfId} assigned to developer {developer.EmpName}");
                return RedirectToAction(nameof(AssignList));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AssignDeveloper: {ex.Message}");
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> TrackCRF()
        {
            try
            {
                var currentUserName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(currentUserName))
                {
                    return RedirectToAction("Login", "Account");
                }

                var assignedCrfs = await _context.CRF_ADDCRFs
                    .Where(c => c.CrfAssignedDev == currentUserName)
                    .ToListAsync();

                return View(assignedCrfs);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in TrackCRF: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDevStatus(int crfId, string status, string report)
        {
            try
            {
                var crf = await _context.CRF_ADDCRFs.FindAsync(crfId);
                if (crf == null)
                {
                    return NotFound();
                }

                var currentUserName = HttpContext.Session.GetString("UserName");
                if (crf.CrfAssignedDev != currentUserName)
                {
                    return Unauthorized();
                }

                crf.CrfDevStatus = status;
                crf.CrfDevReport = report;

                if (status == "Completed")
                {
                    crf.Status = "Completed";
                    crf.CrfLastDate = DateTime.Now;
                }

                _context.Update(crf);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"CRF {crfId} status updated to {status}");
                return RedirectToAction(nameof(TrackCRF));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdateDevStatus: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptAssignment(int id)
        {
            try
            {
                var crf = await _context.CRF_ADDCRFs.FindAsync(id);
                if (crf == null)
                {
                    return NotFound();
                }

                var currentUserName = HttpContext.Session.GetString("UserName");
                if (crf.CrfAssignedDev != currentUserName)
                {
                    return Unauthorized();
                }

                crf.CrfDevStatus = "Accepted";
                crf.Status = "In Progress";

                _context.Update(crf);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"CRF {id} accepted by developer {currentUserName}");
                return RedirectToAction(nameof(TrackCRF));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AcceptAssignment: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectAssignment(int id)
        {
            try
            {
                var crf = await _context.CRF_ADDCRFs.FindAsync(id);
                if (crf == null)
                {
                    return NotFound();
                }

                var currentUserName = HttpContext.Session.GetString("UserName");
                if (crf.CrfAssignedDev != currentUserName)
                {
                    return Unauthorized();
                }

                crf.CrfDevStatus = "Rejected";
                crf.CrfAssignedDev = null;
                crf.Status = "Pending Assignment";

                _context.Update(crf);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"CRF {id} rejected by developer {currentUserName}");
                return RedirectToAction(nameof(TrackCRF));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in RejectAssignment: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkInProcess(int id)
        {
            try
            {
                var crf = await _context.CRF_ADDCRFs.FindAsync(id);
                if (crf == null)
                {
                    return NotFound();
                }

                var currentUserName = HttpContext.Session.GetString("UserName");
                if (crf.CrfAssignedDev != currentUserName)
                {
                    return Unauthorized();
                }

                crf.CrfDevStatus = "In Process";
                crf.Status = "In Progress";

                _context.Update(crf);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"CRF {id} marked as In Process by {currentUserName}");
                return RedirectToAction(nameof(TrackCRF));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in MarkInProcess: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkCompleted(int id)
        {
            try
            {
                var crf = await _context.CRF_ADDCRFs.FindAsync(id);
                if (crf == null)
                {
                    return NotFound();
                }

                var currentUserName = HttpContext.Session.GetString("UserName");
                if (crf.CrfAssignedDev != currentUserName)
                {
                    return Unauthorized();
                }

                crf.CrfDevStatus = "Completed";
                crf.Status = "Completed";
                crf.CrfLastDate = DateTime.Now;

                _context.Update(crf);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"CRF {id} marked as Completed by {currentUserName}");
                return RedirectToAction(nameof(TrackCRF));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in MarkCompleted: {ex.Message}");
                return View("Error");
            }
        }

        [HttpGet]
        public IActionResult GetPendingApprovalCount()
        {
            int count = _context.CRF_ADDCRFs.Count(crf => crf.Status == "Pending");
            return Json(count);
        }

        // GET: CRF/CRFReport
        [HttpGet]
        public IActionResult CRFReport()
        {
            return View();
        }

        // POST: CRF/DownloadReport
        [HttpPost]
        public IActionResult DownloadReport(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                ModelState.AddModelError("", "Start Date cannot be after End Date.");
                return View("CRFReport");
            }

            // Retrieve records whose CrfRequestedDate is within the selected date range
            var records = _context.CRF_ADDCRFs
                .Where(r => r.CrfRequestedDate >= startDate && r.CrfRequestedDate <= endDate)
                .ToList();

            // Build CSV content
            var csv = new StringBuilder();
            // CSV header (ensure the order matches your model)
            csv.AppendLine("CrfId,CrfName,CrfDescription,CrfRequestedDate,CrfTargetDate,CrfLastDate,CrfDepartment,Status,CrfItcStatus,CrfCtoStatus,CrfCeoStatus,CrfAssignedDev,CrfDevStatus,CrfDevReport");

            foreach (var record in records)
            {
                csv.AppendLine(
                    $"{record.CrfId}," +
                    $"{EscapeCsv(record.CrfName)}," +
                    $"{EscapeCsv(record.CrfDescription)}," +
                    $"{record.CrfRequestedDate:yyyy-MM-dd}," +
                    $"{record.CrfTargetDate:yyyy-MM-dd}," +
                    $"{(record.CrfLastDate.HasValue ? record.CrfLastDate.Value.ToString("yyyy-MM-dd") : "")}," +
                    $"{EscapeCsv(record.CrfDepartment)}," +
                    $"{EscapeCsv(record.Status)}," +
                    $"{EscapeCsv(record.CrfItcStatus)}," +
                    $"{EscapeCsv(record.CrfCtoStatus)}," +
                    $"{EscapeCsv(record.CrfCeoStatus)}," +
                    $"{EscapeCsv(record.CrfAssignedDev)}," +
                    $"{EscapeCsv(record.CrfDevStatus)}," +
                    $"{EscapeCsv(record.CrfDevReport)}"
                );
            }

            byte[] buffer = Encoding.UTF8.GetBytes(csv.ToString());

            return File(buffer, "text/csv", $"CRF_Report_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv");
        }

        private string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return "";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }
            return value;
        }


        // GET: CRF/Cost
        public IActionResult Cost()
        {
            var model = new CostViewModel();
            return View(model);
        }


    }
}

