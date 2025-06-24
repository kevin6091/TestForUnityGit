using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MC_WaitingCorruptTable : MissionCondition
{
    private void Start()
    {
        StartCoroutine(Co_FindCorruptTable());
    }

    private IEnumerator Co_FindCorruptTable()
    {
        while (true)
        {
            HashSet<ProbController> probs = Managers.Prob.GetProbs(Define.ProbType.Table_2);
            ProbController coroupptTable = probs.FirstOrDefault<ProbController>(prob => prob.State == Define.State.Corrupt);

            if (coroupptTable)
            {
                break;
            }

            yield return new WaitForSeconds(1f);
        }

        Complete(this);
    }
}
