using CandidateSystem.Data;
using CandidateSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CandidateSystem.Controllers
{
    public class TestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== Helpers =====
        private int GetCandidateId() => HttpContext.Session.GetInt32("CandidateId") ?? 0;
        private IActionResult NotLoggedIn() => RedirectToAction("Login", "Auth");

        // ===== Dashboard =====
        public IActionResult Dashboard()
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0) return NotLoggedIn();

            var candidate = _context.Candidates
                .Include(c => c.PersonalDetails)
                .Include(c => c.AssignedTest)
                .Include(c => c.TestResults)
                    .ThenInclude(tr => tr.Test)
                .FirstOrDefault(c => c.Id == candidateId);

            if (candidate == null) return Content("Candidate not found");

            var results = candidate.TestResults ?? new List<TestResult>();
            ViewBag.TotalTests = results.Count;
            ViewBag.PassedTests = results.Count(r => r.Status == "Pass");
            ViewBag.FailedTests = results.Count(r => r.Status == "Fail");
            ViewBag.LatestResult = results.OrderByDescending(r => r.TestDate).FirstOrDefault();

            return View(candidate);
        }

        // ===== Instruction =====
        public IActionResult Instruction()
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0) return NotLoggedIn();

            var candidate = _context.Candidates
                .Include(c => c.AssignedTest)
                .FirstOrDefault(c => c.Id == candidateId);

            if (candidate == null || candidate.AssignedTest == null)
                return Content("No test assigned.");

            return View(candidate.AssignedTest);
        }

        // ===== Start Test =====
        public IActionResult StartTest()
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0) return NotLoggedIn();

            var candidate = _context.Candidates
                .Include(c => c.AssignedTest)
                .FirstOrDefault(c => c.Id == candidateId);

            if (candidate == null || candidate.AssignedTest == null)
                return Content("No test assigned.");

            if (candidate.IsTestCompleted)
                return Content("You have already completed this test.");

            var questionIds = _context.TestQuestionMappings
                .Where(m => m.TestId == candidate.AssignedTestId)
                .Select(m => m.QuestionId)
                .ToList();

            if (!questionIds.Any()) 
            {
                var testMappingsSummary = _context.TestQuestionMappings
                    .GroupBy(m => m.TestId)
                    .Select(g => new { TestId = g.Key, Count = g.Count() })
                    .ToList();

                string summaryStr = string.Join(", ", testMappingsSummary.Select(s => $"Test {s.TestId} has {s.Count} questions"));
                if (string.IsNullOrEmpty(summaryStr)) summaryStr = "Global mapping table is completely empty";

                return Content($"ERROR: No questions found for Test ID {candidate.AssignedTestId}. Current Database State: {summaryStr}. Please ensure your Candidate is assigned to a Test ID that actually has questions.");
            }

            // --- Handle TotalQuestions and Randomization ---
            var test = candidate.AssignedTest;
            if (test.IsRandom)
            {
                var rand = new Random();
                questionIds = questionIds.OrderBy(q => rand.Next()).ToList();
            }

            if (test.TotalQuestions > 0 && questionIds.Count > test.TotalQuestions)
            {
                questionIds = questionIds.Take(test.TotalQuestions).ToList();
            }
            // ----------------------------------------------

            // Clear previous responses for this candidate to ensure a fresh test start
            var oldResponses = _context.CandidateResponses.Where(r => r.CandidateId == candidateId);
            _context.CandidateResponses.RemoveRange(oldResponses);
            _context.SaveChanges();

            HttpContext.Session.SetString("TestQuestionIds", string.Join(",", questionIds));
            HttpContext.Session.SetInt32("CurrentQuestionIndex", 0);
            HttpContext.Session.SetString("StartTime", DateTime.Now.ToString());
            HttpContext.Session.SetInt32("TestDurationMinutes", test.DurationMinutes);

            return RedirectToAction("Question");
        }

        // ===== Question Page =====
        public IActionResult Question()
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0) return NotLoggedIn();

            var questionIdsStr = HttpContext.Session.GetString("TestQuestionIds");
            int currentIndex = HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;

            // Session Fallback Logic
            if (string.IsNullOrEmpty(questionIdsStr))
            {
                var candidate = _context.Candidates
                    .Include(c => c.AssignedTest)
                    .FirstOrDefault(c => c.Id == candidateId);

                if (candidate?.AssignedTest == null) return Content("No test in progress.");

                var qIds = _context.TestQuestionMappings
                    .Where(m => m.TestId == candidate.AssignedTestId)
                    .Select(m => m.QuestionId)
                    .ToList();

                if (candidate.AssignedTest.TotalQuestions > 0 && qIds.Count > candidate.AssignedTest.TotalQuestions)
                    qIds = qIds.Take(candidate.AssignedTest.TotalQuestions).ToList();

                questionIdsStr = string.Join(",", qIds);
                HttpContext.Session.SetString("TestQuestionIds", questionIdsStr);
                HttpContext.Session.SetInt32("TestDurationMinutes", candidate.AssignedTest.DurationMinutes);
                HttpContext.Session.SetString("StartTime", DateTime.Now.ToString());
            }

            var questionIds = questionIdsStr.Split(',').Select(int.Parse).ToList();
            if (currentIndex >= questionIds.Count)
                return RedirectToAction("CompleteTest");

            var questionId = questionIds[currentIndex];
            var question = _context.TestQuestions.FirstOrDefault(q => q.Id == questionId);

            if (question == null) return Content("Question not found.");

            ViewBag.CurrentIndex = currentIndex + 1;
            ViewBag.TotalQuestions = questionIds.Count;

            // Timer in seconds
            int durationMinutes = HttpContext.Session.GetInt32("TestDurationMinutes") ?? 0;
            if (durationMinutes == 0)
            {
                var testId = _context.TestQuestionMappings.FirstOrDefault(m => m.QuestionId == questionId)?.TestId;
                var test = _context.Tests.FirstOrDefault(t => t.Id == testId);
                durationMinutes = test?.DurationMinutes ?? 0;
            }
            int durationSeconds = durationMinutes * 60;
            int startTimeSec = 0;

            if (HttpContext.Session.GetString("StartTime") != null)
            {
                if (DateTime.TryParse(HttpContext.Session.GetString("StartTime"), out DateTime startTime))
                {
                    startTimeSec = (int)(DateTime.Now - startTime).TotalSeconds;
                }
            }
            else
            {
                HttpContext.Session.SetString("StartTime", DateTime.Now.ToString());
            }

            ViewBag.RemainingTime = Math.Max(durationSeconds - startTimeSec, 0);

            return View(question);
        }

        // ===== Submit Answer =====
        [HttpPost]
        public IActionResult SubmitAnswer(int QuestionId, string SelectedOption)
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0)
                return NotLoggedIn();

            var question = _context.TestQuestions
                .FirstOrDefault(q => q.Id == QuestionId);

            if (question == null)
                return NotFound();

            // Normalize to avoid case & space bugs
            string selectedLetter = SelectedOption?.Trim().ToUpper();
            string correctStored = question.CorrectOption?.Trim().ToUpper();

            bool isCorrect = false;
            if (!string.IsNullOrEmpty(selectedLetter) && !string.IsNullOrEmpty(correctStored))
            {
                if (selectedLetter == correctStored)
                {
                    isCorrect = true;
                }
                else
                {
                    // Try matching text if CorrectOption is the full answer
                    string selectedText = selectedLetter switch
                    {
                        "A" => question.OptionA?.Trim().ToUpper(),
                        "B" => question.OptionB?.Trim().ToUpper(),
                        "C" => question.OptionC?.Trim().ToUpper(),
                        "D" => question.OptionD?.Trim().ToUpper(),
                        _ => null
                    };
                    if (selectedText != null && selectedText == correctStored)
                    {
                        isCorrect = true;
                    }
                }
            }

            int marksObtained = isCorrect ? question.Marks : 0;

            var existingResponse = _context.CandidateResponses
                .FirstOrDefault(r => r.CandidateId == candidateId && r.QuestionId == QuestionId);

            if (existingResponse != null)
            {
                existingResponse.SelectedOption = selectedLetter;
                existingResponse.IsCorrect = isCorrect;
                existingResponse.MarksObtained = marksObtained;
            }
            else
            {
                _context.CandidateResponses.Add(new CandidateResponse
                {
                    CandidateId = candidateId,
                    QuestionId = QuestionId,
                    SelectedOption = selectedLetter,
                    IsCorrect = isCorrect,
                    MarksObtained = marksObtained
                });
            }

            _context.SaveChanges();

            int currentIndex = HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;
            HttpContext.Session.SetInt32("CurrentQuestionIndex", currentIndex + 1);

            return RedirectToAction("Question");
        }
        private void LogAnswerComparison(int questionId, string selected, string correct, bool matched)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "AnswerComparison.log");
            var log = $"QID: {questionId}, Selected: [{selected}], Correct: [{correct}], Match: {matched}, Time: {DateTime.Now}\n";
            System.IO.File.AppendAllText(path, log);
        }

        // ===== Complete Test =====
        public IActionResult CompleteTest()
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0) return NotLoggedIn();

            var candidate = _context.Candidates
                .Include(c => c.AssignedTest)
                .FirstOrDefault(c => c.Id == candidateId);

            if (candidate == null || candidate.AssignedTestId == null)
                return Content("Test not assigned.");

            int testId = candidate.AssignedTestId.Value;
            var test = candidate.AssignedTest;

            // 1. Get ALL responses for this candidate (we'll filter by test mappings if needed)
            var allResponses = _context.CandidateResponses
                .Where(r => r.CandidateId == candidateId)
                .ToList();

            // 2. Identify which questions were actually Part of this test
            string sessionQuestionIds = HttpContext.Session.GetString("TestQuestionIds");
            List<int> questionIds = new List<int>();

            if (!string.IsNullOrEmpty(sessionQuestionIds))
            {
                questionIds = sessionQuestionIds.Split(',').Select(int.Parse).ToList();
                Debug.WriteLine($"[CompleteTest] Found {questionIds.Count} IDs in Session.");
            }
            else
            {
                // Fallback: Use questions the user actually responded to + current mappings
                var respondedIds = allResponses.Select(r => r.QuestionId).ToList();
                var mappingIds = _context.TestQuestionMappings
                    .Where(m => m.TestId == testId)
                    .Select(m => m.QuestionId)
                    .ToList();

                // Start with what they answered (that is still mapped to this test)
                questionIds = respondedIds.Intersect(mappingIds).ToList();
                
                // If they answered fewer than TotalQuestions, fill from mappings
                int limit = (test != null && test.TotalQuestions > 0) ? test.TotalQuestions : mappingIds.Count;
                if (questionIds.Count < limit)
                {
                    var extra = mappingIds.Except(questionIds).Take(limit - questionIds.Count);
                    questionIds.AddRange(extra);
                }
                Debug.WriteLine($"[CompleteTest] Session lost. Reconstructed {questionIds.Count} IDs from mappings and responses.");
            }

            var questions = _context.TestQuestions
                .Where(q => questionIds.Contains(q.Id))
                .ToList();

            int score = 0;
            int correctCount = 0;
            int totalMarks = 0;

            foreach (var q in questions)
            {
                totalMarks += q.Marks;
                var resp = allResponses.FirstOrDefault(r => r.QuestionId == q.Id);

                if (resp != null)
                {
                    // Robust Matching Logic:
                    // 1. Check if SelectedOption (e.g. "A") matches CorrectOption (e.g. "A")
                    // 2. Check if SelectedOption letter's Text matches CorrectOption (e.g. CorrectOption is "Mount Everest")
                    
                    string selectedLetter = resp.SelectedOption?.Trim().ToUpper();
                    string correctStored = q.CorrectOption?.Trim().ToUpper();
                    if (correctStored != null && correctStored.StartsWith("OPTION"))
                    {
                        correctStored = correctStored.Substring("OPTION".Length);
                    }


                    bool isCorrect = false;
                    if (!string.IsNullOrEmpty(selectedLetter) && !string.IsNullOrEmpty(correctStored))
                    {
                        if (selectedLetter == correctStored)
                        {
                            isCorrect = true;

                        }
                        else
                        {
                            // Try matching text if CorrectOption is the full answer
                            string selectedText = selectedLetter switch
                            {
                                "A" => q.OptionA?.Trim().ToUpper(),
                                "B" => q.OptionB?.Trim().ToUpper(),
                                "C" => q.OptionC?.Trim().ToUpper(),
                                "D" => q.OptionD?.Trim().ToUpper(),
                                _ => null
                            };
                            if (selectedText != null && selectedText == correctStored)
                            {
                                isCorrect = true;
                            }
                        }
                    }
                            LogAnswerComparison(q.Id, selectedLetter, correctStored, isCorrect);

                    if (isCorrect)
                    {
                        score += q.Marks;
                        correctCount++;
                        Debug.WriteLine($"QID: {q.Id} | Correct: [{correctStored}] | Score: {score} | SUCCESS");
                    }
                    else
                    {
                        Debug.WriteLine($"QID: {q.Id} | Selected Letter: [{selectedLetter}] | Correct: [{correctStored}] | FAIL");
                    }
                }
            }

            double percentage = totalMarks > 0
                ? (double)score / totalMarks * 100
                : 0;

            // ✅ Save Result
            var result = _context.TestResults.FirstOrDefault(r =>
                r.CandidateId == candidateId && r.TestId == testId);

            if (result == null)
            {
                result = new TestResult
                {
                    CandidateId = candidateId,
                    TestId = testId
                };
                _context.TestResults.Add(result);
            }

            result.TotalQuestions = questions.Count;
            result.CorrectAnswers = correctCount;
            result.Score = score;
            result.TotalMarks = totalMarks;
            result.Status = percentage >= 40 ? "Pass" : "Fail";
            result.TestDate = DateTime.Now;

            candidate.IsTestCompleted = true;
            _context.SaveChanges();

            HttpContext.Session.Clear();
            return View(result);
        }




        // ===== View Result =====
        public IActionResult ViewResult()
        {
            int candidateId = GetCandidateId();
            if (candidateId == 0) return NotLoggedIn();

            var candidate = _context.Candidates
                .Include(c => c.TestResults)
                    .ThenInclude(tr => tr.Test)
                .FirstOrDefault(c => c.Id == candidateId);

            if (candidate == null) return Content("Candidate not found");

            return View(candidate);
        }

        public IActionResult Profile()
        {
            int candidateId = HttpContext.Session.GetInt32("CandidateId") ?? 0;
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var candidate = _context.Candidates
                .Include(c => c.PersonalDetails)
                .Include(c => c.EducationDetails)
                .Include(c => c.WorkExperience)
                .Include(c => c.AssignedCourse)
                .Include(c => c.AssignedTest)
                .Include(c => c.TestResults)
                    .ThenInclude(tr => tr.Test)
                .FirstOrDefault(c => c.Id == candidateId);

            if (candidate == null) return Content("Candidate not found");

            // Test stats
            var results = candidate.TestResults ?? new List<TestResult>();
            ViewBag.TotalTests = results.Count;
            ViewBag.PassedTests = results.Count(r => r.Status == "Pass");
            ViewBag.FailedTests = results.Count(r => r.Status == "Fail");

            return View(candidate);
        }

    }
}
