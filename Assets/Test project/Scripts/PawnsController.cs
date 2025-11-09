using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using GameState;

public class PawnsController : MonoBehaviour
{
    [SerializeField] GameObject PawnPrefab;
    [SerializeField] GameObject LinePrefab;

    private PawnInteractState _pawnState;
    private List<UnilityScriptForPawnFormTechArtists> _pawns = new();
    private Material _connectorsHighlightMat;

    private (UnilityScriptForPawnFormTechArtists pawn, UtilityScriptForConnectorFromTechArtist connector) _lastSelected;

    //—оздание фигур и их настройка дл€ корректной работы
    public async UniTask Init(int count, float spawnRadius, Material connectorsHighlightMat, Material deleteMaterial)
    {
        _pawnState ??= new PawnInteractState();

        _connectorsHighlightMat = connectorsHighlightMat;

        for (int i = 0; i < count; i++)
        {
            var pawn = Instantiate(PawnPrefab, GenerateRandomPointsInRadius(spawnRadius), Quaternion.identity).GetComponent<UnilityScriptForPawnFormTechArtists>();
            _pawns.Add(pawn);
            pawn.Init(deleteMaterial);
            pawn.OnClickDown.AddListener(SetPawnState);
            pawn.OnClickUp.AddListener(SetNeutralState);
            pawn.OnConnectorChosen.AddListener(OnConnectorChosen);
            pawn.OnResolveConnection.AddListener(OnResolveConnection);
            pawn.OnDelete.AddListener(OnPawnDelete);
            await UniTask.WaitForFixedUpdate();
        }
    }
    
    private Vector3 GenerateRandomPointsInRadius(float radius)
    {
        Vector3 point = Random.insideUnitSphere * radius + transform.position;
        point.y = transform.position.y;

        return point;
    }

    private void OnConnectorChosen(UnilityScriptForPawnFormTechArtists pawn, UtilityScriptForConnectorFromTechArtist conector)
    {
        if(_lastSelected.connector != null) return; //≈сли ранее был выбран коннектор, то прекращаем обработку событи€

        _lastSelected = (pawn, conector);

        foreach(var p in _pawns)
        {
            if(p != pawn)
            {
                p.HighlitsConnectors(_connectorsHighlightMat, conector);
            }
        }
    }

    private void OnResolveConnection(UtilityScriptForConnectorFromTechArtist conector)
    {
        if(_lastSelected.pawn.IsParentTo(conector) ||
            _lastSelected.connector.IsConnectedTo(conector)) return; //ѕрекращаем обработку событи€, если выбранный коннектор принадлежит той же фигуре или уже существует такое соединение

        LineRenderer line = Instantiate(LinePrefab).GetComponent<LineRenderer>(); //—оздаЄм и настраиваем линию соединени€
        _lastSelected.connector.SetConnection(line, 0, conector);
        conector.SetConnection(line, 1, _lastSelected.connector);
        foreach(var p in _pawns)
        {
            p.HighlitsConnectors();
        }
        _lastSelected = (null, null); //—брасываем соедин€емый коннектор
    }

    private void SetPawnState()
    {
        GameStateMachine.ChangeState(_pawnState);
    }

    private void SetNeutralState()
    {
        GameStateMachine.ChangeState(GameStateMachine.Neutral);
    }

    private void OnPawnDelete(UnilityScriptForPawnFormTechArtists pawn)
    {
        _pawns.Remove(pawn);//ѕри удалении фигуры убираем еЄ из списка известных фигур, а также отключаем подсвечивание коннектор, если пытались соединить коннектор на удал€емой фигуре
        if(_lastSelected.pawn ==  pawn)
        {
            _lastSelected = (null, null);
            foreach (var p in _pawns)
            {
                p.HighlitsConnectors();
            }
        }
    }
}
