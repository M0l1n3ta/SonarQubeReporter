using System.ComponentModel.DataAnnotations;

namespace SonarQubeReporter.DataModel;

public class Project
{
    [Key]
    public string Key { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Qualifier { get; set; } = string.Empty;

    public string Visibility { get; set; } = string.Empty;

    public DateTime LastAnalysisDate { get; set; }

    public string Revision { get; set; } = string.Empty;
}
