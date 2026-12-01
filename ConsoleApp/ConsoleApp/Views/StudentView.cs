using ConsoleApp.ViewModels;

namespace ConsoleApp.Views
{
    public class StudentView
    {
        private readonly StudentViewModel viewModel;

        public StudentView(StudentViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- Student Management ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Exit");

                Console.Write("\nSelect option: ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        AddStudent();
                        break;

                    case "2":
                        DisplayStudents();
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        private void AddStudent()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            viewModel.AddStudent(name, email);

            Console.WriteLine(viewModel.Message);
        }

        private void DisplayStudents()
        {
            viewModel.LoadStudents();

            Console.WriteLine("\n--- Student Records ---");

            foreach (var student in viewModel.Students)
            {
                Console.WriteLine(
                    $"ID: {student.Id}, " +
                    $"Name: {student.Name}, " +
                    $"Email: {student.Email}");
            }
        }
    }
}
