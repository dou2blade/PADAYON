namespace PADAYON.Models;

public static class ProfileOptions
{
    public static readonly string[] Campuses =
    {
        "A. Mabini (Main / Sta. Mesa)"
    };

    public static readonly string[] Colleges =
    {
        "College of Computer and Information Science (CCIS)"
    };

    public static readonly string[] Programs = 
    {
        "BSCS",
        "BSIT"
    };

    public const string OtherYear = "Other";

    public static readonly string[] YearLevels =
    {
        "1st year", "2nd year", "3rd year", "4th year"
    };

    // What the dropdown shows: the four years plus "Other"
    public static readonly string[] YearLevelChoices =
        YearLevels.Append(OtherYear).ToArray();
}