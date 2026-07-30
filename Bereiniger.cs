using System.IO;
using System.Text.RegularExpressions;

namespace DateinamenBereiniger
{
    /// <summary>
    /// Logik für die Bereinigung der Dateinamen
    /// </summary>
    public class Bereiniger
    {
        private string Ausgabe = "";
        private string Endung = "";

        

        // Start der Bereinigung und Ablauffolge
        public string Bereinigung(string eingabe)
        {
            string ohneEndung = EndungEntfernen(eingabe);
            string sonderzeichen = SonderzeichenEntfernen(ohneEndung);
            string umlaute = UmlauteAendern(sonderzeichen);
            string leerzeichen = LeerzeichenErsetzen(umlaute);
            Ausgabe = EndungAnfuegen(Endung, leerzeichen);
            return Ausgabe;
        }

        // Entfernen der Dateiendung und speichern in Attribut Endung
        private string EndungEntfernen(string eingabe)
        {
            Endung = Path.GetExtension(eingabe);
            return Path.GetFileNameWithoutExtension(eingabe);
        }

        // Entfernung aller Sonderzeichen ausser dem Unterstrich
        private string SonderzeichenEntfernen(string eingabe)
        {
            string ausgabe = Regex.Replace(eingabe, @"[^a-zA-Z0-9ÄÖÜäöüß_ ]", "");
            return ausgabe;
        }

        // Anpassen von sämtlichen Umlauten
        private string UmlauteAendern(string eingabe)
        {
            #region Regex-Umsetzung
            ////Dictionary<string, string> Umlaute = new Dictionary<string, string>
            ////    {
            ////        { "Ä", "AE" }, { "Ö", "OE" }, { "Ü", "UE" },
            ////        { "ä", "ae" }, { "ö", "oe" }, { "ü", "ue" },
            ////        { "ß", "ss" }
            ////    };
            ////string ausgabe = Regex.Replace(eingabe, "[ÄÖÜäöüß]", match =>
            ////    {
            ////        if (Umlaute.TryGetValue(match.Value, out string replacement))
            ////        {
            ////            return replacement;
            ////        }
            ////        return match.Value;
            ////    });
            #endregion


            string ausgabe = eingabe.Replace("ä", "ae").Replace("ö", "oe").Replace("ü", "ue").Replace("Ä", "Ae").Replace("Ö", "Oe").Replace("Ü", "Ue").Replace("ß", "ss");
            return ausgabe;
        }

        // Mehrstellige Leerzeichen werden auf ein einzelnes Reduziert, Leerzeichen werden durch Unterstriche ersetzt
        private string LeerzeichenErsetzen(string eingabe)
        {
            eingabe = Regex.Replace(eingabe.Trim(), @"\s+", " ");
            string ausgabe = eingabe.Replace(' ', '_');
            return ausgabe;
        }

        // Zuvor entfernte Endung wird wieder an den bereinigten Dateinamen angefügt
        private string EndungAnfuegen(string endung, string eingabe)
        {
            string ausgabe = $"{eingabe}{endung}";
            return ausgabe;
        }
    }
}
