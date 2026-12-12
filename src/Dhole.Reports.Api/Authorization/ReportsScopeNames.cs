namespace Dhole.Reports.Api.Authorization;

internal static class ReportsScopeNames
{
    public const string TemplateList = "dhole.reports.templates.view";
    public const string TemplateByCode = "dhole.reports.templates.view-by-code";
    public const string TemplateDetail = "dhole.reports.templates.view-detail";
    public const string TemplatePreview = "dhole.reports.templates.download-preview";
    public const string TemplateRender = "dhole.reports.templates.render-preview";
    public const string TemplateCreate = "dhole.reports.templates.create";
    public const string TemplateEdit = "dhole.reports.templates.edit";
    public const string TemplateDelete = "dhole.reports.templates.delete";
    public const string GenerateById = "dhole.reports.reports.generate";
    public const string GenerateByCode = "dhole.reports.reports.generate-by-code";
    public const string TemplatesCreate = "reports.templates.create";
    public const string TemplatesView = "reports.templates.view";
    public const string TemplatesUpdate = "reports.templates.update";
    public const string TemplatesDelete = "reports.templates.delete";
    public const string ReportsGenerate = "reports.reports.generate";
}
