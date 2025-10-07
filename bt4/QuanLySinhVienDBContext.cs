using Microsoft.EntityFrameworkCore;

public class QuanLySinhVienDBContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Faculty> Faculties { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVien;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Faculty)
            .WithMany(f => f.Students)
            .HasForeignKey(s => s.FacultyID);

        modelBuilder.Entity<Faculty>().HasData(
            new Faculty { FacultyID = "CNTT", FacultyName = "Công nghệ Thông tin" },
            new Faculty { FacultyID = "QTKD", FacultyName = "Quản trị Kinh doanh" },
            new Faculty { FacultyID = "XAYD", FacultyName = "Kỹ thuật Xây dựng" }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student { StudentID = "S000000001", FullName = "Nguyễn Văn A", AverageScore = 8.5, FacultyID = "CNTT" },
            new Student { StudentID = "S000000002", FullName = "Trần Thị B", AverageScore = 7.2, FacultyID = "QTKD" },
            new Student { StudentID = "S000000003", FullName = "Lê Văn C", AverageScore = 9.0, FacultyID = "CNTT" }
        );
    }
}