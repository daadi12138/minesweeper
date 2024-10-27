using UnityEngine;

public class Block : MonoBehaviour
{
    private GridManager gridManager;

    public void Initialize(GridManager manager)
    {
        gridManager = manager;
    }

    private void OnMouseDown()
    {
        gridManager.OnBlockClicked(gameObject);
    }
}