using MVVMStudentApp.Models;

namespace ConsoleApp.Interfaces
{
    public interface IStudentService
    {
        void AddStudent(string name, string email);

        List<Student> GetAllStudents();

        Student GetStudentById(int id);
    }
}
