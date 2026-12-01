using MVVMStudentApp.Models;
using ConsoleApp.Interfaces;

namespace ConsoleApp.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly List<Student> students = new();

        private int nextId = 1;

        public void Add(Student student)
        {
            student.Id = nextId++;

            students.Add(student);
        }

        public List<Student> GetAll()
        {
            return students.ToList();
        }

        public Student GetById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }
    }
}
