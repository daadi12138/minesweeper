using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Enum;
using Event;
using UnityEngine;
using static UnityEngine.Rendering.BlendMode;
using Random = UnityEngine.Random;

namespace Manager
{
    public class GridManager : MonoBehaviour
    {
        private static readonly int Mode = Shader.PropertyToID("_Mode");
        private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
        private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
        private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");
        private static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");
        private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");
        private static readonly string AlphatestOn = "_ALPHATEST_ON";
        private static readonly string AlphablendOn = "_ALPHABLEND_ON";
        private static readonly string AlphapremultiplyOn = "_ALPHAPREMULTIPLY_ON";

        public ObjectPool objectPool;
        public int gridWidth = 5;
        public int gridHeight = 5;
        public int gridDepth = 5;
        public Material highlightMaterial;

        public GameObject plane;

        private float _blockSpacing = 2f;
        private readonly List<GameObject> _blocks = new();
        private readonly HashSet<GameObject> _clearBlocks = new();
        private int _completedAnimations;
        private int _completedExplosiveAnimations;
        private int _mineCounter;
        private int _totalBlocks;
        private GameObject _selectedBlock;
        private bool _isGameOver = true;

        private Material _originalMaterial;

        private void Start()
        {
            EventDispatcher.instance.Regist(InteractionEvents.OnSingleTap, OnBlockClicked);
            EventDispatcher.instance.Regist(InteractionEvents.OnEmptySingleTap, OnClearBlockSelected);
        }

        private void Update()
        {
            if (_totalBlocks - _clearBlocks.Count <= _mineCounter && !_isGameOver)
                TriggerExplosiveAnimation(_isGameOver);
        }

        private void OnDestroy()
        {
            EventDispatcher.instance.UnRegist(InteractionEvents.OnSingleTap, OnBlockClicked);
            EventDispatcher.instance.UnRegist(InteractionEvents.OnEmptySingleTap, OnClearBlockSelected);
        }

        public void GenerateNewGrid(int width, int height, int depth)
        {
            _isGameOver = false;

            ClearGrid();
            GenerateGrid(width, height, depth);
            PlaceMines();
        }

        private void Init(int width, int height, int depth)
        {
            _blockSpacing = objectPool.blockSpacing;
            gridWidth = width;
            gridHeight = height;
            gridDepth = depth;

            //方块总数
            _totalBlocks = gridWidth * gridHeight * gridDepth;
            _mineCounter = _totalBlocks * 20 / 100;
        }

        // 生成三维方块网格并添加动画
        private void GenerateGrid(int width, int height, int depth)
        {
            Init(width, height, depth);

            for (var x = 0; x < gridWidth; x++)
            for (var y = 0; y < gridHeight; y++)
            for (var z = 0; z < gridDepth; z++)
            {
                //随机生成实例化偏移量
                var centerOffset = new Vector3((gridWidth - 1) * _blockSpacing / 2f,
                    (gridHeight - 1) * _blockSpacing / 2f,
                    (gridDepth - 1) * _blockSpacing / 2f);
                var finalPosition = new Vector3(x * _blockSpacing - centerOffset.x, y * _blockSpacing - centerOffset.y,
                    z * _blockSpacing - centerOffset.z);

                var randomOffset = new Vector3(Random.Range(-100f, 100f), Random.Range(50f, 150f),
                    Random.Range(-100f, 100f));
                var block = objectPool.GetObject(finalPosition + randomOffset); // 从对象池获取方块

                var randomDelay = Random.Range(0f, 0.1f);
                block.transform.DOMove(finalPosition, 2f).SetAutoKill(true).SetEase(Ease.InOutBounce)
                    .SetDelay(randomDelay)
                    .OnComplete(() => OnBlockAnimationComplete(_totalBlocks));

                block.name = $"Block_{x}_{y}_{z}";
                SetBlockColor(block, x);

                block.transform.parent = transform;
                _blocks.Add(block);

                block.tag = "Block";
                block.AddComponent<MeshCollider>();
            }

            plane.transform.DOMove(new Vector3(0, -5f, 0) * gridHeight, 1f).SetAutoKill(true).SetEase(Ease.Linear);
            plane.transform.DOScale(new Vector3(0.04f * gridWidth, 0.04f * gridHeight, 0.04f * gridDepth), 1f)
                .SetAutoKill(true).SetEase(Ease.Linear);
        }

