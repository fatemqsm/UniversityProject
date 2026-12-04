using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractTemplates.Dtos;

public sealed record ContractTemplateListItemDto(
    Guid Id,
    string Name,
    string? Description,
    PartyTypeDto PartyType,
    IReadOnlyList<PartyTypeDto> PartyTypes,
    string Scope,
    string Status,
    string? OwnerPartyName,
    string? ContentHtml = null)
{
    public string StatusLabel => AuditText.Label(Status);
    public string ScopeLabel => AuditText.Label(Scope);
}

public sealed record TemplateStepDto(
    Guid Id,
    string Title,
    int DisplayOrder,
    string Audience);

public sealed record TemplateFieldDto(
    Guid Id,
    Guid StepId,
    string Key,
    string Label,
    string FieldType,
    string Source,
    bool Required,
    bool Editable,
    string? DefaultValue,
    string? Placeholder,
    int DisplayOrder,
    string? ValidationJson,
    string? OptionsJson);

public sealed record KnownTemplateFieldDto(
    string Key,
    string Source,
    string FieldType,
    string Label,
    string Category);

public sealed record TemplateVersionDto(
    string ContentHtml,
    IReadOnlyList<TemplateStepDto> Steps,
    IReadOnlyList<TemplateFieldDto> Fields);

public sealed record ContractTemplateDetailDto(
    Guid Id,
    string Name,
    string? Description,
    PartyTypeDto PartyType,
    IReadOnlyList<PartyTypeDto> PartyTypes,
    string Scope,
    string Status,
    string? OwnerPartyName,
    bool CanEdit,
    bool CanPublish,
    bool CanArchive,
    bool CanClone,
    TemplateVersionDto? CurrentVersion)
{
    public string StatusLabel => AuditText.Label(Status);
    public string ScopeLabel => AuditText.Label(Scope);
}

public sealed record TemplateVersionListItemDto(
    Guid Id,
    int VersionNumber,
    string Status,
    DateTime CreatedAt,
    DateTime? PublishedAt);

public sealed record TemplateValidationIssueDto(string Message);

public sealed record TemplateValidationResultDto(
    bool IsValid,
    IReadOnlyList<TemplateValidationIssueDto> Errors);

public sealed record TemplatePreviewDto(
    string RenderedHtml,
    TemplateValidationResultDto Validation);

public sealed record TemplateStepInput(string Title, int DisplayOrder, WizardStepAudience Audience = WizardStepAudience.Requester);

public sealed record TemplateFieldInput(
    int StepDisplayOrder,
    string Key,
    string Label,
    TemplateFieldType FieldType,
    TemplateFieldSource Source,
    bool Required,
    bool Editable,
    string? DefaultValue,
    string? Placeholder,
    int DisplayOrder,
    string? ValidationJson,
    string? OptionsJson);

public static class TemplateDtoMapper
{
    public static IReadOnlyList<PartyTypeDto> MapPartyTypes(
        ContractTemplate template,
        IEnumerable<PartyType>? resolved = null)
    {
        if (resolved is not null)
        {
            var resolvedDtos = resolved.Select(PartyTypeDto.From).ToList();
            if (resolvedDtos.Count > 0)
                return resolvedDtos;
        }

        var fromJunction = template.ApplicablePartyTypes
            .Select(x => x.PartyType)
            .Where(type => type is not null)
            .Select(PartyTypeDto.From)
            .ToList();
        if (fromJunction.Count > 0)
            return fromJunction;

        return [PartyTypeDto.From(template.PartyType)];
    }

    public static ContractTemplateDetailDto ToDetail(
        ContractTemplate template,
        string? ownerPartyName,
        bool canEdit,
        bool canPublish,
        bool canArchive,
        bool canClone,
        TemplateVersionDto? version,
        IEnumerable<PartyType>? resolvedPartyTypes = null)
    {
        var partyTypes = MapPartyTypes(template, resolvedPartyTypes);
        return new(
            template.Id,
            template.Name,
            template.Description,
            partyTypes[0],
            partyTypes,
            template.Scope.ToString(),
            template.Status.ToString(),
            ownerPartyName,
            canEdit,
            canPublish,
            canArchive,
            canClone,
            version);
    }

    public static ContractTemplateListItemDto ToListItem(
        ContractTemplate template,
        string? contentHtml = null)
    {
        var partyTypes = MapPartyTypes(template);
        return new(
            template.Id,
            template.Name,
            template.Description,
            partyTypes[0],
            partyTypes,
            template.Scope.ToString(),
            template.Status.ToString(),
            template.OwnerParty?.Name,
            contentHtml);
    }

    public static TemplateVersionDto MapVersion(ContractTemplateVersion version)
        => new(
            version.ContentHtml,
            version.Steps.OrderBy(s => s.DisplayOrder).Select(s => new TemplateStepDto(s.Id, s.Title, s.DisplayOrder, s.Audience.ToString())).ToList(),
            version.Fields.OrderBy(f => f.DisplayOrder).Select(f => new TemplateFieldDto(
                f.Id, f.StepId, f.Key, f.Label, f.FieldType.ToString(), f.Source.ToString(),
                f.Required, f.Editable, f.DefaultValue, f.Placeholder, f.DisplayOrder,
                f.ValidationJson, f.OptionsJson)).ToList());
}
