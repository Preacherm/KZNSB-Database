using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisabilityServices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organizations_OrganizationId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_Cases_CaseId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_Persons_PersonId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_AspNetUsers_UserId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Persons_PersonId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_Cases_CaseId",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Cases_Persons_PersonId",
                table: "Cases");

            migrationBuilder.DropForeignKey(
                name: "FK_DataPermissions_Organizations_OrganizationId",
                table: "DataPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataPermissions_Persons_PersonId",
                table: "DataPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReferrals_Cases_CaseId",
                table: "ServiceReferrals");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_ServiceCategories_CategoryId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Person_Consent_Province",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Person_IdNumber",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Person_Province_LastName_FirstName",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_DataPermission_PersonId_OrganizationId_Active",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_DataPermission_PersonId_UserId_Active",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_Case_OrganizationId_Status_OpenedDate",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Case_PersonId_Status_PrimaryWorkerId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_CaseId",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_AuditLog_PersonId_Timestamp",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "ContactInfo",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "EligibilityCriteria",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "GeographicCoverage",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "IdNumber",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "DisabilityProfiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "DisabilityProfiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Assessments");

            migrationBuilder.RenameIndex(
                name: "IX_Service_ProviderOrganizationId_IsActive",
                table: "Services",
                newName: "IX_Services_ProviderOrganizationId_IsActive");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "Persons",
                newName: "EncryptedPersonalData");

            migrationBuilder.RenameIndex(
                name: "IX_AuditLog_UserId_Timestamp",
                table: "AuditLogs",
                newName: "IX_AuditLogs_UserId_Timestamp");

            migrationBuilder.RenameIndex(
                name: "IX_AuditLog_Timestamp",
                table: "AuditLogs",
                newName: "IX_AuditLogs_Timestamp");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Services",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Services",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "Services",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactInfoJson",
                table: "Services",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPerson",
                table: "Services",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "Services",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Cost",
                table: "Services",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "Services",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentWaitingList",
                table: "Services",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "Services",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibilityCriteriaJson",
                table: "Services",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeographicCoverageJson",
                table: "Services",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Services",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxWaitingTime",
                table: "Services",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<string>(
                name: "Requirements",
                table: "Services",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresAssessment",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "Services",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "Services",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WaitingListCount",
                table: "Services",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ServiceReferrals",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReferringUserId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReferringOrganizationId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReceivingOrganizationId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualServiceDate",
                table: "ServiceReferrals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "ServiceReferrals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConsentDate",
                table: "ServiceReferrals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ConsentProvided",
                table: "ServiceReferrals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedServiceDate",
                table: "ServiceReferrals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FollowUpNotes",
                table: "ServiceReferrals",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ServiceReferrals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "PersonId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "ServiceReferrals",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferralNumber",
                table: "ServiceReferrals",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferralReason",
                table: "ServiceReferrals",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReferredById",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "ServiceReferrals",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresFollowUp",
                table: "ServiceReferrals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "ServiceCategories",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "ServiceCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "ServiceCategories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "ServiceCategories",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ServiceCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ServiceCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "ServiceCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Province",
                table: "Persons",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Gender",
                table: "Persons",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Persons",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "Persons",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityNumber",
                table: "Persons",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Persons",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Persons",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryDisability",
                table: "Persons",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "Persons",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationUserId",
                table: "Organizations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationUserId1",
                table: "Organizations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "Organizations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "Organizations",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "Organizations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Organizations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationType",
                table: "Organizations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "Organizations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "DisabilityProfiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DisabilityProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "DisabilityProfiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PersonId",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "Conditions",
                table: "DataPermissions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntityId",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "EntityType",
                table: "DataPermissions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GrantedBy",
                table: "DataPermissions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DataPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Permission",
                table: "DataPermissions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "DataPermissions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaseNumber",
                table: "Cases",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "Cases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Cases",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Cases",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Cases",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "Cases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "CaseNotes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorId",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "ApprovalNotes",
                table: "CaseNotes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovedById",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "CaseNotes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToId",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FollowUpDate",
                table: "CaseNotes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "CaseNotes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "CaseNotes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFollowUpComplete",
                table: "CaseNotes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTemplate",
                table: "CaseNotes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NoteType",
                table: "CaseNotes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "CaseNotes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedAssessmentId",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedPersonId",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedServiceReferralId",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresApproval",
                table: "CaseNotes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "CaseNotes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "CaseNotes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TemplateCategory",
                table: "CaseNotes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "AuditLogs",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Action",
                table: "AuditLogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "Details",
                table: "AuditLogs",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntityId",
                table: "AuditLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntityType",
                table: "AuditLogs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "AuditLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "AuditLogs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssessmentNumber",
                table: "Assessments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "Assessments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConsentDate",
                table: "Assessments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ConsentProvided",
                table: "Assessments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ConsentProvidedById",
                table: "Assessments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "Assessments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisabilityLevel",
                table: "Assessments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstimatedDurationMinutes",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Instructions",
                table: "Assessments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Assessments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Assessments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NextAssessmentDate",
                table: "Assessments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Assessments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "Assessments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "RequiresFollowUp",
                table: "Assessments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledDate",
                table: "Assessments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ScoreJson",
                table: "Assessments",
                type: "nvarchar(max)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Assessments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Assessments",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SupportNeeds",
                table: "Assessments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedById",
                table: "Assessments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AssessmentDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsUploaded = table.Column<bool>(type: "bit", nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssessmentDocuments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentDocuments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentDocuments_Assessments_AssessmentId",
                        column: x => x.AssessmentId,
                        principalTable: "Assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentScores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Subcategory = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssessmentScores_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentScores_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentScores_Assessments_AssessmentId",
                        column: x => x.AssessmentId,
                        principalTable: "Assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AssessmentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    EstimatedDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ScoringInstructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplates_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplates_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CaseActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActivityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ActivityDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EstimatedDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    ActualDurationMinutes = table.Column<int>(type: "int", nullable: true),
                    IsUrgent = table.Column<bool>(type: "bit", nullable: false),
                    Outcome = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PerformedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedToId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedServiceReferralId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedAssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedCaseNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseActivities_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseActivities_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseActivities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseActivities_AspNetUsers_PerformedById",
                        column: x => x.PerformedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseActivities_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseActivities_Assessments_RelatedAssessmentId",
                        column: x => x.RelatedAssessmentId,
                        principalTable: "Assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CaseActivities_CaseNotes_RelatedCaseNoteId",
                        column: x => x.RelatedCaseNoteId,
                        principalTable: "CaseNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CaseActivities_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseActivities_Persons_RelatedPersonId",
                        column: x => x.RelatedPersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CaseActivities_ServiceReferrals_RelatedServiceReferralId",
                        column: x => x.RelatedServiceReferralId,
                        principalTable: "ServiceReferrals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CaseDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsUploaded = table.Column<bool>(type: "bit", nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileHash = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Version = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsConfidential = table.Column<bool>(type: "bit", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ApprovedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    RelatedPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedAssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedServiceReferralId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_AspNetUsers_UploadedById",
                        column: x => x.UploadedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_Assessments_RelatedAssessmentId",
                        column: x => x.RelatedAssessmentId,
                        principalTable: "Assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_Persons_RelatedPersonId",
                        column: x => x.RelatedPersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CaseDocuments_ServiceReferrals_RelatedServiceReferralId",
                        column: x => x.RelatedServiceReferralId,
                        principalTable: "ServiceReferrals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CaseNoteComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentCommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsEdited = table.Column<bool>(type: "bit", nullable: false),
                    EditedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EditReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CaseNoteCommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseNoteComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNoteComments_AspNetUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteComments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteComments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteComments_CaseNoteComments_CaseNoteCommentId",
                        column: x => x.CaseNoteCommentId,
                        principalTable: "CaseNoteComments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseNoteComments_CaseNoteComments_ParentCommentId",
                        column: x => x.ParentCommentId,
                        principalTable: "CaseNoteComments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseNoteComments_CaseNotes_CaseNoteId",
                        column: x => x.CaseNoteId,
                        principalTable: "CaseNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseNoteDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileHash = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    IsUploaded = table.Column<bool>(type: "bit", nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UploadedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseNoteDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNoteDocuments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteDocuments_AspNetUsers_CreatedById1",
                        column: x => x.CreatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteDocuments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteDocuments_AspNetUsers_UpdatedById1",
                        column: x => x.UpdatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteDocuments_AspNetUsers_UploadedById",
                        column: x => x.UploadedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseNoteDocuments_CaseNotes_CaseNoteId",
                        column: x => x.CaseNoteId,
                        principalTable: "CaseNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Consents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsGranted = table.Column<bool>(type: "bit", nullable: false),
                    ConsentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ConsentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConsentMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LegalBasis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AdditionalNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ConsentGivenById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consents_AspNetUsers_ConsentGivenById",
                        column: x => x.ConsentGivenById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consents_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consents_AspNetUsers_CreatedById1",
                        column: x => x.CreatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consents_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consents_AspNetUsers_UpdatedById1",
                        column: x => x.UpdatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consents_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceEligibilities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EligibilityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Criteria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    AgeRange = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IncomeRange = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisabilityTypes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GeographicRestrictions = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceEligibilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceEligibilities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceEligibilities_AspNetUsers_CreatedById1",
                        column: x => x.CreatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceEligibilities_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceEligibilities_AspNetUsers_UpdatedById1",
                        column: x => x.UpdatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceEligibilities_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentTemplateSections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    MaxScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ScoringInstructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentTemplateSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateSections_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateSections_AspNetUsers_CreatedById1",
                        column: x => x.CreatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateSections_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateSections_AspNetUsers_UpdatedById1",
                        column: x => x.UpdatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateSections_AssessmentTemplates_AssessmentTemplateId",
                        column: x => x.AssessmentTemplateId,
                        principalTable: "AssessmentTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentTemplateQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentTemplateSectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    QuestionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AnswerOptions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaxScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    HelpText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValidationRules = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentTemplateQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateQuestions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateQuestions_AspNetUsers_CreatedById1",
                        column: x => x.CreatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateQuestions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateQuestions_AspNetUsers_UpdatedById1",
                        column: x => x.UpdatedById1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssessmentTemplateQuestions_AssessmentTemplateSections_AssessmentTemplateSectionId",
                        column: x => x.AssessmentTemplateSectionId,
                        principalTable: "AssessmentTemplateSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("9e7c1b5a-0d36-43d5-b4df-855d4fd132cd"), 0, "b7295705-e203-405d-b768-cb11f2ef9ce3", new DateTime(2025, 7, 6, 21, 11, 21, 150, DateTimeKind.Utc).AddTicks(3565), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEOQyqErdGF10sM+XNPJPBiub09SHyiX3ZfMmjatliTagy/LGcsTJ8VtggTwB7loM1Q==", null, false, 0, "f9ec3937-0d6d-47d1-839d-57ccaab623a3", false, "admin@example.com" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_CreatedById",
                table: "Services",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Services_IsActive",
                table: "Services",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Services_IsActive_ServiceType",
                table: "Services",
                columns: new[] { "IsActive", "ServiceType" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_Name",
                table: "Services",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ProviderOrganizationId",
                table: "Services",
                column: "ProviderOrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceType",
                table: "Services",
                column: "ServiceType");

            migrationBuilder.CreateIndex(
                name: "IX_Services_UpdatedById",
                table: "Services",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReferrals_CreatedById",
                table: "ServiceReferrals",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReferrals_PersonId",
                table: "ServiceReferrals",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReferrals_ReferredById",
                table: "ServiceReferrals",
                column: "ReferredById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReferrals_Status_ReferralDate",
                table: "ServiceReferrals",
                columns: new[] { "Status", "ReferralDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReferrals_UpdatedById",
                table: "ServiceReferrals",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_CreatedById",
                table: "ServiceCategories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_DisplayOrder",
                table: "ServiceCategories",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_IsActive",
                table: "ServiceCategories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_Name",
                table: "ServiceCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_UpdatedById",
                table: "ServiceCategories",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_CreatedById",
                table: "Persons",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_FirstName_LastName_DateOfBirth",
                table: "Persons",
                columns: new[] { "FirstName", "LastName", "DateOfBirth" });

            migrationBuilder.CreateIndex(
                name: "IX_Persons_IdentityNumber",
                table: "Persons",
                column: "IdentityNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Persons_UpdatedById",
                table: "Persons",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ApplicationUserId",
                table: "Organizations",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ApplicationUserId1",
                table: "Organizations",
                column: "ApplicationUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_CreatedById",
                table: "Organizations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_Province_OrganizationType",
                table: "Organizations",
                columns: new[] { "Province", "OrganizationType" });

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_UpdatedById",
                table: "Organizations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DisabilityProfiles_CreatedById",
                table: "DisabilityProfiles",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DisabilityProfiles_UpdatedById",
                table: "DisabilityProfiles",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_CreatedById",
                table: "DataPermissions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_PersonId",
                table: "DataPermissions",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_UpdatedById",
                table: "DataPermissions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CaseNumber",
                table: "Cases",
                column: "CaseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CreatedById",
                table: "Cases",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_OrganizationId",
                table: "Cases",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_PersonId",
                table: "Cases",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_Status_CreatedAt",
                table: "Cases",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Cases_UpdatedById",
                table: "Cases",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_ApprovedById",
                table: "CaseNotes",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_AssignedToId",
                table: "CaseNotes",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_CaseId_CreatedAt",
                table: "CaseNotes",
                columns: new[] { "CaseId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_CreatedById",
                table: "CaseNotes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_NoteType",
                table: "CaseNotes",
                column: "NoteType");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_RelatedAssessmentId",
                table: "CaseNotes",
                column: "RelatedAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_RelatedPersonId",
                table: "CaseNotes",
                column: "RelatedPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_RelatedServiceReferralId",
                table: "CaseNotes",
                column: "RelatedServiceReferralId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_UpdatedById",
                table: "CaseNotes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityType_EntityId",
                table: "AuditLogs",
                columns: new[] { "EntityType", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_PersonId",
                table: "AuditLogs",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_TableName",
                table: "AuditLogs",
                column: "TableName");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_TableName_EntityId",
                table: "AuditLogs",
                columns: new[] { "TableName", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_TableName_RecordId",
                table: "AuditLogs",
                columns: new[] { "TableName", "RecordId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_AssessmentNumber",
                table: "Assessments",
                column: "AssessmentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_ConsentProvidedById",
                table: "Assessments",
                column: "ConsentProvidedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_CreatedById",
                table: "Assessments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_Status_ScheduledDate",
                table: "Assessments",
                columns: new[] { "Status", "ScheduledDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_UpdatedById",
                table: "Assessments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentDocuments_AssessmentId",
                table: "AssessmentDocuments",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentDocuments_CreatedById",
                table: "AssessmentDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentDocuments_UpdatedById",
                table: "AssessmentDocuments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentScores_AssessmentId",
                table: "AssessmentScores",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentScores_CreatedById",
                table: "AssessmentScores",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentScores_UpdatedById",
                table: "AssessmentScores",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateQuestions_AssessmentTemplateSectionId",
                table: "AssessmentTemplateQuestions",
                column: "AssessmentTemplateSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateQuestions_AssessmentTemplateSectionId_DisplayOrder",
                table: "AssessmentTemplateQuestions",
                columns: new[] { "AssessmentTemplateSectionId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateQuestions_CreatedById",
                table: "AssessmentTemplateQuestions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateQuestions_CreatedById1",
                table: "AssessmentTemplateQuestions",
                column: "CreatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateQuestions_UpdatedById",
                table: "AssessmentTemplateQuestions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateQuestions_UpdatedById1",
                table: "AssessmentTemplateQuestions",
                column: "UpdatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplates_AssessmentType",
                table: "AssessmentTemplates",
                column: "AssessmentType");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplates_AssessmentType_Version",
                table: "AssessmentTemplates",
                columns: new[] { "AssessmentType", "Version" });

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplates_CreatedById",
                table: "AssessmentTemplates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplates_DisplayOrder",
                table: "AssessmentTemplates",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplates_IsActive",
                table: "AssessmentTemplates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplates_UpdatedById",
                table: "AssessmentTemplates",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateSections_AssessmentTemplateId",
                table: "AssessmentTemplateSections",
                column: "AssessmentTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateSections_AssessmentTemplateId_DisplayOrder",
                table: "AssessmentTemplateSections",
                columns: new[] { "AssessmentTemplateId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateSections_CreatedById",
                table: "AssessmentTemplateSections",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateSections_CreatedById1",
                table: "AssessmentTemplateSections",
                column: "CreatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateSections_UpdatedById",
                table: "AssessmentTemplateSections",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentTemplateSections_UpdatedById1",
                table: "AssessmentTemplateSections",
                column: "UpdatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_ApprovedById",
                table: "CaseActivities",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_AssignedToId",
                table: "CaseActivities",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_CaseId_ActivityDate",
                table: "CaseActivities",
                columns: new[] { "CaseId", "ActivityDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_CreatedById",
                table: "CaseActivities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_PerformedById",
                table: "CaseActivities",
                column: "PerformedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_RelatedAssessmentId",
                table: "CaseActivities",
                column: "RelatedAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_RelatedCaseNoteId",
                table: "CaseActivities",
                column: "RelatedCaseNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_RelatedPersonId",
                table: "CaseActivities",
                column: "RelatedPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_RelatedServiceReferralId",
                table: "CaseActivities",
                column: "RelatedServiceReferralId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_Status_DueDate",
                table: "CaseActivities",
                columns: new[] { "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CaseActivities_UpdatedById",
                table: "CaseActivities",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_ApprovedById",
                table: "CaseDocuments",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_CaseId",
                table: "CaseDocuments",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_CreatedById",
                table: "CaseDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_DocumentType_Category",
                table: "CaseDocuments",
                columns: new[] { "DocumentType", "Category" });

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_RelatedAssessmentId",
                table: "CaseDocuments",
                column: "RelatedAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_RelatedPersonId",
                table: "CaseDocuments",
                column: "RelatedPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_RelatedServiceReferralId",
                table: "CaseDocuments",
                column: "RelatedServiceReferralId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_Status",
                table: "CaseDocuments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_UpdatedById",
                table: "CaseDocuments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDocuments_UploadedById",
                table: "CaseDocuments",
                column: "UploadedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteComments_AuthorId",
                table: "CaseNoteComments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteComments_CaseNoteCommentId",
                table: "CaseNoteComments",
                column: "CaseNoteCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteComments_CaseNoteId",
                table: "CaseNoteComments",
                column: "CaseNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteComments_CreatedById",
                table: "CaseNoteComments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteComments_ParentCommentId",
                table: "CaseNoteComments",
                column: "ParentCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteComments_UpdatedById",
                table: "CaseNoteComments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteDocuments_CaseNoteId",
                table: "CaseNoteDocuments",
                column: "CaseNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteDocuments_CreatedById",
                table: "CaseNoteDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteDocuments_CreatedById1",
                table: "CaseNoteDocuments",
                column: "CreatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteDocuments_UpdatedById",
                table: "CaseNoteDocuments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteDocuments_UpdatedById1",
                table: "CaseNoteDocuments",
                column: "UpdatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNoteDocuments_UploadedById",
                table: "CaseNoteDocuments",
                column: "UploadedById");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_ConsentGivenById",
                table: "Consents",
                column: "ConsentGivenById");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_CreatedById",
                table: "Consents",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_CreatedById1",
                table: "Consents",
                column: "CreatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_PersonId",
                table: "Consents",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_UpdatedById",
                table: "Consents",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_UpdatedById1",
                table: "Consents",
                column: "UpdatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEligibilities_CreatedById",
                table: "ServiceEligibilities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEligibilities_CreatedById1",
                table: "ServiceEligibilities",
                column: "CreatedById1");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEligibilities_ServiceId",
                table: "ServiceEligibilities",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEligibilities_UpdatedById",
                table: "ServiceEligibilities",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEligibilities_UpdatedById1",
                table: "ServiceEligibilities",
                column: "UpdatedById1");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizations_OrganizationId",
                table: "AspNetUsers",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_AspNetUsers_ConsentProvidedById",
                table: "Assessments",
                column: "ConsentProvidedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_AspNetUsers_CreatedById",
                table: "Assessments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_AspNetUsers_UpdatedById",
                table: "Assessments",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_Cases_CaseId",
                table: "Assessments",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_Persons_PersonId",
                table: "Assessments",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_AspNetUsers_UserId",
                table: "AuditLogs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Persons_PersonId",
                table: "AuditLogs",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_AspNetUsers_ApprovedById",
                table: "CaseNotes",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_AspNetUsers_AssignedToId",
                table: "CaseNotes",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_AspNetUsers_CreatedById",
                table: "CaseNotes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_AspNetUsers_UpdatedById",
                table: "CaseNotes",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_Assessments_RelatedAssessmentId",
                table: "CaseNotes",
                column: "RelatedAssessmentId",
                principalTable: "Assessments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_Cases_CaseId",
                table: "CaseNotes",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_Persons_RelatedPersonId",
                table: "CaseNotes",
                column: "RelatedPersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_ServiceReferrals_RelatedServiceReferralId",
                table: "CaseNotes",
                column: "RelatedServiceReferralId",
                principalTable: "ServiceReferrals",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_AspNetUsers_CreatedById",
                table: "Cases",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_AspNetUsers_UpdatedById",
                table: "Cases",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_Persons_PersonId",
                table: "Cases",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataPermissions_AspNetUsers_CreatedById",
                table: "DataPermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataPermissions_AspNetUsers_UpdatedById",
                table: "DataPermissions",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataPermissions_Organizations_OrganizationId",
                table: "DataPermissions",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataPermissions_Persons_PersonId",
                table: "DataPermissions",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DisabilityProfiles_AspNetUsers_CreatedById",
                table: "DisabilityProfiles",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DisabilityProfiles_AspNetUsers_UpdatedById",
                table: "DisabilityProfiles",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_AspNetUsers_ApplicationUserId",
                table: "Organizations",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_AspNetUsers_ApplicationUserId1",
                table: "Organizations",
                column: "ApplicationUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_AspNetUsers_CreatedById",
                table: "Organizations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_AspNetUsers_UpdatedById",
                table: "Organizations",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_AspNetUsers_CreatedById",
                table: "Persons",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_AspNetUsers_UpdatedById",
                table: "Persons",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceCategories_AspNetUsers_CreatedById",
                table: "ServiceCategories",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceCategories_AspNetUsers_UpdatedById",
                table: "ServiceCategories",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReferrals_AspNetUsers_CreatedById",
                table: "ServiceReferrals",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReferrals_AspNetUsers_ReferredById",
                table: "ServiceReferrals",
                column: "ReferredById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReferrals_AspNetUsers_UpdatedById",
                table: "ServiceReferrals",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReferrals_Cases_CaseId",
                table: "ServiceReferrals",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReferrals_Persons_PersonId",
                table: "ServiceReferrals",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_AspNetUsers_CreatedById",
                table: "Services",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_AspNetUsers_UpdatedById",
                table: "Services",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_ServiceCategories_CategoryId",
                table: "Services",
                column: "CategoryId",
                principalTable: "ServiceCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organizations_OrganizationId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_AspNetUsers_ConsentProvidedById",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_AspNetUsers_CreatedById",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_AspNetUsers_UpdatedById",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_Cases_CaseId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_Persons_PersonId",
                table: "Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_AspNetUsers_UserId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Persons_PersonId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_AspNetUsers_ApprovedById",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_AspNetUsers_AssignedToId",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_AspNetUsers_CreatedById",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_AspNetUsers_UpdatedById",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_Assessments_RelatedAssessmentId",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_Cases_CaseId",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_Persons_RelatedPersonId",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseNotes_ServiceReferrals_RelatedServiceReferralId",
                table: "CaseNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Cases_AspNetUsers_CreatedById",
                table: "Cases");

            migrationBuilder.DropForeignKey(
                name: "FK_Cases_AspNetUsers_UpdatedById",
                table: "Cases");

            migrationBuilder.DropForeignKey(
                name: "FK_Cases_Persons_PersonId",
                table: "Cases");

            migrationBuilder.DropForeignKey(
                name: "FK_DataPermissions_AspNetUsers_CreatedById",
                table: "DataPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataPermissions_AspNetUsers_UpdatedById",
                table: "DataPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataPermissions_Organizations_OrganizationId",
                table: "DataPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataPermissions_Persons_PersonId",
                table: "DataPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DisabilityProfiles_AspNetUsers_CreatedById",
                table: "DisabilityProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_DisabilityProfiles_AspNetUsers_UpdatedById",
                table: "DisabilityProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_AspNetUsers_ApplicationUserId",
                table: "Organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_AspNetUsers_ApplicationUserId1",
                table: "Organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_AspNetUsers_CreatedById",
                table: "Organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_AspNetUsers_UpdatedById",
                table: "Organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_Persons_AspNetUsers_CreatedById",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_Persons_AspNetUsers_UpdatedById",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceCategories_AspNetUsers_CreatedById",
                table: "ServiceCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceCategories_AspNetUsers_UpdatedById",
                table: "ServiceCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReferrals_AspNetUsers_CreatedById",
                table: "ServiceReferrals");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReferrals_AspNetUsers_ReferredById",
                table: "ServiceReferrals");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReferrals_AspNetUsers_UpdatedById",
                table: "ServiceReferrals");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReferrals_Cases_CaseId",
                table: "ServiceReferrals");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReferrals_Persons_PersonId",
                table: "ServiceReferrals");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_AspNetUsers_CreatedById",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_AspNetUsers_UpdatedById",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_ServiceCategories_CategoryId",
                table: "Services");

            migrationBuilder.DropTable(
                name: "AssessmentDocuments");

            migrationBuilder.DropTable(
                name: "AssessmentScores");

            migrationBuilder.DropTable(
                name: "AssessmentTemplateQuestions");

            migrationBuilder.DropTable(
                name: "CaseActivities");

            migrationBuilder.DropTable(
                name: "CaseDocuments");

            migrationBuilder.DropTable(
                name: "CaseNoteComments");

            migrationBuilder.DropTable(
                name: "CaseNoteDocuments");

            migrationBuilder.DropTable(
                name: "Consents");

            migrationBuilder.DropTable(
                name: "ServiceEligibilities");

            migrationBuilder.DropTable(
                name: "AssessmentTemplateSections");

            migrationBuilder.DropTable(
                name: "AssessmentTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Services_CreatedById",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_IsActive",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_IsActive_ServiceType",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_Name",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ProviderOrganizationId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ServiceType",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_UpdatedById",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReferrals_CreatedById",
                table: "ServiceReferrals");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReferrals_PersonId",
                table: "ServiceReferrals");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReferrals_ReferredById",
                table: "ServiceReferrals");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReferrals_Status_ReferralDate",
                table: "ServiceReferrals");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReferrals_UpdatedById",
                table: "ServiceReferrals");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_CreatedById",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_DisplayOrder",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_IsActive",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_Name",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_UpdatedById",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_Persons_CreatedById",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_FirstName_LastName_DateOfBirth",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_IdentityNumber",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_UpdatedById",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_ApplicationUserId",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_ApplicationUserId1",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_CreatedById",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_Province_OrganizationType",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_UpdatedById",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_DisabilityProfiles_CreatedById",
                table: "DisabilityProfiles");

            migrationBuilder.DropIndex(
                name: "IX_DisabilityProfiles_UpdatedById",
                table: "DisabilityProfiles");

            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_CreatedById",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_PersonId",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_UpdatedById",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_Cases_CaseNumber",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_CreatedById",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_OrganizationId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_PersonId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_Status_CreatedAt",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_UpdatedById",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_ApprovedById",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_AssignedToId",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_CaseId_CreatedAt",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_CreatedById",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_NoteType",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_RelatedAssessmentId",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_RelatedPersonId",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_RelatedServiceReferralId",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_CaseNotes_UpdatedById",
                table: "CaseNotes");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_EntityType_EntityId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_PersonId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_TableName",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_TableName_EntityId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_TableName_RecordId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_AssessmentNumber",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_ConsentProvidedById",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_CreatedById",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_Status_ScheduledDate",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_UpdatedById",
                table: "Assessments");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("9e7c1b5a-0d36-43d5-b4df-855d4fd132cd"));

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ContactInfoJson",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ContactPerson",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Cost",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CurrentWaitingList",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "EligibilityCriteriaJson",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "GeographicCoverageJson",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "MaxWaitingTime",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Requirements",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "RequiresAssessment",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "WaitingListCount",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ActualServiceDate",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "ConsentDate",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "ConsentProvided",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "ExpectedServiceDate",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "FollowUpNotes",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "PersonId",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "ReferralNumber",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "ReferralReason",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "ReferredById",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "RequiresFollowUp",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "ServiceReferrals");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "IdentityNumber",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "PrimaryDisability",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId1",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "OrganizationType",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "DisabilityProfiles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DisabilityProfiles");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "DisabilityProfiles");

            migrationBuilder.DropColumn(
                name: "Conditions",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "EntityType",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "GrantedBy",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "Permission",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "DataPermissions");

            migrationBuilder.DropColumn(
                name: "CaseNumber",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "ApprovalNotes",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "AssignedToId",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "FollowUpDate",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "IsFollowUpComplete",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "IsTemplate",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "NoteType",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "RelatedAssessmentId",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "RelatedPersonId",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "RelatedServiceReferralId",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "RequiresApproval",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "TemplateCategory",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "CaseNotes");

            migrationBuilder.DropColumn(
                name: "Details",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "EntityType",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "AssessmentNumber",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "ConsentDate",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "ConsentProvided",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "ConsentProvidedById",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "DisabilityLevel",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "EstimatedDurationMinutes",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Instructions",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "NextAssessmentDate",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "RequiresFollowUp",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "ScheduledDate",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "ScoreJson",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "SupportNeeds",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Assessments");

            migrationBuilder.RenameIndex(
                name: "IX_Services_ProviderOrganizationId_IsActive",
                table: "Services",
                newName: "IX_Service_ProviderOrganizationId_IsActive");

            migrationBuilder.RenameColumn(
                name: "EncryptedPersonalData",
                table: "Persons",
                newName: "UpdatedBy");

            migrationBuilder.RenameIndex(
                name: "IX_AuditLogs_UserId_Timestamp",
                table: "AuditLogs",
                newName: "IX_AuditLog_UserId_Timestamp");

            migrationBuilder.RenameIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                newName: "IX_AuditLog_Timestamp");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Services",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactInfo",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibilityCriteria",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeographicCoverage",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ServiceReferrals",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<Guid>(
                name: "ReferringUserId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ReferringOrganizationId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ReceivingOrganizationId",
                table: "ServiceReferrals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ServiceReferrals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "ServiceReferrals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ServiceCategories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "ServiceCategories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Province",
                table: "Persons",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Gender",
                table: "Persons",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Persons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdNumber",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "DisabilityProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "DisabilityProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "PersonId",
                table: "DataPermissions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "DataPermissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "DataPermissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Cases",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Cases",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "CaseNotes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorId",
                table: "CaseNotes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "CaseNotes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "CaseNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "CaseNotes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "AuditLogs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Action",
                table: "AuditLogs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Score",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Person_Consent_Province",
                table: "Persons",
                columns: new[] { "ConsentDataSharing", "Province" });

            migrationBuilder.CreateIndex(
                name: "IX_Person_IdNumber",
                table: "Persons",
                column: "IdNumber",
                unique: true,
                filter: "IdNumber IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Person_Province_LastName_FirstName",
                table: "Persons",
                columns: new[] { "Province", "LastName", "FirstName" });

            migrationBuilder.CreateIndex(
                name: "IX_DataPermission_PersonId_OrganizationId_Active",
                table: "DataPermissions",
                columns: new[] { "PersonId", "OrganizationId", "IsActive" },
                filter: "IsActive = 1");

            migrationBuilder.CreateIndex(
                name: "IX_DataPermission_PersonId_UserId_Active",
                table: "DataPermissions",
                columns: new[] { "PersonId", "UserId", "IsActive" },
                filter: "IsActive = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Case_OrganizationId_Status_OpenedDate",
                table: "Cases",
                columns: new[] { "OrganizationId", "Status", "OpenedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Case_PersonId_Status_PrimaryWorkerId",
                table: "Cases",
                columns: new[] { "PersonId", "Status", "PrimaryWorkerId" });

            migrationBuilder.CreateIndex(
                name: "IX_CaseNotes_CaseId",
                table: "CaseNotes",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_PersonId_Timestamp",
                table: "AuditLogs",
                columns: new[] { "PersonId", "Timestamp" });

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizations_OrganizationId",
                table: "AspNetUsers",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_Cases_CaseId",
                table: "Assessments",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_Persons_PersonId",
                table: "Assessments",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_AspNetUsers_UserId",
                table: "AuditLogs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Persons_PersonId",
                table: "AuditLogs",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseNotes_Cases_CaseId",
                table: "CaseNotes",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_Persons_PersonId",
                table: "Cases",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DataPermissions_Organizations_OrganizationId",
                table: "DataPermissions",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_DataPermissions_Persons_PersonId",
                table: "DataPermissions",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReferrals_Cases_CaseId",
                table: "ServiceReferrals",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_ServiceCategories_CategoryId",
                table: "Services",
                column: "CategoryId",
                principalTable: "ServiceCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