        private void OnBlockAnimationComplete(int totalBlocks)
        {
            _completedAnimations++;

            // 所有方块的动画完成后，计算相邻方块
            if (_completedAnimations >= totalBlocks) objectPool.CacheNeighbors(_blocks); // 计算相邻方块
        }

        private void SetBlockColor(GameObject block, int layer)
        {
            var blockRenderer = block.GetComponent<MeshRenderer>();
            if (blockRenderer != null)
            {
                // 获取颜色（根据层级）
                var selectedColor = BlockColorEnum.GetColorByLayer(layer);
                blockRenderer.material.color = selectedColor;

                // 设置半透明材质
                blockRenderer.material.SetFloat(Mode, 3);
                blockRenderer.material.SetInt(SrcBlend, (int)SrcAlpha);
                blockRenderer.material.SetInt(DstBlend, (int)OneMinusSrcAlpha);
                blockRenderer.material.SetInt(ZWrite, 0);
                blockRenderer.material.DisableKeyword(AlphatestOn);
                blockRenderer.material.EnableKeyword(AlphablendOn);
                blockRenderer.material.DisableKeyword(AlphapremultiplyOn);
                blockRenderer.material.renderQueue = 3000;
            }
        }

        private void PlaceMines()
        {
            var mineCounter = 0;
            while (mineCounter < _mineCounter)
            {
                var randomIndex = Random.Range(0, _blocks.Count);
                var mineBlock = _blocks[randomIndex];
                if (mineBlock.CompareTag("Mine")) continue;

                mineBlock.tag = "Mine";
                mineCounter++;
            }
        }

        private void SetNumbers(GameObject obj, List<GameObject> blocks)
        {
            var blockComponent = obj.GetComponent<Block>();
            foreach (var neighbor in blocks)
                if (neighbor.CompareTag("Mine"))
                    blockComponent.AddMine(obj, neighbor);
        }

        private void ConfirmBlockClick(GameObject block)
        {
            if (block.CompareTag("Mine"))
            {
                _isGameOver = true;
                TriggerExplosiveAnimation(_isGameOver);
            }
            else
            {
                RevealBlock(block);
            }

            // 清除当前选择
            ClearHighlightEffect();
            _selectedBlock = null;
        }

        private void OnClearBlockSelected(params object[] args)
        {
            // 清除当前选择
            ClearHighlightEffect();
            _selectedBlock = null;
        }

        private void OnBlockClicked(params object[] args)
        {
            if (_isGameOver) return;

            if (args[0] is GameObject obj)
            {
                if (_selectedBlock == obj)
                {
                    ConfirmBlockClick(obj);
                }
                else
                {
                    ClearHighlightEffect();

                    _selectedBlock = obj;
                    ApplyHighlightEffect(obj);
                }
            }
        }

        // 应用边缘特效
        private void ApplyHighlightEffect(GameObject block)
        {
            var meshRenderer = block.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                _originalMaterial = meshRenderer.material;
                meshRenderer.material = highlightMaterial;

                meshRenderer.material.SetFloat(OutlineWidth, 0.0000001f);
                var materialColor = _originalMaterial.color;
                materialColor.a = 1.0f;
                meshRenderer.material.SetColor(OutlineColor, materialColor);
            }
        }

        // 清除边缘特效
        private void ClearHighlightEffect()
        {
            if (_selectedBlock != null)
            {
                var meshRenderer = _selectedBlock.GetComponent<MeshRenderer>();
                if (meshRenderer != null && _originalMaterial != null) meshRenderer.material = _originalMaterial;
            }
        }

        private void RevealBlock(GameObject block)
        {
            StartCoroutine(RevealBlockBfs(block));
        }

