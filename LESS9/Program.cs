namespace LESS9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            public class Employee
        {
            private string _fullName;
            private decimal _salary;

            public string FullName
            {
                get => _fullName;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("სახელი და გვარი არ შეიძლება იყოს ცარიელი.");
                    _fullName = value.Trim();
                }
            }

            public decimal Salary
            {
                get => _salary;
                protected set
                {
                    if (value < 0)
                        throw new ArgumentOutOfRangeException(nameof(Salary), "ხელფასი არ შეიძლება იყოს უარყოფითი.");
                    _salary = value;
                }
            }

            public Employee(string fullName, decimal salary)
            {
                FullName = fullName;
                Salary = salary;
            }

            // კონტროლირებადი გზით ხელფასის შეცვლა
            public bool TryUpdateSalary(decimal newSalary, out string message)
            {
                if (newSalary < 0)
                {
                    message = "შეცდომა: ხელფასი არ შეიძლება იყოს უარყოფითი!";
                    return false;
                }

                _salary = newSalary;
                message = $"ხელფასი წარმატებით განახლდა: {_salary:F2} ₾";
                return true;
            }

            public virtual void ShowInfo()
            {
                Console.WriteLine($"თანამშრომელი: {FullName} | საბაზისო ხელფასი: {Salary:F2} ₾");
            }

            public virtual void PerformDuty()
            {
                Console.WriteLine($"{FullName} ასრულებს ზოგად მოვალეობას.");
            }

            public virtual decimal CalculateBonus()
            {
                return 0m;
            }
        }
    }

}
