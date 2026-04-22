using UnityEngine;

public class CameraFallowPlayer : MonoBehaviour
{
    public GameObject player;
    public GameObject camera;
    float offset = 15;
    void Start()
    {
        camera = this.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        camera.transform.position = new Vector3(player.transform.position.x, offset, player.transform.position.z);
        
    }
}
