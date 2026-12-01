using UnityEngine;
using TMPro; // TextMeshPro 사용 시 필요

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    public TextMeshProUGUI statText; // '목숨 3' 텍스트 연결용
    public GameObject gameOverPanel; // GameOverPanel 연결용

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        // 시작할 때 게임 오버 창 끄기
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        // 목숨이 0이 되면 게임 오버 처리
        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    void UpdateHealthUI()
    {
        if (statText != null)
            statText.text = "목숨 " + currentHealth;
    }

    void GameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // 게임 오버 UI 켜기
        }
        gameOverPanel.SetActive(true);
Time.timeScale = 0f; // 게임 시간 일시정지 (캐릭터/적 멈춤)

        
        // 필요 시 게임 시간 정지 (다시하기 버튼 누를 때 Time.timeScale = 1f; 복구 필수)
        // Time.timeScale = 0f; 
    }
}
