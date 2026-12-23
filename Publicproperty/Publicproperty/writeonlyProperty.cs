namespace Publicproperty
{
    internal class Login
    {
        private string? _password;

        public string Password
        {
            set
            {
                _password = value;
            }
        }

        public void Check(string pwd)
        {
            if (pwd == _password)
            {
                Console.WriteLine("Login successful");
            }
            else
            {
                Console.WriteLine("Wrong password");
            }
        }

        static void Main()
        {
            Login l = new Login();

            l.Password = "abc123";

            l.Check("abc123");
            l.Check("xyz");

            Console.ReadLine();
        }
    }
}
