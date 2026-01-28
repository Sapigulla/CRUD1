
namespace CRUD
{
    public class Program
    {
        private static void Main(string[] args)
        {
            PersonService personService = new PersonService();

            while (true)
            {
                Console.WriteLine("Выберите действие которое вы хотите совершить");

                Console.WriteLine("1. Добавить нового пользователя");

                Console.WriteLine("2. Обновить данные пользователя");

                Console.WriteLine("3. Найти пользователя");

                Console.WriteLine("4. Удалить пользователя");

                int value = Convert.ToInt32(Console.ReadLine());

                switch (value)
                {
                    case 1:
                        {
                            Console.Clear();
                            Console.WriteLine("Введите имя");
                            string name = Console.ReadLine();
                            Console.WriteLine("Введите возраст");
                            int age = Convert.ToInt32(Console.ReadLine());
                            personService.AddPerson(name, age);
                        }
                        break;

                    case 2:
                        {
                            Console.Clear();
                            Console.WriteLine("Введите ID пользователя которого хотите обновить");
                            int id = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Введите новое имя");
                            string name = Console.ReadLine();
                            Console.WriteLine("Введите новый возраст");
                            int age = Convert.ToInt32(Console.ReadLine());
                            personService.UpdatePerson(id, name, age);
                        }
                        break;

                    case 3:
                        {
                            Console.Clear();
                            Console.WriteLine("Введите ID пользователя которого хотите найти");
                            int id = Convert.ToInt32(Console.ReadLine());
                            Person person = personService.GetPersonById(id);
                            Console.WriteLine($"Пользователь {person.Name} ему {person.Age} лет");

                            Thread.Sleep(3000);
                        }

                        break;

                    case 4:
                        {
                            Console.Clear();
                            Console.WriteLine("Какого id пользователя которого хотите удалить?");
                            int id = Convert.ToInt32(Console.ReadLine());
                            personService.RemovePerson(id);
                        }
                        break;
                }
            }
            
        }
    }
}