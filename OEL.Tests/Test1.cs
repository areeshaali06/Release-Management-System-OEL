namespace OEL.Tests
{
    [TestClass]
    public class ReleaseManagerTests
    {
        ReleaseManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new ReleaseManager();
            manager.AddRelease("1.0");
        }

        [TestMethod]
        public void NewReleaseStartsAsPendingTesting()
        {
            Release release = manager.FindRelease("1.0");

            Assert.AreEqual("PendingTesting", release.Status);
        }

        [TestMethod]
        public void PassingTestMovesReleaseToUnderReview()
        {
            manager.RecordTestResult("1.0", "Passed");

            Release release = manager.FindRelease("1.0");

            Assert.AreEqual("UnderReview", release.Status);
        }

        [TestMethod]
        public void FailedTestRejectsRelease()
        {
            manager.RecordTestResult("1.0", "Failed");

            Release release = manager.FindRelease("1.0");

            Assert.AreEqual("Rejected", release.Status);
        }

        [TestMethod]
        public void ApprovalBeforeTestingIsRejected()
        {
            bool exceptionThrown = false;

            try
            {
                manager.ApproveRelease("1.0");
            }
            catch (InvalidOperationException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown);
        }

        [TestMethod]
        public void ReleaseCanBeApprovedAfterReview()
        {
            manager.RecordTestResult("1.0", "Passed");
            manager.ApproveRelease("1.0");

            Release release = manager.FindRelease("1.0");

            Assert.AreEqual("Approved", release.Status);
        }

        [TestMethod]
        public void BugAfterApprovalRejectsRelease()
        {
            manager.RecordTestResult("1.0", "Passed");
            manager.ApproveRelease("1.0");

            manager.RejectRelease("1.0");

            Release release = manager.FindRelease("1.0");

            Assert.AreEqual("Rejected", release.Status);
        }

        [TestMethod]
        public void RejectedReleaseCannotBeApprovedDirectly()
        {
            manager.RejectRelease("1.0");

            bool exceptionThrown = false;

            try
            {
                manager.ApproveRelease("1.0");
            }
            catch (InvalidOperationException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown);
        }

        [TestMethod]
        public void RejectedReleaseMustPassTestingBeforeApproval()
        {
            manager.RejectRelease("1.0");

            manager.RecordTestResult("1.0", "Passed");

            Release release = manager.FindRelease("1.0");

            Assert.AreEqual("UnderReview", release.Status);

            manager.ApproveRelease("1.0");

            Assert.AreEqual("Approved", release.Status);
        }
    }
}
