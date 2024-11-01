using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public GameObject prefab; // 方块预制体
    public int poolSize = 100; // 对象池大小
    public float blockSpacing = 1.1f; // 方块间隔

    private Queue<GameObject> _pool = new Queue<GameObject>();
    private Dictionary<GameObject, List<GameObject>> _neighborsCache = new Dictionary<GameObject, List<GameObject>>();
    private Dictionary<GameObject, int> _mineCounts = new Dictionary<GameObject, int>(); // 相邻地雷数量

    private void Start()
    {
        // 初始化对象池
        for (int i = 0; i < poolSize; i++)
        {
            var obj = Instantiate(prefab);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }

    // 获取对象
    public GameObject GetObject(Vector3 position)
    {
        GameObject obj;
        if (_pool.Count > 0)
        {
            obj = _pool.Dequeue();
        }
        else
        {
            obj = Instantiate(prefab);
        }
        obj.SetActive(true);
        obj.transform.position = position;
        return obj;
    }

    // 归还对象并清除相邻缓存
    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        _neighborsCache.Remove(obj); // 清除相邻缓存
        _mineCounts.Remove(obj); // 清除相邻地雷数量
        _pool.Enqueue(obj);
    }

    // 计算并缓存所有方块的相邻方块
    public void CacheNeighbors(List<GameObject> blocks)
    {
        _neighborsCache.Clear();
        foreach (var block in blocks)
        {
            _neighborsCache[block] = CalculateNeighbors(block, blocks);
        }
    }

    // 获取指定方块的相邻方块
    public List<GameObject> GetNeighbors(GameObject block)
    {
        return _neighborsCache.ContainsKey(block) ? _neighborsCache[block] : new List<GameObject>();
    }

    // 计算各个平面上相邻地雷数量
    public Dictionary<string, int> CalculateMineCounts(GameObject obj)
    {
        List<GameObject> blocks = GetNeighbors(obj);
    
        Dictionary<string, int> mineCountsByPlane = new Dictionary<string, int>
        {
            { "X", 0 },
            { "Y", 0 },
            { "Z", 0 }
        };

        HashSet<GameObject> countedMines = new HashSet<GameObject>();

        foreach (var block in blocks)
        {
            if (block.CompareTag("Mine"))
            {
                continue;
            }

            var neighbors = GetNeighbors(block);
            foreach (var neighbor in neighbors)
            {
                if (neighbor.CompareTag("Mine") && !countedMines.Contains(neighbor))
                {
                    // 根据 neighbor 的位置决定它属于哪个平面
                    Vector3 neighborPosition = neighbor.transform.position;
                    Vector3 blockPosition = block.transform.position;

                    if (Mathf.Abs(neighborPosition.x - blockPosition.x) < 0.01f) // 同Y-Z平面
                    {
                        mineCountsByPlane["Y"]++;
                    }
                    if (Mathf.Abs(neighborPosition.y - blockPosition.y) < 0.01f) // 同X-Z平面
                    {
                        mineCountsByPlane["Z"]++;
                    }
                    if (Mathf.Abs(neighborPosition.z - blockPosition.z) < 0.01f) // 同X-Y平面
                    {
                        mineCountsByPlane["X"]++;
                    }

                    countedMines.Add(neighbor);
                }
            }
        }
        return mineCountsByPlane;
    }


    // 获取指定方块的相邻地雷数量
    public int GetMineCount(GameObject block)
    {
        return _mineCounts.ContainsKey(block) ? _mineCounts[block] : 0;
    }

    // 计算方块的相邻方块，仅获取在三个平面（X-Y、X-Z、Y-Z）上的邻居
    private List<GameObject> CalculateNeighbors(GameObject block, List<GameObject> blocks)
    {
        var neighbors = new List<GameObject>();
        Vector3 pos = block.transform.position;
        var maxSpacing = blockSpacing;

        foreach (var other in blocks)
        {
            if (other == block) continue; // 忽略自己

            Vector3 otherPos = other.transform.position;

            // 判断在同一 X-Y 平面上的邻居
            if (Mathf.Abs(otherPos.z - pos.z) < 0.01f &&
                Vector3.Distance(new Vector3(pos.x, pos.y, 0), new Vector3(otherPos.x, otherPos.y, 0)) <= maxSpacing)
            {
                neighbors.Add(other);
                continue;
            }

            // 判断在同一 X-Z 平面上的邻居
            if (Mathf.Abs(otherPos.y - pos.y) < 0.01f &&
                Vector3.Distance(new Vector3(pos.x, 0, pos.z), new Vector3(otherPos.x, 0, otherPos.z)) <= maxSpacing)
            {
                neighbors.Add(other);
                continue;
            }

            // 判断在同一 Y-Z 平面上的邻居
            if (Mathf.Abs(otherPos.x - pos.x) < 0.01f &&
                Vector3.Distance(new Vector3(0, pos.y, pos.z), new Vector3(0, otherPos.y, otherPos.z)) <= maxSpacing)
            {
                neighbors.Add(other);
            }
        }
        return neighbors;
    }
}
