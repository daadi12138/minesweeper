using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DG.Tweening;
using Enum;
using Event;
using Manager;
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

    [Header("长按标记相关")] public GameObject[] blockMarkeds;
    private static readonly int Mode = Shader.PropertyToID("_Mode");
    private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
    private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");
    private static readonly string AlphatestOn = "_ALPHATEST_ON";
    private static readonly string AlphablendOn = "_ALPHABLEND_ON";
    private static readonly string AlphapremultiplyOn = "_ALPHAPREMULTIPLY_ON";

    private readonly HashSet<GameObject> _processedMines = new();
    private Vector3 _initialScale;
    public bool isMarked;

    private readonly string _pattern = @"Block_(\d+)_(\d+)_(\d+)";

    public Dictionary<string, int> MineCountsByPlane { get; } = new()
    {
        { "X", 0 },
        { "Y", 0 },
        { "Z", 0 }
    };

    private void Start()
    {
        EventDispatcher.instance.Regist(InteractionEvents.OnSingleTap, OnBlockSelected);
        EventDispatcher.instance.Regist(InteractionEvents.OnLongPressTriggered, HandleLongPress);
        EventDispatcher.instance.Regist(InteractionEvents.OnEmptySingleTap, OnClearBlockSelected);
    }

    private void OnDestroy()
    {
        EventDispatcher.instance.UnRegist(InteractionEvents.OnSingleTap, OnBlockSelected);
        EventDispatcher.instance.UnRegist(InteractionEvents.OnLongPressTriggered, HandleLongPress);
        EventDispatcher.instance.UnRegist(InteractionEvents.OnEmptySingleTap, OnClearBlockSelected);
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

    public void AddMine(GameObject block, GameObject neighbor)
    {
        SetTNumbers(block, neighbor);
    }

    private void SetTNumbers(GameObject block, GameObject neighbor)
    {
        if (_processedMines.Contains(neighbor))
            return;

        _processedMines.Add(neighbor);

        var minePosition = neighbor.transform.position;
        var blockPosition = block.transform.position;

        // 根据平面更新地雷计数
        if (Mathf.Abs(minePosition.x - blockPosition.x) < 0.01f) // 同Y-Z平面
        {
            MineCountsByPlane["Y"]++;
            if (!isMarked) UpdateTextOnPlane("Y");
        }

        if (Mathf.Abs(minePosition.y - blockPosition.y) < 0.01f) // 同X-Z平面
        {
            MineCountsByPlane["Z"]++;
            if (!isMarked) UpdateTextOnPlane("Z");
        }

        if (Mathf.Abs(minePosition.z - blockPosition.z) < 0.01f) // 同X-Y平面
        {
            MineCountsByPlane["X"]++;
            if (!isMarked) UpdateTextOnPlane("X");
        }
    }

    private void UpdateTextOnPlane(string plane)
    {
        // 根据平面更新对应的文本
        if (plane == "X")
        {
            if (MineCountsByPlane["X"].ToString().Equals("0")) return;
            front.text = MineCountsByPlane["X"].ToString();
            back.text = MineCountsByPlane["X"].ToString();
            SetFontColor(plane, new[] { front, back });
        }
        else if (plane == "Y")
        {
            if (MineCountsByPlane["Y"].ToString().Equals("0")) return;
            left.text = MineCountsByPlane["Y"].ToString();
            right.text = MineCountsByPlane["Y"].ToString();
            SetFontColor(plane, new[] { left, right });
        }
        else if (plane == "Z")
        {
            if (MineCountsByPlane["Z"].ToString().Equals("0")) return;
            top.text = MineCountsByPlane["Z"].ToString();
            bottom.text = MineCountsByPlane["Z"].ToString();
            SetFontColor(plane, new[] { top, bottom });
        }
    }

    private void SetFontColor(string plane, TMP_Text[] texts)
    {
        if (MineCountsByPlane[plane].ToString().Equals("1") || MineCountsByPlane[plane].ToString().Equals("2") ||
            MineCountsByPlane[plane].ToString().Equals("3"))
            texts[0].color = texts[1].color = Color.blue;
        else if (MineCountsByPlane[plane].ToString().Equals("4") || MineCountsByPlane[plane].ToString().Equals("5") ||
                 MineCountsByPlane[plane].ToString().Equals("6"))
            texts[0].color = texts[1].color = Color.green;
        else if (MineCountsByPlane[plane].ToString().Equals("7") || MineCountsByPlane[plane].ToString().Equals("8"))
            texts[0].color = texts[1].color = Color.red;
        else
            //兜底规则
            texts[0].color = texts[1].color = Color.black;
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

        MineCountsByPlane["X"] = 0;
        MineCountsByPlane["Y"] = 0;
        MineCountsByPlane["Z"] = 0;
        gameObject.tag = "Untagged";

        _processedMines.Clear();

        ResetTextValues();
    }

    private void OnBlockSelected(params object[] args)
    {
        if (args[0] is GameObject block)
        {
            if (block == gameObject)
            {
                var match = Regex.Match(gameObject.name, _pattern);
                if (match.Success)
                {
                    var x = Convert.ToInt32(match.Groups[1].Value);
                    var y = Convert.ToInt32(match.Groups[2].Value);
                    var z = Convert.ToInt32(match.Groups[3].Value);

                    SoundManager.Instance.PlaySoundByGroup(SoundGroupEnum.ClickSounds.ToString(), (x + y + z) % 7);
                }
            }

            // 判断是否在点击方块的 x, y, z 平面上
            var clickedPosition = block.transform.position;
            if (Mathf.Abs(clickedPosition.x - transform.position.x) < 0.01f ||
                Mathf.Abs(clickedPosition.y - transform.position.y) < 0.01f ||
                Mathf.Abs(clickedPosition.z - transform.position.z) < 0.01f)
                SetTransparency(0.8f, false);
            else
                SetTransparency(0.3f, true);
        }
        else
        {
            Debug.LogError("OnBlockClicked 参数类型错误：" + args[0]?.GetType());
        }
    }

    private void OnClearBlockSelected(params object[] args)
    {
        SetTransparency(0.8f, false);
    }

    private void SetTransparency(float alpha, bool isHide)
    {
        var blockRenderer = GetComponent<MeshRenderer>();
        var color = blockRenderer.material.color;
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

        if (!isMarked) GetComponent<MeshCollider>().enabled = !isHide;
    }

    private void HandleLongPress(params object[] args)
    {
        UpdateTextOnPlane("X");
        UpdateTextOnPlane("Y");
        UpdateTextOnPlane("Z");

        if (args[0] is GameObject block)
            if (block == gameObject)
            {
                SoundManager.Instance.PlaySound("lock");
                isMarked = !isMarked;
                SetMark(gameObject);
            }
    }

    private void SetMark(GameObject block)
    {
        for (var i = 0; i < blockMarkeds.Length; i++)
        {
            var component = block.GetComponent<Block>();
            var blockMarked = component.blockMarkeds[i];
            if (blockMarked != null)
            {
                blockMarked.SetActive(isMarked);
                // 触发动画
                block.transform.DOShakeRotation(0.5f)
                    .SetEase(Ease.InSine)
                    .OnComplete(() =>
                    {
                        block.transform.rotation = Quaternion.Euler(Vector3.zero);
                        blockMarked.transform.DOScale(0.15f, 0.3f).SetEase(Ease.OutBack);
                    });
            }
        }
    }
}