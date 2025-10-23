using ServicePractice;

UserService service = new UserService();
//birinci user-leri getAll edek ki, gor kimler var burda

Console.WriteLine("Gorey kim var bizim array-de;");
service.GetAll();
Console.WriteLine("---------");
Console.WriteLine("Teze user-i daxil edek.");
Random random = new Random();
int newId = random.Next(1, 100);
User user = new User(newId, "Cavid", "cavid@gmail.com");
service.Create(user);
Console.WriteLine("*********");
service.Delete(5);
Console.WriteLine("/////////");
service.GetById(4);