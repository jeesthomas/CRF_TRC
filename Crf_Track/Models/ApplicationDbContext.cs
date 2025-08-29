using Crf_Track.Models;
using Microsoft.EntityFrameworkCore;

namespace Crf_Track.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<CRF_ADDCRF> CRF_ADDCRFs { get; set; }
        public DbSet<CRF_USERLOGIN> CRF_USERLOGINs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           


            modelBuilder.Entity<CRF_ADDCRF>(entity =>
            {
                entity.ToTable("CRF_ADDCRF");
                entity.HasKey(e => e.CrfId); 

                entity.Property(e => e.CrfId)
                      .HasColumnName("CRF_ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.CrfName)
                      .HasColumnName("CRF_NAME")
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.CrfDescription)
                      .HasColumnName("CRF_DESCRIPTION")
                      .IsRequired();

                entity.Property(e => e.CrfRequestedDate)
                      .HasColumnName("CRF_REQUESTED_DATE")
                      .IsRequired();

                entity.Property(e => e.CrfTargetDate)
                      .HasColumnName("CRF_TARGET_DATE")
                      .IsRequired();

                entity.Property(e => e.CrfLastDate)
                      .HasColumnName("CRF_LASTDATE");

                entity.Property(e => e.CrfDepartment)
                      .HasColumnName("DEPARTMENT")
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.Status)
                      .HasColumnName("STATUS")
                      .HasMaxLength(100);

                entity.Property(e => e.CrfItcStatus)
                      .HasColumnName("CRF_ITCSTATUS")
                      .HasMaxLength(15);

                entity.Property(e => e.CrfCtoStatus)
                      .HasColumnName("CRF_CTOSTATUS")
                      .HasMaxLength(15);

                entity.Property(e => e.CrfCeoStatus)
                      .HasColumnName("CRF_CEOSTATUS")
                      .HasMaxLength(15);

                entity.Property(e => e.CrfAssignedDev)
                      .HasColumnName("CRF_ASSIGNEDDEV")
                      .HasMaxLength(100);

                entity.Property(e => e.CrfDevStatus)
                      .HasColumnName("CRF_DEVSTATUS")
                      .HasMaxLength(50);

                entity.Property(e => e.CrfDevReport)
                      .HasColumnName("CRF_DEVREPORT");
            });

            
            modelBuilder.Entity<CRF_USERLOGIN>(entity =>
            {
                entity.ToTable("CRF_USERLOGIN");
                entity.HasKey(e => e.EmpCode); 

                entity.Property(e => e.EmpCode)
                      .HasColumnName("EMP_CODE")
                      .IsRequired();

                entity.Property(e => e.EmpName)
                      .HasColumnName("EMP_NAME")
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.EmpRole)
                      .HasColumnName("EMP_ROLE")
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.EmpPassword)
                      .HasColumnName("EMP_PASSWORD")
                      .IsRequired()
                      .HasMaxLength(20);
            });
        }
    }
}
