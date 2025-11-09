using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class UtilityScriptForConnectorFromTechArtist : MonoBehaviour
{
    public UnityEvent<UtilityScriptForConnectorFromTechArtist> OnClickDown;
    public UnityEvent<UtilityScriptForConnectorFromTechArtist> OnClickUp;

    private MeshRenderer _mesh;
    private Material _lastMaterial;
    private Material _originMaterial;

    private List<(LineRenderer connection, int position, UtilityScriptForConnectorFromTechArtist partner)> _connections = new();
    public bool IsConnected => _connections.Count > 0;

    private void Start()
    {
        _mesh = GetComponent<MeshRenderer>();
        _originMaterial = _mesh.material;
    }

    //Перекраска в заданный материал
    public void Highlight(Material material)
    {
        _lastMaterial = _mesh.material;
        _mesh.material = material;
    }

    //Перекраска в стартовый материал
    public void Highlight()
    {
        _lastMaterial = _mesh.material;
        _mesh.material= _originMaterial;
    }

    //Переход к последнему используемому материалу
    public void SetLastMaterial()
    {
        if (_lastMaterial != null)
        {
            _mesh.material = _lastMaterial;
        }
    }

    private void OnMouseDown()
    {
        OnClickDown?.Invoke(this);
    }

    //Обработка OnMouseUp даже если драг была начат на другом коннекторе
    private void OnMouseOver()
    {
        if(Input.GetMouseButtonUp(0))
        {
            OnClickUp?.Invoke(this);
        }
    }

    //Установка соединения с другим коннектором
    public void SetConnection(LineRenderer connection, int position, UtilityScriptForConnectorFromTechArtist partner)
    {
        _connections.Add((connection, position, partner));
        connection.SetPosition(position,transform.position);
    }

    //Перестройка всех установленных соединений
    public void RebuildConnections()
    {
        foreach (var connection in _connections)
        {
            connection.connection.SetPosition(connection.position, transform.position);
        }
    }

    public void Delete()
    {
        foreach(var connection in _connections)
        {
            connection.partner.RemoveFromConnections(this);
            Destroy(connection.connection.gameObject);
        }
    }

    private void RemoveFromConnections(UtilityScriptForConnectorFromTechArtist connector)
    {
        _connections.Remove(_connections.FirstOrDefault(x => x.partner == connector));
    }

    //Проверка наличия соединения между коннекторами
    public bool IsConnectedTo(UtilityScriptForConnectorFromTechArtist connector)
    {
        return _connections.Select(x=>x.partner).Contains(connector);
    }
}
