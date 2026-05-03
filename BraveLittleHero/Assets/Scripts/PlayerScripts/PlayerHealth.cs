using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator healthTextAnim;
    public GameObject deathScreenCanvas;

    private void Start()
    {
        healthText.text = "HP: " + StatsManager.Instance.currentHealth +" / " + StatsManager.Instance.maxHealth;
    }

    public void ChangeHealth(int amount)
    {
        StatsManager.Instance.currentHealth += amount;
        healthTextAnim.Play("TextUpdate");

        healthText.text = "HP: " + StatsManager.Instance.currentHealth + " / " + StatsManager.Instance.maxHealth;

        if (StatsManager.Instance.currentHealth <= 0)
        {
            StartCoroutine(DeathProcess());
        }
    }

    private IEnumerator DeathProcess()
    {
        Animator playerAnim = GetComponent<Animator>();

        playerAnim.Play("Death");

        yield return new WaitForSeconds(1.5f);

        Time.timeScale = 0f;
        
        deathScreenCanvas.SetActive(true);
        
    }

    public void Die()
    {
        StatsManager.Instance.currentHealth = StatsManager.Instance.maxHealth;
        deathScreenCanvas.SetActive(false);
        SceneManager.LoadScene("House");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = new Vector3(-10.0f, -3.0f, 0f);
        Time.timeScale = 1f;
        StatsManager.Instance.UpdateHealth(0);
        Animator playerAnim = GetComponent<Animator>();
        playerAnim.Play("Idle");

    }
}
