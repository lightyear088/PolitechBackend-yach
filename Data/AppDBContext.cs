using Microsoft.EntityFrameworkCore;
using PolitechBackend.Models.Enitities;

namespace PolitechBackend.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserData>().ToTable("user_data");
            modelBuilder.Entity<VerificationCodeModel>().ToTable("verification_codes");
            modelBuilder.Entity<TelegramUsersModel>().ToTable("telegram_users");
            modelBuilder.Entity<UniversityGroupsModel>().ToTable("university_groups");
          
            modelBuilder.Entity<ScheduleGroup>().ToTable("schedule_groups");
            modelBuilder.Entity<ScheduleDay>().ToTable("schedule_days");
            modelBuilder.Entity<ScheduleWeek>().ToTable("schedule_weeks");
            modelBuilder.Entity<ScheduleLesson>().ToTable("schedule_lessons");

            base.OnModelCreating(modelBuilder); // опционально, но рекомендуется
        }

        public DbSet<UserData> UserDatas { get; set; }
        public DbSet<VerificationCodeModel> VerificationCodes { get; set; }
        public DbSet<TelegramUsersModel> TelegramUsers { get; set; }
        public DbSet<UniversityGroupsModel> UniversityGroupsModels { get; set; }
        
        // Расписание
        public DbSet<ScheduleGroup> ScheduleGroups { get; set; }
        public DbSet<ScheduleDay> ScheduleDays { get; set; }
        public DbSet<ScheduleWeek> ScheduleWeeks { get; set; }
        public DbSet<ScheduleLesson> ScheduleLessons { get; set; }

    }
}
