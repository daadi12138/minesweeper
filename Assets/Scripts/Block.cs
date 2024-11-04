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
    
    public void AddMine(GameObject block, GameObject neighbor)
    {
        SetTNumbers(block, neighbor);
    }
    
    private void SetTNumbers(GameObject block, GameObject neighbor)
    {
        Dictionary<string, int> mineCountsByPlane = new Dictionary<string, int>
        {
            { "X", Convert.ToInt32(_front.text) },
            { "Y", Convert.ToInt32(_left.text) },
            { "Z", Convert.ToInt32(_top.text) }
        };

        Vector3 minePosition = neighbor.transform.position;
        Vector3 blockPosition = block.transform.position;

        if (Mathf.Abs(minePosition.x - blockPosition.x) < 0.01f) // 同Y-Z平面
        {
            mineCountsByPlane["Y"]++;
            
            _left.text = mineCountsByPlane["Y"].ToString();
            _right.text = mineCountsByPlane["Y"].ToString();
        }
        if (Mathf.Abs(minePosition.y - blockPosition.y) < 0.01f) // 同X-Z平面
        {
            mineCountsByPlane["Z"]++;
        
            _top.text = mineCountsByPlane["Z"].ToString();
            _bottom.text = mineCountsByPlane["Z"].ToString();
        }
        if (Mathf.Abs(minePosition.z - blockPosition.z) < 0.01f) // 同X-Y平面
        {
            mineCountsByPlane["X"]++;
            
            _front.text = mineCountsByPlane["X"].ToString();
            _back.text = mineCountsByPlane["X"].ToString();
        }
    }
}