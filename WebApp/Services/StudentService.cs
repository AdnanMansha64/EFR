using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        public async Task<List<Student>> GetAllStudents()
        {
            return await studentRepository.GetAll();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await studentRepository.GetById(id);
        }

        public async Task AddStudent(Student student)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(student.Name))
            {
                throw new ArgumentException(
                    "Student name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(student.Email))
            {
                throw new ArgumentException(
                    "Email cannot be empty.");
            }

            if (!student.Email.Contains("@"))
            {
                throw new ArgumentException(
                    "Invalid email address.");
            }

            // Delegate data operation to repository
            await studentRepository.Add(student);
        }

        public async Task UpdateStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
                throw new ArgumentException("Student name cannot be empty.");

            if (string.IsNullOrWhiteSpace(student.Email) ||
                !student.Email.Contains("@"))
                throw new ArgumentException("Invalid email address.");

            await studentRepository.Update(student);
        }

        public async Task DeleteStudent(int id)
        {
            await studentRepository.Delete(id);
        }
    }
}