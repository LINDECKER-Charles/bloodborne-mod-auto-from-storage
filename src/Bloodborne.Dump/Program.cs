using System.CommandLine;
using Bloodborne.Dump;
using Bloodborne.Formats;

var gameOption = new Option<string>("--game") { Description = "Dossier du jeu dumpé (contient dvdroot_ps4).", Required = true };
var outOption = new Option<string>("--out") { Description = "Dossier où écrire les données (ex. kb/donnees).", Required = true };
var csvOption = new Option<bool>("--csv") { Description = "Exporter aussi chaque table de params en CSV (plusieurs dizaines de Mo)." };

var root = new RootCommand("Extrait les données de référence de Bloodborne (paramdefs, params, objets, textes) pour la base de connaissance.")
{
    gameOption,
    outOption,
    csvOption,
};
root.SetAction(result =>
{
    try
    {
        var output = Path.GetFullPath(result.GetValue(outOption)!);
        new KnowledgeDump(GameInstall.Open(result.GetValue(gameOption)!), output).Run(result.GetValue(csvOption));
        Console.WriteLine($"Données écrites dans {output}");
        return 0;
    }
    catch (Exception error) when (error is GameFileFormatException or IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"Erreur : {error.Message}");
        return 1;
    }
});
return root.Parse(args).Invoke();
