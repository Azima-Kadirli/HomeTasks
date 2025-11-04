using StudentManagement;
//biz bele yazsaq bu 1telebe yaratmaq ucun available olacaq, ona gore de array ve ya list ile yazmaliyiq.
//Student student = new Student();
Student[] students = new Student[0];
while (true)
{
    Console.WriteLine("Telebe idareetme sistemine xos gelmisiniz!");
    Console.WriteLine("1. Yeni telebe elave et.");
    Console.WriteLine("2. Telebeye qiymet elave et.");
    Console.WriteLine("3.Butun telebeleri goster.");
    Console.WriteLine("4.Cixis");
    Console.WriteLine("Zehmet olmasa, bu secimlerden birini secin.");

    //bunu if serti istifade ederek, hem de switch-case ile de yaza bilerik.
    string option = Console.ReadLine();
    switch (option)
    {
        case "1":

            Console.WriteLine("Telebenin adini daxil edin.");
            string name = Console.ReadLine();
            Console.WriteLine("Telebenin soyadini daxil edin.");
            string surname = Console.ReadLine();
            //indi ne etmeliyik, demeli biz evvelde bir array yaratdiq, hansi ki, biz ora telebeleri elave edirik ve bu zaman array-in uzunlugu artmalidir.O zaman biz Student-in id-ni artirmaliyiq
            int id = students.Length + 1;
            //artiq yeni telebe yarada bilerik, buna gore de bir obyekt yaratmaliyiq
            Student student = new Student()
            {
                Id = id,
                Name = name,
                Surname = surname,
                Grades = new int[0]
            };
            //telebeni array-e elave etmek ucun, array-in avtomatik resize metodundan istifade ede bilerik
            Array.Resize(ref students, students.Length + 1);
            students[students.Length - 1] = student;
            Console.WriteLine("Yeni telebe ugurla elave olundu.");
            break;
        case "2":

            break;

        case "3":
            //ilk once butun telebeleri cap etmekden oteri, 1ci telebe arrayinin bos olub olmadigini yoxlamaliyiq
            if (students.Length == 0)
            {
                Console.WriteLine("Array bosdur, bu o demekdir ki, telebe yoxdur.");
            }
            else
            {
                foreach (var st in students)
                {
                    st.ShowInfo();
                }
            }
            break;

        case "4":
            Console.WriteLine("Cixis edilir.");
            return;

        default:
            Console.WriteLine("Bele bir option yoxdur, zehmet olmasa option-i duzgun daxil edin.");
            break;
    }

}