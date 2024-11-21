using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public GameObject prefab; // 方块预制体
    public int poolSize = 100; // 对象池大小
    public float blockSpacing = 1.1f; // 方块间隔

    private Queue<GameObject> _pool = new Queue<GameObject>();
    private Dictionary<GameObject, List<GameObject>> _neighborsCache = new Dictionary<GameObject, List<GameObject>>();

    private void Start()
    {
        // 初始化对象池
        for (int i = 0; i < poolSize; i++)
        {
            var obj = Instantiate(prefab, transform, true);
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
        Block block = obj.GetComponent<Block>();
        if (block != null)
        {
            block.ResetState();
        }
        
        obj.SetActive(false);
        obj.transform.parent = transform;
        _neighborsCache.Remove(obj); // 清除相邻缓存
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

    // 计算方块的相邻方块，仅获取在三个平面（X-Y、X-Z、Y-Z）上的邻居
    private List<GameObject> CalculateNeighbors(GameObject block, List<GameObject> blocks)
    {
        var neighbors = new List<GameObject>();
        Vector3 pos = block.transform.position;
        float faceDiagonal = Mathf.Sqrt(2) * blockSpacing;
        float spaceDiagonal = Mathf.Sqrt(3) * blockSpacing;

        foreach (var other in blocks)
        {
            if (other == block || !other.activeSelf) continue; 

            Vector3 otherPos = other.transform.position;

            // 计算在 X、Y、Z 轴方向上的距离差
            float dx = Mathf.Abs(otherPos.x - pos.x);
            float dy = Mathf.Abs(otherPos.y - pos.y);
            float dz = Mathf.Abs(otherPos.z - pos.z);

            // 判断是否在相邻位置
            bool isNeighbor = 
                (dx <= blockSpacing && dy < 0.01f && dz < 0.01f) ||  // X方向邻居
                (dy <= blockSpacing && dx < 0.01f && dz < 0.01f) ||  // Y方向邻居
                (dz <= blockSpacing && dx < 0.01f && dy < 0.01f) ||  // Z方向邻居
                (dx <= faceDiagonal && dy <= faceDiagonal && dz < 0.01f) ||  // XY平面邻居
                (dx <= faceDiagonal && dz <= faceDiagonal && dy < 0.01f) ||  // XZ平面邻居
                (dy <= faceDiagonal && dz <= faceDiagonal && dx < 0.01f) ||  // YZ平面邻居
                (dx <= spaceDiagonal && dy <= spaceDiagonal && dz <= spaceDiagonal);  // XYZ 角邻居

            if (isNeighbor)
            {
                neighbors.Add(other);
            }
        }
        return neighbors;
    }
}
