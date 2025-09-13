using System.Collections.Generic;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public class QRHandler : MonoBehaviour
{
    [SerializeField] private List<MRUKTrackable> MRUKTrackables;

    [SerializeField] private GameObject visualizerPrefab;

    [SerializeField] private List<GameObject> visualizersList;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        for (int i = 0; i < MRUKTrackables.Count; i++)
        {
            visualizersList[i].transform.position = MRUKTrackables[i].transform.position;
            visualizersList[i].transform.rotation = MRUKTrackables[i].transform.rotation;

        }
        
    }
    
    public void OnTrackableAdded(MRUKTrackable trackable)
    {
        if (trackable.TrackableType == OVRAnchor.TrackableType.QRCode)
        {

            MRUKTrackables.Add(trackable);

            //if it already exists, do not add another visualizer
            // I know this is a bad way to do this sorry...
            if (visualizersList.Count >= MRUKTrackables.Count && visualizersList[MRUKTrackables.Count - 1] != null)
            {
                Debug.Log("QR code added.");
                return;
            }

            GameObject visualizer = Instantiate(visualizerPrefab, trackable.transform.position, Quaternion.identity);
            visualizersList.Add(visualizer);
            Debug.Log("QR code added.");
        }

        if (trackable.MarkerPayloadString != null)
        {
            Debug.Log($"Detected QR code: {trackable.MarkerPayloadString}");
        }
    }
}
