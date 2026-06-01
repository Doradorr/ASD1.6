namespace Lab1_6
{
    public class Student
    {
        public string Surname { get; set; }
        public int DebtsCount { get; set; }

        public Student(
            string surname,
            int debtsCount)
        {
            Surname = surname;
            DebtsCount = debtsCount;
        }
    }
}