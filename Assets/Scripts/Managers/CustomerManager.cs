using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CustomerManager : BaseManager
{
    HashSet<CustomerController> _customers { get; set; } = new HashSet<CustomerController>();
    GameObject root = null;

    public override void Init()
    {
        root = new GameObject { name = "@Customers" };
    }

    public override void Clear()
    {
        _customers.Clear();
        GameObject.Destroy(root);
        root = null;
    }

    public GameObject Create(Vector3 startPos)
    {
        GameObject customer = Create();

        NavMeshAgent agent = customer.GetComponent<NavMeshAgent>();

        if(agent != null)
        {
            agent.enabled = false;
        }

        if(customer != null)
        {
            customer.transform.position = startPos;
        }

        if (agent != null)
        {
            agent.enabled = true;
        }

        return customer;
    }

    public GameObject Create()
    {
        GameObject gameObject = Managers.Resource.Instantiate($"Customer");
        CustomerController customer = null;

        if (gameObject != null)
        {
            customer = gameObject.GetComponent<CustomerController>();
        }

        if (customer != null)
        {
            _customers.Add(customer);
            customer.transform.SetParent(root.transform, false);
            return gameObject;
        }

        Debug.Log($"Failed To Created Custoer");

        return null;
    }

    public bool Destroy(GameObject customerObject, float time = 0f)
    {
        CustomerController customer = customerObject.GetComponent<CustomerController>();

        if (_customers.Contains(customer) == false)
        {
            return false;
        }

        customer.StartCoroutine(Co_Remove(customer, time));

        return true;
    }

    private IEnumerator Co_Remove(CustomerController customer, float time = 0f)
    {
        yield return new WaitForSeconds(time);

        _customers.Remove(customer);
        Managers.Resource.Destroy(customer.gameObject, time);
    }

    public CustomerController FindCustomer(Func<CustomerController, bool> selectFunc = null)
    {
        CustomerController foundCustomer = null;
        if(selectFunc == null)
        {
            return null;
        }

        foreach (CustomerController customer in _customers)
        {
            if (selectFunc(customer) == false)
            {
                continue;
            }

            foundCustomer = customer;
            break;
        }

        return foundCustomer;
    }

    public List<CustomerController> FindCustomers(Func<CustomerController, bool> selectFunc = null)
    {
        List<CustomerController> foundCustomers = new List<CustomerController>();
        if( selectFunc == null)
        {
            return foundCustomers;
        }

        foreach (CustomerController customer in _customers)
        {
            if (selectFunc(customer) == false)
            {
                continue;
            }

            foundCustomers.Add(customer);
        }

        return foundCustomers;
    }
}
