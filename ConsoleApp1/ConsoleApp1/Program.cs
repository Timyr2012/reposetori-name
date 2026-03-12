using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {

        Random rand = new Random();
        static void Main(string[] args)
        {
            var rand = new Random();
            //Варіант 1
            Console.WriteLine("Введіть місто");
            string placeName1 = Console.ReadLine();
            Console.WriteLine("Введіть кількіть днів яку ви подорожували");
            int daysTravelled1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введіть кількіть кілометрів яку ви находили/наїздили");
            float distanceTravelled1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Чи є дощ (true/false)");
            bool isRaining1 = bool.Parse(Console.ReadLine());
            Console.WriteLine("Введіть кількіть енергії яка у вас є");
            int energyLevel1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Оцінісь погоду");
            Console.WriteLine("s - супер (10/10)");
            Console.WriteLine("a - дуже хороша (9/10)");
            Console.WriteLine("b - хороша (8/10)");
            Console.WriteLine("c - класна (7/10)");
            Console.WriteLine("d - нормальна (6/10)");
            Console.WriteLine("e - не погана (5/10)");
            Console.WriteLine("f - так собі (4/10)");
            Console.WriteLine("g - погана (3/10)");
            Console.WriteLine("h - дуже погано (2/10)");
            Console.WriteLine("i - schaiße(1/10)");
            char weatherGrade1 = char.Parse(Console.ReadLine());

            Console.WriteLine($"Я прибув в {placeName1}.День {daysTravelled1}. пройшов {distanceTravelled1}. Енергія: {energyLevel1}. Дощ: {weatherGrade1}.");


            daysTravelled1 += 1;

            Console.WriteLine("Введіть кількіть кілометрів яку ви находили/наїздили");
            distanceTravelled1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Чи є дощ (true/false)");
            isRaining1 = bool.Parse(Console.ReadLine());
            Console.WriteLine("Введіть кількіть енергії яка у вас є");
            energyLevel1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Оцінісь погоду");
            weatherGrade1 = char.Parse(Console.ReadLine());

            Console.WriteLine($"День {daysTravelled1}. пройшов {distanceTravelled1}. Енергія: {energyLevel1}. Дощ: {weatherGrade1}.");
            
            Console.WriteLine("Введіть кількіть кілометрів яку ви находили/наїздили");
            distanceTravelled1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Чи є дощ (true/false)");
            isRaining1 = bool.Parse(Console.ReadLine());
            Console.WriteLine("Введіть кількіть енергії яка у вас є");
            energyLevel1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Оцінісь погоду");
            weatherGrade1 = char.Parse(Console.ReadLine());

            Console.WriteLine($"День {daysTravelled1}. пройшов {distanceTravelled1}. Енергія: {energyLevel1}. Дощ: {weatherGrade1}.");







            //Варіант 2
            /*
             * string placeName2 = "Берлін";
             * int daysTravelled2 = rand.Next(1, 40);
             * float distanceTravelled2 = rand.Next(0, 300);
             * bool isRaining2 = false;
             * int energyLevel2 = 100 - (daysTravelled2 * 2);
             * char weatherGrade2 = 's';
             * Console.WriteLine($"Я прибув в {placeName2}.День {daysTravelled2}. пройшов {distanceTravelled2}. Енергія: {energyLevel2}. Погода: {weatherGrade2}.");
            */




        }
    }
}
