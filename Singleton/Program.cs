using System;
using System.Collections.Generic;
using System.IO;

namespace Singleton
{
    class Program
    {
        static void Main(string[] args)
        {
            Population _population1 = Population.GetInstance();
            Population _population2 = Population.GetInstance();

            Console.WriteLine(_population1.GetPopulation("Washington, D.C."));
            Console.WriteLine(_population2.GetPopulation("London"));
        }

        
        public class Population // This is a singleton class
        {
            private Dictionary<string, int> _capitals = new Dictionary<string, int>();
            
            // 1. the main constructor is always private
            // It initiate the object with the needed data
            private Population() {
                Console.WriteLine("I am creating a new instance"); // only for verification
                
                var elements = File.ReadAllLines("Capitals.txt"); // rigth click on the file > properties > copy ...> copy always

                for (int i = 0; i < elements.Length; i += 2)
                {
                    _capitals.Add(elements[i], int.Parse(elements[i + 1]));
                }
            }

            // 2. we storage the Population instance in the _instance private static field
            private static Population _instance;

            // 3. this is a method that access the private constructor and create the instance
            // if the instance already exists it is return that
            public static Population GetInstance()
            {
                if (_instance == null)
                {
                    _instance = new Population();
                }
                return _instance;
            }

            // 4. this is the business logic
            // We can create all the needed methods to work with the instance
            public int GetPopulation(string city)
            {
                return _capitals[city];
            }
        }
    }
}
