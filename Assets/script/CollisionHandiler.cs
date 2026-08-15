using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandiler : MonoBehaviour
{
    
    private AudioSource audiosource;
    [Header("SFX")]
    [SerializeField] private AudioClip sfxFinish;
    [SerializeField] private AudioClip sfxDestroy;

    [Header("VFX")]
    [SerializeField] private ParticleSystem vfxFinish;
    [SerializeField] private ParticleSystem vfxDestroy;

    [Header("TimeDelay")]
    [SerializeField] float delayTime = 2f;
    bool Controllable = false;
    private void Start()
    {
        audiosource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if(Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        if(Keyboard.current.cKey.wasPressedThisFrame)
        {
           Controllable = !Controllable;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(Controllable)
        {
            return;
        }
        /*
        if (collision.gameObject.tag == "Friendly")
        {
            //do some friendly stuff
        }
        else if (collision.gameObject.tag == "Fuel")
        {
            //refill the fuel
        }
        else if (collision.gameObject.tag == "Finish")
        {
            //Finish the game
        }
        else
        {
            //Explote the object
        }
        */
        switch (collision.gameObject.tag)
        {
            case "Friendly":
                break;
            case "Fuel":
                break;
            case "Finish":
                StartFinishScene();
                break;
            default:
                StartCrashScene();
                break;

                 
        }
    }
    private void StartCrashScene()
    {
        Controllable = true;
        audiosource.PlayOneShot(sfxDestroy);
        vfxDestroy.Play();
        //Movement movement = GetComponent<Movement>();
        //movement.enabled = false;
        //Invoke("Reloadscene", 2f);
        // or
        GetComponent<Movement>().enabled = false;
        Invoke("Reloadscene", delayTime);

    }
    private void StartFinishScene()
    {
        Controllable= true;
        audiosource.PlayOneShot(sfxFinish);
        vfxFinish.Play();
        GetComponent<Movement>().enabled=false;
        Invoke("LoadNextLevel" , delayTime);
    }
    private void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if(currentIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            nextIndex = 0;
        }
        SceneManager.LoadScene(nextIndex);
    }
    private void Reloadscene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }
    
}
