using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjectApp.Domain.Entities;
using ProjectApp.Domain.Enum;

namespace ProjectApp.Api.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApplicantEducation> ApplicantEducations { get; set; }

    public virtual DbSet<ApplicantJobApplication> ApplicantJobApplications { get; set; }

    public virtual DbSet<ApplicantProfile> ApplicantProfiles { get; set; }

    //public virtual DbSet<ApplicantResume> ApplicantResumes { get; set; }

    public virtual DbSet<ApplicantSkill> ApplicantSkills { get; set; }

    public virtual DbSet<ApplicantTestimonial> ApplicantTestimonials { get; set; }

    public virtual DbSet<ApplicantWorkHistory> ApplicantWorkHistories { get; set; }

    //public virtual DbSet<CarouselSliderImage> CarouselSliderImages { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<CompanyJob> CompanyJobs { get; set; }

    public virtual DbSet<CompanyJobSector> CompanyJobSectors { get; set; }

    public virtual DbSet<CompanyLocation> CompanyLocations { get; set; }

    public virtual DbSet<CompanyProfile> CompanyProfiles { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    //public virtual DbSet<ProvinceDemoFileAttachment> ProvinceDemoFileAttachments { get; set; }

    public virtual DbSet<RegisteredUser> RegisteredUsers { get; set; }

    //public virtual DbSet<Role> Roles { get; set; }

    //public virtual DbSet<RoleClaim> RoleClaims { get; set; }

    public virtual DbSet<Sector> Sectors { get; set; }

    // public virtual DbSet<UserClaim> UserClaims { get; set; }

    // public virtual DbSet<UserLogin> UserLogins { get; set; }

    public virtual DbSet<UserSector> UserSectors { get; set; }

    // public virtual DbSet<UserToken> UserTokens { get; set; }

    // public virtual DbSet<VSectorJobCount> VSectorJobCounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicantEducation>(entity =>
        {
            entity.ToTable("Applicant_Educations");

            entity.HasIndex(e => e.ApplicantProfileId, "IX_Applicant_Educations_Applicant_Profile_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplicantProfileId).HasColumnName("Applicant_Profile_ID");
            entity.Property(e => e.CertificateDiploma)
                .HasMaxLength(100)
                .HasColumnName("Certificate_Diploma");
            entity.Property(e => e.CompletionYear).HasColumnName("Completion_Year");
            entity.Property(e => e.IsInProgress).HasColumnName("Is_In_Progress");
            entity.Property(e => e.Major).HasMaxLength(100);
            entity.Property(e => e.StartYear).HasColumnName("Start_Year");

            entity.HasOne(d => d.ApplicantProfile).WithMany(p => p.ApplicantEducations).HasForeignKey(d => d.ApplicantProfileId);
        });

        modelBuilder.Entity<ApplicantJobApplication>(entity =>
        {
            entity.ToTable("Applicant_Job_Applications");

            entity.HasIndex(e => e.ApplicantProfileId, "IX_Applicant_Job_Applications_Applicant_Profile_ID");

            entity.HasIndex(e => e.CompanyJobId, "IX_Applicant_Job_Applications_Company_Job_Id");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplicantProfileId).HasColumnName("Applicant_Profile_ID");
            entity.Property(e => e.ApplicationDate).HasColumnName("Application_Date");
            entity.Property(e => e.ApplicationStatus)
                .HasDefaultValue(ApplicationStatus.Applied)
                .HasColumnName("Application_Status");
            entity.Property(e => e.CompanyJobId).HasColumnName("Company_Job_Id");
            entity.Property(e => e.CoverLetterLocation).HasColumnName("CoverLetter_Location");
            entity.Property(e => e.DeleteFlag).HasColumnName("Delete_Flag");
            entity.Property(e => e.ExpectedSalary)
                .HasMaxLength(50)
                .HasColumnName("Expected_Salary");
            entity.Property(e => e.ResumeLocation).HasColumnName("Resume_Location");
            entity.Property(e => e.SkillMatrixLocation).HasColumnName("Skill_Matrix_Location");

            entity.HasOne(d => d.ApplicantProfile).WithMany(p => p.ApplicantJobApplications).HasForeignKey(d => d.ApplicantProfileId);

            entity.HasOne(d => d.CompanyJob).WithMany(p => p.ApplicantJobApplications).HasForeignKey(d => d.CompanyJobId);
        });

        modelBuilder.Entity<ApplicantProfile>(entity =>
        {
            entity.ToTable("Applicant_Profiles");

            entity.HasIndex(e => e.CityId, "IX_Applicant_Profiles_City_ID");

            entity.HasIndex(e => e.CountryId, "IX_Applicant_Profiles_Country_ID");

            entity.HasIndex(e => e.ProvinceId, "IX_Applicant_Profiles_Province_ID");

            entity.HasIndex(e => e.RegisteredUserId, "IX_Applicant_Profiles_Registered_User_ID").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AcademicLevel).HasColumnName("Academic_Level");
            entity.Property(e => e.CityId).HasColumnName("City_ID");
            entity.Property(e => e.CountryId).HasColumnName("Country_ID");
            entity.Property(e => e.GitHubUrl)
                .HasMaxLength(100)
                .HasColumnName("GitHub_URL");
            entity.Property(e => e.JobTitle)
                .HasMaxLength(100)
                .HasColumnName("Job_Title");
            entity.Property(e => e.LinkedInUrl)
                .HasMaxLength(100)
                .HasColumnName("LinkedIn_URL");
            entity.Property(e => e.ProfileImg).HasColumnName("Profile_Img");
            entity.Property(e => e.ProfileIsPublic).HasColumnName("Profile_Is_Public");
            entity.Property(e => e.ProfileUrl)
                .HasMaxLength(100)
                .HasColumnName("Profile_URL");
            entity.Property(e => e.ProvinceId).HasColumnName("Province_ID");
            entity.Property(e => e.RegisteredUserId).HasColumnName("Registered_User_ID");
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ResumeLocation).HasColumnName("Resume_Location");
            // entity.Property(e => e.StreetAddress)
            //     .HasMaxLength(100)
            //     .HasColumnName("Street_Address");
            //entity.Property(e => e.ZipPostalCode).HasColumnName("Zip_Postal_Code");

             entity.HasOne(d => d.City).WithMany(p => p.ApplicantProfiles).HasForeignKey(d => d.CityId);

             entity.HasOne(d => d.Country).WithMany(p => p.ApplicantProfiles).HasForeignKey(d => d.CountryId);

             entity.HasOne(d => d.Province).WithMany(p => p.ApplicantProfiles).HasForeignKey(d => d.ProvinceId);

            entity.HasOne(d => d.RegisteredUser).WithOne(p => p.ApplicantProfile).HasForeignKey<ApplicantProfile>(d => d.RegisteredUserId);
        });

        //modelBuilder.Entity<ApplicantResume>(entity =>
        // {
        //     entity.HasKey(e => e.ResumeId);

        //     entity.ToTable("Applicant_Resumes");

        //     entity.HasIndex(e => e.ApplicantProfileId, "IX_Applicant_Resumes_Applicant_Profile_ID");

        //     entity.Property(e => e.ResumeId).HasColumnName("Resume_ID");
        //     entity.Property(e => e.ApplicantProfileId).HasColumnName("Applicant_Profile_ID");
        //     entity.Property(e => e.ResumeLocation).HasColumnName("Resume_Location");

        //     entity.HasOne(d => d.ApplicantProfile).WithMany(p => p.ApplicantResumes).HasForeignKey(d => d.ApplicantProfileId);
        // });

        modelBuilder.Entity<ApplicantSkill>(entity =>
        {
            entity.ToTable("Applicant_Skills");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplicantProfileId).HasColumnName("Applicant_Profile_ID");
            entity.Property(e => e.SkillName).HasMaxLength(100);
        });

        modelBuilder.Entity<ApplicantTestimonial>(entity =>
        {
            entity.ToTable("Applicant_Testimonial");

            entity.HasIndex(e => e.ApplicantProfileId, "IX_Applicant_Testimonial_Applicant_Profile_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplicantProfileId).HasColumnName("Applicant_Profile_ID");

            entity.HasOne(d => d.ApplicantProfile).WithMany(p => p.ApplicantTestimonials).HasForeignKey(d => d.ApplicantProfileId);
        });

        modelBuilder.Entity<ApplicantWorkHistory>(entity =>
        {
            entity.ToTable("Applicant_Work_History");

            entity.HasIndex(e => e.ApplicantProfileId, "IX_Applicant_Work_History_Applicant_Profile_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplicantProfileId).HasColumnName("Applicant_Profile_ID");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(100)
                .HasColumnName("Company_Name");
            entity.Property(e => e.EndYear).HasColumnName("End_Year");
            entity.Property(e => e.IsPresent).HasColumnName("Is_Present");
            entity.Property(e => e.JobDescription)
                .HasMaxLength(500)
                .HasColumnName("Job_Description");
            entity.Property(e => e.JobTitle)
                .HasMaxLength(100)
                .HasColumnName("Job_Title");
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.StartMonth).HasColumnName("Start_Month");
            entity.Property(e => e.StartYear).HasColumnName("Start_Year");

            entity.HasOne(d => d.ApplicantProfile).WithMany(p => p.ApplicantWorkHistories).HasForeignKey(d => d.ApplicantProfileId);
        });

        //modelBuilder.Entity<CarouselSliderImage>(entity =>
        // {
        //     entity.Property(e => e.CarouselButtonTitle)
        //         .HasMaxLength(150)
        //         .HasColumnName("Carousel_Button_Title");
        //     entity.Property(e => e.CarouselButtonUrl)
        //         .HasMaxLength(150)
        //         .HasColumnName("Carousel_Button_URL");
        //     entity.Property(e => e.ContentCaption)
        //         .HasMaxLength(250)
        //         .HasColumnName("Content_Caption");
        //     entity.Property(e => e.Csimage).HasColumnName("CSImage");
        //     entity.Property(e => e.HeadingContent)
        //         .HasMaxLength(150)
        //         .HasColumnName("Heading_Content");
        // });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasIndex(e => e.ProvinceId, "IX_Cities_Province_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CityName)
                .HasMaxLength(50)
                .HasColumnName("City_Name");
            entity.Property(e => e.ProvinceId).HasColumnName("Province_ID");

            entity.HasOne(d => d.Province).WithMany(p => p.Cities).HasForeignKey(d => d.ProvinceId);
        });

        modelBuilder.Entity<CompanyJob>(entity =>
        {
            entity.ToTable("Company_Jobs");

            entity.HasIndex(e => e.CityId, "IX_Company_Jobs_City_ID");

            entity.HasIndex(e => e.CompanyProfileId, "IX_Company_Jobs_Company_Profile_ID");

            entity.HasIndex(e => e.CountryId, "IX_Company_Jobs_Country_ID");

            //entity.HasIndex(e => e.ProvinceDemoFileAttachmentId, "IX_Company_Jobs_Province_Demo_File_Attachment_ID");

            entity.HasIndex(e => e.ProvinceId, "IX_Company_Jobs_Province_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CityId).HasColumnName("City_ID");
            entity.Property(e => e.CompanyProfileId).HasColumnName("Company_Profile_ID");
            entity.Property(e => e.CountryId).HasColumnName("Country_ID");
            entity.Property(e => e.DemoFileAttachment).HasColumnName("Demo_File_Attachment");
            entity.Property(e => e.ExpireDate).HasColumnName("Expire_Date");
            entity.Property(e => e.FileAttachment).HasColumnName("File_Attachment");
            entity.Property(e => e.IsAttachmentRequired).HasColumnName("Is_Attachment_Required");
            entity.Property(e => e.IsCompanyHidden).HasColumnName("Is_Company_Hidden");
            entity.Property(e => e.IsInactive).HasColumnName("Is_Inactive");
            entity.Property(e => e.JobDescription).HasColumnName("Job_Description");
            entity.Property(e => e.JobExperience).HasColumnName("Job_Experience");
            entity.Property(e => e.JobQualification).HasColumnName("Job_Qualification");
            entity.Property(e => e.JobTitle)
                .HasMaxLength(100)
                .HasColumnName("Job_Title");
            entity.Property(e => e.PostingDate).HasColumnName("Posting_Date");
            //entity.Property(e => e.ProvinceDemoFileAttachmentId).HasColumnName("Province_Demo_File_Attachment_ID");
            entity.Property(e => e.ProvinceId).HasColumnName("Province_ID");
            // entity.Property(e => e.StreetAddress)
            //     .HasMaxLength(100)
            //     .HasColumnName("Street_Address");
            // entity.Property(e => e.ZipPostalCode).HasColumnName("Zip_Postal_Code");

            entity.HasOne(d => d.City).WithMany(p => p.CompanyJobs).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.CompanyProfile).WithMany(p => p.CompanyJobs).HasForeignKey(d => d.CompanyProfileId);

            entity.HasOne(d => d.Country).WithMany(p => p.CompanyJobs)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            //entity.HasOne(d => d.ProvinceDemoFileAttachment).WithMany(p => p.CompanyJobs).HasForeignKey(d => d.ProvinceDemoFileAttachmentId);

            entity.HasOne(d => d.Province).WithMany(p => p.CompanyJobs)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<CompanyJobSector>(entity =>
        {
            entity.HasIndex(e => e.CompanyJobId, "IX_CompanyJobSectors_Company_Job_ID");

            entity.HasIndex(e => e.SectorId, "IX_CompanyJobSectors_Sector_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyJobId).HasColumnName("Company_Job_ID");
            entity.Property(e => e.SectorId).HasColumnName("Sector_ID");

            entity.HasOne(d => d.CompanyJob).WithMany(p => p.CompanyJobSectors).HasForeignKey(d => d.CompanyJobId);

            //entity.HasOne(d => d.Sector).WithMany(p => p.CompanyJobSectors).HasForeignKey(d => d.SectorId);
        });

        modelBuilder.Entity<CompanyLocation>(entity =>
        {
            entity.ToTable("Company_Locations");

            entity.HasIndex(e => e.CityId, "IX_Company_Locations_City_ID");

            //entity.HasIndex(e => e.CompanyId, "IX_Company_Locations_Company_ID");

            entity.HasIndex(e => e.CountryId, "IX_Company_Locations_Country_ID");

            entity.HasIndex(e => e.ProvinceId, "IX_Company_Locations_Province_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CityId).HasColumnName("City_ID");
            //entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CountryId).HasColumnName("Country_ID");
            entity.Property(e => e.ProvinceId).HasColumnName("Province_ID");
            // entity.Property(e => e.StreetAddress)
            //     .HasMaxLength(100)
            //     .HasColumnName("Street_Address");
            // entity.Property(e => e.ZipPostalCode).HasColumnName("Zip_Postal_Code");

            entity.HasOne(d => d.City).WithMany(p => p.CompanyLocations)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            //entity.HasOne(d => d.Company).WithMany(p => p.CompanyLocations).HasForeignKey(d => d.CompanyId);

            entity.HasOne(d => d.Country).WithMany(p => p.CompanyLocations)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Province).WithMany(p => p.CompanyLocations)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<CompanyProfile>(entity =>
        {
            entity.ToTable("Company_Profiles");

            entity.HasIndex(e => e.RegisteredUserId, "IX_Company_Profiles_Registered_User_ID").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyLogo).HasColumnName("Company_Logo");
            entity.Property(e => e.CompanyWebsite).HasColumnName("Company_Website");
            entity.Property(e => e.ContactName)
                .HasMaxLength(100)
                .HasColumnName("Contact_Name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(13)
                .HasColumnName("Contact_Phone");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.IsApproved).HasColumnName("Is_Approved");
            entity.Property(e => e.IsInactive).HasColumnName("Is_Inactive");
            //entity.Property(e => e.LinkedInUrl).HasColumnName("LinkedInURL");
            entity.Property(e => e.RegisteredUserId).HasColumnName("Registered_User_ID");
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.RegisteredUser).WithOne(p => p.CompanyProfile).HasForeignKey<CompanyProfile>(d => d.RegisteredUserId);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.HasIndex(e => e.CountryId, "IX_Provinces_Country_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CountryId).HasColumnName("Country_ID");
            entity.Property(e => e.ProvinceAbbreviation)
                .HasMaxLength(3)
                .HasColumnName("Province_Abbreviation");
            entity.Property(e => e.ProvinceName)
                .HasMaxLength(50)
                .HasColumnName("Province_Name");

            entity.HasOne(d => d.Country).WithMany(p => p.Provinces).HasForeignKey(d => d.CountryId);
        });

        //modelBuilder.Entity<ProvinceDemoFileAttachment>(entity =>
        // {
        //     entity.Property(e => e.Id).HasColumnName("ID");
        //     entity.Property(e => e.FileName).HasColumnName("File_Name");
        //     entity.Property(e => e.ProvinceName).HasColumnName("Province_Name");
        // });

        modelBuilder.Entity<RegisteredUser>(entity =>
        {
            //entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            // entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
            //     .IsUnique()
            //     .HasFilter("([NormalizedUserName] IS NOT NULL)");

            //entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            // entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            // entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.OrganizationName).HasMaxLength(100);
            // entity.Property(e => e.UserName).HasMaxLength(256);
            entity.Property(e => e.UserPhone).HasMaxLength(13);

            // entity.HasMany(d => d.Roles).WithMany(p => p.Users)
            //     .UsingEntity<Dictionary<string, object>>(
            //         "UserRole",
            //         r => r.HasOne<Role>().WithMany().HasForeignKey("RoleId"),
            //         l => l.HasOne<RegisteredUser>().WithMany().HasForeignKey("UserId"),
            //         j =>
            //         {
            //             j.HasKey("UserId", "RoleId");
            //             j.ToTable("UserRoles");
            //             j.HasIndex(new[] { "RoleId" }, "IX_UserRoles_RoleId");
            //         });
        });

        // modelBuilder.Entity<Role>(entity =>
        // {
        //     entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
        //         .IsUnique()
        //         .HasFilter("([NormalizedName] IS NOT NULL)");

        //     entity.Property(e => e.Name).HasMaxLength(256);
        //     entity.Property(e => e.NormalizedName).HasMaxLength(256);
        // });

        // modelBuilder.Entity<RoleClaim>(entity =>
        // {
        //     entity.HasIndex(e => e.RoleId, "IX_RoleClaims_RoleId");

        //     entity.HasOne(d => d.Role).WithMany(p => p.RoleClaims).HasForeignKey(d => d.RoleId);
        // });

        modelBuilder.Entity<Sector>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.SectorName)
                .HasMaxLength(100)
                .HasColumnName("Sector_Name");
        });

        // modelBuilder.Entity<UserClaim>(entity =>
        // {
        //     entity.HasIndex(e => e.UserId, "IX_UserClaims_UserId");

        //     entity.HasOne(d => d.User).WithMany(p => p.UserClaims).HasForeignKey(d => d.UserId);
        // });

        // modelBuilder.Entity<UserLogin>(entity =>
        // {
        //     entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

        //     entity.HasIndex(e => e.UserId, "IX_UserLogins_UserId");

        //     entity.HasOne(d => d.User).WithMany(p => p.UserLogins).HasForeignKey(d => d.UserId);
        // });

        modelBuilder.Entity<UserSector>(entity =>
        {
            entity.HasIndex(e => e.SectorId, "IX_UserSectors_Sector_ID");

            //entity.HasIndex(e => e.UserId, "IX_UserSectors_User_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.SectorId).HasColumnName("Sector_ID");
            //entity.Property(e => e.UserId).HasColumnName("User_ID");

            // entity.HasOne(d => d.Sector).WithMany(p => p.UserSectors).HasForeignKey(d => d.SectorId);

            // entity.HasOne(d => d.User).WithMany(p => p.UserSectors).HasForeignKey(d => d.UserId);
        });

        // modelBuilder.Entity<UserToken>(entity =>
        // {
        //     entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

        //     entity.HasOne(d => d.User).WithMany(p => p.UserTokens).HasForeignKey(d => d.UserId);
        // });

        // modelBuilder.Entity<VSectorJobCount>(entity =>
        // {
        //     entity
        //         .HasNoKey()
        //         .ToView("V_Sector_Job_Count");

        //     entity.Property(e => e.Id).HasColumnName("ID");
        //     entity.Property(e => e.JobCount).HasColumnName("Job_Count");
        //     entity.Property(e => e.SectorName)
        //         .HasMaxLength(100)
        //         .HasColumnName("Sector_Name");
        // });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
