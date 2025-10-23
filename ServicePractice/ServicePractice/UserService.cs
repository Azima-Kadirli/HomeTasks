namespace ServicePractice
{
    public class UserService
    {
        private readonly DbContext _dbContext;
        private User[] _users;

        public UserService()
        {
            _dbContext = new DbContext();
            _users = _dbContext.users;
        }

        public void Create(User user)
        {
            foreach (var us in _dbContext.users)
            {
                if (us.Id == user.Id)
                {
                    Console.WriteLine($"Sizin daxil etdiyiniz id {us.Id} ile toqqusur. Eyni id olmaz!");
                    return;
                }
            }
            User[] newArr = new User[_dbContext.users.Length + 1]; // burda men yeni array yaratdim, cunki biz array-in olcusunu evvelceden 5vermishik, indi yeni user elave etsek olcu deyisecek.
            for (int i = 0; i < _dbContext.users.Length; i++)
            {
                newArr[i] = _dbContext.users[i];
            }
            newArr[newArr.Length - 1] = user;
            _dbContext.users = newArr;
            Console.WriteLine($"{user.Name} bizim arraya xos gelmisinizzz!!!");
        }

        public void GetAll()
        {
            foreach (var us in _dbContext.users)
            {
                Console.WriteLine($" {us.Id} {us.Name} {us.Email}");
            }
        }

        public void Delete(int id)
        {
            bool IsExistedUser = false;
            User[] newArr = new User[_users.Length - 1];
            int k = 0;

            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i].Id == id)
                {
                    IsExistedUser = true;
                    continue;
                }
                newArr[k++] = _users[i];    //bu o demekdir ki, user silinenden sonra yeni array yaradilmalidi.
            }

            if (IsExistedUser)
            {
                _users = newArr;
                Console.WriteLine("Useri sildik. Xos getdiz.");
            }
            else
            {
                Console.WriteLine("Bele bir id-ye mexsus hech kes yoxdur.");
            }
        }

        public void GetById(int id)
        {
            foreach (var us in _dbContext.users)
            {
                if (us.Id == id)
                {
                    Console.WriteLine($"{us.Name} bu id-ye malik olan userdir.");
                    return;
                }
            }
            Console.WriteLine("Teessuf ki, bele id-ye uygun hech kes yoxdu.");
        }
    }
}
