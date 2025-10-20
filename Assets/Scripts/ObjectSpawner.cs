using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class SingleObjectSpawner : MonoBehaviour
{
    // The prefab to spawn (your cube).
    public GameObject objectToPlace;

    // A reference to the AR Plane Manager.
    public ARPlaneManager planeManager;

    // This is the key variable that "remembers" the spawned object.
    private GameObject spawnedObject = null;

    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        // We need to get the ARRaycastManager from the XR Origin.
        raycastManager = GetComponentInParent<ARRaycastManager>();
    }

    void Update()
    {
        // If an object has already been spawned, do nothing.
        if (spawnedObject != null)
        {
            return;
        }

        // Check for a tap.
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            // If the tap hits a plane...
            if (raycastManager.Raycast(Input.GetTouch(0).position, hits, TrackableType.PlaneWithinPolygon))
            {
                var hitPose = hits[0].pose;

                // Spawn the object and store a reference to it.
                spawnedObject = Instantiate(objectToPlace, hitPose.position, hitPose.rotation);

                // Hide the plane visualizers.
                TurnOffPlaneDetection();
            }
        }
    }

    // This public function allows the ColorController to find the object.
    public GameObject GetSpawnedObject()
    {
        return spawnedObject;
    }

    private void TurnOffPlaneDetection()
    {
        if (planeManager != null)
        {
            planeManager.enabled = false;
            foreach (var plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(false);
            }
        }
    }
}