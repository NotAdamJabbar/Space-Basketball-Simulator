using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetSpawn : MonoBehaviour
{
    public GameObject m_target;
    private int score = 0;
    public Text scoretext;

    void Start()
    {
        SpawnTarget();
    }

    //"hard coded" spawn positions to spawn targets within the plane
    public void SpawnTarget()
    {
        float spawnPointX = Random.Range(-5.0f, 4.0f);
        float spawnPointZ = Random.Range(-5.0f, 5.0f);
        Vector3 spawnPosition = new Vector3(spawnPointX, 0.1f, spawnPointZ);

        Instantiate(m_target, spawnPosition, Quaternion.identity);
    }

    public void IncrementScore()
    {
        score++;
        scoretext.text = "Score: " + score;
    }
}
