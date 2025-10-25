using System.Diagnostics;

namespace DebuggerDisplayExample
{

    [DebuggerDisplay("Name = {Name}, Age = {Age}, FavoriteLanguage = {FavoriteLanguage}")]
    internal class Developer
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string FavoriteLanguage { get; set; }
        public Developer(string name, int age, string favoriteLanguage)
        {
            Name = name;
            Age = age;
            FavoriteLanguage = favoriteLanguage;
        }

        [DebuggerDisplay("{DebuggerDisplay,nq}")]
        private string DebuggerDisplay => $"Name = {Name}, Age = {Age}, FavoriteLanguage = {FavoriteLanguage}";
    }
}
