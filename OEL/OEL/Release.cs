namespace OEL
{
    public class Release
    {
        public string Version { get; set; }
        public string LatestTestResult { get; set; }
        public string Status { get; set; }

        public Release(string version)
        {
            Version = version;
            LatestTestResult = "Not Tested";
            Status = "PendingTesting";
        }
    }
}