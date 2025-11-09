using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class UnilityScriptForPawnFormTechArtists : MonoBehaviour
{
    #region События
    public UnityEvent OnClickDown;
    public UnityEvent OnClickUp;
    public UnityEvent<UnilityScriptForPawnFormTechArtists, UtilityScriptForConnectorFromTechArtist> OnConnectorChosen;
    public UnityEvent<UtilityScriptForConnectorFromTechArtist> OnResolveConnection;
    public UnityEvent<UnilityScriptForPawnFormTechArtists> OnDelete;
    #endregion

    [SerializeField] private List<UtilityScriptForConnectorFromTechArtist> Connectors;
    [SerializeField] private MeshRenderer CubeBody;


    [SerializeField, Range(0.1f, 3f)] private float speed = 1;
    private Material _originMaterial;
    private Material _deleteMaterial;

    private bool _isReadyForDelete = false;

    public void Init(Material mat)
    {
        _deleteMaterial = mat;
        _originMaterial = CubeBody.material;
    }

    private void OnMouseDown()
    {
        OnClickDown?.Invoke();
    }
    private void OnMouseDrag()
    {
        Vector3 delta = new(Input.GetAxis("Mouse X"), 0, Input.GetAxis("Mouse Y")); //Передвигаем коннектор в направлении драга

        transform.Translate(delta*speed);
        foreach (var connector in Connectors) //Перестраиваем линии у соединённых коннекторов
        {
            if(connector.IsConnected)
            {
                connector.RebuildConnections();
            }
        }
    }

    private void OnMouseUp()
    {
        OnClickUp?.Invoke();
        if (_isReadyForDelete)
        {
            Delete();
        }
    }

    //Перекрашивание всех коннекторов в заданный материал, исключая соединенные с connector
    public void HighlitsConnectors(Material material, UtilityScriptForConnectorFromTechArtist connector)
    {
        foreach (var c in Connectors)
        {
            if(!c.IsConnectedTo(connector))
            {
                c.Highlight(material);
            }
        }
    }

    //Перекрашивание всех коннекторов в заданный материал
    public void HighlitsConnectors(Material material)
    {
        foreach(var connector in Connectors)
        {
            connector.Highlight(material);
        }
    }

    //Перекрашивание всех коннекторов в стартовый материал
    public void HighlitsConnectors()
    {
        foreach (var connector in Connectors)
        {
            connector.Highlight();
        }
    }

    //Обертка для передачи клика по коннектору
    public void OnConnectrorClickDownWrapper(UtilityScriptForConnectorFromTechArtist connector)
    {
        OnConnectorChosen?.Invoke(this, connector);
        OnClickDown?.Invoke();
    }

    //Обертка для передачи клика по коннектору
    public void OnConnectorClickUpWrapper(UtilityScriptForConnectorFromTechArtist connector)
    {
        OnResolveConnection?.Invoke(connector);
        OnClickUp?.Invoke();
    }


    public void Delete()
    {
        foreach(var connector in Connectors)
        {
            connector.Delete();
        }
        OnDelete?.Invoke(this);
        Destroy(gameObject);
    }

    //Подготовка к удалению
    public void PrepareForDelete()
    {
        CubeBody.material = _deleteMaterial;
        HighlitsConnectors(_deleteMaterial);
        _isReadyForDelete = true;
    }

    //Возврат в нормальное состояние из подготовления к удалению
    public void ReturnToNormal()
    {
        if(_isReadyForDelete)
        {
            CubeBody.material = _originMaterial;
            foreach (var connector in Connectors)
            {
                connector.SetLastMaterial();
            }
            _isReadyForDelete = false;
        }
    }

    //Проверка является ли переданный коннектор частью фигуры
    public bool IsParentTo(UtilityScriptForConnectorFromTechArtist connector)
    {
        return Connectors.Contains(connector);
    }
}
