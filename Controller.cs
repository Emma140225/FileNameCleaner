using System.IO;

namespace DateinamenBereiniger
{
    /// <summary>
    /// Controllerklasse zur Steuerung der Klassen
    /// </summary>
    internal class Controller
    {
        public string Output = "";

        private string Input = "";

        private string Pfad = "";

        public string NewFilePath = "";


        public Controller(string input)
        {
            Input = input;
        }

        // Steuerung der Bereinigung
        public void StartBereinigung()
        {
            PfadEntfernen();
            Bereiniger bereiniger = new Bereiniger();
            Output = bereiniger.Bereinigung(Input);
            PfadBauen();
        }

        // Steuerung zur Umbenennung
        public void StartRename()
        {
            StartBereinigung();
            IO io = new IO(Input, NewFilePath);
            io.Rename();
        }

        // Dateipfad von Datei trennen und in zwischen speichern
        private void PfadEntfernen()
        {
            Pfad = Path.GetDirectoryName(Input);
        }

        // Nach der Bereinigung vom Dateinamen müssen Pateipfad und Name wieder zusammengesetzt werden
        private void PfadBauen()
        {
            if (Pfad != "")
            {
                NewFilePath = $"{Pfad}\\{Output}";
            }
                
        }
    }
}
