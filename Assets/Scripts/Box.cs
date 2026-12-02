using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using Random = UnityEngine.Random;

public class Box : MonoBehaviour
{
    [SerializeField] GameObject dust;
    public List<Inventory.SewingItem> contents=new List<Inventory.SewingItem>();
    Outline outline;
    public bool remove;
    bool shot;
    float initialTimer = 0;
    [SerializeField] float minImpulse;
    [SerializeField] float maxImpulse;
    Rigidbody rigidbody;
    [SerializeField] GameObject visuals;
    [SerializeField] AudioSource audioSource;
    
    void Start()
    {
        audioSource = GetComponentInChildren<AudioSource>();
        outline = GetComponent<Outline>();
        Outline Outline;
        visuals.SetActive(false);
        rigidbody=GetComponent<Rigidbody>();
        rigidbody.constraints=RigidbodyConstraints.FreezeAll;
    }

    void Update()
    {
        if (!shot)
        {
            initialTimer += Time.deltaTime;
            if (initialTimer > 2)
            {
                rigidbody.constraints = RigidbodyConstraints.None;
                visuals.SetActive(true);
                rigidbody.AddForce(Vector3.right * Random.Range(minImpulse, maxImpulse), ForceMode.Impulse);
                shot = true;
            }
        }
        if (remove)
        {
            outline.OutlineWidth = 0;
        }
        if (outline.OutlineWidth == 10)
        {
            remove = true;
        }
        else
        {
            remove = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (audioSource != null)
        {
            AudioSource.PlayClipAtPoint(audioSource.clip, transform.position);
            Destroy(audioSource);
        }
    }

    private void OnDestroy()
    {
        Instantiate(dust,transform.position,dust.transform.rotation);
    }
}
