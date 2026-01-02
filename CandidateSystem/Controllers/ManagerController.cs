using CandidateSystem.Data;
using CandidateSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml; // EPPlus required
using System.IO;

namespace CandidateSystem.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ManagerController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsManager() => HttpContext.Session.GetString("UserRole") == "Manager";

        public IActionResult Dashboard()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            // Dynamic counts
            var totalCandidates = _context.Candidates.Count();
            var clearedReports = _context.TestResults.Count(r => r.Status == "Pass");
            var failedTests = _context.TestResults.Count(r => r.Status == "Fail");
            var pendingTests = _context.Candidates.Count(c => !c.IsTestCompleted);

            ViewBag.TotalCandidates = totalCandidates;
            ViewBag.ClearedReports = clearedReports;
            ViewBag.FailedTests = failedTests;
            ViewBag.PendingTests = pendingTests;

            return View();
        }


        // --- Course Management ---
        public IActionResult CourseList()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            return View(_context.Courses.ToList());
        }

        [HttpGet]
        public IActionResult AddCourse()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            return View();
        }

        [HttpPost]
        public IActionResult AddCourse(Course course)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            if (!ModelState.IsValid) return View(course);

            _context.Courses.Add(course);
            _context.SaveChanges();
            return RedirectToAction("CourseList");
        }

        // --- Candidate Management ---
        [HttpGet]
        public IActionResult AddCandidate()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            ViewBag.Courses = _context.Courses.ToList();
            ViewBag.Tests = _context.Tests.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult AddCandidate(Candidate model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = _context.Courses.ToList();
                ViewBag.Tests = _context.Tests.ToList();
                return View(model);
            }

            model.PersonalDetails ??= new PersonalDetails();
            model.EducationDetails ??= new EducationDetails();
            model.WorkExperience ??= new WorkExperience();

            model.PersonalDetails.Candidate = model;
            model.EducationDetails.Candidate = model;
            model.WorkExperience.Candidate = model;

            _context.Candidates.Add(model);
            _context.SaveChanges();

            return RedirectToAction("CandidateList");
        }

        [Route("Manager/Candidates")]
        public IActionResult CandidateList()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            var candidates = _context.Candidates
                .Include(c => c.PersonalDetails)
                .Include(c => c.TestResults)
                .ToList();
            return View(candidates);
        }

        [HttpGet]
        public IActionResult EditCandidate(int id)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            var candidate = _context.Candidates
                .Include(c => c.PersonalDetails)
                .Include(c => c.EducationDetails)
                .Include(c => c.WorkExperience)
                .FirstOrDefault(c => c.Id == id);

            if (candidate == null) return NotFound();

            ViewBag.Courses = _context.Courses.ToList();
            ViewBag.Tests = _context.Tests.ToList();
            return View(candidate);
        }

        [HttpPost]
        public IActionResult EditCandidate(Candidate model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = _context.Courses.ToList();
                ViewBag.Tests = _context.Tests.ToList();
                return View(model);
            }

            var existing = _context.Candidates
                .Include(c => c.PersonalDetails)
                .Include(c => c.EducationDetails)
                .Include(c => c.WorkExperience)
                .FirstOrDefault(c => c.Id == model.Id);

            if (existing != null)
            {
                existing.Username = model.Username;
                existing.Password = model.Password;
                existing.AssignedCourseId = model.AssignedCourseId;
                existing.AssignedTestId = model.AssignedTestId;
                existing.IsTestCompleted = model.IsTestCompleted;

                existing.PersonalDetails ??= new PersonalDetails();
                existing.PersonalDetails.FullName = model.PersonalDetails.FullName;
                existing.PersonalDetails.Email = model.PersonalDetails.Email;
                existing.PersonalDetails.Phone = model.PersonalDetails.Phone;
                existing.PersonalDetails.Address = model.PersonalDetails.Address;
                existing.PersonalDetails.DOB = model.PersonalDetails.DOB;

                existing.EducationDetails ??= new EducationDetails();
                existing.EducationDetails.Degree = model.EducationDetails.Degree;
                existing.EducationDetails.University = model.EducationDetails.University;
                existing.EducationDetails.PassingYear = model.EducationDetails.PassingYear;
                existing.EducationDetails.Percentage = model.EducationDetails.Percentage;

                existing.WorkExperience ??= new WorkExperience();
                existing.WorkExperience.CompanyName = model.WorkExperience.CompanyName;
                existing.WorkExperience.Role = model.WorkExperience.Role;
                existing.WorkExperience.YearsOfExperience = model.WorkExperience.YearsOfExperience;

                _context.SaveChanges();
            }

            return RedirectToAction("CandidateList");
        }

        // --- Question Management ---
        public IActionResult QuestionList(int? courseId)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            ViewBag.Courses = _context.Courses.ToList();
            ViewBag.SelectedCourse = courseId;

            var query = _context.TestQuestions.AsQueryable();
            if (courseId.HasValue)
                query = query.Where(q => q.CourseId == courseId.Value);

            return View(query.Include(q => q.Course).ToList());
        }

        [HttpGet]
        public IActionResult AddQuestion()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddQuestion(TestQuestion question)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                ViewBag.Courses = _context.Courses.ToList();
                return View(question);
            }

            _context.TestQuestions.Add(question);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Question added successfully!";
            return RedirectToAction("QuestionList");
        }

        [HttpPost]
        [Route("Manager/UploadQuestions")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadQuestions(IFormFile excelFile)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["Error"] = "Please select a valid Excel file!";
                return RedirectToAction("AddQuestion");
            }

            using var stream = new MemoryStream();
            await excelFile.CopyToAsync(stream);
            stream.Position = 0; // 🔥 MUST

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets.First();
            int rowCount = worksheet.Dimension.Rows;

            var questionsList = new List<TestQuestion>();

            for (int row = 2; row <= rowCount; row++)
            {
                if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 2].Text))
                    continue;

                questionsList.Add(new TestQuestion
                {
                    CourseId = int.TryParse(worksheet.Cells[row, 1].Text, out var cid) ? cid : null,
                    QuestionText = worksheet.Cells[row, 2].Text,
                    OptionA = worksheet.Cells[row, 3].Text,
                    OptionB = worksheet.Cells[row, 4].Text,
                    OptionC = worksheet.Cells[row, 5].Text,
                    OptionD = worksheet.Cells[row, 6].Text,
                    CorrectOption = worksheet.Cells[row, 7].Text,
                    Marks = int.TryParse(worksheet.Cells[row, 8].Text, out var marks) ? marks : 1
                });
            }

            await _context.TestQuestions.AddRangeAsync(questionsList);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{questionsList.Count} questions uploaded successfully!";
            return RedirectToAction("QuestionList");
        }


        // --- Test Management ---
        public IActionResult TestList()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            var tests = _context.Tests.Include(t => t.Course).ToList();
            return View(tests);
        }

        [HttpGet]
        public IActionResult CreateTest()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult CreateTest(Test test)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            _context.Tests.Add(test);
            _context.SaveChanges();
            return RedirectToAction("SelectQuestions", new { id = test.Id });
        }

        [HttpGet]
        public IActionResult SelectQuestions(int id)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            var test = _context.Tests.Include(t => t.Course).FirstOrDefault(t => t.Id == id);
            var questions = _context.TestQuestions.Include(q => q.Course).ToList();

            ViewBag.Test = test;
            return View(questions);
        }

        [HttpPost]
        public IActionResult SelectQuestions(int testId, List<int> selectedQuestions)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            // Clear old mappings first to prevent accumulation
            var oldMappings = _context.TestQuestionMappings.Where(m => m.TestId == testId);
            _context.TestQuestionMappings.RemoveRange(oldMappings);

            if (selectedQuestions != null)
            {
                foreach (var qId in selectedQuestions)
                {
                    _context.TestQuestionMappings.Add(new TestQuestionMapping
                    {
                        TestId = testId,
                        QuestionId = qId
                    });
                }
            }
            _context.SaveChanges();
            return RedirectToAction("TestList");
        }

        // --- Transfer & Reports ---
        public IActionResult TransferToAptiClear()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            var clearedIds = _context.AptiClear.Select(a => a.OriginalCandidateId).ToList();
            var toTransfer = _context.TestResults
                .Include(r => r.Candidate)
                .ThenInclude(c => c.PersonalDetails)
                .Include(r => r.Candidate.EducationDetails)
                .Where(r => r.Status == "Pass" && !clearedIds.Contains(r.CandidateId))
                .ToList();

            foreach (var item in toTransfer)
            {
                _context.AptiClear.Add(new AptiClear
                {
                    OriginalCandidateId = item.CandidateId,
                    FullName = item.Candidate.PersonalDetails?.FullName ?? "Unknown",
                    Email = item.Candidate.PersonalDetails?.Email ?? "Unknown",
                    Phone = item.Candidate.PersonalDetails?.Phone ?? "Unknown",
                    Degree = item.Candidate.EducationDetails?.Degree ?? "Unknown",
                    Score = item.Score
                });
            }

            _context.SaveChanges();
            return RedirectToAction("AptiClearList");
        }

        public IActionResult AptiClearList()
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");
            return View(_context.AptiClear.ToList());
        }

        public IActionResult Reports(string filterType)
        {
            if (!IsManager()) return RedirectToAction("Login", "Auth");

            var query = _context.TestResults.Include(r => r.Candidate).ThenInclude(c => c.PersonalDetails).AsQueryable();

            if (filterType == "Week")
                query = query.Where(r => r.TestDate >= DateTime.Now.AddDays(-7));
            else if (filterType == "Month")
                query = query.Where(r => r.TestDate >= DateTime.Now.AddDays(-30));

            return View(query.ToList());
        }
    }
}
