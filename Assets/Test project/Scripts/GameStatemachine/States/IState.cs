namespace GameState
{
    //Интерфейс для обработки игровых состояний
    public interface IState
    {
        public void Enter();
        public void Exit();
    }
}