namespace ServicePractice
{
    public class DbContext
    {
        public User[] users { get; set; }


        public DbContext()
        {
            users = new User[5]
            {
                new User(1,"Azima","azima@gmail.com"),
                new User(2,"Ramzi Muellim","ramzi@gmail.com"),
                new User(3,"Vilayat Muellim","vilayat@gmail.com"),
                new User(4,"Nihat","niko@gmail.com"),
                new User(5,"Seyid","seyid@gmail.com")
            };
        }
    }
}
