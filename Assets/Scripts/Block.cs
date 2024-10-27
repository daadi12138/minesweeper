using UnityEngine;

public class Block : MonoBehaviour
{
    private GridManager _gridManager;

    public void Initialize(GridManager manager)
    {
        _gridManager = manager;
    }

    private void OnMouseDown()
    {
        _gridManager.OnBlockClicked(gameObject);
    }
}