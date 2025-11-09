using Cysharp.Threading.Tasks;
using UnityEngine;

// ласс отвественный за создание и обработку событий св€занных с доской
public class BoardController : MonoBehaviour
{
    [SerializeField] private GameObject Board;
    [SerializeField, Range(0.1f, 10f)] private float CellSize = 1.5f;

    [Header("»мена свойств материала")]
    [SerializeField] private string BlackCellColor = "_Color_A";
    [SerializeField] private string WhiteCellColor = "_Color_B";
    [SerializeField] private string CellCount = "_Cell_Count";

    public async UniTask Init(int size, Color blackCellColor, Color whiteCellColor)
    {
        transform.localScale = new(size * CellSize, 0, size * CellSize);
        MeshRenderer mesh = Board.GetComponent<MeshRenderer>();
        mesh.material.SetColor(BlackCellColor, blackCellColor);
        mesh.material.SetColor (WhiteCellColor, whiteCellColor);
        mesh.material.SetFloat(CellCount, size);
        await UniTask.Yield();
    }

    public void OnTriggerExit(Collider other)
    {
        if(other.gameObject.TryGetComponent(out UnilityScriptForPawnFormTechArtists pawn))
        {
            pawn.PrepareForDelete();
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out UnilityScriptForPawnFormTechArtists pawn))
        {
            pawn.ReturnToNormal();
        }
    }
}
