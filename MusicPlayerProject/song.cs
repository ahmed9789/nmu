using System;

namespace MusicPlayerProject
{
    public class Song
    {
        public string Name { get; set; }
        public string FilePath { get; set; }

        public Song(string name, string filePath)
        {
            Name = name;
            FilePath = filePath;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
