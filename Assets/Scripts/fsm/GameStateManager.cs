using UnityEngine;
using UnityEngine.UIElements;

namespace fsm
{
    public class GameStateManager : MonoBehaviour
    {
        // 单例实例
        public static GameStateManager Instance { get; private set; }

        [SerializeField] private VisualTreeAsset startPage;
        [SerializeField] private VisualTreeAsset playingPage;
        [SerializeField] private VisualTreeAsset pausedPage;

        private VisualElement root;
        private VisualElement currentPage;
        private GameState currentState;

        private void Awake()
        {
            // 检查是否已经存在一个实例
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject); // 如果有其他实例，销毁新创建的对象
                return;
            }

            Instance = this; // 赋值单例实例
            DontDestroyOnLoad(gameObject); // 防止场景切换时被销毁

            root = GetComponent<UIDocument>().rootVisualElement;
            SetGameState(GameState.Start); // 初始化到开始状态
        }

        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;

            currentState = newState;

            switch (currentState)
            {
                case GameState.Start:
                    ShowPage(startPage);
                    break;
                case GameState.Playing:
                    ShowPage(playingPage);
                    break;
                case GameState.Paused:
                    ShowPage(pausedPage);
                    break;
            }
        }

        private void ShowPage(VisualTreeAsset page)
        {
            if (currentPage != null)
            {
                root.Remove(currentPage);
            }

            currentPage = page.CloneTree();
            root.Add(currentPage);
        }

        public void StartGame()
        {
            SetGameState(GameState.Playing);
        }

        public void PauseGame()
        {
            SetGameState(GameState.Paused);
        }

        public void ReturnToStart()
        {
            SetGameState(GameState.Start);
        }
    }
}