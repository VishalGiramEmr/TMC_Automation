using Microsoft.VisualStudio.TestTools.UnitTesting;
using TMM_AutomationTests.Core;
using System;

namespace TMM_AutomationTests
{
    [TestClass]
    public abstract class BaseTest : IDisposable
    {
        protected DriverManager Driver { get; set; } = null!;

        [TestInitialize]
        public virtual void TestInitialize()
        {
            Driver = new DriverManager();
            Console.WriteLine($"Test: {TestContext.TestName} - Started");
        }

        [TestCleanup]
        public virtual void TestCleanup()
        {
            Console.WriteLine($"Test: {TestContext.TestName} - Completed");
            Dispose();
        }

        public TestContext TestContext { get; set; } = null!;

        protected void LogStep(string stepDescription)
        {
            Console.WriteLine($"[STEP] {stepDescription}");
            TestContext.WriteLine($"[STEP] {stepDescription}");
        }

        protected void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {message}");
            TestContext.WriteLine($"[INFO] {message}");
        }

        protected void LogError(string message)
        {
            Console.WriteLine($"[ERROR] {message}");
            TestContext.WriteLine($"[ERROR] {message}");
        }

        protected static void LogStatic(string message)
        {
            Console.WriteLine(message);
        }

        public void Dispose()
        {
            Driver?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
