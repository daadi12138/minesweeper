using UnityEngine;

namespace fsm
{
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        [SerializeField] private GameObject startPage;
        [SerializeField] private GameObject playingPage;
        [SerializeField] private GameObject donePage;
        
        private GameState _currentState;
        private GameObject _currentPage;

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

            SetGameState(GameState.Start); // 初始化到开始状态
            _currentPage = startPage;
        }

        public void SetGameState(GameState newState)
        {
            if (_currentState == newState) return;

            _currentState = newState;

            switch (_currentState)
            {
                case GameState.Start:
                    ShowPage(startPage);
                    break;
                case GameState.Playing:
                    ShowPage(playingPage);
                    break;
                case GameState.GameOver:
                    ShowPage(donePage);
                    break;
            }
        }

        private void ShowPage(GameObject page)
        {
            if (_currentPage != null)
            {
                _currentPage.SetActive(false);
            }

            _currentPage = page;
            _currentPage.SetActive(true);
        }

        public void StartGame()
        {
            SetGameState(GameState.Playing);
        }

        public void PauseGame()
        {
            SetGameState(GameState.Paused);
        }
        
        public void DoneGame()
        {
            SetGameState(GameState.GameOver);
        }

        public void ReturnToStart()
        {
            SetGameState(GameState.Start);
        }
    }
}