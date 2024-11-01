using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    private static readonly int Mode = Shader.PropertyToID("_Mode");
    private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
    private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");

    public ObjectPool objectPool; // 对象池
    public GameObject explosionPrefab; // 爆炸效果预制体
    public RawImage gameOverImage; // 游戏结束提示
    public int gridWidth = 5;
    public int gridHeight = 5;
    public int gridDepth = 5;
    public int mineCount = 10;
    public float mineRatio = 0.2f;

    private float blockSpacing = 2f;
    private readonly List<GameObject> _blocks = new(); // 存储所有方块
    private int _completedAnimations;
    private bool _isGameOver;

    private void Start()
    {
        GenerateGrid(gridWidth, gridHeight, gridDepth);
        PlaceMines();

        gameOverImage.gameObject.SetActive(false);
    }

    public void GenerateNewGrid(int width, int height, int depth)
    {
        ClearGrid();
        GenerateGrid(width, height, depth);
        PlaceMines();

        gameOverImage.gameObject.SetActive(false);
        _isGameOver = false;
    }

    private void Init(int width, int height, int depth)
    {
        blockSpacing = objectPool.blockSpacing;
        gridWidth = width;
        gridHeight = height;
        gridDepth = depth;
    }

    // 生成三维方块网格并添加动画
    private void GenerateGrid(int width, int height, int depth)
    {
        Init(width, height, depth);
        
        //方块总数
        var totalBlocks = gridWidth * gridHeight * gridDepth;
        
        for (var x = 0; x < gridWidth; x++)
        for (var y = 0; y < gridHeight; y++)
        for (var z = 0; z < gridDepth; z++)
        {
            //随机生成实例化偏移量
            var centerOffset = new Vector3((gridWidth - 1) * blockSpacing / 2f, (gridHeight - 1) * blockSpacing / 2f, (gridDepth - 1) * blockSpacing / 2f);
            var finalPosition = new Vector3(x * blockSpacing - centerOffset.x, y * blockSpacing - centerOffset.y, z * blockSpacing - centerOffset.z);

            var randomOffset = new Vector3(Random.Range(-100f, 100f), Random.Range(50f, 150f), Random.Range(-100f, 100f));
            var block = objectPool.GetObject(finalPosition + randomOffset); // 从对象池获取方块

            var randomDelay = Random.Range(0f, 0.5f);
            block.transform.DOMove(finalPosition, 2f).SetEase(Ease.InOutBounce).SetDelay(randomDelay).OnComplete(() => OnBlockAnimationComplete(block, totalBlocks)); ;

            block.name = $"Block_{x}_{y}_{z}";
            SetBlockColor(block);

            block.transform.parent = transform;
            _blocks.Add(block);

            block.AddComponent<BoxCollider>();
            block.AddComponent<Block>().Initialize(this);
        }
    }
    
    private void OnBlockAnimationComplete(GameObject block, int totalBlocks)
    {
        _completedAnimations++;

        // 所有方块的动画完成后，计算相邻方块
        if (_completedAnimations >= totalBlocks)
        {
            objectPool.CacheNeighbors(_blocks); // 计算相邻方块
        }
    }

    private void SetBlockColor(GameObject block)
    {
        var blockRenderer = block.GetComponent<MeshRenderer>();
        if (blockRenderer != null)
        {
            var randomColor = new Color(Random.value, Random.value, Random.value, 0.5f);
            blockRenderer.material.color = randomColor;

            blockRenderer.material.SetFloat(Mode, 3);
            blockRenderer.material.SetInt(SrcBlend, (int)BlendMode.SrcAlpha);
            blockRenderer.material.SetInt(DstBlend, (int)BlendMode.OneMinusSrcAlpha);
            blockRenderer.material.SetInt(ZWrite, 0);
            blockRenderer.material.DisableKeyword("_ALPHATEST_ON");
            blockRenderer.material.EnableKeyword("_ALPHABLEND_ON");
            blockRenderer.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            blockRenderer.material.renderQueue = 3000;
        }
    }

    private void PlaceMines()
    {
        mineCount = Mathf.Max(1, Mathf.FloorToInt(_blocks.Count * mineRatio));
        for (var i = 0; i < mineCount; i++)
        {
            var randomIndex = Random.Range(0, _blocks.Count);
            var mineBlock = _blocks[randomIndex];
            mineBlock.tag = "Mine";
            mineBlock.GetComponent<MeshRenderer>().material.color = Color.black;
        }
    }

    public void OnBlockClicked(GameObject block)
    {
        if (_isGameOver) return;

        var calculateMineCounts = objectPool.CalculateMineCounts(block);
        Debug.Log($"X 平面的地雷数量: {calculateMineCounts["X"]}");
        Debug.Log($"Y 平面的地雷数量: {calculateMineCounts["Y"]}");
        Debug.Log($"Z 平面的地雷数量: {calculateMineCounts["Z"]}");

        // if (block.CompareTag("Mine"))
        // {
        //     _isGameOver = true;
        //     ClearGrid();
        //     ShowGameOverUI();
        // }
        // else
        // {
        //     RevealBlock(block);
        // }
    }

    private IEnumerator RevealBlockBfs(GameObject startBlock)
    {
        var queue = new Queue<GameObject>();
        queue.Enqueue(startBlock);

        while (queue.Count > 0)
        {
            var block = queue.Dequeue();
            if (block == null || !block.activeSelf) continue;

            var adjacentMines = objectPool.GetMineCount(block);
            if (adjacentMines > 0)
            {
                block.SetActive(false);
                continue;
            }

            var component = block.GetComponent<MeshRenderer>();
            if (component == null) continue;
            var material = component.material;
            var startColor = material.color;

            for (var alpha = 1f; alpha > 0; alpha -= 0.1f)
            {
                material.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return new WaitForSeconds(0.05f);
            }

            if (block != null) block.SetActive(false);

            foreach (var neighbor in objectPool.GetNeighbors(block))
                if (neighbor != null && neighbor.activeSelf && objectPool.GetMineCount(neighbor) == 0)
                    queue.Enqueue(neighbor);
        }
    }

    private void RevealBlock(GameObject block)
    {
        StartCoroutine(RevealBlockBfs(block));
    }

    private void ClearGrid()
    {
        foreach (var block in _blocks) objectPool.ReturnObject(block); // 将方块返回到对象池
        _completedAnimations = 0;
        _blocks.Clear();
    }

    private void ShowGameOverUI()
    {
        gameOverImage.gameObject.SetActive(true);
    }
}