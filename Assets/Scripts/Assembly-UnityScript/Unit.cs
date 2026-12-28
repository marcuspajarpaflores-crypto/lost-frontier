using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Unit : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024delayedDBAssign_00241764 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Unit _0024self__00241765;

			public _0024(Unit self_)
			{
				_0024self__00241765 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241765.DB = (Database)GameObject.Find("DATABASE").GetComponent(typeof(Database));
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Unit _0024self__00241766;

		public _0024delayedDBAssign_00241764(Unit self_)
		{
			_0024self__00241766 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241766);
		}
	}

	[Serializable]
	internal sealed class _0024freeze_00241767 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241768;

			internal int _0024i2_00241769;

			internal float _0024tempDelay_00241770;

			internal Unit _0024self__00241771;

			public _0024(float tempDelay, Unit self_)
			{
				_0024tempDelay_00241770 = tempDelay;
				_0024self__00241771 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (!(_0024tempDelay_00241770 <= 0f))
					{
						for (_0024i_00241768 = 0; _0024i_00241768 < Extensions.get_length((Array)_0024self__00241771.facings); _0024i_00241768++)
						{
							for (_0024i2_00241769 = 0; _0024i2_00241769 < Extensions.get_length((Array)_0024self__00241771.facings[_0024i_00241768].animator); _0024i2_00241769++)
							{
								if ((bool)_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769])
								{
									_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769].speed = 1f;
									_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769].enabled = true;
									_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769].cullingMode = AnimatorCullingMode.AlwaysAnimate;
								}
							}
						}
						result = (Yield(2, new WaitForSeconds(_0024tempDelay_00241770)) ? 1 : 0);
						break;
					}
					goto case 2;
				case 2:
					for (_0024i_00241768 = 0; _0024i_00241768 < Extensions.get_length((Array)_0024self__00241771.facings); _0024i_00241768++)
					{
						for (_0024i2_00241769 = 0; _0024i2_00241769 < Extensions.get_length((Array)_0024self__00241771.facings[_0024i_00241768].animator); _0024i2_00241769++)
						{
							if ((bool)_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769])
							{
								_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769].speed = 0f;
								_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769].enabled = false;
								_0024self__00241771.facings[_0024i_00241768].animator[_0024i2_00241769].cullingMode = AnimatorCullingMode.CullCompletely;
							}
						}
						for (_0024i2_00241769 = 0; _0024i2_00241769 < Extensions.get_length((Array)_0024self__00241771.facings[_0024i_00241768].renderers); _0024i2_00241769++)
						{
							if ((bool)_0024self__00241771.facings[_0024i_00241768].renderers[_0024i2_00241769])
							{
								_0024self__00241771.facings[_0024i_00241768].renderers[_0024i2_00241769].color = new Color(0.6f, 0.6f, 0.6f, 1f);
							}
						}
					}
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024tempDelay_00241772;

		internal Unit _0024self__00241773;

		public _0024freeze_00241767(float tempDelay, Unit self_)
		{
			_0024tempDelay_00241772 = tempDelay;
			_0024self__00241773 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024tempDelay_00241772, _0024self__00241773);
		}
	}

	[Serializable]
	internal sealed class _0024die_00241774 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024myTempFaction_00241775;

			internal Tile _0024tempTile_00241776;

			internal GameObject _0024tempGO_00241777;

			internal Unit _0024tempUnit_00241778;

			internal UnitType _0024whichUnitTypeToRaise_00241779;

			internal Unit _0024whoKilledMe_00241780;

			internal Unit _0024self__00241781;

			public _0024(Unit whoKilledMe, Unit self_)
			{
				_0024whoKilledMe_00241780 = whoKilledMe;
				_0024self__00241781 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024myTempFaction_00241775 = _0024self__00241781.faction;
					if (_0024whoKilledMe_00241780 == null || !_0024self__00241781.isHuman)
					{
						if (_0024self__00241781.explosiveDeath > 0 && UnityEngine.Random.Range(1, 101) <= _0024self__00241781.explosiveDeath)
						{
							_0024self__00241781.ExplosiveDeath();
						}
						else
						{
							_0024self__00241781.motherBrain.tombstoneEffect.Play(_0024self__00241781.myTransform.position);
							_0024self__00241781.motherBrain.soundPool.Play(6);
						}
						if ((bool)_0024self__00241781.myTile && _0024self__00241781.myTile.unit == _0024self__00241781)
						{
							_0024tempTile_00241776 = _0024self__00241781.myTile;
							_0024self__00241781.myTile.unit = null;
						}
						else
						{
							MonoBehaviour.print("whoops, tile ownership is not correct");
						}
						result = (Yield(2, new WaitForSeconds(0.08f)) ? 1 : 0);
						break;
					}
					if ((bool)_0024whoKilledMe_00241780)
					{
						if (_0024whoKilledMe_00241780.unitType == UnitType.vampire || _0024whoKilledMe_00241780.unitType == UnitType.romanov)
						{
							_0024whichUnitTypeToRaise_00241779 = UnitType.vampire;
						}
						else
						{
							_0024whichUnitTypeToRaise_00241779 = UnitType.ghoul;
							if (_0024self__00241781.unitType == UnitType.posse)
							{
								_0024whichUnitTypeToRaise_00241779 = UnitType.ghoulpack;
							}
						}
						if ((bool)_0024self__00241781.myTile && _0024self__00241781.myTile.unit == _0024self__00241781)
						{
							_0024tempTile_00241776 = _0024self__00241781.myTile;
							_0024self__00241781.myTile.unit = null;
						}
						else
						{
							MonoBehaviour.print("whoops, tile ownership is not correct");
						}
						_0024self__00241781.motherBrain.tombstoneEffect.Play(_0024self__00241781.myTransform.position);
						_0024self__00241781.motherBrain.soundPool.Play(6);
						result = (Yield(3, new WaitForSeconds(0.08f)) ? 1 : 0);
						break;
					}
					goto IL_042a;
				case 2:
					if (_0024self__00241781.parachutes && _0024tempTile_00241776.terrain != TerrainType.cliffs && _0024tempTile_00241776.terrain != TerrainType.water)
					{
						_0024tempGO_00241777 = UnityEngine.Object.Instantiate(_0024self__00241781.motherBrain.unitPrefabs[0]);
						_0024tempUnit_00241778 = (Unit)_0024tempGO_00241777.GetComponent(typeof(Unit));
						_0024tempUnit_00241778.faction = _0024self__00241781.faction;
						_0024tempUnit_00241778.health = 100;
						_0024tempTile_00241776.unit = _0024tempUnit_00241778;
						_0024tempUnit_00241778.myTile = _0024tempTile_00241776;
						_0024tempUnit_00241778.updateFactionArt();
						_0024tempGO_00241777.transform.position = _0024tempTile_00241776.myTransform.position;
					}
					UnityEngine.Object.Destroy(_0024self__00241781.gameObject);
					goto IL_042a;
				case 3:
					UnityEngine.Object.Destroy(_0024self__00241781.gameObject);
					result = (Yield(4, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 4:
					_0024tempGO_00241777 = UnityEngine.Object.Instantiate(_0024self__00241781.motherBrain.unitPrefabs[(int)_0024whichUnitTypeToRaise_00241779]);
					_0024tempUnit_00241778 = (Unit)_0024tempGO_00241777.GetComponent(typeof(Unit));
					_0024tempUnit_00241778.faction = _0024whoKilledMe_00241780.faction;
					_0024tempUnit_00241778.health = 100;
					_0024tempTile_00241776.unit = _0024tempUnit_00241778;
					_0024tempUnit_00241778.myTile = _0024tempTile_00241776;
					_0024tempUnit_00241778.updateFactionArt();
					_0024tempGO_00241777.transform.position = _0024tempTile_00241776.myTransform.position;
					goto IL_042a;
				case 5:
					_0024self__00241781.motherBrain.UpdateMasterUnitArray();
					_0024self__00241781.motherBrain.checkForDefeat(_0024myTempFaction_00241775);
					YieldDefault(1);
					goto case 1;
				case 1:
					{
						result = 0;
						break;
					}
					IL_042a:
					result = (Yield(5, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Unit _0024whoKilledMe_00241782;

		internal Unit _0024self__00241783;

		public _0024die_00241774(Unit whoKilledMe, Unit self_)
		{
			_0024whoKilledMe_00241782 = whoKilledMe;
			_0024self__00241783 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024whoKilledMe_00241782, _0024self__00241783);
		}
	}

	public Transform targetMapNode;

	public int fleeThreshold;

	public int AIPriority;

	public int snakeOilPriority;

	public PriorityInfo priorityInfo;

	public bool UIelement;

	public string displayName;

	public string description;

	public AIType AI;

	public AIState state;

	public bool longRange;

	public bool canMoveAndAct;

	public float tenacity;

	public bool alwaysFullCapturePower;

	public bool alwaysDoFullHealing;

	public bool turnDone;

	private MotherBrain motherBrain;

	public Database DB;

	public bool legend;

	public UnitType unitType;

	public Tile myTile;

	public Transform myTransform;

	public Animator myJiggler;

	public int movementRange;

	public int baseMovementRange;

	public int bonusMoveAtNight;

	public int bonusMoveDay;

	public int bonusMovementWhileOiled;

	public int movementSound;

	public int[] movementCosts;

	public float[] defenseBonuses;

	public float healOnHit;

	public int healOnKill;

	public int regen;

	public int conversion;

	public float daytimeDamageMod;

	public float nightDamageMod;

	public float healingMod;

	public float minDamageModifier;

	public float maxDamageModifier;

	public float moneyModifier;

	public float bonusVsHumans;

	public float fullHealthDamageModifier;

	public float neighborShielding;

	public float bonusDamageAura;

	public bool buffAuraOnlyEffectsMaxDamage;

	public float bonusSelfHeal;

	public float counterArmor;

	public float humanArmor;

	public float shortRangeArmor;

	public float longRangeArmor;

	public float machineArmor;

	public float monsterArmor;

	public float extraCoverBonus;

	public bool canCapture;

	public bool preferCapture;

	public bool canAttack;

	public bool healer;

	public bool canAssistHumans;

	public bool canAssistMechanical;

	public bool canAttackCliffs;

	public bool canCounter;

	public bool isCounterable;

	public bool immuneToUndeadCounters;

	public bool immuneToSlayerCounters;

	public bool isHuman;

	public bool isMechanical;

	public bool isMonster;

	public bool ignoreEnemyUnitCollision;

	public bool ignoreEnemyBuildingCollision;

	public bool flyOverTerrain;

	public Vector2 attackRange;

	public int buildPrice;

	public float priceMod;

	public int bountyValue;

	public int airBountyValue;

	public float moneyOnHit;

	public int snakeOilTurns;

	public float snakeOilPower;

	public int snakeOilBaseTurns;

	public float snakeOilBasePower;

	public int snakeOilHealing;

	public float airSuperiority;

	public bool parachutes;

	public bool multikill;

	public bool valentine;

	public int bonusTurns;

	public float graveyardCaptureBonus;

	public bool gatheringPower;

	public float gatheringPowerStacks;

	public int attackFactionArt;

	public AttackValue[] attackValues;

	public int faction;

	public int health;

	public float maxHealth;

	public int explosiveDeath;

	public int hamedoChance;

	public int instantKillChance;

	public int instantHealChance;

	public bool stealMachines;

	public bool snakeOilOnHeal;

	public Effect transformEffect;

	public WerewolfMode werewolfMode;

	public BuildingType buildsAt;

	public Facing[] facings;

	public FacingDirection facingDirection;

	public bool restPoseAfterAttack;

	public bool dontFlip;

	public int vampireTransformEffect;

	public int vampireTransformSound;

	public FacingDirection restingFacing;

	public Tile[] animationPath;

	public ParticleSystem[] movementParticles;

	public SpriteRenderer[] healthBarRenderers;

	public Sprite[] healthBarRed;

	public Sprite[] healthBarBlue;

	public Sprite[] healthBarGreen;

	public Sprite[] healthBarYellow;

	public Tile tileOfOrigin;

	public Tile moveToTile;

	public bool walkingPath;

	private int currentPathStep;

	private float unitMoveSpeed;

	public Transform healthBar;

	public SpriteRenderer healthBarFlash;

	public Transform healthBarDeficit;

	public int minPotential;

	public int maxPotential;

	public bool defending;

	private float turnOffJiggler;

	public virtual void mapUpdate()
	{
		if (!targetMapNode)
		{
			return;
		}
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				if ((bool)facings[i].animator[j])
				{
					facings[i].animator[j].speed = 2.8f;
				}
			}
		}
		if (!(targetMapNode.position.x <= myTransform.position.x))
		{
			float x = myTransform.position.x + Time.deltaTime * 7f;
			Vector3 position = myTransform.position;
			float num = (position.x = x);
			Vector3 vector = (myTransform.position = position);
			if (targetMapNode.position.x > myTransform.position.x)
			{
				return;
			}
			float x2 = targetMapNode.position.x;
			Vector3 position2 = myTransform.position;
			float num2 = (position2.x = x2);
			Vector3 vector3 = (myTransform.position = position2);
			facingDirection = restingFacing;
			updateFacingArt();
			targetMapNode = null;
			for (int i = 0; i < Extensions.get_length((Array)facings); i++)
			{
				for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
				{
					if ((bool)facings[i].animator[j])
					{
						facings[i].animator[j].speed = 1f;
					}
				}
			}
		}
		else if (!(targetMapNode.position.x >= myTransform.position.x))
		{
			float x3 = myTransform.position.x - Time.deltaTime * 7f;
			Vector3 position3 = myTransform.position;
			float num3 = (position3.x = x3);
			Vector3 vector5 = (myTransform.position = position3);
			if (targetMapNode.position.x < myTransform.position.x)
			{
				return;
			}
			float x4 = targetMapNode.position.x;
			Vector3 position4 = myTransform.position;
			float num4 = (position4.x = x4);
			Vector3 vector7 = (myTransform.position = position4);
			facingDirection = restingFacing;
			updateFacingArt();
			targetMapNode = null;
			for (int i = 0; i < Extensions.get_length((Array)facings); i++)
			{
				for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
				{
					if ((bool)facings[i].animator[j])
					{
						facings[i].animator[j].speed = 1f;
					}
				}
			}
		}
		else
		{
			if (targetMapNode.position.x != myTransform.position.x)
			{
				return;
			}
			facingDirection = restingFacing;
			updateFacingArt();
			targetMapNode = null;
			for (int i = 0; i < Extensions.get_length((Array)facings); i++)
			{
				for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
				{
					if ((bool)facings[i].animator[j])
					{
						facings[i].animator[j].speed = 1f;
					}
				}
			}
		}
	}

	public virtual void updateFacingArt()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].renderers); j++)
			{
				if ((bool)facings[i].renderers[j])
				{
					facings[i].renderers[j].enabled = false;
				}
			}
			for (int j = 0; j < Extensions.get_length((Array)facings[i].particles); j++)
			{
				if ((bool)facings[i].particles[j])
				{
					facings[i].particles[j].Stop();
				}
			}
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				if ((bool)facings[i].animator[j])
				{
					facings[i].animator[j].enabled = false;
				}
			}
		}
		if (facingDirection == FacingDirection.south)
		{
			int num = 0;
			int num2 = Extensions.get_length((Array)facings[0].renderers);
			if (facings[0].werewolfCutoff != -1)
			{
				if ((werewolfMode == WerewolfMode.normal && motherBrain.day) || werewolfMode == WerewolfMode.dayOnly)
				{
					num2 = facings[0].werewolfCutoff;
				}
				else if ((werewolfMode == WerewolfMode.normal && !motherBrain.day) || werewolfMode == WerewolfMode.nightOnly)
				{
					num = facings[0].werewolfCutoff;
				}
			}
			for (int i = num; i < num2; i++)
			{
				if ((bool)facings[0].renderers[i])
				{
					facings[0].renderers[i].enabled = true;
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[0].animator); i++)
			{
				if ((bool)facings[0].animator[i])
				{
					facings[0].animator[i].enabled = true;
					facings[0].animator[i].Play("start", 0, 0f);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[0].particles); i++)
			{
				if ((bool)facings[0].particles[i])
				{
					facings[0].particles[i].Play();
				}
			}
		}
		else if (facingDirection == FacingDirection.north)
		{
			int num = 0;
			int num2 = Extensions.get_length((Array)facings[1].renderers);
			if (facings[1].werewolfCutoff != -1)
			{
				if ((werewolfMode == WerewolfMode.normal && motherBrain.day) || werewolfMode == WerewolfMode.dayOnly)
				{
					num2 = facings[1].werewolfCutoff;
				}
				else if ((werewolfMode == WerewolfMode.normal && !motherBrain.day) || werewolfMode == WerewolfMode.nightOnly)
				{
					num = facings[1].werewolfCutoff;
				}
			}
			for (int i = num; i < num2; i++)
			{
				if ((bool)facings[1].renderers[i])
				{
					facings[1].renderers[i].enabled = true;
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[1].animator); i++)
			{
				if ((bool)facings[1].animator[i])
				{
					facings[1].animator[i].enabled = true;
					facings[1].animator[i].Play("start", 0, 0f);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[1].particles); i++)
			{
				if ((bool)facings[1].particles[i])
				{
					facings[1].particles[i].Play();
				}
			}
		}
		else if (facingDirection == FacingDirection.special)
		{
			for (int i = 0; i < Extensions.get_length((Array)facings[3].renderers); i++)
			{
				if ((bool)facings[3].renderers[i])
				{
					facings[3].renderers[i].enabled = true;
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[3].animator); i++)
			{
				if ((bool)facings[3].animator[i])
				{
					facings[3].animator[i].enabled = true;
					facings[3].animator[i].Play("start", 0, 0f);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[3].particles); i++)
			{
				if ((bool)facings[3].particles[i])
				{
					facings[3].particles[i].Play();
				}
			}
		}
		else if (facingDirection == FacingDirection.east || facingDirection == FacingDirection.west)
		{
			int num = 0;
			int num2 = Extensions.get_length((Array)facings[2].renderers);
			if (facings[2].werewolfCutoff != -1)
			{
				if ((werewolfMode == WerewolfMode.normal && motherBrain.day) || werewolfMode == WerewolfMode.dayOnly)
				{
					num2 = facings[2].werewolfCutoff;
				}
				else if ((werewolfMode == WerewolfMode.normal && !motherBrain.day) || werewolfMode == WerewolfMode.nightOnly)
				{
					num = facings[2].werewolfCutoff;
				}
			}
			for (int i = num; i < num2; i++)
			{
				if ((bool)facings[2].renderers[i])
				{
					facings[2].renderers[i].enabled = true;
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[2].animator); i++)
			{
				if ((bool)facings[2].animator[i])
				{
					facings[2].animator[i].enabled = true;
					facings[2].animator[i].Play("start", 0, 0f);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[2].particles); i++)
			{
				if ((bool)facings[2].particles[i])
				{
					facings[2].particles[i].Play();
				}
			}
		}
		if (facingDirection == FacingDirection.west && !UIelement)
		{
			for (int i = 0; i < Extensions.get_length((Array)facings[2].myTransform); i++)
			{
				if ((bool)facings[2].myTransform[i])
				{
					int num3 = 1;
					Vector3 localScale = facings[2].myTransform[i].localScale;
					float num4 = (localScale.x = num3);
					Vector3 vector = (facings[2].myTransform[i].localScale = localScale);
				}
			}
		}
		else
		{
			if (facingDirection != FacingDirection.east || dontFlip || UIelement)
			{
				return;
			}
			for (int i = 0; i < Extensions.get_length((Array)facings[2].myTransform); i++)
			{
				if ((bool)facings[2].myTransform[i])
				{
					int num5 = -1;
					Vector3 localScale2 = facings[2].myTransform[i].localScale;
					float num6 = (localScale2.x = num5);
					Vector3 vector3 = (facings[2].myTransform[i].localScale = localScale2);
				}
			}
		}
	}

	public virtual void jiggle(string whichClip)
	{
		myJiggler.enabled = true;
		myJiggler.Play(whichClip, 0, 0f);
		turnOffJiggler = 1f;
	}

	public virtual void RemoteUpdate()
	{
		if (walkingPath)
		{
			pathAnimation();
		}
		healthBarAnimation();
		if (!(turnOffJiggler <= 0f))
		{
			turnOffJiggler -= Time.deltaTime;
			if (!(turnOffJiggler > 0f))
			{
				myJiggler.enabled = false;
			}
		}
	}

	public virtual void updateHealthBar()
	{
		if (health < 100)
		{
			showHealthBar(true);
			healthBarFlash.enabled = true;
			float a = 1f;
			Color color = healthBarFlash.color;
			float num = (color.a = a);
			Color color2 = (healthBarFlash.color = color);
		}
		else
		{
			health = 100;
			showHealthBar(false);
		}
		float x = healthBar.localScale.x;
		Vector3 localScale = healthBarDeficit.localScale;
		float num2 = (localScale.x = x);
		Vector3 vector = (healthBarDeficit.localScale = localScale);
		float num3 = health;
		if (!(num3 >= 0f))
		{
			num3 = 0f;
		}
		float num4 = num3 / 100f;
		float x2 = num4 * 20f;
		Vector3 localScale2 = healthBar.localScale;
		float num5 = (localScale2.x = x2);
		Vector3 vector3 = (healthBar.localScale = localScale2);
		if (!(healthBar.localScale.x >= 1.2f) && health > 0)
		{
			float x3 = 1.2f;
			Vector3 localScale3 = healthBar.localScale;
			float num6 = (localScale3.x = x3);
			Vector3 vector5 = (healthBar.localScale = localScale3);
		}
	}

	public virtual void updateFactionArt()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			if (Extensions.get_length((Array)facings[i].artSets) <= 0)
			{
				continue;
			}
			for (int j = 0; j < Extensions.get_length((Array)facings[i].renderers); j++)
			{
				if ((bool)facings[i].renderers[j])
				{
					int num = Extensions.get_length((Array)facings[i].artSets[faction - 1].sprites);
					if (j >= num * 2)
					{
						facings[i].renderers[j].sprite = facings[i].artSets[faction - 1].sprites[j - num * 2];
					}
					else if (j >= num)
					{
						facings[i].renderers[j].sprite = facings[i].artSets[faction - 1].sprites[j - num];
					}
					else
					{
						facings[i].renderers[j].sprite = facings[i].artSets[faction - 1].sprites[j];
					}
				}
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if ((bool)healthBarRenderers[j])
			{
				if (faction == 1)
				{
					healthBarRenderers[j].sprite = healthBarRed[j];
				}
				else if (faction == 2)
				{
					healthBarRenderers[j].sprite = healthBarBlue[j];
				}
				else if (faction == 3)
				{
					healthBarRenderers[j].sprite = healthBarGreen[j];
				}
				else if (faction == 4)
				{
					healthBarRenderers[j].sprite = healthBarYellow[j];
				}
			}
		}
	}

	public virtual void applyPerks(int whichLegend, bool forceUnlock)
	{
		if (whichLegend == 999 || motherBrain.legendPowers[faction - 1] == LegendPowerSetting.off)
		{
			return;
		}
		for (int i = 0; i < Extensions.get_length((Array)DB.legends[whichLegend].perkList); i++)
		{
			if (!DB.legends[whichLegend].perkList[i].unlocked && !forceUnlock && motherBrain.legendPowers[faction - 1] != LegendPowerSetting.all)
			{
				continue;
			}
			for (int j = 0; j < Extensions.get_length((Array)DB.legends[whichLegend].perkList[i].effects); j++)
			{
				if (!DB.legends[whichLegend].perkList[i].effects[j].globalEffect && (DB.legends[whichLegend].perkList[i].effects[j].effectAllUnits || DB.legends[whichLegend].perkList[i].effects[j].unitType == unitType || (DB.legends[whichLegend].perkList[i].effects[j].effectAllHumans && isHuman && unitType != UnitType.werewolf)))
				{
					if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.damage)
					{
						daytimeDamageMod += DB.legends[whichLegend].perkList[i].effects[j].power;
						nightDamageMod += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.health)
					{
						maxHealth += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.healing)
					{
						healingMod += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.movementRange)
					{
						movementRange = (int)((float)movementRange + DB.legends[whichLegend].perkList[i].effects[j].power);
						baseMovementRange = (int)((float)baseMovementRange + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.attackRange)
					{
						attackRange.y += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.hamedoChance)
					{
						hamedoChance = (int)((float)hamedoChance + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.maxDamage)
					{
						maxDamageModifier += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.minDamage)
					{
						minDamageModifier += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.shortRangeResist)
					{
						shortRangeArmor -= DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.longRangeResist)
					{
						longRangeArmor -= DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.ignoreDifficultTerrain)
					{
						movementCosts[4] = movementCosts[0];
						movementCosts[5] = movementCosts[0];
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.moveAndAct)
					{
						canMoveAndAct = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.setMinimumRange)
					{
						attackRange.x = DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.valentine)
					{
						valentine = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.fullHealthDamageBonus)
					{
						fullHealthDamageModifier += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.neighborShielding)
					{
						neighborShielding -= DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.bonusSelfHeal)
					{
						bonusSelfHeal += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.tenacity)
					{
						tenacity += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.bountyPower)
					{
						bountyValue = (int)((float)bountyValue + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.counterImmune)
					{
						isCounterable = false;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.snakeOilDuration)
					{
						snakeOilBaseTurns = (int)((float)snakeOilBaseTurns + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.snakeOilPower)
					{
						snakeOilBasePower += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.snakeOilHealing)
					{
						snakeOilHealing = (int)((float)snakeOilHealing + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.moneyPower)
					{
						moneyModifier += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.alwaysFullCapturePower)
					{
						alwaysFullCapturePower = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.bonusMovementWhileOiled)
					{
						bonusMovementWhileOiled = (int)((float)bonusMovementWhileOiled + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.moneyOnHit)
					{
						moneyOnHit += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.instantKillChance)
					{
						instantKillChance = (int)((float)instantKillChance + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.instantHealChance)
					{
						instantHealChance = (int)((float)instantHealChance + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.stealMachines)
					{
						stealMachines = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.machineArmor)
					{
						machineArmor -= DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.snakeOilOnHeal)
					{
						snakeOilOnHeal = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.explosiveDeath)
					{
						explosiveDeath = (int)((float)explosiveDeath + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.passThroughEnemies)
					{
						ignoreEnemyUnitCollision = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.canCapture)
					{
						canCapture = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.airSuperiority)
					{
						airSuperiority += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.airBountyValue)
					{
						airBountyValue = (int)((float)airBountyValue + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.parachutes)
					{
						parachutes = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.passThroughBuildings)
					{
						ignoreEnemyBuildingCollision = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.multikill)
					{
						multikill = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.nightDamage)
					{
						nightDamageMod += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.dayDamage)
					{
						daytimeDamageMod += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.counterArmor)
					{
						counterArmor -= DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.regen)
					{
						regen = (int)((float)regen + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.conversion)
					{
						conversion = (int)((float)conversion + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.dayMovement)
					{
						bonusMoveDay = (int)((float)bonusMoveDay + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.healOnKill)
					{
						healOnKill = (int)((float)healOnKill + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.bonusDamageAura)
					{
						bonusDamageAura += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.monsterArmor)
					{
						monsterArmor += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.graveyardCaptureBonus)
					{
						graveyardCaptureBonus += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.immuneToUndeadCounters)
					{
						immuneToUndeadCounters = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.extraCoverBonus)
					{
						extraCoverBonus += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.gatheringPower)
					{
						gatheringPower = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.maxDamageAura)
					{
						buffAuraOnlyEffectsMaxDamage = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.bonusVsHumans)
					{
						bonusVsHumans += DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.humanArmor)
					{
						humanArmor -= DB.legends[whichLegend].perkList[i].effects[j].power;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.nightMovement)
					{
						bonusMoveAtNight = (int)((float)bonusMoveAtNight + DB.legends[whichLegend].perkList[i].effects[j].power);
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.immuneToSlayerCounters)
					{
						immuneToSlayerCounters = true;
					}
					else if (DB.legends[whichLegend].perkList[i].effects[j].buffType == BuffType.patch)
					{
						facingDirection = FacingDirection.west;
						restingFacing = FacingDirection.west;
						restPoseAfterAttack = true;
						werewolfMode = WerewolfMode.nightOnly;
						facings[0].attackAnimation = 36;
						facings[1].attackAnimation = 38;
						facings[2].attackAnimation = 37;
						updateFacingArt();
					}
				}
			}
		}
	}

	public virtual IEnumerator freeze(float tempDelay)
	{
		return new _0024freeze_00241767(tempDelay, this).GetEnumerator();
	}

	public virtual void walkPath()
	{
		motherBrain.stopAllMovementSounds();
		motherBrain.movementSound[movementSound].Play();
		motherBrain.movementSound[movementSound].time = UnityEngine.Random.Range(0f, motherBrain.movementSound[movementSound].clip.length);
		motherBrain.movementSound[movementSound].volume = 1f * motherBrain.DB.masterVolume * motherBrain.DB.SFXVolume;
		motherBrain.moveSoundFade = false;
		if (vampireTransformEffect != -1)
		{
			motherBrain.globalEffects[vampireTransformEffect].Play(myTransform.position + new Vector3(0f, 3f, 0f));
		}
		if (vampireTransformSound != -1)
		{
			motherBrain.soundPool.Play(vampireTransformSound);
		}
		popUp();
		walkingPath = true;
		currentPathStep = 0;
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				facings[i].animator[j].speed = motherBrain.unitMoveSpeed * 2.8f;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)movementParticles); i++)
		{
			movementParticles[i].Play();
		}
	}

	public virtual void calculateDamage(Unit victim, bool counter)
	{
		UnitType unitType = victim.unitType;
		if (unitType == UnitType.werewolf && motherBrain.day)
		{
			unitType = UnitType.gunslinger;
		}
		float num = health;
		float num2 = num / 100f;
		float num3 = 1f - num2;
		num3 *= 1f - tenacity;
		num2 = 1f - num3;
		TerrainType terrainType = victim.myTile.terrain;
		if (terrainType == TerrainType.water && victim.myTile.variant == 2)
		{
			terrainType = TerrainType.road;
		}
		float num4 = victim.defenseBonuses[(int)terrainType];
		minPotential = (int)(attackValues[(int)unitType].damage.x * num2 * num4);
		maxPotential = (int)(attackValues[(int)unitType].damage.y * num2 * num4);
		minPotential = (int)((float)minPotential / victim.maxHealth * 100f);
		maxPotential = (int)((float)maxPotential / victim.maxHealth * 100f);
		if (motherBrain.day)
		{
			minPotential = (int)((float)minPotential * daytimeDamageMod);
			maxPotential = (int)((float)maxPotential * daytimeDamageMod);
		}
		else if (!motherBrain.day)
		{
			minPotential = (int)((float)minPotential * nightDamageMod);
			maxPotential = (int)((float)maxPotential * nightDamageMod);
		}
		minPotential = (int)((float)minPotential * minDamageModifier);
		maxPotential = (int)((float)maxPotential * maxDamageModifier);
		if (snakeOilTurns > 0)
		{
			minPotential = (int)((float)minPotential * (1f + snakeOilPower));
			maxPotential = (int)((float)maxPotential * (1f + snakeOilPower));
		}
		if (health == 100)
		{
			minPotential = (int)((float)minPotential * fullHealthDamageModifier);
			maxPotential = (int)((float)maxPotential * fullHealthDamageModifier);
		}
		if (!(airSuperiority <= 0f))
		{
			int num5 = 0;
			GameObject[] array = null;
			array = GameObject.FindGameObjectsWithTag("Unit");
			for (int i = 0; i < Extensions.get_length((Array)array); i++)
			{
				Unit unit = (Unit)array[i].GetComponent(typeof(Unit));
				if ((bool)unit && unit.faction == faction && num5 < 10 && (unit.unitType == UnitType.gyrocopter || unit.unitType == UnitType.biplane || unit.unitType == UnitType.dutch || unit.unitType == UnitType.zeppelin))
				{
					num5++;
				}
			}
			float num6 = 1f + (float)num5 * airSuperiority;
			minPotential = (int)((float)minPotential * num6);
			maxPotential = (int)((float)maxPotential * num6);
		}
		if (!(moneyModifier <= 0f))
		{
			float num7 = motherBrain.money[faction - 1];
			float num8 = num7 / 5000f;
			num8 *= moneyModifier;
			minPotential = (int)((float)minPotential * (num8 + 1f));
			maxPotential = (int)((float)maxPotential * (num8 + 1f));
		}
		if (!(gatheringPowerStacks <= 0f))
		{
			minPotential = (int)((float)minPotential * (1f + gatheringPowerStacks * 0.02f));
			maxPotential = (int)((float)maxPotential * (1f + gatheringPowerStacks * 0.02f));
		}
		float num9 = checkAuraBuffing(this);
		if (!buffAuraOnlyEffectsMaxDamage)
		{
			minPotential = (int)((float)minPotential * num9);
		}
		maxPotential = (int)((float)maxPotential * num9);
		if (victim.isHuman)
		{
			minPotential = (int)((float)minPotential * bonusVsHumans);
			maxPotential = (int)((float)maxPotential * bonusVsHumans);
		}
		if (longRange)
		{
			minPotential = (int)((float)minPotential * victim.longRangeArmor);
			maxPotential = (int)((float)maxPotential * victim.longRangeArmor);
		}
		else
		{
			minPotential = (int)((float)minPotential * victim.shortRangeArmor);
			maxPotential = (int)((float)maxPotential * victim.shortRangeArmor);
		}
		if (victim.snakeOilTurns > 0)
		{
			minPotential = (int)((float)minPotential * (1f - victim.snakeOilPower));
			maxPotential = (int)((float)maxPotential * (1f - victim.snakeOilPower));
		}
		if (victim.machineArmor != 1f && isMechanical)
		{
			minPotential = (int)((float)minPotential * victim.machineArmor);
			maxPotential = (int)((float)maxPotential * victim.machineArmor);
		}
		if (!(victim.extraCoverBonus <= 0f) && (terrainType == TerrainType.cover || terrainType == TerrainType.rubble))
		{
			minPotential = (int)((float)minPotential * (1f - victim.extraCoverBonus));
			maxPotential = (int)((float)maxPotential * (1f - victim.extraCoverBonus));
		}
		if (victim.monsterArmor != 1f && isMonster)
		{
			minPotential = (int)((float)minPotential * victim.monsterArmor);
			maxPotential = (int)((float)maxPotential * victim.monsterArmor);
		}
		if (counter && victim.counterArmor != 1f)
		{
			minPotential = (int)((float)minPotential * victim.counterArmor);
			maxPotential = (int)((float)maxPotential * victim.counterArmor);
		}
		if (victim.humanArmor != 1f && isHuman)
		{
			minPotential = (int)((float)minPotential * victim.humanArmor);
			maxPotential = (int)((float)maxPotential * victim.humanArmor);
		}
		float num10 = checkShielding(victim);
		minPotential = (int)((float)minPotential * num10);
		maxPotential = (int)((float)maxPotential * num10);
		if (minPotential <= 0)
		{
			minPotential = 1;
		}
		if (maxPotential <= 5)
		{
			maxPotential = 5;
		}
	}

	public virtual void calculateHealing(Unit victim)
	{
		UnitType unitType = victim.unitType;
		float num = health;
		float num2 = ((!alwaysDoFullHealing) ? (num / 100f) : 1f);
		minPotential = (int)(attackValues[(int)unitType].healing.x * num2);
		maxPotential = (int)(attackValues[(int)unitType].healing.y * num2);
		minPotential = (int)((float)minPotential / victim.maxHealth * 100f);
		maxPotential = (int)((float)maxPotential / victim.maxHealth * 100f);
		minPotential = (int)((float)minPotential * healingMod);
		maxPotential = (int)((float)maxPotential * healingMod);
		if (minPotential <= 0)
		{
			minPotential = 1;
		}
		if (maxPotential <= 5)
		{
			maxPotential = 5;
		}
	}

	public virtual void calculateCaptureDamage(Building victim)
	{
		float num = health;
		float num2 = num / 100f;
		if (alwaysFullCapturePower)
		{
			minPotential = 25;
		}
		else
		{
			minPotential = (int)(25f * num2);
		}
		if (snakeOilTurns > 0)
		{
			minPotential *= 2;
		}
		if (victim.buildingType == BuildingType.graveyard)
		{
			minPotential = (int)((float)minPotential * graveyardCaptureBonus);
			if (victim.faction != 0)
			{
				minPotential = (int)((float)minPotential * motherBrain.graveyardArmor[victim.faction - 1]);
			}
		}
		if (minPotential <= 5)
		{
			minPotential = 5;
		}
		maxPotential = minPotential;
	}

	public virtual Tile truncatePath()
	{
		Tile result = null;
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < Extensions.get_length((Array)animationPath); i++)
		{
			if ((bool)animationPath[i])
			{
				num2 = i;
			}
			if ((bool)animationPath[i] && animationPath[i].moveCost > movementRange)
			{
				if (num == -1)
				{
					num = i - 1;
				}
				animationPath[i] = null;
			}
		}
		if (num == -1)
		{
			num = num2;
		}
		for (int i = num; i > -1; i--)
		{
			if (!(bool)animationPath[i])
			{
				continue;
			}
			if ((bool)animationPath[i].unit || (bool)animationPath[i].building || ((bool)animationPath[i] && !animationPath[i].validMoveTarget))
			{
				animationPath[i] = null;
			}
			else
			{
				result = animationPath[i];
				i = -1;
			}
		}
		return result;
	}

	public virtual void stopAllAnimators()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				if ((bool)facings[i].animator[j])
				{
					facings[i].animator[j].enabled = false;
				}
			}
		}
	}

	public virtual void thaw()
	{
		turnDone = false;
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				if ((bool)facings[i].animator[j])
				{
					facings[i].animator[j].speed = 1f;
					updateFacingArt();
				}
			}
			for (int j = 0; j < Extensions.get_length((Array)facings[i].renderers); j++)
			{
				if ((bool)facings[i].renderers[j])
				{
					facings[i].renderers[j].color = new Color(1f, 1f, 1f, 1f);
				}
			}
		}
	}

	public virtual void popUp()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].myTransform); j++)
			{
				float y = facings[i].myTransform[j].position.y + 0.5f;
				Vector3 position = facings[i].myTransform[j].position;
				float num = (position.y = y);
				Vector3 vector = (facings[i].myTransform[j].position = position);
			}
		}
	}

	public virtual void popDown()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].myTransform); j++)
			{
				float y = facings[i].myTransform[j].position.y - 0.5f;
				Vector3 position = facings[i].myTransform[j].position;
				float num = (position.y = y);
				Vector3 vector = (facings[i].myTransform[j].position = position);
			}
		}
	}

	public virtual void hideFacingArt()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].renderers); j++)
			{
				facings[i].renderers[j].enabled = false;
			}
			for (int j = 0; j < Extensions.get_length((Array)facings[i].particles); j++)
			{
				facings[i].particles[j].Stop();
			}
		}
	}

	public virtual void freezeAnimations()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				facings[i].animator[j].speed = 0f;
			}
		}
	}

	public virtual IEnumerator die(Unit whoKilledMe)
	{
		return new _0024die_00241774(whoKilledMe, this).GetEnumerator();
	}

	public virtual void thawAnimations()
	{
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				facings[i].animator[j].speed = 1f;
			}
		}
	}

	public Unit()
	{
		fleeThreshold = 20;
		canMoveAndAct = true;
		movementRange = 4;
		baseMovementRange = 4;
		daytimeDamageMod = 1f;
		nightDamageMod = 1f;
		healingMod = 1f;
		minDamageModifier = 1f;
		maxDamageModifier = 1f;
		bonusVsHumans = 1f;
		fullHealthDamageModifier = 1f;
		neighborShielding = 1f;
		bonusDamageAura = 1f;
		counterArmor = 1f;
		humanArmor = 1f;
		shortRangeArmor = 1f;
		longRangeArmor = 1f;
		machineArmor = 1f;
		monsterArmor = 1f;
		canCapture = true;
		preferCapture = true;
		canAttack = true;
		canCounter = true;
		isCounterable = true;
		isHuman = true;
		attackRange = new Vector2(1f, 1f);
		buildPrice = 100;
		priceMod = 1f;
		snakeOilBaseTurns = 2;
		snakeOilBasePower = 0.1f;
		bonusTurns = 1;
		graveyardCaptureBonus = 1f;
		attackFactionArt = -1;
		faction = 1;
		health = 100;
		maxHealth = 100f;
		facingDirection = FacingDirection.south;
		vampireTransformEffect = -1;
		vampireTransformSound = -1;
		restingFacing = FacingDirection.south;
		unitMoveSpeed = 7.5f;
	}

	public virtual void Awake()
	{
		if ((bool)myJiggler)
		{
			myJiggler.enabled = false;
		}
		myTransform = transform;
		if ((bool)GameObject.Find("MOTHERBRAIN"))
		{
			motherBrain = (MotherBrain)GameObject.Find("MOTHERBRAIN").GetComponent(typeof(MotherBrain));
		}
		if (DB == null && (bool)GameObject.Find("DATABASE"))
		{
			DB = (Database)GameObject.Find("DATABASE").GetComponent(typeof(Database));
		}
		if (!UIelement)
		{
			updateFacingArt();
		}
	}

	public virtual IEnumerator delayedDBAssign()
	{
		return new _0024delayedDBAssign_00241764(this).GetEnumerator();
	}

	public virtual void pathAnimation()
	{
		// Guard: skip any path step the unit is already standing on (e.g. the AI picked
		// its own tile as the move target, or a step is null). Without this none of the
		// four direction branches match, currentPathStep never increments, walkingPath
		// stays true forever and the AI turn never completes.
		while (currentPathStep < Extensions.get_length((Array)animationPath) && animationPath[currentPathStep] != null)
		{
			Vector3 stepPos = animationPath[currentPathStep].myTransform.position;
			if (Mathf.Abs(stepPos.x - myTransform.position.x) <= 0.05f && Mathf.Abs(stepPos.z - myTransform.position.z) <= 0.05f)
			{
				myTransform.position = stepPos;
				currentPathStep++;
			}
			else
			{
				break;
			}
		}
		if (currentPathStep < Extensions.get_length((Array)animationPath) && animationPath[currentPathStep] != null)
		{
		if (!(animationPath[currentPathStep].myTransform.position.x >= myTransform.position.x - 0.05f))
		{
			if (facingDirection != FacingDirection.west)
			{
				facingDirection = FacingDirection.west;
				updateFacingArt();
			}
			float x = myTransform.position.x - Time.deltaTime * unitMoveSpeed * motherBrain.unitMoveSpeed;
			Vector3 position = myTransform.position;
			float num = (position.x = x);
			Vector3 vector = (myTransform.position = position);
			if (!(animationPath[currentPathStep].myTransform.position.x < myTransform.position.x - 0.05f))
			{
				myTransform.position = animationPath[currentPathStep].myTransform.position;
				currentPathStep++;
			}
		}
		else if (!(animationPath[currentPathStep].myTransform.position.x <= myTransform.position.x + 0.05f))
		{
			if (facingDirection != FacingDirection.east)
			{
				facingDirection = FacingDirection.east;
				updateFacingArt();
			}
			float x2 = myTransform.position.x + Time.deltaTime * unitMoveSpeed * motherBrain.unitMoveSpeed;
			Vector3 position2 = myTransform.position;
			float num2 = (position2.x = x2);
			Vector3 vector3 = (myTransform.position = position2);
			if (!(animationPath[currentPathStep].myTransform.position.x > myTransform.position.x + 0.05f))
			{
				myTransform.position = animationPath[currentPathStep].myTransform.position;
				currentPathStep++;
			}
		}
		else if (!(animationPath[currentPathStep].myTransform.position.z >= myTransform.position.z - 0.05f))
		{
			if (facingDirection != FacingDirection.south)
			{
				facingDirection = FacingDirection.south;
				updateFacingArt();
			}
			float z = myTransform.position.z - Time.deltaTime * unitMoveSpeed * motherBrain.unitMoveSpeed;
			Vector3 position3 = myTransform.position;
			float num3 = (position3.z = z);
			Vector3 vector5 = (myTransform.position = position3);
			if (!(animationPath[currentPathStep].myTransform.position.z < myTransform.position.z - 0.05f))
			{
				myTransform.position = animationPath[currentPathStep].myTransform.position;
				currentPathStep++;
			}
		}
		else if (!(animationPath[currentPathStep].myTransform.position.z <= myTransform.position.z + 0.05f))
		{
			if (facingDirection != FacingDirection.north)
			{
				facingDirection = FacingDirection.north;
				updateFacingArt();
			}
			float z2 = myTransform.position.z + Time.deltaTime * unitMoveSpeed * motherBrain.unitMoveSpeed;
			Vector3 position4 = myTransform.position;
			float num4 = (position4.z = z2);
			Vector3 vector7 = (myTransform.position = position4);
			if (!(animationPath[currentPathStep].myTransform.position.z > myTransform.position.z + 0.05f))
			{
				myTransform.position = animationPath[currentPathStep].myTransform.position;
				currentPathStep++;
			}
		}
		}
		if (currentPathStep < Extensions.get_length((Array)animationPath) && !(animationPath[currentPathStep] == null))
		{
			return;
		}
		popDown();
		walkingPath = false;
		for (int i = 0; i < Extensions.get_length((Array)facings); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)facings[i].animator); j++)
			{
				facings[i].animator[j].speed = 1f;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)movementParticles); i++)
		{
			movementParticles[i].Stop();
		}
		if (facingDirection != restingFacing)
		{
			facingDirection = restingFacing;
			updateFacingArt();
		}
		if (vampireTransformEffect != -1)
		{
			motherBrain.globalEffects[vampireTransformEffect].Play(myTransform.position + new Vector3(0f, 3f, 0f));
		}
		motherBrain.resolveMove();
	}

	public virtual void healthBarAnimation()
	{
		if (healthBarFlash.enabled && !(healthBarFlash.color.a <= 0f))
		{
			float a = healthBarFlash.color.a - Time.deltaTime * 4f;
			Color color = healthBarFlash.color;
			float num = (color.a = a);
			Color color2 = (healthBarFlash.color = color);
			if (!(healthBarFlash.color.a > 0f))
			{
				healthBarFlash.enabled = false;
			}
		}
		if (!(healthBarDeficit.localScale.x <= healthBar.localScale.x))
		{
			float x = healthBarDeficit.localScale.x - Time.deltaTime * 20f;
			Vector3 localScale = healthBarDeficit.localScale;
			float num2 = (localScale.x = x);
			Vector3 vector = (healthBarDeficit.localScale = localScale);
			if (!(healthBarDeficit.localScale.x >= 0f))
			{
				int num3 = 0;
				Vector3 localScale2 = healthBarDeficit.localScale;
				float num4 = (localScale2.x = num3);
				Vector3 vector3 = (healthBarDeficit.localScale = localScale2);
			}
		}
	}

	public virtual void showHealthBar(bool showOrNot)
	{
		for (int i = 0; i < Extensions.get_length((Array)healthBarRenderers); i++)
		{
			healthBarRenderers[i].enabled = showOrNot;
		}
	}

	public virtual void ExplosiveDeath()
	{
		motherBrain.globalEffects[11].Play(myTransform.position + new Vector3(0f, 3.1f, 0f));
		motherBrain.soundPool.Play(14);
		Tile north = myTile.north;
		if ((bool)north && (bool)north.unit && north.unit.faction != faction)
		{
			north.unit.health = north.unit.health - 20;
			if (north.unit.health < 1)
			{
				north.unit.health = 1;
			}
			north.unit.updateHealthBar();
		}
		north = myTile.south;
		if ((bool)north && (bool)north.unit && north.unit.faction != faction)
		{
			north.unit.health = north.unit.health - 20;
			if (north.unit.health < 1)
			{
				north.unit.health = 1;
			}
			north.unit.updateHealthBar();
		}
		north = myTile.west;
		if ((bool)north && (bool)north.unit && north.unit.faction != faction)
		{
			north.unit.health = north.unit.health - 20;
			if (north.unit.health < 1)
			{
				north.unit.health = 1;
			}
			north.unit.updateHealthBar();
		}
		north = myTile.east;
		if ((bool)north && (bool)north.unit && north.unit.faction != faction)
		{
			north.unit.health = north.unit.health - 20;
			if (north.unit.health < 1)
			{
				north.unit.health = 1;
			}
			north.unit.updateHealthBar();
		}
	}

	public virtual float checkAuraBuffing(Unit whichUnit)
	{
		float num = 1f;
		if ((bool)whichUnit.myTile.north && (bool)whichUnit.myTile.north.unit && !(whichUnit.myTile.north.unit.bonusDamageAura <= num) && whichUnit.myTile.north.unit.faction == faction)
		{
			num = whichUnit.myTile.north.unit.bonusDamageAura;
		}
		if ((bool)whichUnit.myTile.east && (bool)whichUnit.myTile.east.unit && !(whichUnit.myTile.east.unit.bonusDamageAura <= num) && whichUnit.myTile.east.unit.faction == faction)
		{
			num = whichUnit.myTile.east.unit.bonusDamageAura;
		}
		if ((bool)whichUnit.myTile.west && (bool)whichUnit.myTile.west.unit && !(whichUnit.myTile.west.unit.bonusDamageAura <= num) && whichUnit.myTile.west.unit.faction == faction)
		{
			num = whichUnit.myTile.west.unit.bonusDamageAura;
		}
		if ((bool)whichUnit.myTile.south && (bool)whichUnit.myTile.south.unit && !(whichUnit.myTile.south.unit.bonusDamageAura <= num) && whichUnit.myTile.south.unit.faction == faction)
		{
			num = whichUnit.myTile.south.unit.bonusDamageAura;
		}
		return num;
	}

	public virtual float checkShielding(Unit whichUnit)
	{
		float num = 1f;
		if ((bool)whichUnit.myTile.north && (bool)whichUnit.myTile.north.unit && !(whichUnit.myTile.north.unit.neighborShielding >= num) && whichUnit.myTile.north.unit.faction == faction)
		{
			num = whichUnit.myTile.north.unit.neighborShielding;
		}
		if ((bool)whichUnit.myTile.east && (bool)whichUnit.myTile.east.unit && !(whichUnit.myTile.east.unit.neighborShielding >= num) && whichUnit.myTile.east.unit.faction == faction)
		{
			num = whichUnit.myTile.east.unit.neighborShielding;
		}
		if ((bool)whichUnit.myTile.west && (bool)whichUnit.myTile.west.unit && !(whichUnit.myTile.west.unit.neighborShielding >= num) && whichUnit.myTile.west.unit.faction == faction)
		{
			num = whichUnit.myTile.west.unit.neighborShielding;
		}
		if ((bool)whichUnit.myTile.south && (bool)whichUnit.myTile.south.unit && !(whichUnit.myTile.south.unit.neighborShielding >= num) && whichUnit.myTile.south.unit.faction == faction)
		{
			num = whichUnit.myTile.south.unit.neighborShielding;
		}
		if (motherBrain.structureShields[faction - 1] != 1f && !(motherBrain.structureShields[faction - 1] >= num))
		{
			if ((bool)whichUnit.myTile.north && (bool)whichUnit.myTile.north.building && whichUnit.myTile.north.building.faction == faction)
			{
				num = motherBrain.structureShields[faction - 1];
			}
			if ((bool)whichUnit.myTile.east && (bool)whichUnit.myTile.east.building && whichUnit.myTile.east.building.faction == faction)
			{
				num = motherBrain.structureShields[faction - 1];
			}
			if ((bool)whichUnit.myTile.west && (bool)whichUnit.myTile.west.building && whichUnit.myTile.west.building.faction == faction)
			{
				num = motherBrain.structureShields[faction - 1];
			}
			if ((bool)whichUnit.myTile.south && (bool)whichUnit.myTile.south.building && whichUnit.myTile.south.building.faction == faction)
			{
				num = motherBrain.structureShields[faction - 1];
			}
		}
		return num;
	}

	public virtual void Main()
	{
	}
}
