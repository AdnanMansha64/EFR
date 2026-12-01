using MVVMStudentApp.Models;
using ConsoleApp.Interfaces;

namespace ConsoleApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository studentRepository;

        // Constructor Injection
        public StudentService(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        public void AddStudent(string name, string email)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Student name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException(
                    "Email cannot be empty.");
            }

            if (!email.Contains("@"))
            {
                throw new ArgumentException(
                    "Invalid email address.");
            }

            // Create student
            Student student = new Student
            {
                Name = name,
                Email = email
            };

            // Delegate data operation to repository
            studentRepository.Add(student);
        }

        public List<Student> GetAllStudents()
        {
            return studentRepository.GetAll();
        }

        public Student GetStudentById(int id)
        {
            return studentRepository.GetById(id);
        }
    }
}
