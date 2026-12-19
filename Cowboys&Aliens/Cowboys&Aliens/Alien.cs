using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Cowboys_Aliens
{
    internal class Alien
    {
        private int strength;
        private string name;

        private static readonly List<string> alienNames = new List<string>
    {
        "Zorg", "Kree", "Xel'Naga", "Ghorr", "Vortigern"
    };

        public Alien(Random rand)
        {
            strength = rand.Next(25, 101); // Fuerza aleatoria entre 25 y 100
            name = alienNames[rand.Next(alienNames.Count)]; // Nombre aleatorio de la lista
        }

        public int Strength { get => strength; set => strength = value; }
        public string Name { get => name; set => name = value; }

        public override string ToString()
        {
            return $" {name}, Fuerza: {strength}";
        }
    }
}
