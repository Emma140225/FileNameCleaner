using System.IO;

namespace DateinamenBereiniger
{
    /// <summary>
    /// Logik zur automatischen Umbennenung
    /// </summary>
    public class IO
    {
        private string OldPath;
        private string NewPath;

        // Konstruktor
        public IO(string oldPath, string newPath)
        {
            OldPath = oldPath;
            NewPath = newPath;
        }

        // Datei wird umbenannt indem sie einfach verschoben wird
        public void Rename()
        {
            if (File.Exists(OldPath))
            {
                File.Move(OldPath, NewPath);
            }
        }
    }
}
