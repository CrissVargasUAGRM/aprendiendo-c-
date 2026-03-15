using System;

namespace MyApp.Personas
{
class Persona : IPersona
    {
        public string Name {get; set;}
        public string Age {get; set;}
        public string Gender {get; set;}
        public string Occupation {get; set;}

        public Persona (string name = "Unknown", string age = "Unknown", string gender = "Binary", string occupation = "Developer")
        {
            Name = name;
            Age = age;
            Gender = gender;
            Occupation = occupation;
        }

        public string GetInfo()
        {
            try
            {
                return $"Hola soy {Name}, tengo {Age} años, soy {Gender} y trabajo como {Occupation}.";
            } catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                return "Error retrieving information.";
            }
        }

        public int GetAge()
        {
            try
            {
                int ageToInt = int.Parse(Age);
                return ageToInt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                throw new InvalidOperationException("Unable to parse age.", ex); 
            }
        }
    }

    
}

