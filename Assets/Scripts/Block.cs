using System;
using System.Collections.Generic;
using Event;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Block : MonoBehaviour
{
    public TMP_Text front;
    public TMP_Text back;
    public TMP_Text left;
    public TMP_Text right;
    public TMP_Text top;
    public TMP_Text bottom;
    
    private static readonly int Mode = Shader.PropertyToID("_Mode");
    private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
    private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");
    private static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");
    private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");
    private static readonly string AlphatestOn = "_ALPHATEST_ON";
    private static readonly string AlphablendOn = "_ALPHABLEND_ON";
    private static readonly string AlphapremultiplyOn = "_ALPHAPREMULTIPLY_ON";
    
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

    private void Start()
    {
        EventDispatcher.instance.Regist("OnBlockClicked", OnBlockClicked);
        EventDispatcher.instance.Regist("OnReset", OnReset);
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

    private void OnDestroy()
    {
        EventDispatcher.instance.UnRegist("OnBlockClicked", OnBlockClicked);
        EventDispatcher.instance.UnRegist("OnReset", OnReset);
    }

    public void Initialize(GridManager manager)
    {
        _gridManager = manager;
    }

    private void OnMouseDown()
    {
        EventDispatcher.instance.DispatcherEvent("OnBlockClicked", this);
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
    
    private void OnBlockClicked(params object[] args)
    {
        if (args[0] is Block block)
        {
            if (block == this) return;
            // 判断是否在点击方块的 x, y, z 平面上
            var clickedPosition = block.transform.position;
            if (Mathf.Abs(clickedPosition.x - transform.position.x) < 0.01f || 
                Mathf.Abs(clickedPosition.y - transform.position.y) < 0.01f || 
                Mathf.Abs(clickedPosition.z - transform.position.z) < 0.01f)
            {
                SetTransparency(0.8f, false);
            }
            else
            {
                SetTransparency(0.1f, true);
            }
        }
        else
        {
            Debug.LogError("OnBlockClicked 参数类型错误：" + args[0]?.GetType());
        }
    }

    private void OnReset(object eventData)
    {
        SetTransparency(0.8f, false);
    }
    
    private void SetTransparency(float alpha, Boolean isHide)
    {
        var blockRenderer = GetComponent<MeshRenderer>();
        Color color = blockRenderer.material.color;
        color.a = alpha;
        blockRenderer.material.color = color;

        // 设置材质的渲染模式为透明
        blockRenderer.material.SetFloat(Mode, 3);
        blockRenderer.material.SetInt(SrcBlend, (int)BlendMode.SrcAlpha);
        blockRenderer.material.SetInt(DstBlend, (int)BlendMode.OneMinusSrcAlpha);
        blockRenderer.material.SetInt(ZWrite, 0);
        blockRenderer.material.DisableKeyword(AlphatestOn);
        blockRenderer.material.EnableKeyword(AlphablendOn);
        blockRenderer.material.DisableKeyword(AlphapremultiplyOn);
        blockRenderer.material.renderQueue = 3000;

        GetComponent<BoxCollider>().enabled = !isHide;
    }
}