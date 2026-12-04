using System.Threading;
using UnityEngine;
using UnityEngine.AI;

public class GuardPatrolState : GuardBaseState
{



    public GuardPatrolState(Detector guard) : base(guard)
    {
    }

    public override void Enter()
    {
        Guard.agent.autoBraking = false;
        Guard.NextStep();
        Guard.PatrolMod();

    }
    public override void Tick()
    {
       if (!Guard.agent.pathPending && Guard.agent.remainingDistance < 0.5f)
            Guard.NextStep();

        if(Guard.Detection() == true) {
            Guard.StaterChanger(Guard.alertState);
        }
    }


    public override void Exit()
    {

    }
}


public class GuardAlertState : GuardBaseState
{

    public GuardAlertState(Detector guard) : base(guard)
    {

    }

    public override void Enter()
    {
        Guard.Chase();
        Guard.ChaseMod();

        Debug.Log("ALERTE");
    }
    public override void Tick()
    {
        float distance = Guard.GetDistanceToPlayer();
        if( distance > 5f) { 
            Guard.Chase();
        }
        else
        {
            Guard.StaterChanger(Guard.shootingState);

        }
        if (Guard.Detection() == false) {
            Guard.StaterChanger(Guard.susState);
        }

    }
    public override void Exit()
    {

    }
}

public class GuardShootingState : GuardBaseState
{

    public GuardShootingState(Detector guard) : base(guard)
    {

    }

    public override void Enter()
    {
        GameManager.Instance.UpdateGameState(GameState.Lose);
    }
    public override void Tick()
    {

    }
    public override void Exit()
    {

    }
}



public class GuardSusState : GuardBaseState
{
    private enum Phase { GoToLastPosition, LookRight, LookLeft }
    private Phase phase;

    private float baseYaw;   // direction du garde à son arrivée
    private float timer;

    private const float lookAngle = 80f;      // angle de chaque côté
    private const float turnSpeed = 120f;     // degrés par seconde
    private const float pauseDuration = 1f;   // pause à chaque extrémité

    public GuardSusState(Detector guard) : base(guard)
    {
    }

    public override void Enter()
    {
        Guard.SuspicionMod();

        phase = Phase.GoToLastPosition;
        timer = 0f;

        Vector3 playerPosition = Guard.WhereIsPlayer();
        Guard.isSuspicious(playerPosition);
    }

    public override void Tick()
    {
        // Priorité : s'il revoit le joueur, retour en alerte
        if (Guard.Detection())
        {
            Guard.StaterChanger(Guard.alertState);
            return;
        }

        switch (phase)
        {
            case Phase.GoToLastPosition:
                if (Guard.HasReachedDestination())
                {
                    Guard.StopAndLook();
                    baseYaw = Guard.transform.eulerAngles.y;
                    phase = Phase.LookRight;
                }
                break;

            case Phase.LookRight:
                if (Guard.RotateTowardsYaw(baseYaw + lookAngle, turnSpeed))
                {
                    timer += Time.deltaTime;
                    if (timer >= pauseDuration)
                    {
                        timer = 0f;
                        phase = Phase.LookLeft;
                    }
                }
                break;

            case Phase.LookLeft:
                if (Guard.RotateTowardsYaw(baseYaw - lookAngle, turnSpeed))
                {
                    timer += Time.deltaTime;
                    if (timer >= pauseDuration)
                    {
                        // Personne vu : retour en patrouille
                        Guard.StaterChanger(Guard.patrolState);
                    }
                }
                break;
        }
    }

    public override void Exit()
    {
        // Indispensable, sinon le garde reste bloqué en patrouille ou en alerte
        Guard.ResumeAgent();
    }
}
