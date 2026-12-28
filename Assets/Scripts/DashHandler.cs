using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DashHandler : MonoBehaviour
{
    public InputAction DashAction;
    public GameObject Player;
    public GameObject DashTrail;
    public float Cooldown = 3.0f;
    public float DashTime = 0.25f;
    public float DashSpeed = 30f;
    private PlayerController playerController;
    private float nextFrameWhereDashOffCooldown;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = Player.GetComponent<PlayerController>();
        DashAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (DashAction.WasPressedThisFrame() && Time.time > nextFrameWhereDashOffCooldown)
        {
            nextFrameWhereDashOffCooldown = Time.time + Cooldown;
            StartCoroutine("Dash");
        }
    }

    private IEnumerator Dash()
    {
        SfxPlayer.Instance?.PlayBlock();
        float originalSpeed = playerController.Speed;

        DashTrail.SetActive(true);
        playerController.Speed = DashSpeed;

        yield return new WaitForSeconds(DashTime);

        playerController.Speed = originalSpeed;

        yield return new WaitForSeconds(0.2f);
        DashTrail.SetActive(false);
    }
}
