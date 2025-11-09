using UnityEngine;

namespace GameState
{
    //Класс для обработки игровых состояний, контролирует переход из одного в другое
    public class GameStateMachine : MonoBehaviour
    {
        private static GameStateMachine Current;

        private NeutralGameState _neutral;
        public static NeutralGameState Neutral => Current._neutral;

        private IState _currentState;
        public static IState CurrentState => Current != null ? Current._currentState : null;

        public static void ChangeState(IState newState)
        {
            if (newState == null || Current == null)
            {
                Debug.LogWarning("Попытка перейти в null-состояние или пропущена инициализация GameStateMachine!");
            }

            Current._currentState?.Exit();

            Current._currentState = newState;

            Current._currentState.Enter();
        }

        public void Init()
        {
            if (Current == null)
            {
                Current = this;
                _neutral = new NeutralGameState();
                ChangeState(_neutral);
            }
        }
    }
}