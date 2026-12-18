using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Director> Directors { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<AdditionalDocs> AdditionalDocs { get; set; }
        public DbSet<Declension> Declensions { get; set; }

        public DbSet<DemonstrationExam> DemonstrationExams { get; set; }
        public DbSet<Diploma> Diplomas { get; set; }
        public DbSet<DiplomWork> DiplomWorks { get; set; }
        public DbSet<FormAttestation> FormAttestations { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Movement> Movements { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Subjects> Subjects { get; set; }
        public DbSet<Syllabus> Syllabi { get; set; }
        public DbSet<StudySyllabusAttestation> StudySyllabusAttestations { get; set; }
        public DbSet<Total> Totals { get; set; }
        public DbSet<EducationForm> EducationForms { get; set; }
        public DbSet<Speciality> Specialities { get; set; }
        public DbSet<DiplomaSPO> DiplomaSPOs { get; set; }

        public DbSet<Domain.Entities.Application> Applications { get; set; }
        public DbSet<AdmissionRequirement> AdmissionRequirements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=test.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().OwnsOne(s => s.Passport);
            modelBuilder.Entity<Student>().OwnsOne(s => s.Snils);
            modelBuilder.Entity<Student>().OwnsOne(s => s.Document);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.AdditionalDocs)
                .WithOne(a => a.Student)
                .HasForeignKey<AdditionalDocs>(a => a.StudentId);

            modelBuilder.Entity<Total>()
                .HasOne(t => t.Student)
                .WithOne(s => s.Total)
                .HasForeignKey<Total>(t => t.StudentId);

            modelBuilder.Entity<Total>()
                .HasOne(t => t.DiplomaWork)
                .WithOne(w => w.Total)
                .HasForeignKey<DiplomWork>(w => w.Id);

            modelBuilder.Entity<Total>()
                .HasOne(t => t.DemonstrationExam)
                .WithOne(e => e.Total)
                .HasForeignKey<DemonstrationExam>(e => e.Id);

            modelBuilder.Entity<Total>()
                .HasOne(t => t.Diploma)
                .WithOne(d => d.Total)
                .HasForeignKey<Diploma>(d => d.Id);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.EducationForm)
                .WithMany(e => e.Students)
                .HasForeignKey(s => s.EducationFormId);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.DiplomaSPO)
                .WithOne(d => d.Student)
                .HasForeignKey<DiplomaSPO>(d => d.StudentId);

            modelBuilder.Entity<Student>()
                .OwnsOne(s => s.Snils, b =>
                {
                    b.Property(x => x.Number).IsRequired(false);
                });
            modelBuilder.Entity<Domain.Entities.Application>()
                .HasOne(a => a.Education)
                .WithMany()
                .HasForeignKey(a => a.EducationId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<AdmissionRequirement>()
                .HasOne(r => r.MinEducation)
                .WithMany()
                .HasForeignKey(r => r.MinEducationId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Student>().OwnsOne(s => s.Snils, b =>
            {
                b.Property(x => x.Number).IsRequired(false);
            });
        }
    }
}