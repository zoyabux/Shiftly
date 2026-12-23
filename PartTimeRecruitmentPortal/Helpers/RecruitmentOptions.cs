namespace PartTimeRecruitmentPortal.Helpers;

public class RecruitmentOptions
{
    public const string SectionName = "Recruitment";

    public bool EnableMinimumAge { get; set; } = true;
    public int DefaultMinimumAge { get; set; } = 18;
    public bool EnableEmployerModeration { get; set; } = true;
    public bool EnableJobModeration { get; set; } = false;
    public int JobPageSize { get; set; } = 9;
    public string DefaultCurrency { get; set; } = "INR";
}
