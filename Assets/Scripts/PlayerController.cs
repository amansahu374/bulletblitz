using CodeMonkey.HealthSystemCM;
using QuantumTek.SimpleMenu;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Inventory))]
public class PlayerController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject explosivePrefab;
    public GameObject tank;
    public GameObject bustedTank;
    public SM_Window pauseMenu;

    public float speed = 6.0f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public float turnSpeed = 10f;

    private Vector3 moveDirection = Vector3.zero;
    private bool isAlive = true;
    private float timeBetweenShooting = 1f;
    private bool isPause = false;

    private void Start()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        GetComponent<HealthSystemComponent>().GetHealthSystem().OnDead += OnDead;
        GetComponent<HealthSystemComponent>().GetHealthSystem().SetHealthMax(10, true);
    }

    public void TogglePauseMenu(bool tog)
    {
        isPause = tog;
        pauseMenu.Toggle(tog);
        Time.timeScale = 0;

        if (!tog)
            Time.timeScale = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseMenu(!isPause);
            AudioManager.instance.StopMove();
            
            Cursor.visible = isPause;
        }

        if (!isAlive && !isPause)
            return;
        
        timeBetweenShooting += Time.deltaTime;

        CharacterController controller = GetComponent<CharacterController>();
        if (controller.isGrounded)
        {
            if (Input.GetAxis("Vertical") > 0)
                AudioManager.instance.PlayMove(true);
            else
                AudioManager.instance.PlayMove(false);

            moveDirection = new Vector3(0, 0, Input.GetAxis("Vertical"));
            moveDirection = transform.TransformDirection(moveDirection);
            moveDirection *= speed;
            if (Input.GetButton("Jump"))
                moveDirection.y = jumpSpeed;
        }
        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);

        //LookTowardsMouse();

        if (Input.GetKeyDown(KeyCode.Alpha1)) //gun
        {
            //use 1
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) //explosive
        {
            var exp = GetComponent<Inventory>().UseExplosive();
            if(exp > 0)
            {
                var obj = Instantiate(explosivePrefab, transform);
                obj.transform.localPosition = Vector3.zero;
                obj.GetComponent<Explosive>().Init(exp);
                obj.transform.SetParent(null);
            }

        }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) //health
        {
            var heal = GetComponent<HealthSystemComponent>().GetHealthSystem().GetHealth() + GetComponent<Inventory>().UseHealth();
            GetComponent<HealthSystemComponent>().GetHealthSystem().SetHealth(heal);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4)) //powerup
        {
            //use 1
        }
        else if (Input.GetMouseButtonDown(0) && !isPause) //shooting
        {
            if (timeBetweenShooting > GetComponent<Inventory>().GetWeaponDelay() && GetComponent<Inventory>().CanShoot())
            {
                timeBetweenShooting = 0;
                var obj = Instantiate(bulletPrefab, transform);
                obj.transform.localPosition = Vector3.zero;
                obj.transform.localPosition += Vector3.forward * 2;
                obj.transform.localRotation = Quaternion.Euler(90, 0, 0);
                obj.GetComponent<Bullet>().Init(20 , GetComponent<Inventory>().GetWeaponDamage());
                obj.transform.SetParent(null);
                AudioManager.instance.PlayShoot();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isAlive)
            return;

        transform.Rotate(new Vector3(0, Input.GetAxis("Mouse X"), 0) * Time.fixedDeltaTime * turnSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Item>())
        {
            AudioManager.instance.PlayPickup();
            GetComponent<Inventory>().PickNewItem(other.gameObject);
            other.GetComponentInChildren<Collider>().enabled = false;
            other.GetComponent<Item>().StopActivity();

            foreach (var item in other.GetComponentsInChildren<MeshRenderer>())
            {
                item.enabled = false;
            }
        }
    }

    private void OnDead(object sender, System.EventArgs e)
    {
        isAlive = false;
        bustedTank.SetActive(true);
        tank.SetActive(false);
        AudioManager.instance.PlayerDead();
        StartCoroutine(OnPlayerDead());
    }

    IEnumerator OnPlayerDead()
    {
        Time.timeScale = .5f;
        yield return new WaitForSeconds(2);
        Exit();   
    }

    public void Exit()
    {
        SceneManager.LoadScene(0);
    }

    private void OnDestroy()
    {
        GetComponent<HealthSystemComponent>().GetHealthSystem().OnDead -= OnDead; ;
    }
}
