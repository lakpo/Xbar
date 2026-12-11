using Xbar.ExplorerIntegration;
using Xbar.Localization;

namespace Xbar.Actions;

/// <summary>
/// Ouvre l'emplacement affiche dans un nouvel onglet de la meme fenetre.
///
/// La commande "Dupliquer l'onglet" du menu contextuel des onglets de Windows 11 n'est exposee
/// ni par API ni par raccourci : ExplorerNavigator.DuplicateActiveTabAsync en reproduit l'effet,
/// y compris pour les dossiers virtuels (Accueil, Ce PC, Galerie, Reseau...).
/// </summary>
public sealed class DuplicateTabAction : XbarAction
{
    public const string ActionId = "tabs.duplicate";

    public override string Id => ActionId;
    public override string Title => Strings.Get("Action_DuplicateTab");
    public override string Glyph => ""; // Segoe Fluent Icons : Copy

    public override async Task ExecuteAsync(ActionContext context)
    {
        switch (await ExplorerNavigator.DuplicateActiveTabAsync(context.ExplorerWindow))
        {
            case null:
                context.Report(Strings.Get("Msg_DuplicateTabNoFolder"), false);
                break;
            case true:
                context.Report(Strings.Get("Msg_DuplicateTabDone"));
                break;
            case false:
                context.Report(Strings.Get("Msg_DuplicateTabFailed"), false);
                break;
        }
    }
}
