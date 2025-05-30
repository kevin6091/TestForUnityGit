using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipBox : MonoBehaviour
{
    InteractCollider interCollider { get; set; } = null;

    private void Awake()
    {
        GameObject InteractColliderObject = transform.Find("InteractCollider").gameObject;
        interCollider = InteractColliderObject.GetComponent<InteractCollider>();


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {

        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.tag == "Player")
        {
            GameScene scene = Managers.Scene.CurrentScene as GameScene;
            if(scene != null)
            {

            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {

        }
    }

    private 

    void Start()
    {
        
    }

	void Update()
    {
        
    }
}
