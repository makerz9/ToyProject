using UnityEngine;

public class PlanetRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 20f;
    [SerializeField] private Vector3 worldAxis = Vector3.up;
    [SerializeField] private bool pauseInModifyMode = true;

    private GameManager gameManager;

    private void Start()
    {
        GameObject findGo = GameObject.FindGameObjectWithTag("GameController");
        if (findGo != null)
        {
            gameManager = findGo.GetComponent<GameManager>();
        }
    }

    private void Update()
    {
        if (pauseInModifyMode && gameManager != null && gameManager.IsModifyMode)
        {
            return;
        }
        transform.Rotate(worldAxis.normalized * rotationSpeed * Time.deltaTime, Space.World);
    }
}