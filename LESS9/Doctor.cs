using static LESS9.Program;

namespace LESS9
{
    internal class Doctor
    {
        public class Doctor : Employee
        {
            private const decimal BonusPerPatient = 25m;

            public string Specialization { get; set; }
            public int ExaminedPatientsCount { get; private set; }

            public Doctor(string fullName, decimal salary, string specialization, int initialExaminedPatients = 0)
                : base(fullName, salary)
            {
                if (string.IsNullOrWhiteSpace(specialization))
                    throw new ArgumentException("სპეციალიზაცია აუცილებელია.");
                if (initialExaminedPatients < 0)
                    throw new ArgumentOutOfRangeException(nameof(initialExaminedPatients));

                Specialization = specialization.Trim();
                ExaminedPatientsCount = initialExaminedPatients;
            }

            public override void PerformDuty()
            {
                ExaminedPatientsCount++;
                Console.WriteLine($"[ექიმი] {FullName} ({Specialization}) სინჯავს პაციენტს. (სულ გასინჯულია: {ExaminedPatientsCount})");
            }

            public override decimal CalculateBonus()
            {
                return ExaminedPatientsCount * BonusPerPatient;
            }

            public override void ShowInfo()
            {
                Console.WriteLine(
                    $"ექიმი: {FullName} | სპეციალიზაცია: {Specialization} | " +
                    $"ხელფასი: {Salary:F2} ₾ | გასინჯული პაციენტი: {ExaminedPatientsCount} | ბონუსი: {CalculateBonus():F2} ₾");
            }
        }
    }
}