        private IEnumerator RevealBlockBfs(GameObject startBlock)
        {
            var blockPosition = startBlock.transform.position;

            var queue = new Queue<GameObject>();
            queue.Enqueue(startBlock);

            while (queue.Count > 0)
            {
                var block = queue.Dequeue();
                if (block == null || !block.activeSelf) continue;

                var isMarked = block.GetComponent<Block>().isMarked;
                var neighbors = objectPool.GetNeighbors(block);
                SetNumbers(block, neighbors);

                _clearBlocks.Add(block);
                if (!isMarked)
                {
                    block.transform.DOScale(new Vector3(50f, 50f, 50f), 0.1f);
                    block.GetComponent<MeshCollider>().enabled = false;
                }

                yield return new WaitForSeconds(0.05f);

                var blockComponent = block.GetComponent<Block>();
                if (blockComponent != null)
                {
                    var minesCounts = blockComponent.MineCountsByPlane;
                    if (minesCounts["X"] == 0 && minesCounts["Y"] == 0 && minesCounts["Z"] == 0 &&
                        !blockComponent.isMarked) block.SetActive(false);
                }

                foreach (var neighbor in neighbors)
                {
                    if (neighbor == null || !neighbor.activeSelf || neighbor.CompareTag("Mine")) continue;

                    var neighborPosition = neighbor.transform.position;
                    if (Mathf.Abs(neighborPosition.z - blockPosition.z) < 0.01f &&
                        Vector3.Distance(new Vector3(blockPosition.x, blockPosition.y, 0),
                            new Vector3(neighborPosition.x, neighborPosition.y, 0)) <= _blockSpacing)
                        if (neighbor.activeSelf && !neighbor.CompareTag("Mine"))
                            queue.Enqueue(neighbor);
                    if (Mathf.Abs(neighborPosition.y - blockPosition.y) < 0.01f &&
                        Vector3.Distance(new Vector3(blockPosition.x, 0, blockPosition.z),
                            new Vector3(neighborPosition.x, 0, neighborPosition.z)) <= _blockSpacing)
                        if (neighbor.activeSelf && !neighbor.CompareTag("Mine"))
                            queue.Enqueue(neighbor);
                    if (Mathf.Abs(neighborPosition.x - blockPosition.x) < 0.01f &&
                        Vector3.Distance(new Vector3(0, blockPosition.y, blockPosition.z),
                            new Vector3(0, neighborPosition.y, neighborPosition.z)) <= _blockSpacing)
                        if (neighbor.activeSelf && !neighbor.CompareTag("Mine"))
                            queue.Enqueue(neighbor);
                }
            }
        }

        // 触发爆炸动画
        private void TriggerExplosiveAnimation(bool isGameOver)
        {
            if (isGameOver)
                StartCoroutine(PlayExplosiveAnimation());
            else
                StartCoroutine(PlayWinExplosiveAnimation());
        }

        private IEnumerator PlayExplosiveAnimation()
        {
            foreach (var block in _blocks.ToList())
            {
                var randomDirection = new Vector3(
                    Random.Range(-1f, 1f),
                    Random.Range(-1f, 1f),
                    Random.Range(-1f, 1f)
                ).normalized;

                var flyDirection = randomDirection * Random.Range(50f, 50f);
                yield return block.transform.DOMove(flyDirection, 0.5f)
                    .SetEase(Ease.Linear)
                    .AsyncWaitForCompletion();

                OnBlockExplosiveAnimationComplete(_totalBlocks);
            }
        }

        private IEnumerator PlayWinExplosiveAnimation()
        {
            foreach (var block in _blocks.ToList())
            {
                yield return block.transform.DOMove(Vector3.zero, 1f)
                    .SetAutoKill(true)
                    .SetEase(Ease.InOutBounce)
                    .AsyncWaitForCompletion();
                ;
                OnBlockExplosiveAnimationComplete(_totalBlocks);
            }
        }

        private void OnBlockExplosiveAnimationComplete(int totalBlocks)
        {
            _completedExplosiveAnimations++;
            if (_completedExplosiveAnimations == totalBlocks) ShowGameOverUI();
        }

        private void ClearGrid()
        {
            foreach (var block in _blocks) objectPool.ReturnObject(block);
            _completedAnimations = 0;
            _completedExplosiveAnimations = 0;
            _clearBlocks.Clear();
            _blocks.Clear();
        }

        private void ShowGameOverUI()
        {
            //TODO 显示游戏结束界面
            if (gridWidth <= 5 && !_isGameOver)
            {
                gridWidth += 1;
                gridHeight += 1;
                gridDepth += 1;
                _isGameOver = !_isGameOver;
            }
            EventDispatcher.instance.DispatcherEvent(GameEvents.OnGameCompleted);
            GenerateNewGrid(gridWidth, gridHeight, gridDepth);
        }
    }
}