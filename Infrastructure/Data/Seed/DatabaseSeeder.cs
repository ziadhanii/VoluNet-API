using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public const string SeedPassword = "Taw3ny#Dev1";

    public static async Task SeedAsync(Taw3nyContext context, UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager, IConfiguration configuration, ILogger logger)
    {
        await SeedRolesAsync(roleManager);

        if (await context.Users.AnyAsync())
        {
            logger.LogInformation("Seed data already present, skipping");
            return;
        }

        var now = DateTime.UtcNow;

        var admin = await CreateUserAsync(userManager, "إدارة تطوعي", "admin@taw3ny.dev", Roles.Admin);
        var charityUser = await CreateUserAsync(userManager, "جمعية الرحمة لتنمية المجتمع", "charity@taw3ny.dev", Roles.Charity);
        var pendingCharityUser = await CreateUserAsync(userManager, "مؤسسة النور للتنمية", "charity2@taw3ny.dev", Roles.Charity);
        var volunteerUser = await CreateUserAsync(userManager, "أحمد سعيد الشرقاوي", "volunteer@taw3ny.dev", Roles.Volunteer);
        var secondVolunteerUser = await CreateUserAsync(userManager, "منة الله حسن عبد الرحمن", "volunteer2@taw3ny.dev", Roles.Volunteer);

        var charity = new Charity
        {
            Id = charityUser.Id,
            WebsiteUrl = "https://example.org",
            RegistrationNumber = "12345",
            VerificationStatus = CharityVerificationStatus.Approved,
            VerificationSubmittedAt = now.AddDays(-30),
            VerificationDecidedAt = now.AddDays(-28),
            CreatedAt = now.AddDays(-30)
        };

        var pendingCharity = new Charity
        {
            Id = pendingCharityUser.Id,
            RegistrationNumber = "67890",
            VerificationStatus = CharityVerificationStatus.Pending,
            VerificationSubmittedAt = now.AddDays(-2),
            CreatedAt = now.AddDays(-5)
        };

        var volunteer = new Volunteer
        {
            Id = volunteerUser.Id,
            Governorate = Governorate.Gharbia,
            Gender = GenderType.Male,
            DateOfBirth = new DateTime(2003, 3, 3),
            Education = EducationType.HigherEducation,
            Interests = new List<InterestType> { InterestType.Education, InterestType.Environment },
            TotalVolunteerHours = 12,
            HoursForOpportunities = 12,
            TotalPoints = 120,
            IdentityVerifiedAt = now.AddDays(-10),
            IdentityVerifiedByCharityId = charity.Id,
            CreatedAt = now.AddDays(-20)
        };

        var secondVolunteer = new Volunteer
        {
            Id = secondVolunteerUser.Id,
            Governorate = Governorate.Cairo,
            Gender = GenderType.Female,
            TotalVolunteerHours = 4,
            HoursForOpportunities = 4,
            TotalPoints = 40,
            CreatedAt = now.AddDays(-15)
        };

        await context.Charities.AddRangeAsync(charity, pendingCharity);
        await context.Volunteers.AddRangeAsync(volunteer, secondVolunteer);

        await context.VolunteerInCharities.AddRangeAsync(
            new VolunteerInCharity
            {
                VolunteerId = volunteer.Id,
                CharityId = charity.Id,
                JoinedAt = now.AddDays(-18),
                CreatedAt = now.AddDays(-18)
            },
            new VolunteerInCharity
            {
                VolunteerId = secondVolunteer.Id,
                CharityId = charity.Id,
                JoinedAt = now.AddDays(-12),
                CreatedAt = now.AddDays(-12)
            });

        var educationOpportunity = new Opportunity
        {
            CharityId = charity.Id,
            Title = "فصول محو الأمية للأطفال",
            Description = "دعم دراسي لأطفال المرحلة الابتدائية في القرية، مرتين أسبوعياً.",
            Location = "طنطا، الغربية",
            StartDate = DateOnly.FromDateTime(now.AddDays(3)),
            EndDate = DateOnly.FromDateTime(now.AddDays(10)),
            Category = CategoryTypeEnum.Education,
            MaxVolunteers = 20,
            TotalHours = 20,
            CreatedAt = now.AddDays(-6)
        };

        var environmentOpportunity = new Opportunity
        {
            CharityId = charity.Id,
            Title = "حملة تنظيف كورنيش الإسكندرية",
            Description = "حملة تنظيف على مدار يوم واحد بالتعاون مع أهالي المنطقة.",
            Location = "الإسكندرية، الإسكندرية",
            StartDate = DateOnly.FromDateTime(now.AddDays(-7)),
            EndDate = DateOnly.FromDateTime(now.AddDays(-7)),
            Category = CategoryTypeEnum.Environment,
            MaxVolunteers = 50,
            TotalHours = 8,
            CreatedAt = now.AddDays(-20)
        };

        var healthOpportunity = new Opportunity
        {
            CharityId = pendingCharity.Id,
            Title = "قافلة طبية في قرى المنوفية",
            Description = "قافلة كشف مجاني وتوعية صحية لأهالي القرى.",
            Location = "شبين الكوم، المنوفية",
            StartDate = DateOnly.FromDateTime(now.AddDays(14)),
            EndDate = DateOnly.FromDateTime(now.AddDays(15)),
            Category = CategoryTypeEnum.Health,
            MaxVolunteers = 15,
            TotalHours = 16,
            CreatedAt = now.AddDays(-1)
        };

        await context.Opportunities.AddRangeAsync(educationOpportunity, environmentOpportunity, healthOpportunity);

        await context.VolunteersInOpportunities.AddRangeAsync(
            new VolunteerInOpportunity
            {
                VolunteerId = volunteer.Id,
                OpportunityId = environmentOpportunity.Id,
                ApplicationDate = now.AddDays(-14),
                Status = VolunteerOpportunityStatus.Approved
            },
            new VolunteerInOpportunity
            {
                VolunteerId = secondVolunteer.Id,
                OpportunityId = environmentOpportunity.Id,
                ApplicationDate = now.AddDays(-13),
                Status = VolunteerOpportunityStatus.Pending
            },
            new VolunteerInOpportunity
            {
                VolunteerId = secondVolunteer.Id,
                OpportunityId = educationOpportunity.Id,
                ApplicationDate = now.AddDays(-5),
                Status = VolunteerOpportunityStatus.Rejected,
                RejectionReason = "اكتمل العدد قبل مراجعة الطلب"
            });

        var confirmedAttendance = new Attendance
        {
            VolunteerId = volunteer.Id,
            CharityId = charity.Id,
            OpportunityId = environmentOpportunity.Id,
            CheckInTime = now.AddDays(-7).AddHours(-6),
            CheckOutTime = now.AddDays(-7).AddHours(2),
            VerificationStatus = AttendanceVerificationStatus.Confirmed,
            ConfirmedHours = 8,
            ConfirmedAt = now.AddDays(-6)
        };

        var pendingAttendance = new Attendance
        {
            VolunteerId = secondVolunteer.Id,
            CharityId = charity.Id,
            OpportunityId = environmentOpportunity.Id,
            CheckInTime = now.AddDays(-7).AddHours(-5),
            CheckOutTime = now.AddDays(-7).AddHours(1),
            VerificationStatus = AttendanceVerificationStatus.Pending
        };

        await context.Attendances.AddRangeAsync(confirmedAttendance, pendingAttendance);

        await context.AttendanceProofs.AddAsync(new AttendanceProof
        {
            Attendance = confirmedAttendance,
            ImageUrl = "/images/seed/attendance-proof.png",
            UploadedAt = now.AddDays(-7)
        });

        var dailyTask = new DailyTask
        {
            Title = "تجهيز وتوزيع كراتين رمضان",
            Description = "مساعدة في تجهيز وتوزيع كراتين المواد الغذائية على الأسر الأولى بالرعاية.",
            Hours = 4,
            Location = "طنطا، الغربية",
            Instructions = "الحضور الساعة 9 صباحاً."
        };

        await context.DailyTasks.AddAsync(dailyTask);

        await context.VolunteerDailyTasks.AddAsync(new VolunteerDailyTask
        {
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            DailyTask = dailyTask,
            IsCompleted = true,
            CompletedAt = now.AddDays(-3)
        });

        var reward = new Reward
        {
            Name = "تيشيرت تطوعي",
            Description = "تيشيرت بشعار المنصة.",
            PointsRequired = 100,
            PictureUrl = "/images/seed/reward.png"
        };

        await context.Rewards.AddAsync(reward);

        await context.VolunteerRewards.AddAsync(new VolunteerReward
        {
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Reward = reward,
            EarnedAt = now.AddDays(-2)
        });

        await context.HoursCertificates.AddAsync(new HoursCertificate
        {
            Code = "SEEDCERT01",
            VolunteerId = volunteer.Id,
            VolunteerName = volunteerUser.FullName,
            TotalHours = 8,
            IssuedAt = now.AddDays(-1)
        });

        await context.OpportunityReports.AddAsync(new OpportunityReport
        {
            OpportunityId = healthOpportunity.Id,
            VolunteerId = volunteer.Id,
            Reason = "الموعد غير مطابق",
            Details = "نفس الفعالية منشورة مرتين بنفس التاريخ.",
            Status = OpportunityReportStatus.Open
        });

        await context.SavedOpportunities.AddAsync(new SavedOpportunity
        {
            VolunteerId = volunteer.Id,
            OpportunityId = educationOpportunity.Id
        });

        await context.NotificationPreferences.AddAsync(new NotificationPreference
        {
            UserId = volunteer.Id,
            Category = NotificationCategory.Attendance,
            InApp = true,
            Email = true
        });

        await context.Notifications.AddRangeAsync(
            new Notification
            {
                ReceiverId = volunteer.Id,
                ReceiverName = volunteerUser.FullName,
                SenderId = charity.Id,
                SenderName = charityUser.FullName,
                Title = "تم تأكيد ساعاتك",
                Message = "تم تأكيد 8 ساعات لحضورك في حملة تنظيف الشاطئ.",
                Category = NotificationCategory.Attendance,
                CreatedAt = now.AddDays(-6)
            },
            new Notification
            {
                ReceiverId = volunteer.Id,
                ReceiverName = volunteerUser.FullName,
                SenderId = admin.Id,
                SenderName = admin.FullName,
                Title = "أهلاً بك في تطوعي",
                Message = "حسابك جاهز. ابدأ بالتقديم على الفرص القريبة منك.",
                Category = NotificationCategory.Account,
                CreatedAt = now.AddDays(-20)
            });

        await context.SaveChangesAsync();

        logger.LogInformation("Seed data created for admin, charities, volunteers, opportunities and attendance");
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { Roles.Admin, Roles.Volunteer, Roles.Charity })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task<AppUser> CreateUserAsync(UserManager<AppUser> userManager, string fullName,
        string email, string role)
    {
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            HasAcceptedTerms = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await userManager.CreateAsync(user, SeedPassword);
        if (!created.Succeeded)
            throw new InvalidOperationException(
                $"Could not seed {email}: {string.Join(", ", created.Errors.Select(e => e.Description))}");

        await userManager.AddToRoleAsync(user, role);

        return user;
    }
}
