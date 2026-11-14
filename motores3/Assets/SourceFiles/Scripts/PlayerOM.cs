using System;

public static class PlayerOM
{
    // Evento disparado quando um jogador coleta uma moeda (PlayerID, TotalMoedas)
    public static Action<int, int> OnCoinCountChanged;

    // Evento disparado durante a recarga do empurrão (PlayerID, ProgressoDe0a1)
    public static Action<int, float> OnPushCooldownChanged;

    // Evento disparado quando um robô cai para fora da arena (PlayerID de quem caiu)
    public static Action<int> OnPlayerFell;

    // Evento disparado quando o placar de rounds muda (RoundsP1, RoundsP2)
    public static Action<int, int> OnRoundScoreChanged;

    // Evento disparado no fim do jogo (Mensagem de Vitória)
    public static Action<string> OnGameOver;
}