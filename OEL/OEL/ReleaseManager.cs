
using System;
using System.Collections.Generic;

namespace OEL
{
    public class ReleaseManager
    {
        private List<Release> releases = new List<Release>();

        public void AddRelease(string version)
        {
            if (FindRelease(version) != null)
            {
                throw new ArgumentException("Release cannot be repeated.");
            }
            else
            {
                releases.Add(new Release(version));
            }
        }

        public Release FindRelease(string version)
        {
            foreach (Release r in releases)
            {
                if (r.Version.Equals(version, StringComparison.OrdinalIgnoreCase))
                {
                    return r;
                }
            }

            return null;
        }

        public void RecordTestResult(string version, string result)
        {
            Release release = FindRelease(version);

            if (release == null)
            {
                throw new ArgumentException("Release not found.");
            }

            if (result != "Passed" && result != "Failed")
            {
                throw new ArgumentException("Invalid test result.");
            }

            release.LatestTestResult = result;

            UpdateReleaseStatus(release, result);
        }
        private void UpdateReleaseStatus(Release release, string result)
        {
            if (result == "Passed")
            {
                release.Status = "UnderReview";
            }
            else
            {
                release.Status = "Rejected";
            }
        }

        public void ApproveRelease(string version)
        {
            Release release = FindRelease(version);

            if (release == null)
            {
                throw new ArgumentException("Release not found.");
            }

            if (release.Status == "UnderReview" &&
                release.LatestTestResult == "Passed")
            {
                release.Status = "Approved";
            }
            else
            {
                throw new InvalidOperationException(
                    "Release must pass testing and be under review before approval.");
            }
        }

        public void RejectRelease(string version)
        {
            Release release = FindRelease(version);

            if (release == null)
            {
                throw new ArgumentException("Release not found.");
            }

            release.Status = "Rejected";
        }

        public List<Release> GetAllReleases()
        {
            if (releases.Count == 0)
            {
                throw new InvalidOperationException("No releases found.");
            }
            else
            {
                return releases;
            }
        }
    }
}
