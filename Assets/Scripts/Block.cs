using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Block : MonoBehaviour
{
    public TMP_Text _front;
    public TMP_Text _back;
    public TMP_Text _left;
    public TMP_Text _right;
    public TMP_Text _top;
    public TMP_Text _bottom;
    
    private GridManager _gridManager;
    private HashSet<GameObject> _mines = new();

    private void Start()
    {
        _front.text = "0";
        _back.text = "0";
        _left.text = "0";
        _right.text = "0";
        _top.text = "0";
        _bottom.text = "0";
    }

    public void Initialize(GridManager manager)
    {
        _gridManager = manager;
    }

    private void OnMouseDown()
    {
        _gridManager.OnBlockClicked(gameObject);
    }
    
    public void AddMine(GameObject mine)
    {
        _mines.Add(mine);
        // CalculateMineCounts();
    }
    
    private void CalculateMineCounts()
    {
        Dictionary<string, int> mineCountsByPlane = new Dictionary<string, int>
        {
            { "X", 0 },
            { "Y", 0 },
            { "Z", 0 }
        };

        foreach (var mine in _mines)
        {
            Vector3 minePosition = mine.transform.position;
            Vector3 blockPosition = transform.position;

            if (Mathf.Abs(minePosition.x - blockPosition.x) < 0.01f) // 同Y-Z平面
            {
                mineCountsByPlane["Y"]++;
            }
            if (Mathf.Abs(minePosition.y - blockPosition.y) < 0.01f) // 同X-Z平面
            {
                mineCountsByPlane["Z"]++;
            }
            if (Mathf.Abs(minePosition.z - blockPosition.z) < 0.01f) // 同X-Y平面
            {
                mineCountsByPlane["X"]++;
            }
        }
        
        // _front.text = mineCountsByPlane["X"].ToString();
        // _back.text = mineCountsByPlane["X"].ToString();
        // _left.text = mineCountsByPlane["Y"].ToString();
        // _right.text = mineCountsByPlane["Y"].ToString();
        // _top.text = mineCountsByPlane["Z"].ToString();
        // _bottom.text = mineCountsByPlane["Z"].ToString();
    }
}