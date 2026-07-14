using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("Set higher for front layers (0.1), lower for back layers (0.02).")]
    public float scrollSpeed = 0.1f;
    private Renderer rend;
    void Start()
    {
        rend = GetComponent<Renderer>();
    }
    void Update()
    {
        float offset = Time.time * scrollSpeed;
        rend.material.mainTextureOffset = new Vector2(offset, 0);
    }
}