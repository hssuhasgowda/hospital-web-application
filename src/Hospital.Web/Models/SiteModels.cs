namespace Hospital.Web.Models;

public record DepartmentModel(
    string Slug,
    string Name,
    string Summary,
    string IconClass,
    string ImageUrl,
    string[] OverviewParagraphs,
    string[]? SpecializationPoints = null,
    string? HospitalNote = null);

public record DoctorModel(
    string Name,
    string Title,
    string Specialty,
    string Experience,
    string ImageUrl,
    string[] Highlights,
    string DepartmentSlug,
    string Qualifications = "");

public record TestimonialModel(
    string Quote,
    string Name,
    string Role,
    int Rating);

public record ServiceModel(
    string Title,
    string Description,
    string IconClass);

public record BlogPreviewModel(
    string Title,
    string Excerpt,
    string Date,
    string ImageUrl,
    string Category);

public record FaqItem(string Question, string Answer);

public record StatModel(string Value, string Label, string Suffix = "");
