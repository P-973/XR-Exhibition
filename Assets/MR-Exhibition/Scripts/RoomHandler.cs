using System.Collections.Generic;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public class RoomHandler : MonoBehaviour
{
    private MRUKRoom MRUKRoom;

    [SerializeField] private GameObject visualizer;

    Transform keyWallTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        visualizer.transform.position = keyWallTransform.position;
        visualizer.transform.rotation = keyWallTransform.rotation;
        
    }
    
    public void OnTrackableAdded(MRUKRoom room)
    {
        if (room != null)
        {
            MRUKRoom = room;

            // 1. Retrieve the current room
            var currentRoom = MRUK.Instance.GetCurrentRoom();

            // 2. Find the key wall (longest, unobstructed)
            Vector2 wallScale;
            var keyWall = currentRoom.GetKeyWall(out wallScale);

            // 3. Create and align a quad
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.transform.SetPositionAndRotation(
                keyWall.transform.position,
                keyWall.transform.rotation
            );

            quad.transform.localScale = new Vector3(wallScale.x, wallScale.y, 1f);
            keyWallTransform = keyWall.transform;

        }
    }
}
