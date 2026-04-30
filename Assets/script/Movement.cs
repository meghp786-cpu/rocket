using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Input Action")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;

    [Header("Particle System")]
    [SerializeField] private ParticleSystem vfxMain;
    [SerializeField] private ParticleSystem vfxRight;
    [SerializeField] private ParticleSystem vfxLeft;
    
    [Header("Component Refrences")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private AudioSource audiosource;
    [SerializeField] private AudioClip sfxThrust;

    [Header("Power Values")]
    [SerializeField] private float thrustpower;
    [SerializeField] private float rotationpower;

    private void Start()
    {
        rb=GetComponent<Rigidbody>();
        audiosource=GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
    }

    private void Update()
    {
        ProcessRotation();
    }

    private void ProcessRotation()
    {
        float rotationValue = rotation.ReadValue<float>();
        /*if (rotationValue == -1)
        {
            transform.Rotate(Vector3.forward * rotationpower * Time.deltaTime);
        }
        else if (rotationValue == 1)
        {
            transform.Rotate(Vector3.forward * rotationpower * Time.deltaTime);
        }*/
                            //or
        if(rotationValue != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(rotationValue * Vector3.forward * rotationpower * Time.deltaTime);
            rb.freezeRotation = false;
        }
        else
        {
            vfxRight.Stop();
            vfxLeft.Stop();
        }
        if(rotationValue == 1)
        {
            vfxRight.Play();
        }
        if(rotationValue == -1)
        {
            vfxLeft.Play();
        }
        
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            if(!audiosource.isPlaying)
            {
                //audiosource.Play();
                audiosource.PlayOneShot(sfxThrust);
            }
            if(!vfxMain.isPlaying)
            {
                vfxMain.Play();
            }
            rb.AddRelativeForce(Vector3.up * thrustpower * Time.deltaTime);
        }
        else
        {
            audiosource.Stop();
            vfxMain.Stop();
        }
    }
}
