using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractRequests;

internal static class RequestWizardMapper
{
    public static ContractRequestWizardDto Map(
        ContractRequest request,
        Party requester,
        Party target,
        ContractRequestCapabilitiesDto capabilities,
        IReadOnlyList<ContractTemplateListItemDto> applicableTemplates,
        ContractTemplate? template = null,
        ContractTemplateVersion? version = null,
        bool canEditRequesterSteps = false,
        bool canEditRecipientSteps = false)
    {
        IReadOnlyList<WizardStepDto> steps = [];
        IReadOnlyList<WizardFieldDto> systemFields = [];
        var contentHtml = string.Empty;
        var renderedHtml = string.Empty;

        if (template is not null && version is not null)
        {
            var stored = request.FieldValueMap();
            var renderMap = TemplateFieldPopulator.RenderMap(
                version, stored, requester, target, null, request.ContractType, request.StartDate, request.EndDate);
            contentHtml = version.ContentHtml;
            renderedHtml = version.Render(renderMap);

            WizardFieldDto MapField(ContractTemplateField field, bool editable)
            {
                stored.TryGetValue(field.Key, out var value);
                var display = field.Source == TemplateFieldSource.UserInput
                    ? value
                    : TemplateFieldPopulator.Resolve(field, requester, target, null, request.ContractType, request.StartDate, request.EndDate) ?? value;
                return new WizardFieldDto(
                    field.Id, field.StepId, field.Key, field.Label, field.FieldType.ToString(), field.Source.ToString(),
                    field.Required, editable, field.Placeholder, field.DefaultValue, field.ValidationJson, field.OptionsJson, display);
            }

            systemFields = version.Fields
                .Where(field => field.IsActive
                    && field.Source == TemplateFieldSource.System
                    && !KnownTemplateFields.IsContractDateKey(field.Key))
                .OrderBy(field => field.DisplayOrder)
                .Select(field => MapField(field, false))
                .ToList();

            steps = version.Steps
                    .Where(step => step.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .Select(step => new WizardStepDto(
                        step.Id,
                        step.Title,
                        step.DisplayOrder,
                        version.Fields
                            .Where(f => f.StepId == step.Id && f.IsActive && f.Source == TemplateFieldSource.UserInput)
                            .OrderBy(f => f.DisplayOrder)
                            .Select(field => MapField(
                                field,
                                field.Editable && (
                                    (step.Audience == WizardStepAudience.Requester && canEditRequesterSteps)
                                    || (step.Audience == WizardStepAudience.Recipient && canEditRecipientSteps))))
                            .ToList(),
                        "Fields",
                        step.Audience.ToString()))
                    .Where(step => step.Fields.Count > 0)
                    .ToList();
        }

        if (capabilities.CanSelectTemplate)
        {
            steps = new List<WizardStepDto>
            {
                new(Guid.Empty, "انتخاب قالب", 0, [], "TemplateSelection", nameof(WizardStepAudience.Recipient))
            }.Concat(steps).ToList();
        }

        return new ContractRequestWizardDto(
            request.Id,
            request.Status.ToString(),
            template?.Id ?? request.TemplateId,
            version?.Id ?? request.TemplateVersionId,
            template?.Name,
            requester.Id,
            requester.Name,
            target.Id,
            target.Name,
            contentHtml,
            renderedHtml,
            capabilities,
            applicableTemplates,
            steps,
            request.RequiresPayment,
            request.RequesterManagesContract,
            request.PaymentResponsibility,
            systemFields,
            ContractDateRules.Format(request.StartDate),
            ContractDateRules.Format(request.EndDate));
    }
}
