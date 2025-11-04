namespace StudentManagement
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int[] Grades { get; set; }

        //Sagirdlerin ortalama qiymetlerini almaq ucun metod yaradiriq ve burda en 1ci yoxlamaliyiq ki, hansisa telebenin belke hec qiymeti yoxdu
        public int GetAverage()
        {
            if (Grades == null)
            {
                return 0;
            }
            //indi normal bildiyimiz qayda ile average tapiriq, gradde-leri toplayib, arrayin uzunluguna bolmeliyik

            int sum = 0;
            foreach (var item in Grades)
            {
                sum += item;
            }
            int result = sum / Grades.Length;
            return result;
        }

        //indi telebe haqda melumatlari cixariririq.
        public void ShowInfo()
        {
            Console.WriteLine($"Telebenin id-si {Id};  Telebenin adi {Name};  Telebenin soyadi; {Surname}; Telebenin ortalama bali: {GetAverage} ");
        }
    }
}
