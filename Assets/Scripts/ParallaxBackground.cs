using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    
    private Vector3 lastCameraPos;
    private float backgroundWidth;
    
    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        lastCameraPos = mainCamera.transform.position;
        
        // Calculate camera dimensions
        float cameraHalfHeight = mainCamera.orthographicSize;
        float cameraHalfWidth = cameraHalfHeight * mainCamera.aspect;
        
        // Scale all backgrounds to camera size
        ScaleBackgroundsToCamera(cameraHalfHeight, cameraHalfWidth);
        
        // Calculate background width
        var sky1 = transform.Find("Sky1");
        if (sky1 != null)
        {
            var spriteRenderer = sky1.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                backgroundWidth = spriteRenderer.sprite.bounds.size.x * sky1.localScale.x;
            }
        }
    }
    
    private void ScaleBackgroundsToCamera(float cameraHalfHeight, float cameraHalfWidth)
    {
        Transform[] children = GetComponentsInChildren<Transform>();
        
        for (int i = 1; i < children.Length; i++)
        {
            Transform child = children[i];
            SpriteRenderer spriteRenderer = child.GetComponent<SpriteRenderer>();
            
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                float spriteWidth = spriteRenderer.sprite.bounds.size.x;
                float spriteHeight = spriteRenderer.sprite.bounds.size.y;
                
                float scaleX = (cameraHalfWidth * 2) / spriteWidth;
                float scaleY = (cameraHalfHeight * 2) / spriteHeight;
                float scale = Mathf.Max(scaleX, scaleY);
                
                child.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
    
    private void LateUpdate()
    {
        Vector3 cameraPos = mainCamera.transform.position;
        Vector3 cameraDelta = cameraPos - lastCameraPos;
        
        // Move entire Background container with camera
        Vector3 newPos = transform.position;
        newPos.x += cameraDelta.x;
        newPos.y += cameraDelta.y;
        transform.position = newPos;
        
        // Wrap backgrounds when they go too far
        WrapLayer("Sky1");
        WrapLayer("sky2");
        WrapLayer("sky3");
        
        lastCameraPos = cameraPos;
    }
    
    private void WrapLayer(string layerName)
    {
        var center = transform.Find(layerName);
        var left = transform.Find(layerName + "_Left");
        var right = transform.Find(layerName + "_Right");
        
        if (center == null || left == null || right == null)
            return;
        
        float wrapPoint = backgroundWidth * 3f;
        
        if (center.localPosition.x > wrapPoint)
        {
            center.localPosition = new Vector3(center.localPosition.x - wrapPoint, center.localPosition.y, 0);
            left.localPosition = new Vector3(left.localPosition.x - wrapPoint, left.localPosition.y, 0);
            right.localPosition = new Vector3(right.localPosition.x - wrapPoint, right.localPosition.y, 0);
        }
        else if (center.localPosition.x < -wrapPoint)
        {
            center.localPosition = new Vector3(center.localPosition.x + wrapPoint, center.localPosition.y, 0);
            left.localPosition = new Vector3(left.localPosition.x + wrapPoint, left.localPosition.y, 0);
            right.localPosition = new Vector3(right.localPosition.x + wrapPoint, right.localPosition.y, 0);
        }
    }
}
