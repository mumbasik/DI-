using static DI_.Program;
using static DI_.Task3x4;
using Microsoft.Extensions.DependencyInjection;
using System.Drawing;
namespace DI_
{
    internal class Program
    {
        //N1  
        public interface IAnimal
        {
            string Sound();
            string Name();
        }

        public interface IPrint
        {
            void Message(string message);
        }
        public class ConsoleOutput : IPrint
        {
            public void Message(string message) => Console.WriteLine(message);
        }
        public class FileOutput : IPrint
        {
            private readonly string path;

            public FileOutput(string path)
            {
                this.path = path;
            }

            public void Message(string message)
            {
                File.AppendAllText(path, message + Environment.NewLine);
            }
        }

        public class Wolf : IAnimal
        {
            public string Sound() => "Howl";

            public string Name() => "Wolf";
        }
        public class Cat : IAnimal
        {
            public string Sound() => "Meow";

            public string Name() => "Cat";
        }
        public class Dog : IAnimal
        {
            public string Sound() => "Bark";

            public string Name() => "Dog";
        }

        class Animal
        {
            public IAnimal animal;
            public IPrint print;
            public Animal(IAnimal animal, IPrint print)
            {
                this.animal = animal;
                this.print = print;
            }
            public void MakeSound()
            {
                print.Message($"The {animal.Name()} says: {animal.Sound()}");

            }

        }

        static void Main(string[] args)
        {

            //N1  
            var services = new ServiceCollection();

            services.AddTransient<IAnimal, Dog>();
            services.AddTransient<IAnimal, Cat>();
            services.AddTransient<IAnimal, Wolf>();


            services.AddTransient<IPrint>(provider => new FileOutput("animals.txt"));

            var serviceProvider = services.BuildServiceProvider();
            var animals = serviceProvider.GetServices<IAnimal>();
            var output = serviceProvider.GetService<IPrint>();

            foreach (var animal in animals)
            {
                var animalSound = new Animal(animal, output);
                animalSound.MakeSound();
            }
            //N2  
            var services2 = new ServiceCollection();

            services2.AddTransient<IFigure, Triangle>();
            services2.AddTransient<IFigure, Square>();
            services2.AddTransient<IFigure, DI_.Task3x4.Rectangle>(); 


            services2.AddTransient<IPrint>(provider => new FileOutput("figures.txt"));

            var serviceProvider2 = services2.BuildServiceProvider();
            var figures = serviceProvider2.GetServices<IFigure>();
            var output2 = serviceProvider2.GetService<IPrint>();

            foreach (var figure in figures)
            {
                var fig = new Figure(figure, output2);
                fig.Print();
            }

        }
    }
}
