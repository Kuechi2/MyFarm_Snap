using System.IO;
using System.Windows;
using System.Windows.Media;

namespace MyFarm
{
    internal class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Grüsse()
        {
            MessageBox.Show($"Das Tier {Name} Grüßt!");
        }






















        // Eine Methode ("Bauplan für eine Aktion"): Sie gehört zu einem Tier-Objekt und gibt nichts zurück ("void").
        public void Greet()
        {
            // Erstellt ein MediaPlayer-Objekt aus .NET, das Audiodateien abspielen kann.
            MediaPlayer AnimalSound = new();

            // Legt den genauen Speicherort (Pfad) der MP3-Datei fest (Doppel-Backslash "\\", weil "\" in Strings ein Steuerzeichen ist).
            string soundPath = Path.Combine("C:\\Users\\skuec\\source\\repos\\MyFarm\\MyFarm\\Media\\wauwau.mp3");

            // Lädt die Datei in den MediaPlayer ("new(...)" erstellt hier ein Uri-Objekt mit dem Pfad).
            AnimalSound.Open(new(soundPath));

            // Startet die Wiedergabe im Hintergrund.
            AnimalSound.Play();

            // Zeigt ein Pop-up-Fenster an und setzt den Text mit dem Namen des Tiers ("Name") zusammen.
            MessageBox.Show("Hallo, ich bin " + Name);
        }
    }
}
