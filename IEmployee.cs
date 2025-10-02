using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    public interface IEmployee
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string Department { get; set; }
        string JobTitle { get; set; }

        decimal CalculateSalary();
        void DisplaySalary();
    }

    public abstract class Employee : IEmployee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string JobTitle { get; set; }

        public Employee(string firstName, string lastName, string department, string jobTitle)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Department = department;
            this.JobTitle = jobTitle;
        }

        public abstract decimal CalculateSalary();

        public virtual void DisplaySalary()
        {
            Console.WriteLine("--- Employee Salary Information ---");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Job Title: {JobTitle}");
            Console.WriteLine($"Calculated Salary: ₱{CalculateSalary():N2}");
        }
    }

    public class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; set; }

        public FullTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal monthlySalary)
            : base(firstName, lastName, department, jobTitle)
        {
            this.MonthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return MonthlySalary * 12;
        }
    }

    public class PartTimeEmployee : Employee
    {
        public decimal RatePerHour { get; set; }
        public int TotalHoursWorked { get; set; }

        public PartTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)
            : base(firstName, lastName, department, jobTitle)
        {
            this.RatePerHour = ratePerHour;
            this.TotalHoursWorked = 0;
        }

        public void AddHours(int hours)
        {
            this.TotalHoursWorked += hours;
        }

        public override decimal CalculateSalary()
        {
            return TotalHoursWorked * RatePerHour;
        }
    }

    public class Intern : Employee
    {
        public decimal MonthlyStipend { get; set; }

        public Intern(string firstName, string lastName, string department, string jobTitle, decimal monthlyStipend)
            : base(firstName, lastName, department, jobTitle)
        {
            this.MonthlyStipend = monthlyStipend;
        }

        public override decimal CalculateSalary()
        {
            return MonthlyStipend;
        }
    }

    public class ContractEmployee : Employee
    {
        public decimal RatePerHour { get; set; }
        public int TotalHoursWorked { get; set; }

        public ContractEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)
            : base(firstName, lastName, department, jobTitle)
        {
            this.RatePerHour = ratePerHour;
            this.TotalHoursWorked = 0;
        }

        public void AddHours(int hours)
        {
            this.TotalHoursWorked += hours;
        }

        public override decimal CalculateSalary()
        {
            return TotalHoursWorked * RatePerHour;
        }
    }
}