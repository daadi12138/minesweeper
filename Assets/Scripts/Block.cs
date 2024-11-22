using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Block : MonoBehaviour
{
    public TMP_Text front;
    public TMP_Text back;
    public TMP_Text left;
    public TMP_Text right;
    public TMP_Text top;
    public TMP_Text bottom;
    
    private GridManager _gridManager;
    private readonly HashSet<GameObject> _processedMines = new HashSet<GameObject>();
    private Vector3 _initialScale;
    private readonly Dictionary<string, int> _mineCountsByPlane = new Dictionary<string, int>
    {
        { "X", 0 },
        { "Y", 0 },
        { "Z", 0 }
    };
    
    public Dictionary<string, int> MineCountsByPlane
    {
        get { return _mineCountsByPlane; }
    }
    
    private void Awake()
    {
        _initialScale = transform.localScale;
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
        if (_processedMines.Contains(neighbor))
            return;

        _processedMines.Add(neighbor);

        Vector3 minePosition = neighbor.transform.position;
        Vector3 blockPosition = block.transform.position;

        // 根据平面更新地雷计数
        if (Mathf.Abs(minePosition.x - blockPosition.x) < 0.01f) // 同Y-Z平面
        {
            _mineCountsByPlane["Y"]++;
            UpdateTextOnPlane("Y");
        }
        if (Mathf.Abs(minePosition.y - blockPosition.y) < 0.01f) // 同X-Z平面
        {
            _mineCountsByPlane["Z"]++;
            UpdateTextOnPlane("Z");
        }
        if (Mathf.Abs(minePosition.z - blockPosition.z) < 0.01f) // 同X-Y平面
        {
            _mineCountsByPlane["X"]++;
            UpdateTextOnPlane("X");
        }
    }

    private void UpdateTextOnPlane(string plane)
    {
        // 根据平面更新对应的文本
        if (plane == "X")
        {
            front.text = _mineCountsByPlane["X"].ToString();
            back.text = _mineCountsByPlane["X"].ToString();
            SetFontColor(plane, new[] { front, back });
        }
        else if (plane == "Y")
        {
            left.text = _mineCountsByPlane["Y"].ToString();
            right.text = _mineCountsByPlane["Y"].ToString();
            SetFontColor(plane, new[] { left, right });
        }
        else if (plane == "Z")
        {
            top.text = _mineCountsByPlane["Z"].ToString();
            bottom.text = _mineCountsByPlane["Z"].ToString();
            SetFontColor(plane, new[] { top, bottom });
        }
    }

    private void SetFontColor(String plane, TMP_Text[] texts)
    {
        if (_mineCountsByPlane[plane].ToString().Equals("1") || _mineCountsByPlane[plane].ToString().Equals("2") || _mineCountsByPlane[plane].ToString().Equals("3"))
        {
            texts[0].color = texts[1].color = Color.blue;
        }
        else if (_mineCountsByPlane[plane].ToString().Equals("4") || _mineCountsByPlane[plane].ToString().Equals("5") || _mineCountsByPlane[plane].ToString().Equals("6"))
        {
            texts[0].color = texts[1].color = Color.green;
        }
        else if (_mineCountsByPlane[plane].ToString().Equals("7") || _mineCountsByPlane[plane].ToString().Equals("8"))
        {
            texts[0].color = texts[1].color = Color.red;
        }
        else
        {
            //兜底规则
            texts[0].color = texts[1].color = Color.black;
        }
    }

    private void ResetTextValues()
    {
        front.text = "";
        back.text = "";
        left.text = "";
        right.text = "";
        top.text = "";
        bottom.text = "";
    }
    
    public void ResetState()
    {
        transform.localScale = _initialScale;

        _mineCountsByPlane["X"] = 0;
        _mineCountsByPlane["Y"] = 0;
        _mineCountsByPlane["Z"] = 0;
        gameObject.tag = "Untagged";
        
        _processedMines.Clear();

        ResetTextValues();
    }
}