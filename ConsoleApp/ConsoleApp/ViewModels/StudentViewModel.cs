using System.Collections.ObjectModel;
using MVVMStudentApp.Models;
using ConsoleApp.Interfaces;

namespace ConsoleApp.ViewModels
{
    public class StudentViewModel
    {
        private readonly IStudentService studentService;

        public ObservableCollection<Student> Students { get; }

        public string Message { get; private set; }

        // Constructor Injection
        public StudentViewModel(IStudentService studentService)
        {
            this.studentService = studentService;

            Students = new ObservableCollection<Student>();
            Message = string.Empty;
        }

        public void AddStudent(string name, string email)
        {
            try
            {
                studentService.AddStudent(name, email);

                Message = "Student added successfully.";

                LoadStudents();
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        public void LoadStudents()
        {
            Students.Clear();

            var students = studentService.GetAllStudents();

            foreach (var student in students)
            {
                Students.Add(student);
            }
        }
    }
}
