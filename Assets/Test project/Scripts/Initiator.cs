using CrazyPawn;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using GameState;

public class Initiator : MonoBehaviour
{
    [SerializeField] private CrazyPawnSettings Settings;

    public UnityEvent<string, float> OnProgressChanged;
    public UnityEvent OnInitiateEnd;

    [Inject]//Подготавливаем сцену на основе данных из Settings
    private async void Init(BoardController board,
                            PawnsController spawner,
                            GameStateMachine machine)
    {
        OnProgressChanged?.Invoke("Создаём площадку", 0f);
        await board.Init(Settings.CheckerboardSize, Settings.BlackCellColor, Settings.WhiteCellColor);
        OnProgressChanged?.Invoke("Размещаем объекты", 0.5f);
        await spawner.Init(Settings.InitialPawnCount, Settings.InitialZoneRadius, Settings.ActiveConnectorMaterial, Settings.DeleteMaterial);
        machine.Init();
        OnProgressChanged?.Invoke("Подготовка завершена", 1f);
        OnInitiateEnd?.Invoke();
    }
}
