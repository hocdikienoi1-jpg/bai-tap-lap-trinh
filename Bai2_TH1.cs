using System;
class Employee
{
    private static int dem = 0;
    private int id;
    private string name;
    private int yearOfBirth;
    private double salaryLevel;
    private static double basicSalary;
    public Employee(string name, int yearOfBirth)
    {
        dem++;
        id = dem;
        this.name = name;
        this.yearOfBirth = yearOfBirth;
    }
    public int getId
    {
        get { return id; }
    }
    public string getName
    {
        get { return name; }
    }
    public int getYearOfBirth
    {
        get { return yearOfBirth; }
    }
    public double getIncome()
    {
        return salaryLevel * basicSalary;
    }
    public void display()
    {
        Console.Write("Ma dinh danh: " + id);
        Console.Write("Ho va ten: " + name);
        Console.Write("Nam sinh: " + yearOfBirth);
        Console.Write("Luong co ban: " + basicSalary);
        Console.Write("Thu nhap: " + salaryLevel);
    }
    public void setSalaryLevel(double salaryLevel)
    {
        this.salaryLevel = salaryLevel;
    }
    public void setBasicSalary(double salary)
    {
        basicSalary = salary;
    }
}
class App
{
    static void Main(string[] args)
    {
        Employee nv1 = new Employee("Luong huy hien", 2007);
        nv1.setSalaryLevel(3.0);

        Employee nv2 = new Employee("Nguyen Dinh Kien", 2008);
        nv2.setSalaryLevel(4.0);

        Employee.setBasicSalary(50000000);
    }
}
