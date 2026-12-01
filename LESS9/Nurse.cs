using static LESS9.Program;

namespace LESS9
{
    internal class Nurse
    {
        public class Nurse : Employee
        {
            private const decimal BonusPerShift = 40m;

            public string Department { get; set; }
            public int CompletedShiftsCount { get; private set; }

            public Nurse(string fullName, decimal salary, string department, int initialShifts = 0)
                : base(fullName, salary)
            {
                if (string.IsNullOrWhiteSpace(department))
                    throw new ArgumentException("განყოფილება აუცილებელია.");
                if (initialShifts < 0)
                    throw new ArgumentOutOfRangeException(nameof(initialShifts));

                Department = department.Trim();
                CompletedShiftsCount = initialShifts;
            }

            public override void PerformDuty()
            {
                CompletedShiftsCount++;
                Console.WriteLine($"[ექთანი] {FullName} ({Department}) უწევს დახმარებას პაციენტს. (შესრულებული ცვლები: {CompletedShiftsCount})");
            }

            public override decimal CalculateBonus()
            {
                return CompletedShiftsCount * BonusPerShift;
            }

            public override void ShowInfo()
            {
                Console.WriteLine(
                    $"ექთანი: {FullName} | განყოფილება: {Department} | " +
                    $"ხელფასი: {Salary:F2} ₾ | შესრულებული ცვლა: {CompletedShiftsCount} | ბონუსი: {CalculateBonus():F2} ₾");
            }
        }
    }
}
