using CandidateSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CandidateSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Check if mappings already exist
            if (context.TestQuestionMappings.Any())
            {
                return; // DB has been seeded
            }

            // 1. Ensure a Test exists
            var test = context.Tests.FirstOrDefault();
            if (test == null)
            {
                var course = context.Courses.FirstOrDefault();
                if (course == null)
                {
                    course = new Course { Name = "General Aptitude" };
                    context.Courses.Add(course);
                    context.SaveChanges();
                }

                test = new Test
                {
                    TestName = "Default Aptitude Test",
                    DurationMinutes = 10,
                    CourseId = course.Id
                };
                context.Tests.Add(test);
                context.SaveChanges();
            }

            // 2. Ensure Questions exist
            if (!context.TestQuestions.Any())
            {
                var questions = new List<TestQuestion>
                {
                    new TestQuestion { QuestionText = "What is 2 + 2?", OptionA = "3", OptionB = "4", OptionC = "5", OptionD = "6", CorrectOption = "B", Marks = 1, CourseId = test.CourseId },
                    new TestQuestion { QuestionText = "Capital of France?", OptionA = "London", OptionB = "Berlin", OptionC = "Paris", OptionD = "Madrid", CorrectOption = "C", Marks = 1, CourseId = test.CourseId },
                    new TestQuestion { QuestionText = "Which is a programming language?", OptionA = "HTML", OptionB = "CSS", OptionC = "C#", OptionD = "XML", CorrectOption = "C", Marks = 1, CourseId = test.CourseId },
                    new TestQuestion { QuestionText = "10 / 2 = ?", OptionA = "2", OptionB = "4", OptionC = "5", OptionD = "8", CorrectOption = "C", Marks = 1, CourseId = test.CourseId },
                    new TestQuestion { QuestionText = "Sky is...?", OptionA = "Blue", OptionB = "Red", OptionC = "Green", OptionD = "Yellow", CorrectOption = "A", Marks = 1, CourseId = test.CourseId }
                };
                context.TestQuestions.AddRange(questions);
                context.SaveChanges();
            }

            // 3. Map Questions to Test
            var allQuestions = context.TestQuestions.ToList();
            foreach (var q in allQuestions)
            {
                if (!context.TestQuestionMappings.Any(m => m.TestId == test.Id && m.QuestionId == q.Id))
                {
                    context.TestQuestionMappings.Add(new TestQuestionMapping
                    {
                        TestId = test.Id,
                        QuestionId = q.Id
                    });
                }
            }
            context.SaveChanges();

            // 4. Assign Test to Candidate (ID 1) strictly for debugging/demo
            var candidate = context.Candidates.FirstOrDefault(c => c.Id == 1);
            if (candidate != null)
            {
                candidate.AssignedTestId = test.Id;
                context.SaveChanges();
            }
        }
    }
}
