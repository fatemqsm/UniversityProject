namespace ContractPlatform.Domain;

public static class ContractTypes
{
    public const string HealthcareInsurance = "HealthcareInsurance";

    public const string HealthcareInsuranceDisplay = "قرارداد بیمه درمانی";

    public static string Canonical(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return HealthcareInsurance;

        var trimmed = value.Trim();
        if (trimmed.Equals(HealthcareInsurance, StringComparison.OrdinalIgnoreCase)
            || trimmed.Equals(HealthcareInsuranceDisplay, StringComparison.OrdinalIgnoreCase))
            return HealthcareInsurance;

        return trimmed;
    }
}
