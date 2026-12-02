using System.CommandLine;
using AutoRefill;
using AutoRefill.Deployment;
using AutoRefill.Listing;
using AutoRefill.Packaging;
using Bloodborne.Formats;

var gameOption = new Option<string?>("--game") { Description = "Dossier du jeu dumpé (contient dvdroot_ps4). Défaut : gameDir de local.settings.json, sinon le jeu du launcher bbport, sinon celui détecté dans shadPS4." };
var itemsOption = new Option<string?>("--items") { Description = "Liste des objets (défaut : config/auto-refill-items.json)." };
var baseOption = new Option<string?>("--base") { Description = "gameparam.parambnd.dcx d'un autre mod à prendre comme base, pour cumuler les deux." };
var outOption = new Option<string?>("--out") { Description = "Dossier de sortie (défaut : out/)." };
var allOption = new Option<bool>("--all") { Description = "Lister tous les objets, pas seulement les candidats." };
var dirOption = new Option<string?>("--dir") { Description = "bbport : son dossier (défaut : bbportDir, sinon détecté près du jeu de son launcher). shadPS4 : le dossier du jeu (défaut : shadps4GameDir, sinon détecté dans ses dossiers de jeux)." };
var forceOption = new Option<bool>("--force") { Description = "Remplacer un fichier qui n'a pas été posé par cet outil." };
var targetArgument = new Argument<InstallTarget>("cible") { Description = "bbport ou shadps4." };
var referenceFileOption = new Option<string?>("--out") { Description = "Fichier à écrire (défaut : config/README.txt)." };

var list = new Command("list", "Liste les consommables candidats, leur drapeau de recharge et leur présence dans la liste.") { gameOption, itemsOption, allOption };
list.SetAction(result => Run(() =>
{
    var context = Context.Create(result.GetValue(itemsOption));
    var game = context.Game(result.GetValue(gameOption));
    Console.WriteLine($"Objets : {context.ItemsOrigin}");
    GoodsListing.Print(GoodsListing.Build(game, context.Items, result.GetValue(allOption)), Console.Out);
}));

var reference = new Command("reference", "Écrit config/README.txt : les clés de la liste d'objets et tous les objets acceptés, lus dans le jeu.") { gameOption, referenceFileOption };
reference.SetAction(result => Run(() =>
{
    var context = Context.Create(null);
    var path = result.GetValue(referenceFileOption) ?? context.Workspace.ReferenceFile;
    var goods = GoodsListing.Build(context.Game(result.GetValue(gameOption)), RefillItemList.Default, all: false);
    AtomicFile.WriteAllText(path, ConfigReference.Render(goods, RefillItemList.Default));
    Console.WriteLine($"Écrit : {path}");
}));

var build = new Command("build", "Génère le mod dans out/ depuis les fichiers du jeu.") { gameOption, baseOption, itemsOption, outOption };
build.SetAction(result => Run(() =>
{
    var context = Context.Create(result.GetValue(itemsOption));
    var mod = context.Build(context.Game(result.GetValue(gameOption)), result.GetValue(baseOption), result.GetValue(outOption));
    Console.WriteLine($"Mod généré : {mod.Root}");
}));

var install = new Command("install", "Génère le mod puis l'installe pour bbport ou shadPS4.") { targetArgument, dirOption, gameOption, baseOption, itemsOption, forceOption };
install.SetAction(result => Run(() =>
{
    var context = Context.Create(result.GetValue(itemsOption));
    var dir = result.GetValue(dirOption);
    var deployment = result.GetValue(targetArgument) switch
    {
        InstallTarget.Bbport => InstallBbport(context, dir, result.GetValue(gameOption), result.GetValue(baseOption), result.GetValue(forceOption)),
        _ => InstallShadps4(context, dir, result.GetValue(gameOption), result.GetValue(baseOption), result.GetValue(forceOption)),
    };
    Console.WriteLine($"Installé : {deployment.Location}");
    PrintWarnings(deployment);
    Console.WriteLine("Relance le jeu pour charger le mod.");
}));

var uninstall = new Command("uninstall", "Retire le mod (seulement les fichiers posés par cet outil).") { targetArgument, dirOption };
uninstall.SetAction(result => Run(() =>
{
    var context = Context.Create(null);
    var dir = result.GetValue(dirOption);
    var removed = result.GetValue(targetArgument) switch
    {
        InstallTarget.Bbport => BbportDeployer.Uninstall(context.BbportDir(dir), context.Launcher),
        _ => Shadps4Deployer.Uninstall(GameInstall.Open(context.Shadps4GameDir(dir))),
    };
    Console.WriteLine($"Retiré de : {removed.Location}");
}));

var root = new RootCommand("Bloodborne — recharge automatique des consommables depuis le stockage (bbport et shadPS4).")
{
    list,
    reference,
    build,
    install,
    uninstall,
};
return root.Parse(args).Invoke();

static DeploymentResult InstallBbport(Context context, string? dir, string? gameDir, string? baseFile, bool force)
{
    var bbportDir = context.BbportDir(dir);
    var game = context.Game(gameDir);
    return BbportDeployer.Install(context.Build(game, baseFile, null), bbportDir, context.Launcher, game, force);
}

static DeploymentResult InstallShadps4(Context context, string? dir, string? gameDir, string? baseFile, bool force)
{
    var overlayGame = GameInstall.Open(context.Shadps4GameDir(dir));
    var sourceGame = gameDir is null ? overlayGame : GameInstall.Open(gameDir);
    return Shadps4Deployer.Install(context.Build(sourceGame, baseFile, null), overlayGame, context.Launcher, force);
}

static void PrintWarnings(DeploymentResult deployment)
{
    foreach (var warning in deployment.Warnings)
    {
        Console.WriteLine($"Attention : {warning}");
    }
}

static int Run(Action action)
{
    try
    {
        action();
        return 0;
    }
    catch (Exception error) when (error is ModException or GameFileFormatException or IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"Erreur : {error.Message}");
        return 1;
    }
}
