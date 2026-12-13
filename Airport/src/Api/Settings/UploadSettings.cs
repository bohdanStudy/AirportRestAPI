namespace Api.Settings
{
    public class UploadSettings
    {
        public const string SectionName = "Upload";

        public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
    }
}
