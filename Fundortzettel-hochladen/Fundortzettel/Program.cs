using Fundortzettel.Fenster;
using Fundortzettel.Logik;

namespace Fundortzettel;

internal static class Program {

    /// <summary>Startet das Programm. Als Aufrufparameter kann ein Sammlungsordner übergeben werden.</summary>
    [STAThread]
    private static void Main(string[] parameter) {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        // Ein unerwarteter Fehler soll das Programm nicht mit ungespeicherten Eingaben beenden
        Application.ThreadException += (_, e) => MessageBox.Show(e.Exception.Message, "Unerwarteter Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new HauptFenster(parameter.FirstOrDefault() ?? Programmeinstellungen.LeseOrdner()));
    }
}
