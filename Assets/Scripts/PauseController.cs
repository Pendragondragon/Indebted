using UnityEngine;

/*
 * Classe responsável por gerir o estado de pausa do jogo.
 * Permite que diferentes scripts comuniquem entre si relativamente à pausa e à retoma do jogo.
 */
public class PauseController : MonoBehaviour
{
   public static bool IsGamePaused { get; private set; } = false;
   
   public static void SetPause(bool pause)
    {
        IsGamePaused = pause;
    }
}