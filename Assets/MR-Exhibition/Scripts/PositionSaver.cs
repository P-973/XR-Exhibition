using UnityEngine;

public class PositionSaver : MonoBehaviour
{
    [SerializeField] private Transform referenceRoot;
    
    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private string positionKey;
    private string rotationKey;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.parent = referenceRoot;
        
        // Create unique keys for this object's position and rotation
        positionKey = $"{gameObject.name}_Position";
        rotationKey = $"{gameObject.name}_Rotation";
        
        // Restore saved position and rotation if they exist
        RestoreTransform();
        
        // Initialize tracking variables
        lastPosition = transform.localPosition;
        lastRotation = transform.localRotation;
    }

    public void Reset()
    {
        // Reset position and rotation
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        SaveTransform();
    }

    // Update is called once per frame
    void Update()
    {
        // Check if position or rotation has changed
        if (transform.localPosition != lastPosition || transform.localRotation != lastRotation)
        {
            SaveTransform();
            lastPosition = transform.localPosition;
            lastRotation = transform.localRotation;
        }
    }
    
    private void SaveTransform()
    {
        // Save position
        PlayerPrefs.SetFloat($"{positionKey}_X", transform.localPosition.x);
        PlayerPrefs.SetFloat($"{positionKey}_Y", transform.localPosition.y);
        PlayerPrefs.SetFloat($"{positionKey}_Z", transform.localPosition.z);

        // Save rotation
        PlayerPrefs.SetFloat($"{rotationKey}_X", transform.localRotation.x);
        PlayerPrefs.SetFloat($"{rotationKey}_Y", transform.localRotation.y);
        PlayerPrefs.SetFloat($"{rotationKey}_Z", transform.localRotation.z);
        PlayerPrefs.SetFloat($"{rotationKey}_W", transform.localRotation.w);
        
        PlayerPrefs.Save();
    }
    
    private void RestoreTransform()
    {
        // Check if saved data exists
        if (PlayerPrefs.HasKey($"{positionKey}_X"))
        {
            // Restore position
            Vector3 savedPosition = new Vector3(
                PlayerPrefs.GetFloat($"{positionKey}_X"),
                PlayerPrefs.GetFloat($"{positionKey}_Y"),
                PlayerPrefs.GetFloat($"{positionKey}_Z")
            );
            
            // Restore rotation
            Quaternion savedRotation = new Quaternion(
                PlayerPrefs.GetFloat($"{rotationKey}_X"),
                PlayerPrefs.GetFloat($"{rotationKey}_Y"),
                PlayerPrefs.GetFloat($"{rotationKey}_Z"),
                PlayerPrefs.GetFloat($"{rotationKey}_W")
            );
            
            transform.position = savedPosition;
            transform.rotation = savedRotation;
        }
    }
}
