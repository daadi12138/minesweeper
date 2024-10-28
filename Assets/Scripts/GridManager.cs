using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GridManager : MonoBehaviour
{
    private static readonly int Mode = Shader.PropertyToID("_Mode");
    private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
    private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");

    public GameObject blockPrefab; // 方块的预制体
    public int gridWidth = 5; // 网格的宽度
    public int gridHeight = 5; // 网格的高度
    public int gridDepth = 5; // 网格的深度
    public float blockSpacing = 1.1f; // 方块之间的间隔
    public int mineCount = 10; // 地雷数量

    private readonly List<GameObject> _blocks = new(); // 存储所有方块
    private readonly Dictionary<GameObject, int> _mineCounts = new(); // 相邻地雷数量
    private bool _isGameOver;

    private void Start()
    {
        GenerateGrid();
        PlaceMines();
        CalculateAdjacentMines();
    }

    // 生成三维方块网格
    private void GenerateGrid()
    {
        var centerOffset = new Vector3((gridWidth - 1) * blockSpacing / 2f, (gridHeight - 1) * blockSpacing / 2f,
            (gridDepth - 1) * blockSpacing / 2f);

        for (var x = 0; x < gridWidth; x++)
        for (var y = 0; y < gridHeight; y++)
        for (var z = 0; z < gridDepth; z++)
        {
            var blockPosition = new Vector3(
                x * blockSpacing - centerOffset.x,
                y * blockSpacing - centerOffset.y,
                z * blockSpacing - centerOffset.z
            );

            var block = Instantiate(blockPrefab, blockPosition, Quaternion.identity);
            block.name = $"Block_{x}_{y}_{z}";
            SetBlockColor(block);

            block.transform.parent = transform;
            _blocks.Add(block);

            // 添加点击事件
            block.AddComponent<BoxCollider>();
            block.AddComponent<Block>().Initialize(this);
        }
    }

    // 设置方块的随机颜色和透明效果
    private void SetBlockColor(GameObject block)
    {
        var blockRenderer = block.GetComponent<Renderer>();
        if (blockRenderer != null)
        {
            var randomColor = new Color(Random.value, Random.value, Random.value, 0.5f); // 半透明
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

    // 随机放置地雷
    private void PlaceMines()
    {
        for (var i = 0; i < mineCount; i++)
        {
            var randomIndex = Random.Range(0, _blocks.Count);
            var mineBlock = _blocks[randomIndex];
            mineBlock.tag = "Mine";
            mineBlock.GetComponent<Renderer>().material.color = Color.red;
        }
    }

    // 计算每个方块的相邻地雷数量
    private void CalculateAdjacentMines()
    {
        foreach (var block in _blocks)
            if (block.CompareTag("Mine"))
            {
                _mineCounts[block] = -1; // 地雷标记为-1
            }
            else
            {
                var count = 0;
                foreach (var neighbor in GetNeighbors(block))
                    if (neighbor.CompareTag("Mine"))
                        count++;
                _mineCounts[block] = count;
            }
    }

    // 获取指定方块的相邻方块
    private List<GameObject> GetNeighbors(GameObject block)
    {
        var neighbors = new List<GameObject>();
        var pos = block.transform.position;

        foreach (var other in _blocks)
            if (other != block && Vector3.Distance(pos, other.transform.position) < blockSpacing * 1.5f)
                neighbors.Add(other);
        return neighbors;
    }

    // 响应点击事件
    public void OnBlockClicked(GameObject block)
    {
        if (_isGameOver) return;

        if (block.CompareTag("Mine"))
        {
            ExplodeAllMines();
            Debug.Log("Game Over");
        }
        else
        {
            var adjacentMines = _mineCounts[block];
            block.SetActive(false); // 移除方块
        }
    }

    // 显示所有地雷并游戏结束
    private void ExplodeAllMines()
    {
        foreach (var block in _blocks)
            if (block.CompareTag("Mine"))
                ExplodeBlock(block);
        _isGameOver = true;
    }

    // 设置地雷爆炸效果
    private void ExplodeBlock(GameObject block)
    {
        block.GetComponent<Renderer>().material.color = Color.black; // 可替换为爆炸效果
    }
}