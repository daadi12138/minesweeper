using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GridManager : MonoBehaviour
{
    private static readonly int Mode = Shader.PropertyToID("_Mode");
    private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
    private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");

    public GameObject blockPrefab;     // 方块的预制体
    public int gridWidth = 5;          // 网格的宽度
    public int gridHeight = 5;         // 网格的高度
    public int gridDepth = 5;          // 网格的深度
    public float blockSpacing = 1.1f;  // 方块之间的间隔
    public int mineCount = 10;         // 地雷数量

    private List<GameObject> _blocks = new List<GameObject>(); // 存储所有方块
    private Dictionary<GameObject, int> _mineCounts = new Dictionary<GameObject, int>(); // 相邻地雷数量
    private bool _isGameOver = false;

    void Start()
    {
        GenerateGrid();
        PlaceMines();
        CalculateAdjacentMines();
    }

    // 生成三维方块网格
    void GenerateGrid()
    {
        Vector3 centerOffset = new Vector3((gridWidth - 1) * blockSpacing / 2f, (gridHeight - 1) * blockSpacing / 2f, (gridDepth - 1) * blockSpacing / 2f);

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                for (int z = 0; z < gridDepth; z++)
                {
                    Vector3 blockPosition = new Vector3(
                        x * blockSpacing - centerOffset.x,
                        y * blockSpacing - centerOffset.y,
                        z * blockSpacing - centerOffset.z
                    );

                    GameObject block = Instantiate(blockPrefab, blockPosition, Quaternion.identity);
                    block.name = $"Block_{x}_{y}_{z}";
                    SetBlockColor(block);

                    block.transform.parent = this.transform;
                    _blocks.Add(block);

                    // 添加点击事件
                    block.AddComponent<BoxCollider>();
                    block.AddComponent<Block>().Initialize(this);
                }
            }
        }
    }

    // 设置方块的随机颜色和透明效果
    void SetBlockColor(GameObject block)
    {
        Renderer blockRenderer = block.GetComponent<Renderer>();
        if (blockRenderer != null)
        {
            Color randomColor = new Color(Random.value, Random.value, Random.value, 0.5f); // 半透明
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
    void PlaceMines()
    {
        for (int i = 0; i < mineCount; i++)
        {
            int randomIndex = Random.Range(0, _blocks.Count);
            GameObject mineBlock = _blocks[randomIndex];
            mineBlock.tag = "Mine";
            mineBlock.GetComponent<Renderer>().material.color = Color.red;
        }
    }

    // 计算每个方块的相邻地雷数量
    void CalculateAdjacentMines()
    {
        foreach (GameObject block in _blocks)
        {
            if (block.CompareTag("Mine"))
            {
                _mineCounts[block] = -1; // 地雷标记为-1
            }
            else
            {
                int count = 0;
                foreach (GameObject neighbor in GetNeighbors(block))
                {
                    if (neighbor.CompareTag("Mine"))
                        count++;
                }
                _mineCounts[block] = count;
            }
        }
    }

    // 获取指定方块的相邻方块
    List<GameObject> GetNeighbors(GameObject block)
    {
        List<GameObject> neighbors = new List<GameObject>();
        Vector3 pos = block.transform.position;

        foreach (GameObject other in _blocks)
        {
            if (other != block && Vector3.Distance(pos, other.transform.position) < blockSpacing * 1.5f)
                neighbors.Add(other);
        }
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
            int adjacentMines = _mineCounts[block];
            block.SetActive(false); // 移除方块

            if (adjacentMines > 0)
            {
                ShowMineCount(block.transform.position, adjacentMines);
            }
        }
    }

    // 显示所有地雷并游戏结束
    void ExplodeAllMines()
    {
        foreach (GameObject block in _blocks)
        {
            if (block.CompareTag("Mine"))
                ExplodeBlock(block);
        }
        _isGameOver = true;
    }

    // 设置地雷爆炸效果
    void ExplodeBlock(GameObject block)
    {
        block.GetComponent<Renderer>().material.color = Color.black; // 可替换为爆炸效果
    }

    // 显示相邻地雷数量
    void ShowMineCount(Vector3 position, int count)
    {
        GameObject textObj = new GameObject("MineCount");
        textObj.transform.position = position;
        TextMesh text = textObj.AddComponent<TextMesh>();
        text.text = count.ToString();
        text.fontSize = 32;
        text.color = Color.white;
    }
}