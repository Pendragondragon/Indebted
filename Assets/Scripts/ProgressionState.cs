using System;
using UnityEngine;

/*
* Classe responsável por guardar e gerir o estado da progressão do jogador.
* Mantém os atributos permanentes e os pontos disponíveis, permitindo que
* estes dados sejam partilhados entre diferentes cenas.
* Também permite confirmar alterações aos atributos, adicionar ou definir pontos disponíveis
* e guardar ou carregar os dados da progressão.
 */
public class PlayerProgressionState
{
    public static PlayerProgressionState Instance { get; } = new PlayerProgressionState();

    public event Action Changed;

    public Attributes BaseAttributes { get; private set; }
    public int AvailablePoints { get; private set; }

    //Inicializa o estado da progressão do jogador.
    public PlayerProgressionState()
    {
        BaseAttributes = new Attributes();
        AvailablePoints = 0;
    }

    //Repõe os atributos e os pontos disponíveis para um novo jogo.
    public void ResetState()
    {
        BaseAttributes = new Attributes();
        AvailablePoints = 0;
        Changed?.Invoke();
    }

    /*
    * Confirma as alterações feitas à progressão do jogador.
    * Atualiza os atributos permanentes e a quantidade de pontos restantes.
    * Cria uma cópia dos atributos recebidos.
     */
    public void Commit(Attributes newBaseAttributes, int remainingPoints)
    {
        BaseAttributes = newBaseAttributes != null ? newBaseAttributes.Clone() : new Attributes();
        AvailablePoints = Mathf.Max(0, remainingPoints);
        Changed?.Invoke();
    }

    //Define a quantidade de pontos disponíveis para o jogador.
    public void SetAvailablePoints(int points)
    {
        AvailablePoints = Mathf.Max(0, points);
        Changed?.Invoke();
    }

    //Adiciona pontos à quantidade disponível do jogador.
    public void AddPoints(int pointsToAdd)
    {
        if (pointsToAdd <= 0)
        {
            return;
        }

        AvailablePoints += pointsToAdd;
        Changed?.Invoke();
    }

    #region Save and Load
    /*
    * Guarda os dados da progressão do jogador.
    * Transfere a quantidade de pontos disponíveis e uma cópia dos atributos permanentes
    * para a estrutura ProgressionSaveData.
     */
    public void Save(ref ProgressionSaveData data)
    {
        data.AvailablePoints = AvailablePoints;
        data.Attributes = BaseAttributes != null ? BaseAttributes.Clone() : new Attributes();
    }

    /*
    * Carrega os dados da progressão do jogador.
    * Restaura os atributos permanentes e os pontos disponíveis.
     */
    public void Load(ProgressionSaveData data)
    {
        BaseAttributes = data.Attributes != null ? data.Attributes.Clone() : new Attributes();
        AvailablePoints = Mathf.Max(0, data.AvailablePoints);
        Changed?.Invoke();
    }
    #endregion
}

//Estrutura responsável por armazenar os dados da progressão do jogador.
[Serializable]
public struct ProgressionSaveData
{
    public int AvailablePoints;
    public Attributes Attributes;
}