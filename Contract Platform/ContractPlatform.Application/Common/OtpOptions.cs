namespace ContractPlatform.Application.Common;

public sealed class OtpOptions
{
    public const string SectionName = "contract-platform";
    public int Length { get; set; } = 6;
    public int ExpirationInSeconds { get; set; } = 120;
    public bool ReturnDevCode { get; set; }
}
