using Zenject;
using GameState;

//Реализация Zenject внутри проекта
public class CrazyPawnMonoInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<GameStateMachine>().FromComponentInHierarchy().AsSingle();
        Container.Bind<BoardController>().FromComponentInHierarchy().AsCached();
        Container.Bind<PawnsController>().FromComponentInHierarchy().AsCached();
    }
}