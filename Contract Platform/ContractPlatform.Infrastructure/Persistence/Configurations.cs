using ContractPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Infrastructure.Persistence;

internal static class ModelBuilderExtensions
{
    public static void ConfigureDomain(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(b =>
        {
            b.ToTable("Tenants");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Code).HasMaxLength(50).IsRequired();
            b.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<PartyType>(b =>
        {
            b.ToTable("PartyTypes");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();
            b.Property(x => x.Code).HasMaxLength(100).IsRequired();
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(500);
            b.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            // Target of the rules' composite FKs, so a rule cannot point at another tenant's type.
            b.HasAlternateKey(x => new { x.TenantId, x.Id });
            b.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });

        modelBuilder.Entity<PartyTypeContractRule>(b =>
        {
            b.ToTable("PartyTypeContractRules");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();
            b.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.FromPartyType)
                .WithMany()
                .HasForeignKey(x => new { x.TenantId, x.FromPartyTypeId })
                .HasPrincipalKey(x => new { x.TenantId, x.Id })
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ToPartyType)
                .WithMany()
                .HasForeignKey(x => new { x.TenantId, x.ToPartyTypeId })
                .HasPrincipalKey(x => new { x.TenantId, x.Id })
                .OnDelete(DeleteBehavior.Restrict);
            b.Property(x => x.ContractType).HasMaxLength(100).IsRequired();
            b.HasIndex(x => new { x.TenantId, x.FromPartyTypeId, x.ToPartyTypeId }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.ToPartyTypeId });
        });

        modelBuilder.Entity<Permission>(b =>
        {
            b.ToTable("Permissions");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();
            b.Property(x => x.Code).HasMaxLength(100).IsRequired();
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<UserPermission>(b =>
        {
            b.ToTable("UserPermissions");
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.UserId, x.PermissionId }).IsUnique();
            b.HasOne(x => x.Permission)
                .WithMany()
                .HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => x.PermissionId);
            // Granter only; the user's own rows cascade from Users, so this one must not.
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.GrantedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => x.GrantedByUserId);
        });

        modelBuilder.Entity<Party>(b =>
        {
            b.ToTable("Parties");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.NationalCode).HasMaxLength(20);
            b.Property(x => x.NationalId).HasMaxLength(20);
            b.Property(x => x.SiamCode).HasMaxLength(50);
            b.Property(x => x.SepicUserId);
            b.Property(x => x.Phone).HasMaxLength(50);
            b.Property(x => x.BaleBotToken).HasMaxLength(100);
            b.Property(x => x.BaleWalletId).HasMaxLength(100);
            b.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.PartyType)
                .WithMany()
                .HasForeignKey(x => x.PartyTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Users)
                .WithOne(x => x.Party)
                .HasForeignKey(x => x.PartyId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            b.Navigation(x => x.Users).HasField("_users").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasIndex(x => x.PartyTypeId);
            b.HasIndex(x => x.NationalCode).IsUnique().HasFilter("[NationalCode] IS NOT NULL");
            b.HasIndex(x => x.NationalId).IsUnique().HasFilter("[NationalId] IS NOT NULL");
            b.HasIndex(x => x.SepicUserId).IsUnique().HasFilter("[SepicUserId] IS NOT NULL");
        });

        modelBuilder.Entity<User>(b =>
        {
            // A party-less user is a platform user (System.* permissions only, enforced by User).
            b.ToTable("Users");
            b.HasKey(x => x.Id);
            b.Property(x => x.Username).HasMaxLength(100).IsRequired().IsUnicode();
            b.Property(x => x.Email).HasMaxLength(200);
            b.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            b.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            // Concurrent permission edits: the second save fails instead of silently overwriting.
            b.Property(x => x.PermissionsVersion).IsConcurrencyToken();
            b.Ignore(x => x.IsPlatformUser);
            b.HasMany(x => x.Permissions)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.Permissions).HasField("_permissions").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<ContractTemplate>(b =>
        {
            b.ToTable("ContractTemplates");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(1000);
            b.Property(x => x.Body).IsRequired();
            b.HasOne(x => x.PartyType)
                .WithMany()
                .HasForeignKey(x => x.PartyTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.OwnerParty)
                .WithMany()
                .HasForeignKey(x => x.OwnerPartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Versions)
                .WithOne(v => v.Template)
                .HasForeignKey(v => v.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.Versions).HasField("_versions").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasOne(x => x.CurrentPublishedVersion)
                .WithMany()
                .HasForeignKey(x => x.CurrentPublishedVersionId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne(x => x.CurrentDraftVersion)
                .WithMany()
                .HasForeignKey(x => x.CurrentDraftVersionId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasMany(x => x.ApplicablePartyTypes)
                .WithOne(x => x.Template)
                .HasForeignKey(x => x.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.ApplicablePartyTypes).HasField("_applicablePartyTypes").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasIndex(x => new { x.Scope, x.OwnerPartyId, x.PartyTypeId, x.Status });
        });

        modelBuilder.Entity<ContractTemplatePartyType>(b =>
        {
            b.ToTable("ContractTemplatePartyTypes");
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.TemplateId, x.PartyTypeId }).IsUnique();
            b.HasOne(x => x.PartyType)
                .WithMany()
                .HasForeignKey(x => x.PartyTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => x.PartyTypeId);
        });

        modelBuilder.Entity<ContractTemplateVersion>(b =>
        {
            b.ToTable("ContractTemplateVersions");
            b.HasKey(x => x.Id);
            b.Property(x => x.ContentHtml).IsRequired();
            b.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);
            b.HasMany(x => x.Steps)
                .WithOne(s => s.TemplateVersion)
                .HasForeignKey(s => s.TemplateVersionId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasMany(x => x.Fields)
                .WithOne(f => f.TemplateVersion)
                .HasForeignKey(f => f.TemplateVersionId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.Steps).HasField("_steps").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.Navigation(x => x.Fields).HasField("_fields").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasIndex(x => new { x.TemplateId, x.VersionNumber }).IsUnique();
        });

        modelBuilder.Entity<ContractTemplateStep>(b =>
        {
            b.ToTable("ContractTemplateSteps");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Audience).IsRequired();
            b.HasIndex(x => new { x.TemplateVersionId, x.DisplayOrder });
        });

        modelBuilder.Entity<ContractTemplateField>(b =>
        {
            b.ToTable("ContractTemplateFields");
            b.HasKey(x => x.Id);
            b.Property(x => x.Key).HasMaxLength(100).IsRequired();
            b.Property(x => x.Label).HasMaxLength(200).IsRequired();
            b.Property(x => x.DefaultValue);
            b.Property(x => x.Placeholder).HasMaxLength(200);
            b.HasIndex(x => new { x.TemplateVersionId, x.Key }).IsUnique();
            b.HasIndex(x => new { x.StepId, x.DisplayOrder });
            b.HasOne(x => x.Step)
                .WithMany()
                .HasForeignKey(x => x.StepId)
                .OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<ContractRequest>(b =>
        {
            b.ToTable("ContractRequests");
            b.HasKey(x => x.Id);
            b.Ignore(x => x.ContractType);
            b.HasOne(x => x.PartyTypeContractRule)
                .WithMany()
                .HasForeignKey(x => x.PartyTypeContractRuleId)
                .OnDelete(DeleteBehavior.Restrict);
            b.Property(x => x.RequesterInputCompleted).IsRequired();
            b.Property(x => x.RequiresPayment).IsRequired();
            b.Property(x => x.RequesterManagesContract).IsRequired();
            b.Property(x => x.PaymentResponsibility).IsRequired();
            b.Ignore(x => x.PaymentPayerPartyId);
            b.Ignore(x => x.PaymentPayeePartyId);
            b.Property(x => x.StartDate).HasMaxLength(10);
            b.Property(x => x.EndDate).HasMaxLength(10);
            b.Property(x => x.RejectionReason).HasMaxLength(2000);
            b.HasOne(x => x.RequesterParty)
                .WithMany()
                .HasForeignKey(x => x.RequesterPartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.TargetParty)
                .WithMany()
                .HasForeignKey(x => x.TargetPartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Template)
                .WithMany()
                .HasForeignKey(x => x.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.TemplateVersion)
                .WithMany()
                .HasForeignKey(x => x.TemplateVersionId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ResultingContract)
                .WithMany()
                .HasForeignKey(x => x.ResultingContractId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasMany(x => x.FieldValues)
                .WithOne(v => v.ContractRequest)
                .HasForeignKey(v => v.ContractRequestId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasMany(x => x.Comments)
                .WithOne(c => c.ContractRequest)
                .HasForeignKey(c => c.ContractRequestId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasMany(x => x.Attachments)
                .WithOne(a => a.ContractRequest)
                .HasForeignKey(a => a.ContractRequestId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.FieldValues).HasField("_fieldValues").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.Navigation(x => x.Comments).HasField("_comments").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.Navigation(x => x.Attachments).HasField("_attachments").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasIndex(x => new { x.Status, x.CreatedAt });
            b.HasIndex(x => x.TemplateVersionId);
        });

        modelBuilder.Entity<ContractRequestFieldValue>(b =>
        {
            b.ToTable("ContractRequestFieldValues");
            b.HasKey(x => x.Id);
            b.Property(x => x.FieldKey).HasMaxLength(100).IsRequired();
            b.HasOne(x => x.Field)
                .WithMany()
                .HasForeignKey(x => x.FieldId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => new { x.ContractRequestId, x.FieldKey }).IsUnique();
        });

        modelBuilder.Entity<ContractRequestComment>(b =>
        {
            b.ToTable("ContractRequestComments");
            b.HasKey(x => x.Id);
            b.Property(x => x.Body).HasMaxLength(4000).IsRequired();
            b.HasOne(x => x.AuthorUser)
                .WithMany()
                .HasForeignKey(x => x.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.ContractRequestId, x.CreatedAt });
        });

        modelBuilder.Entity<ContractRequestAttachment>(b =>
        {
            b.ToTable("ContractRequestAttachments");
            b.HasKey(x => x.Id);
            b.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            b.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
            b.Property(x => x.StoragePath).HasMaxLength(500).IsRequired();
            b.HasOne(x => x.UploadedByUser)
                .WithMany()
                .HasForeignKey(x => x.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Contract>(b =>
        {
            b.ToTable("Contracts");
            b.HasKey(x => x.Id);
            b.Property(x => x.ContractNumber).HasMaxLength(50).IsRequired();
            b.Property(x => x.ContractType).HasMaxLength(100).IsRequired();
            b.Property(x => x.EffectiveFrom).HasMaxLength(10);
            b.Property(x => x.EffectiveTo).HasMaxLength(10);
            b.Property(x => x.RequiresPayment).IsRequired();
            b.Property(x => x.RequesterManagesContract).IsRequired();
            b.Property(x => x.PaymentResponsibility).IsRequired();
            b.Ignore(x => x.PaymentPayerPartyId);
            b.Ignore(x => x.PaymentPayeePartyId);
            b.HasOne(x => x.RequesterParty)
                .WithMany()
                .HasForeignKey(x => x.RequesterPartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.TargetParty)
                .WithMany()
                .HasForeignKey(x => x.TargetPartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Template)
                .WithMany()
                .HasForeignKey(x => x.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.TemplateVersion)
                .WithMany()
                .HasForeignKey(x => x.TemplateVersionId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ContractRequest)
                .WithMany()
                .HasForeignKey(x => x.ContractRequestId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Versions)
                .WithOne(v => v.Contract)
                .HasForeignKey(v => v.ContractId);
            b.HasMany(x => x.Signatures)
                .WithOne(s => s.Contract)
                .HasForeignKey(s => s.ContractId);
            b.HasMany(x => x.Documents)
                .WithOne(d => d.Contract)
                .HasForeignKey(d => d.ContractId);
            b.Navigation(x => x.Versions).HasField("_versions").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.Navigation(x => x.Signatures).HasField("_signatures").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.Navigation(x => x.Documents).HasField("_documents").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasIndex(x => x.ContractNumber);
        });

        modelBuilder.Entity<ContractPayment>(b =>
        {
            b.ToTable("ContractPayments");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(32).IsRequired();
            b.Property(x => x.Description).HasMaxLength(255).IsRequired();
            b.Property(x => x.InvoicePayload).HasMaxLength(128).IsRequired();
            b.Property(x => x.InvoiceLink).HasMaxLength(1000);
            b.Property(x => x.PayeeBotToken).HasMaxLength(100).IsRequired();
            b.Property(x => x.PayeeWalletId).HasMaxLength(100).IsRequired();
            b.Property(x => x.BaleChargeId).HasMaxLength(200);
            b.Property(x => x.ProviderChargeId).HasMaxLength(200);
            b.HasOne(x => x.Contract)
                .WithMany()
                .HasForeignKey(x => x.ContractId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.PayerParty)
                .WithMany()
                .HasForeignKey(x => x.PayerPartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.PayeeParty)
                .WithMany()
                .HasForeignKey(x => x.PayeePartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => x.InvoicePayload).IsUnique();
            b.HasIndex(x => x.ContractId);
            b.HasIndex(x => x.BaleChargeId);
        });

        modelBuilder.Entity<ContractVersion>(b =>
        {
            b.ToTable("ContractVersions");
            b.HasKey(x => x.Id);
            b.Property(x => x.Body).IsRequired();
            b.Property(x => x.ChangeSummary).HasMaxLength(1000);
            b.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.ContractId, x.VersionNumber }).IsUnique();
        });

        modelBuilder.Entity<Signature>(b =>
        {
            b.ToTable("Signatures");
            b.HasKey(x => x.Id);
            b.Property(x => x.OtpHash).HasMaxLength(128);
            b.Property(x => x.IpAddress).HasMaxLength(64);
            b.Property(x => x.Phone).HasMaxLength(50);
            b.HasOne(x => x.Party)
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.SignedByUser)
                .WithMany()
                .HasForeignKey(x => x.SignedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.ContractId, x.PartyId }).IsUnique();
        });

        modelBuilder.Entity<Document>(b =>
        {
            b.ToTable("Documents");
            b.HasKey(x => x.Id);
            b.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            b.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
            b.Property(x => x.StoragePath).HasMaxLength(500).IsRequired();
            b.HasOne(x => x.ContractVersion)
                .WithMany()
                .HasForeignKey(x => x.ContractVersionId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<AuditLog>(b =>
        {
            b.ToTable("AuditLogs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Action).HasConversion<string>().HasMaxLength(100).IsRequired();
            b.Property(x => x.EntityType).HasConversion<string>().HasMaxLength(100).IsRequired();
            b.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne(x => x.Contract)
                .WithMany()
                .HasForeignKey(x => x.ContractId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => new { x.TenantId, x.ContractId, x.CreatedAt });
        });

        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.ToTable("OutboxMessages");
            b.HasKey(x => x.Id);
            b.Property(x => x.EventType).HasMaxLength(200).IsRequired();
            b.Property(x => x.Payload).IsRequired();
            b.HasIndex(x => x.ProcessedAt);
        });

        modelBuilder.Entity<IdempotencyRecord>(b =>
        {
            b.ToTable("IdempotencyRecords");
            b.HasKey(x => x.Id);
            b.Property(x => x.Key).HasMaxLength(100).IsRequired();
            b.Property(x => x.ResponseJson).IsRequired();
            b.HasIndex(x => new { x.TenantId, x.Key }).IsUnique();
        });
    }
}
