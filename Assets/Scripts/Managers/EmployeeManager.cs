using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class EmployeeManager : BaseManager
{
    private Queue<EmployeeController> Employees { get; } = new Queue<EmployeeController>();

    public EmployeeController TryPeekEmployees { get { return Employees.Count() > 0 ? Employees.Peek() : null; } }
    public EmployeeController DeQueueEmployees { get { return Employees.Dequeue(); } }

    public GameObject Root
    {
        get
        {
            GameObject root = GameObject.Find("@Employee_Root");
            if (root == null)
                root = new GameObject { name = "@Employee_Root" };
            return root;
        }
    }


    private int _characterIndex = 0;

    public void GenerateEmployee()
    {
        AddEmployee(InstantiateEmployee());
    }

    public void AddEmployee(EmployeeController employee)
    {
        Employees.Enqueue(employee);
    }

    private EmployeeController InstantiateEmployee()
    {
        GameObject gameObject = Managers.Resource.Instantiate($"Employee/Employee");
        gameObject.transform.SetParent(Root.transform);

        Managers.Character.AddCharacter(gameObject, _characterIndex++);

        return gameObject.GetOrAddComponent<EmployeeController>();
    }

    public List<NavMeshAgent> GetAgents()
    {
        EmployeeController[] employees = Employees.ToArray(); 
        List<NavMeshAgent> agents = new List<NavMeshAgent>();   
        foreach( EmployeeController employee in employees )
        {
            agents.Add(employee.GetComponent<NavMeshAgent>());
        }

        return agents;
    }
}
