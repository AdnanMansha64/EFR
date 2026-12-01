using MVVMStudentApp.Models;

namespace ConsoleApp.Interfaces
{
    public interface IStudentRepository
    {
        void Add(Student student);

        List<Student> GetAll();

        Student GetById(int id);
    }
}

