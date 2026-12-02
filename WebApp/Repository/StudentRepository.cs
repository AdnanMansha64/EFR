using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly List<Student> students = new();

        private int nextId = 1;

        public Task<List<Student>> GetAll()
        {
            return Task.FromResult(students.ToList());
        }

        public Task<Student?> GetById(int id)
        {
            Student? student = students
                .FirstOrDefault(s => s.Id == id);

            return Task.FromResult(student);
        }

        public Task Add(Student student)
        {
            student.Id = nextId++;

            students.Add(student);

            return Task.CompletedTask;
        }

        public Task Update(Student student)
        {
            Student? existingStudent = students
                .FirstOrDefault(s => s.Id == student.Id);

            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Email = student.Email;
            }

            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            Student? student = students
                .FirstOrDefault(s => s.Id == id);

            if (student != null)
            {
                students.Remove(student);
            }

            return Task.CompletedTask;
        }
    }
}