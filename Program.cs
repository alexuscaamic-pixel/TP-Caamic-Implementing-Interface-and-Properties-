using EmployeeManagementSystem;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== EMPLOYEE MANAGEMENT SYSTEM ===");


        Console.WriteLine();

        IEmployee fullTime = new FullTimeEmployee("John", "Doe", "IT", "Software Engineer", 4200m);
        fullTime.DisplaySalary();

        Console.WriteLine();

        IEmployee intern = new Intern("Ivan", "Caamic", "Cybersecurity", "Intern", 21000m);
        intern.DisplaySalary();

        Console.WriteLine();

        IEmployee partTime = new PartTimeEmployee("Jesus", "Balajadia", "Tourism", "Admin", 1225m);
        ((PartTimeEmployee)partTime).AddHours(100); 
        partTime.DisplaySalary();


        Console.WriteLine();

        IEmployee contract = new ContractEmployee("Juan", "Dela Cruz", "Marketing", "Consultant", 640m);
        ((ContractEmployee)contract).AddHours(150); 
        contract.DisplaySalary();

    }
}

