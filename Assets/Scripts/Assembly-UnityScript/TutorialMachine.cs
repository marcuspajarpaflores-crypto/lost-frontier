using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TutorialMachine : MonoBehaviour
{
	public MotherBrain motherBrain;

	public Database DB;

	public int myMap;

	public Vector2[] forceStep;

	public TutorialStep[] tutorialSteps;

	private int currentStep;

	public virtual void Start()
	{
		if ((bool)GameObject.Find("MOTHERBRAIN"))
		{
			motherBrain = (MotherBrain)GameObject.Find("MOTHERBRAIN").GetComponent(typeof(MotherBrain));
		}
		if (DB == null && (bool)GameObject.Find("DATABASE"))
		{
			DB = (Database)GameObject.Find("DATABASE").GetComponent(typeof(Database));
		}
	}

	public virtual void Update()
	{
		if ((bool)DB && DB.levelToLoad != myMap)
		{
			enabled = false;
		}
		else
		{
			if (!DB || !motherBrain)
			{
				return;
			}
			for (int i = 0; i < Extensions.get_length((Array)forceStep); i++)
			{
				if (forceStep[i].x == (float)motherBrain.currentRound && !((float)currentStep >= forceStep[i].y))
				{
					currentStep = (int)forceStep[i].y;
				}
			}
			if (currentStep < Extensions.get_length((Array)tutorialSteps) && !motherBrain.cinematicMode)
			{
				if (tutorialSteps[currentStep].stepType == TutorialStepType.selectedRestrictedTile && (bool)motherBrain.lastTappedTile && (float)motherBrain.lastTappedTile.r == motherBrain.restrictInputToTile.x && (float)motherBrain.lastTappedTile.c == motherBrain.restrictInputToTile.y)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.lastTappedTile = null;
					currentStep++;
				}
				else if (tutorialSteps[currentStep].stepType == TutorialStepType.connedEnemy && motherBrain.conTutorial)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.conTutorial = false;
					currentStep++;
				}
				else if (tutorialSteps[currentStep].stepType == TutorialStepType.combat && motherBrain.combatTutorial)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.combatTutorial = false;
					currentStep++;
				}
				else if (tutorialSteps[currentStep].stepType == TutorialStepType.finalizedPurchase && motherBrain.finalizePurchaseTutorial)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.finalizePurchaseTutorial = false;
					currentStep++;
				}
				else if (tutorialSteps[currentStep].stepType == TutorialStepType.captureComplete && motherBrain.captureCompleteTutorial)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.captureCompleteTutorial = false;
					currentStep++;
				}
				else if (tutorialSteps[currentStep].stepType == TutorialStepType.boughtUnit && motherBrain.purchaseTutorial)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.purchaseTutorial = false;
					currentStep++;
				}
				else if (tutorialSteps[currentStep].stepType == TutorialStepType.selectedRifleman && motherBrain.riflemanTutorial)
				{
					motherBrain.forceCinematic(tutorialSteps[currentStep].cinematicToTrigger);
					motherBrain.riflemanTutorial = false;
					currentStep++;
				}
			}
		}
	}

	public virtual void Main()
	{
	}
}
