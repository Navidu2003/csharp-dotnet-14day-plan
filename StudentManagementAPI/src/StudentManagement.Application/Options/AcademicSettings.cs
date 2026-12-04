namespace StudentManagement.Application.Options;

public class AcademicSettings
{
    public const string SectionName = "AcademicSettings";
    public string InstitutionName { get; set; } = "Faculty of Engineering, University of Jaffna";
    public double PassMark { get; set; } = 40.0;
}
