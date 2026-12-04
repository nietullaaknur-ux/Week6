using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Week5.Data;
namespace Week5.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("202612030002_StudentProfile")]
public class StudentProfile : Migration {
 protected override void Up(MigrationBuilder m) {
 m.AddColumn<string>(name:"Specialty",table:"Students",type:"TEXT",nullable:false,defaultValue:"Информатика");
 m.AddColumn<string>(name:"ProfileImagePath",table:"Students",type:"TEXT",nullable:true);
 m.Sql("INSERT INTO Students (Id,FirstName,LastName,Specialty) VALUES (3,'Айару','Ахметова','Информатика'),(4,'Аружан','Омарова','Информатика'),(5,'Алихан','Алиев','Информатика'),(6,'Мадина','Серикова','Информатика'),(7,'Асан','Ким','Информатика'),(8,'Дана','Абишева','Информатика'),(9,'Ерлан','Нуров','Кибербезопасность'),(10,'Амина','Исаева','Кибербезопасность'),(11,'Нурлан','Каримов','Кибербезопасность'),(12,'Сауле','Тлеуова','Кибербезопасность')");
 }
 protected override void Down(MigrationBuilder m) { m.Sql("DELETE FROM Students WHERE Id BETWEEN 3 AND 12"); m.Sql("ALTER TABLE Students DROP COLUMN ProfileImagePath"); m.Sql("ALTER TABLE Students DROP COLUMN Specialty"); }
}
