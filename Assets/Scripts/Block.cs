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
    private HashSet<GameObject> processedMines = new HashSet<GameObject>();
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;
    private Dictionary<string, int> mineCountsByPlane = new Dictionary<string, int>
    {
        { "X", 0 },
        { "Y", 0 },
        { "Z", 0 }
    };
    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;
        ResetTextValues();
    }

    private void OnEnable()
    {
        ResetState();
    }

    private void OnDisable()
    {
        ResetState();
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
        if (processedMines.Contains(neighbor))
            return;

        processedMines.Add(neighbor);

        Vector3 minePosition = neighbor.transform.position;
        Vector3 blockPosition = block.transform.position;

        // 根据平面更新地雷计数
        if (Mathf.Abs(minePosition.x - blockPosition.x) < 0.01f) // 同Y-Z平面
        {
            mineCountsByPlane["Y"]++;
            UpdateTextOnPlane("Y");
        }
        if (Mathf.Abs(minePosition.y - blockPosition.y) < 0.01f) // 同X-Z平面
        {
            mineCountsByPlane["Z"]++;
            UpdateTextOnPlane("Z");
        }
        if (Mathf.Abs(minePosition.z - blockPosition.z) < 0.01f) // 同X-Y平面
        {
            mineCountsByPlane["X"]++;
            UpdateTextOnPlane("X");
        }
    }

    private void UpdateTextOnPlane(string plane)
    {
        // 根据平面更新对应的文本
        if (plane == "X")
        {
            _front.text = mineCountsByPlane["X"].ToString();
            _back.text = mineCountsByPlane["X"].ToString();
        }
        else if (plane == "Y")
        {
            _left.text = mineCountsByPlane["Y"].ToString();
            _right.text = mineCountsByPlane["Y"].ToString();
        }
        else if (plane == "Z")
        {
            _top.text = mineCountsByPlane["Z"].ToString();
            _bottom.text = mineCountsByPlane["Z"].ToString();
        }
    }
    
    private void ResetTextValues()
    {
        _front.text = "";
        _back.text = "";
        _left.text = "";
        _right.text = "";
        _top.text = "";
        _bottom.text = "";
    }
    
    public void ResetState()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        transform.localScale = initialScale;

        mineCountsByPlane["X"] = 0;
        mineCountsByPlane["Y"] = 0;
        mineCountsByPlane["Z"] = 0;
        gameObject.tag = "Untagged";
        
        processedMines.Clear();

        ResetTextValues();
    }
}