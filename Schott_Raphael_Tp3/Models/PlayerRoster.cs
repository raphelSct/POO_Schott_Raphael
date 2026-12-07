namespace Models;

/// <summary>Les joueurs inscrits et le joueur courant, celui qui lance les parties.</summary>
public class PlayerRoster
{
    private readonly List<Player> _players = new List<Player>();

    public IReadOnlyList<Player> Players => _players;
    public Player? Current { get; private set; }

    /// <summary>
    /// Inscrit un joueur, sauf si son pseudo est déjà pris (deux joueurs de même pseudo sont égaux, voir Player.Equals).
    /// S'il n'y a pas de joueur courant, le nouveau le devient.
    /// </summary>
    public bool Add(Player player)
    {
        if (_players.Contains(player))
        {
            return false;
        }
        _players.Add(player);
        Current ??= player;
        return true;
    }

    // Question 2.8 : si l'on supprime le joueur courant, il n'y a plus de joueur courant. On n'en désigne pas un autre
    // d'office, car on lancerait une partie avec le vaisseau de quelqu'un d'autre sans l'avoir choisi. Le menu du
    // vaisseau et « Lancer une partie » demandent alors d'en choisir un.
    public void Remove(Player player)
    {
        if (_players.Remove(player) && player.Equals(Current))
        {
            Current = null;
        }
    }

    public void Select(Player player)
    {
        if (_players.Contains(player))
        {
            Current = player;
        }
    }

    public string DescribeCurrent()
    {
        return $"Joueur courant : {Current?.ToString() ?? "aucun"}";
    }
}
