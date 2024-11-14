using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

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
    public GameObject explosionPrefab; // 爆炸效果预制体
    public RawImage gameOverImage; // 游戏结束提示
    
    [Range(0.1f, 0.5f)] // 设置比例范围，比如 10% 到 50%
    public float mineRatio = 0.2f; 

    private List<GameObject> _blocks = new(); // 存储所有方块
    private Dictionary<GameObject, List<GameObject>> _neighborsCache = new(); // 缓存邻居方块
    private Dictionary<GameObject, int> _mineCounts = new(); // 相邻地雷数量
    private bool _isGameOver;

    private void Start()
    {
        GenerateGrid();
        PlaceMines(mineCount);
        CalculateAdjacentMines();
        gameOverImage.gameObject.SetActive(false);
    }
    
    public void GenerateNewGrid(int width, int height, int depth)
    {
        // 清除现有方块
        foreach (var block in _blocks)
        {
            Destroy(block);
        }
        _blocks.Clear();

        // 设置新的网格尺寸
        gridWidth = width;
        gridHeight = height;
        gridDepth = depth;

        // 重新生成网格
        GenerateGrid();
        
        mineCount = Mathf.Max(1, Mathf.FloorToInt(_blocks.Count * mineRatio));
        PlaceMines(mineCount);
        CalculateAdjacentMines();
        
        gameOverImage.gameObject.SetActive(false);
        _isGameOver = false;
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
        
        foreach (var block in _blocks)
        {
            _neighborsCache[block] = CalculateNeighbors(block);
        }
    }

    // 设置方块的随机颜色和透明效果
    private void SetBlockColor(GameObject block)
    {
        var blockRenderer = block.GetComponent<MeshRenderer>();
        if (blockRenderer != null)
        {
            // blockRenderer.material = blockMaterial;
            
            // 生成随机颜色
            Color randomColor = new Color(Random.value, Random.value, Random.value, 0.5f); // 半透明
            blockRenderer.material.color = randomColor;

            // 设置透明材质的渲染模式
            blockRenderer.material.SetFloat(Mode, 3); // 设置为透明模式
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
    private void PlaceMines(int mineCount)
    {
        int mineCounter = 0;
        while (mineCounter < mineCount)
        {
            int randomIndex = Random.Range(0, _blocks.Count);
            GameObject mineBlock = _blocks[randomIndex];
            if (mineBlock.CompareTag("Mine")) continue;
            
            mineBlock.tag = "Mine";
            // mineBlock.GetComponent<MeshRenderer>().material.color = Color.black;
            mineCounter++;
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
                foreach (var neighbor in _neighborsCache[block])
                    if (neighbor.CompareTag("Mine"))
                        count++;
                _mineCounts[block] = count;
            }
    }
    
    // 计算并返回指定方块的邻居
    private List<GameObject> CalculateNeighbors(GameObject block)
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
            // ExplodeAllMines();
            _isGameOver = true;
            ClearGrid(); // 清除方块
            ShowGameOverUI(); // 显示 Game Over UI
            Debug.Log("Game Over");
        }
        else
        {
            RevealBlock(block);
        }
    }

    // 使用队列实现广度优先搜索来展开空白方块
    private IEnumerator RevealBlockBfs(GameObject startBlock)
    {
        var queue = new Queue<GameObject>();
        queue.Enqueue(startBlock);

        while (queue.Count > 0)
        {
            var block = queue.Dequeue();
        
            // 检查方块是否有效
            if (block == null || !block.activeSelf) continue; 

            var adjacentMines = _mineCounts[block];
            if (adjacentMines > 0)
            {
                block.SetActive(false);
                continue;
            }

            // 渐变隐藏
            var component = block.GetComponent<MeshRenderer>();
            if (component == null) continue; // 确保组件存在
            var material = component.material;
            var startColor = material.color;

            for (float alpha = 1f; alpha > 0; alpha -= 0.1f)
            {
                material.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return new WaitForSeconds(0.05f);
            }

            // 检查方块是否仍然有效
            if (block != null) 
            {
                block.SetActive(false);
            }

            foreach (var neighbor in _neighborsCache[block])
            {
                // 确保邻居方块有效且未被隐藏
                if (neighbor != null && neighbor.activeSelf && _mineCounts[neighbor] == 0)
                    queue.Enqueue(neighbor);
            }
        }
    }

    private void RevealBlock(GameObject block)
    {
        StartCoroutine(RevealBlockBfs(block));
    }
    
    // 清除所有方块
    private void ClearGrid()
    {
        foreach (var block in _blocks)
        {
            Destroy(block); // 销毁方块
        }
        _blocks.Clear(); // 清空方块列表
    }

    // 显示 Game Over UI
    private void ShowGameOverUI()
    {
        gameOverImage.gameObject.SetActive(true); 
    }

    // 显示所有地雷并游戏结束
    private void ExplodeAllMines()
    {
        foreach (var block in _blocks)
            if (block.CompareTag("Mine"))
                ExplodeBlock(block);
    }

    // 设置地雷爆炸效果
    private void ExplodeBlock(GameObject block)
    {
        var explosion = Instantiate(explosionPrefab, block.transform.position, Quaternion.identity);
        Destroy(explosion, 2.0f); // 2秒后销毁爆炸效果
        block.SetActive(false); // 隐藏被引爆的方块
    }
}