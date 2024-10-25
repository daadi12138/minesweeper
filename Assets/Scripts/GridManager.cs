using UnityEngine;

public class GridManager : MonoBehaviour
{
    public GameObject blockPrefab;  // 方块的预制体
    public int gridWidth = 5;       // 网格的宽度（X方向方块数）
    public int gridHeight = 5;      // 网格的高度（Y方向方块数）
    public int gridDepth = 5;       // 网格的深度（Z方向方块数）
    public float blockSpacing = 1.1f; // 方块之间的间隔

    void Start()
    {
        GenerateGrid();
    }

    // 生成带随机颜色的三维方块网格
    void GenerateGrid()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                for (int z = 0; z < gridDepth; z++)
                {
                    // 计算每个方块的位置，以（0,0,0）为中心
                    Vector3 blockPosition = new Vector3(
                        (x - gridWidth / 2f) * blockSpacing,
                        (y - gridHeight / 2f) * blockSpacing,
                        (z - gridDepth / 2f) * blockSpacing
                    );

                    // 生成方块实例
                    GameObject block = Instantiate(blockPrefab, blockPosition, Quaternion.identity);

                    // 为每个方块命名
                    block.name = $"Block_{x}_{y}_{z}";

                    // 设置随机颜色和半透明效果
                    Renderer blockRenderer = block.GetComponent<Renderer>();
                    if (blockRenderer != null)
                    {
                        // 生成随机颜色
                        Color randomColor = new Color(Random.value, Random.value, Random.value, 0.5f); // 半透明
                        blockRenderer.material.color = randomColor;

                        // 设置透明材质的渲染模式
                        blockRenderer.material.SetFloat("_Mode", 3); // 设置为透明模式
                        blockRenderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                        blockRenderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                        blockRenderer.material.SetInt("_ZWrite", 0);
                        blockRenderer.material.DisableKeyword("_ALPHATEST_ON");
                        blockRenderer.material.EnableKeyword("_ALPHABLEND_ON");
                        blockRenderer.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                        blockRenderer.material.renderQueue = 3000;
                    }

                    // 将生成的方块设为当前对象的子对象
                    block.transform.parent = this.transform;
                }
            }
        }
    }
}
