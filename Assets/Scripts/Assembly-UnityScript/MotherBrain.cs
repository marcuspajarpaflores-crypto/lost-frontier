using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityScript.Lang;

[Serializable]
public class MotherBrain : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024gainMoney_00241557 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024howMuch_00241558;

			internal int _0024whichFaction_00241559;

			internal MotherBrain _0024self__00241560;

			public _0024(int howMuch, int whichFaction, MotherBrain self_)
			{
				_0024howMuch_00241558 = howMuch;
				_0024whichFaction_00241559 = whichFaction;
				_0024self__00241560 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024whichFaction_00241559 == _0024self__00241560.activeFaction)
					{
						result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					_0024self__00241560.soundPool.Play(39);
					goto IL_0181;
				case 2:
					_0024self__00241560.soundPool.Play(39);
					_0024self__00241560.cashText[2].text = "+$" + _0024howMuch_00241558.ToString();
					_0024self__00241560.cashText[3].text = _0024self__00241560.cashText[2].text;
					_0024self__00241560.cashRenderers[0].enabled = false;
					_0024self__00241560.cashRenderers[1].enabled = false;
					_0024self__00241560.cashRenderers[2].enabled = true;
					_0024self__00241560.cashRenderers[3].enabled = true;
					_0024self__00241560.cashAnimator.Play("pulse", 0, 0f);
					result = (Yield(3, new WaitForSeconds(0.6f)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241560.cashRenderers[0].enabled = true;
					_0024self__00241560.cashRenderers[1].enabled = true;
					_0024self__00241560.cashRenderers[2].enabled = false;
					_0024self__00241560.cashRenderers[3].enabled = false;
					goto IL_0181;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0181:
					_0024self__00241560.money[_0024whichFaction_00241559 - 1] = _0024self__00241560.money[_0024whichFaction_00241559 - 1] + _0024howMuch_00241558;
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal int _0024howMuch_00241561;

		internal int _0024whichFaction_00241562;

		internal MotherBrain _0024self__00241563;

		public _0024gainMoney_00241557(int howMuch, int whichFaction, MotherBrain self_)
		{
			_0024howMuch_00241561 = howMuch;
			_0024whichFaction_00241562 = whichFaction;
			_0024self__00241563 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024howMuch_00241561, _0024whichFaction_00241562, _0024self__00241563);
		}
	}

	[Serializable]
	internal sealed class _0024resupply_00241564 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024buildingCount_00241565;

			internal GameObject[] _0024buildings_00241566;

			internal int _0024i_00241567;

			internal Building _0024tempBuilding_00241568;

			internal int _0024moneyGain_00241569;

			internal GameObject[] _0024units_00241570;

			internal Unit _0024tempUnit_00241571;

			internal bool _0024adjacentGY_00241572;

			internal bool _0024adjacentWagon_00241573;

			internal MotherBrain _0024self__00241574;

			public _0024(MotherBrain self_)
			{
				_0024self__00241574 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241574.resupplyActive = true;
					_0024self__00241574.cashDisplayCurrent = _0024self__00241574.money[_0024self__00241574.activeFaction - 1];
					_0024self__00241574.cashText[0].text = "$" + _0024self__00241574.cashDisplayCurrent.ToString();
					_0024self__00241574.cashText[1].text = _0024self__00241574.cashText[0].text;
					_0024buildingCount_00241565 = 0;
					_0024buildings_00241566 = null;
					_0024buildings_00241566 = GameObject.FindGameObjectsWithTag("Building");
					for (_0024i_00241567 = 0; _0024i_00241567 < Extensions.get_length((Array)_0024buildings_00241566); _0024i_00241567++)
					{
						_0024tempBuilding_00241568 = (Building)_0024buildings_00241566[_0024i_00241567].GetComponent(typeof(Building));
						if ((bool)_0024tempBuilding_00241568 && _0024tempBuilding_00241568.faction == _0024self__00241574.activeFaction)
						{
							_0024buildingCount_00241565++;
						}
					}
					_0024buildingCount_00241565 += _0024self__00241574.handicap[_0024self__00241574.activeFaction - 1];
					if (_0024buildingCount_00241565 > 0)
					{
						_0024moneyGain_00241569 = default(int);
						if (_0024self__00241574.day)
						{
							_0024moneyGain_00241569 = (int)((float)(_0024buildingCount_00241565 * 100) * _0024self__00241574.dayIncome[_0024self__00241574.activeFaction - 1]);
						}
						else
						{
							_0024moneyGain_00241569 = (int)((float)(_0024buildingCount_00241565 * 100) * _0024self__00241574.nightIncome[_0024self__00241574.activeFaction - 1]);
						}
						_0024self__00241574.StartCoroutine_Auto(_0024self__00241574.gainMoney(_0024moneyGain_00241569, _0024self__00241574.activeFaction));
					}
					_0024units_00241570 = null;
					_0024units_00241570 = GameObject.FindGameObjectsWithTag("Unit");
					_0024i_00241567 = 0;
					goto IL_0c71;
				case 2:
					_0024self__00241574.soundPool.Play(9);
					_0024self__00241574.globalEffects[12].Play(_0024tempUnit_00241571.myTransform.position);
					_0024tempUnit_00241571.jiggle("pulse");
					_0024tempUnit_00241571.health += _0024self__00241574.graveyardHeals[_0024self__00241574.activeFaction - 1];
					_0024tempUnit_00241571.updateHealthBar();
					result = (Yield(3, new WaitForSeconds(0.25f)) ? 1 : 0);
					break;
				case 3:
					if ((bool)_0024tempUnit_00241571 && _0024tempUnit_00241571.health < 100 && _0024tempUnit_00241571.regen > 0 && _0024tempUnit_00241571.faction == _0024self__00241574.activeFaction)
					{
						_0024self__00241574.cameraCenter(_0024tempUnit_00241571.myTransform.position);
						result = (Yield(4, new WaitForSeconds(0.25f)) ? 1 : 0);
						break;
					}
					goto case 5;
				case 4:
					_0024self__00241574.soundPool.Play(9);
					_0024self__00241574.globalEffects[12].Play(_0024tempUnit_00241571.myTransform.position);
					_0024tempUnit_00241571.jiggle("pulse");
					_0024tempUnit_00241571.health += _0024tempUnit_00241571.regen;
					_0024tempUnit_00241571.updateHealthBar();
					result = (Yield(5, new WaitForSeconds(0.25f)) ? 1 : 0);
					break;
				case 5:
					_0024adjacentWagon_00241573 = false;
					if ((bool)_0024tempUnit_00241571 && _0024tempUnit_00241571.isHuman && _0024tempUnit_00241571.faction == _0024self__00241574.activeFaction)
					{
						_0024self__00241574.tempTile = null;
						_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.north;
						if (((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.unit && _0024self__00241574.tempTile.unit.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.unit.unitType == UnitType.wagon) || (_0024self__00241574.resupplyFromStructures[_0024self__00241574.activeFaction - 1] && (bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction))
						{
							_0024adjacentWagon_00241573 = true;
						}
						_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.south;
						if (((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.unit && _0024self__00241574.tempTile.unit.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.unit.unitType == UnitType.wagon) || (_0024self__00241574.resupplyFromStructures[_0024self__00241574.activeFaction - 1] && (bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction))
						{
							_0024adjacentWagon_00241573 = true;
						}
						_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.east;
						if (((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.unit && _0024self__00241574.tempTile.unit.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.unit.unitType == UnitType.wagon) || (_0024self__00241574.resupplyFromStructures[_0024self__00241574.activeFaction - 1] && (bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction))
						{
							_0024adjacentWagon_00241573 = true;
						}
						_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.west;
						if (((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.unit && _0024self__00241574.tempTile.unit.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.unit.unitType == UnitType.wagon) || (_0024self__00241574.resupplyFromStructures[_0024self__00241574.activeFaction - 1] && (bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction))
						{
							_0024adjacentWagon_00241573 = true;
						}
						if (_0024adjacentWagon_00241573 && _0024tempUnit_00241571.health < 100)
						{
							_0024self__00241574.cameraCenter(_0024tempUnit_00241571.myTransform.position);
							result = (Yield(6, new WaitForSeconds(0.25f)) ? 1 : 0);
							break;
						}
					}
					goto case 7;
				case 6:
					_0024self__00241574.soundPool.Play(9);
					_0024self__00241574.globalEffects[12].Play(_0024tempUnit_00241571.myTransform.position);
					_0024tempUnit_00241571.jiggle("pulse");
					_0024tempUnit_00241571.health += _0024self__00241574.wagonHealingPower[_0024self__00241574.activeFaction - 1];
					_0024tempUnit_00241571.updateHealthBar();
					result = (Yield(7, new WaitForSeconds(0.25f)) ? 1 : 0);
					break;
				case 7:
					_0024i_00241567++;
					goto IL_0c71;
				case 8:
					_0024self__00241574.StartCoroutine_Auto(_0024self__00241574.saveMap());
					result = (Yield(9, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 9:
					PlayerPrefs.SetString("SuspendStory", _0024self__00241574.DB.editorMap);
					PlayerPrefs.Save();
					goto IL_0e2b;
				case 10:
					_0024self__00241574.StartCoroutine_Auto(_0024self__00241574.saveMap());
					result = (Yield(11, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 11:
					PlayerPrefs.SetString("SuspendChallenge", _0024self__00241574.DB.editorMap);
					PlayerPrefs.Save();
					goto IL_0e2b;
				case 12:
					_0024self__00241574.StartCoroutine_Auto(_0024self__00241574.saveMap());
					result = (Yield(13, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 13:
					PlayerPrefs.SetString("SuspendCustom", _0024self__00241574.DB.editorMap);
					PlayerPrefs.Save();
					goto IL_0e2b;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0c71:
					if (_0024i_00241567 < Extensions.get_length((Array)_0024units_00241570))
					{
						_0024tempUnit_00241571 = (Unit)_0024units_00241570[_0024i_00241567].GetComponent(typeof(Unit));
						if ((bool)_0024tempUnit_00241571 && _0024tempUnit_00241571.health < 100 && _0024self__00241574.graveyardHeals[_0024self__00241574.activeFaction - 1] > 0)
						{
							_0024adjacentGY_00241572 = false;
							_0024self__00241574.tempTile = null;
							_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.north;
							if ((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.building.buildingType == BuildingType.graveyard)
							{
								_0024adjacentGY_00241572 = true;
							}
							_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.south;
							if ((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.building.buildingType == BuildingType.graveyard)
							{
								_0024adjacentGY_00241572 = true;
							}
							_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.east;
							if ((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.building.buildingType == BuildingType.graveyard)
							{
								_0024adjacentGY_00241572 = true;
							}
							_0024self__00241574.tempTile = _0024tempUnit_00241571.myTile.west;
							if ((bool)_0024self__00241574.tempTile && (bool)_0024self__00241574.tempTile.building && _0024self__00241574.tempTile.building.faction == _0024self__00241574.activeFaction && _0024self__00241574.tempTile.building.buildingType == BuildingType.graveyard)
							{
								_0024adjacentGY_00241572 = true;
							}
							if (_0024adjacentGY_00241572)
							{
								_0024self__00241574.cameraCenter(_0024tempUnit_00241571.myTransform.position);
								result = (Yield(2, new WaitForSeconds(0.25f)) ? 1 : 0);
								break;
							}
						}
						goto case 3;
					}
					_0024self__00241574.resupplyActive = false;
					_0024self__00241574.turnWarmup = false;
					_0024self__00241574.triggeredCinematicAlready = false;
					if (_0024self__00241574.players[_0024self__00241574.activeFaction - 1] == PlayerStatus.player)
					{
						if (_0024self__00241574.DB.activeStoryChapter == -1)
						{
							result = (((_0024self__00241574.DB.activeChallengeChapter == -1) ? Yield(12, new WaitForSeconds(1.5f)) : Yield(10, new WaitForSeconds(1.5f))) ? 1 : 0);
						}
						else
						{
							result = (Yield(8, new WaitForSeconds(1.5f)) ? 1 : 0);
						}
						break;
					}
					goto IL_0e2b;
					IL_0e2b:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241575;

		public _0024resupply_00241564(MotherBrain self_)
		{
			_0024self__00241575 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241575);
		}
	}

	[Serializable]
	internal sealed class _0024crossFade_00241576 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MotherBrain _0024self__00241577;

			public _0024(MotherBrain self_)
			{
				_0024self__00241577 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (!_0024self__00241577.transitionsOff)
					{
						_0024self__00241577.fadeAlpha = 1f;
						if (!_0024self__00241577.renderTex)
						{
							_0024self__00241577.renderTex = new RenderTexture(Screen.width, Screen.height, 24);
						}
						if (_0024self__00241577.day)
						{
							_0024self__00241577.toggleWaterAnimation(false, true);
							_0024self__00241577.transitionsOff = true;
							_0024self__00241577.cameraLens.targetTexture = _0024self__00241577.renderTex;
							_0024self__00241577.tex = _0024self__00241577.renderTex;
							_0024self__00241577.cameraLensNight.enabled = true;
							_0024self__00241577.cameraLens.enabled = true;
							result = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
							break;
						}
						if (!_0024self__00241577.day)
						{
							_0024self__00241577.toggleWaterAnimation(true, true);
							_0024self__00241577.transitionsOff = true;
							_0024self__00241577.cameraLensNight.targetTexture = _0024self__00241577.renderTex;
							_0024self__00241577.tex = _0024self__00241577.renderTex;
							_0024self__00241577.cameraLensNight.enabled = true;
							_0024self__00241577.cameraLens.enabled = true;
							result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
							break;
						}
					}
					goto IL_025d;
				case 2:
					_0024self__00241577.day = false;
					_0024self__00241577.evaluateDayNightEffects(true, null);
					_0024self__00241577.transitionsOff = false;
					_0024self__00241577.cameraLens.enabled = false;
					_0024self__00241577.cameraLens.targetTexture = null;
					_0024self__00241577.renderTex.Release();
					_0024self__00241577.toggleWaterAnimation(true, false);
					goto IL_025d;
				case 3:
					_0024self__00241577.day = true;
					_0024self__00241577.evaluateDayNightEffects(true, null);
					_0024self__00241577.transitionsOff = false;
					_0024self__00241577.cameraLensNight.enabled = false;
					_0024self__00241577.cameraLensNight.targetTexture = null;
					_0024self__00241577.renderTex.Release();
					_0024self__00241577.toggleWaterAnimation(false, false);
					goto IL_025d;
				case 1:
					{
						result = 0;
						break;
					}
					IL_025d:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241578;

		public _0024crossFade_00241576(MotherBrain self_)
		{
			_0024self__00241578 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241578);
		}
	}

	[Serializable]
	internal sealed class _0024oilDecay_00241579 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject[] _0024units_00241580;

			internal int _0024i_00241581;

			internal Unit _0024tempUnit_00241582;

			internal float _0024timeDelay_00241583;

			internal MotherBrain _0024self__00241584;

			public _0024(float timeDelay, MotherBrain self_)
			{
				_0024timeDelay_00241583 = timeDelay;
				_0024self__00241584 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(_0024timeDelay_00241583)) ? 1 : 0);
					break;
				case 2:
					_0024units_00241580 = null;
					_0024units_00241580 = GameObject.FindGameObjectsWithTag("Unit");
					for (_0024i_00241581 = 0; _0024i_00241581 < Extensions.get_length((Array)_0024units_00241580); _0024i_00241581++)
					{
						_0024tempUnit_00241582 = (Unit)_0024units_00241580[_0024i_00241581].GetComponent(typeof(Unit));
						if ((bool)_0024tempUnit_00241582 && _0024tempUnit_00241582.faction == _0024self__00241584.activeFaction)
						{
							if (_0024tempUnit_00241582.snakeOilTurns > 0)
							{
								_0024tempUnit_00241582.snakeOilTurns--;
							}
							if (_0024tempUnit_00241582.snakeOilTurns > 0 && _0024tempUnit_00241582.bonusMovementWhileOiled > 0)
							{
								_0024tempUnit_00241582.movementRange += _0024tempUnit_00241582.bonusMovementWhileOiled;
							}
							if (_0024tempUnit_00241582.multikill)
							{
								_0024tempUnit_00241582.bonusTurns = 1;
							}
							if (_0024tempUnit_00241582.valentine)
							{
								_0024tempUnit_00241582.bonusTurns = 1;
								_0024tempUnit_00241582.canAssistHumans = true;
								_0024tempUnit_00241582.canAttack = true;
								_0024tempUnit_00241582.healer = true;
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

		internal float _0024timeDelay_00241585;

		internal MotherBrain _0024self__00241586;

		public _0024oilDecay_00241579(float timeDelay, MotherBrain self_)
		{
			_0024timeDelay_00241585 = timeDelay;
			_0024self__00241586 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024timeDelay_00241585, _0024self__00241586);
		}
	}

	[Serializable]
	internal sealed class _0024saveMap_00241587 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal string _0024tempTerrainString_00241588;

			internal int _0024r_00241589;

			internal int _0024c_00241590;

			internal int _0024tempInt_00241591;

			internal string _0024borderString_00241592;

			internal GameObject[] _0024doodads_00241593;

			internal string _0024doodadString_00241594;

			internal int _0024i_00241595;

			internal string _0024buildingString_00241596;

			internal int _0024tempBuildingType_00241597;

			internal string _0024unitString_00241598;

			internal string _0024defendString_00241599;

			internal string _0024snakeOilString_00241600;

			internal int _0024tempUnitType_00241601;

			internal string _0024turnDoneInfo_00241602;

			internal string _0024cinematicTileString_00241603;

			internal string _0024legendString_00241604;

			internal MotherBrain _0024self__00241605;

			public _0024(MotherBrain self_)
			{
				_0024self__00241605 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.05f)) ? 1 : 0);
					break;
				case 2:
					_0024tempTerrainString_00241588 = string.Empty;
					for (_0024r_00241589 = 0; _0024r_00241589 < Extensions.get_length((Array)_0024self__00241605.grid.row); _0024r_00241589++)
					{
						for (_0024c_00241590 = 0; _0024c_00241590 < Extensions.get_length((Array)_0024self__00241605.grid.row[_0024r_00241589].column); _0024c_00241590++)
						{
							if ((bool)_0024self__00241605.grid.row[_0024r_00241589].column[_0024c_00241590])
							{
								_0024self__00241605.tempTile = _0024self__00241605.grid.row[_0024r_00241589].column[_0024c_00241590];
								_0024tempInt_00241591 = 0;
								_0024tempInt_00241591 = (int)_0024self__00241605.tempTile.terrain;
								_0024tempTerrainString_00241588 += _0024tempInt_00241591.ToString();
								_0024tempTerrainString_00241588 += _0024self__00241605.tempTile.variant;
							}
							else
							{
								_0024tempTerrainString_00241588 += "01";
							}
						}
					}
					_0024tempTerrainString_00241588 += "*";
					_0024borderString_00241592 = string.Empty + _0024self__00241605.worldBorderSW.position.x + "|" + _0024self__00241605.worldBorderSW.position.z + "|" + _0024self__00241605.worldBorderNE.position.x + "|" + _0024self__00241605.worldBorderNE.position.z;
					_0024tempTerrainString_00241588 += _0024borderString_00241592;
					_0024tempTerrainString_00241588 += "*";
					_0024doodads_00241593 = null;
					_0024doodads_00241593 = GameObject.FindGameObjectsWithTag("Doodad");
					_0024doodadString_00241594 = string.Empty;
					for (_0024i_00241595 = 0; _0024i_00241595 < Extensions.get_length((Array)_0024doodads_00241593); _0024i_00241595++)
					{
						_0024doodadString_00241594 = _0024doodadString_00241594 + _0024doodads_00241593[_0024i_00241595].transform.name + "|" + _0024doodads_00241593[_0024i_00241595].transform.position.x + "|" + _0024doodads_00241593[_0024i_00241595].transform.position.z;
						if (_0024i_00241595 != Extensions.get_length((Array)_0024doodads_00241593) - 1)
						{
							_0024doodadString_00241594 += "|";
						}
					}
					_0024tempTerrainString_00241588 += _0024doodadString_00241594;
					_0024tempTerrainString_00241588 += "*";
					_0024buildingString_00241596 = string.Empty;
					for (_0024r_00241589 = 0; _0024r_00241589 < Extensions.get_length((Array)_0024self__00241605.grid.row); _0024r_00241589++)
					{
						for (_0024c_00241590 = 0; _0024c_00241590 < Extensions.get_length((Array)_0024self__00241605.grid.row[_0024r_00241589].column); _0024c_00241590++)
						{
							if ((bool)_0024self__00241605.grid.row[_0024r_00241589].column[_0024c_00241590])
							{
								_0024self__00241605.tempTile = _0024self__00241605.grid.row[_0024r_00241589].column[_0024c_00241590];
								if ((bool)_0024self__00241605.tempTile.building)
								{
									_0024tempBuildingType_00241597 = (int)_0024self__00241605.tempTile.building.buildingType;
									if (_0024buildingString_00241596 != string.Empty)
									{
										_0024buildingString_00241596 += "|";
									}
									_0024buildingString_00241596 = _0024buildingString_00241596 + _0024r_00241589.ToString() + "|" + _0024c_00241590.ToString() + "|" + _0024tempBuildingType_00241597.ToString() + "|" + _0024self__00241605.tempTile.building.faction.ToString() + "|" + _0024self__00241605.tempTile.building.health.ToString();
								}
							}
						}
					}
					_0024tempTerrainString_00241588 += _0024buildingString_00241596;
					_0024tempTerrainString_00241588 += "*";
					_0024unitString_00241598 = string.Empty;
					_0024defendString_00241599 = string.Empty;
					_0024snakeOilString_00241600 = string.Empty;
					for (_0024r_00241589 = 0; _0024r_00241589 < Extensions.get_length((Array)_0024self__00241605.grid.row); _0024r_00241589++)
					{
						for (_0024c_00241590 = 0; _0024c_00241590 < Extensions.get_length((Array)_0024self__00241605.grid.row[_0024r_00241589].column); _0024c_00241590++)
						{
							if ((bool)_0024self__00241605.grid.row[_0024r_00241589].column[_0024c_00241590])
							{
								_0024self__00241605.tempTile = _0024self__00241605.grid.row[_0024r_00241589].column[_0024c_00241590];
								if ((bool)_0024self__00241605.tempTile.unit)
								{
									_0024tempUnitType_00241601 = (int)_0024self__00241605.tempTile.unit.unitType;
									if (_0024unitString_00241598 != string.Empty)
									{
										_0024unitString_00241598 += "|";
									}
									_0024turnDoneInfo_00241602 = "0";
									if (_0024self__00241605.tempTile.unit.turnDone)
									{
										_0024turnDoneInfo_00241602 = "1";
									}
									_0024unitString_00241598 = _0024unitString_00241598 + _0024r_00241589.ToString() + "|" + _0024c_00241590.ToString() + "|" + _0024tempUnitType_00241601.ToString() + "|" + _0024self__00241605.tempTile.unit.faction.ToString() + "|" + _0024self__00241605.tempTile.unit.health.ToString() + "|" + _0024turnDoneInfo_00241602;
									if (_0024self__00241605.tempTile.unit.defending)
									{
										if (_0024defendString_00241599 != string.Empty)
										{
											_0024defendString_00241599 += "|";
										}
										_0024defendString_00241599 = _0024defendString_00241599 + _0024r_00241589.ToString() + "|" + _0024c_00241590.ToString();
									}
									if (_0024self__00241605.tempTile.unit.snakeOilTurns > 0)
									{
										if (_0024snakeOilString_00241600 != string.Empty)
										{
											_0024snakeOilString_00241600 += "|";
										}
										_0024snakeOilString_00241600 = _0024snakeOilString_00241600 + _0024r_00241589.ToString() + "|" + _0024c_00241590.ToString() + "|" + _0024self__00241605.tempTile.unit.snakeOilTurns.ToString() + "|" + _0024self__00241605.tempTile.unit.snakeOilPower.ToString();
									}
								}
							}
						}
					}
					_0024tempTerrainString_00241588 += _0024unitString_00241598;
					if (_0024self__00241605.day)
					{
						_0024tempTerrainString_00241588 += "*1*";
					}
					else if (!_0024self__00241605.day)
					{
						_0024tempTerrainString_00241588 += "*0*";
					}
					_0024cinematicTileString_00241603 = string.Empty;
					for (_0024i_00241595 = 0; _0024i_00241595 < Extensions.get_length((Array)_0024self__00241605.cinematicTiles); _0024i_00241595++)
					{
						if (_0024self__00241605.cinematicTiles[_0024i_00241595] != new Vector2(-1f, -1f))
						{
							if (_0024cinematicTileString_00241603 != string.Empty)
							{
								_0024cinematicTileString_00241603 += "|";
							}
							_0024cinematicTileString_00241603 = _0024cinematicTileString_00241603 + _0024i_00241595.ToString() + "|" + _0024self__00241605.cinematicTiles[_0024i_00241595].x.ToString() + "|" + _0024self__00241605.cinematicTiles[_0024i_00241595].y.ToString();
						}
					}
					_0024tempTerrainString_00241588 += _0024cinematicTileString_00241603;
					_0024tempTerrainString_00241588 += "*";
					_0024tempTerrainString_00241588 += _0024defendString_00241599;
					_0024tempTerrainString_00241588 += "*";
					_0024tempTerrainString_00241588 += _0024snakeOilString_00241600;
					_0024tempTerrainString_00241588 += "*";
					_0024legendString_00241604 = string.Empty;
					for (_0024i_00241595 = 0; _0024i_00241595 < 4; _0024i_00241595++)
					{
						if (_0024legendString_00241604 != string.Empty)
						{
							_0024legendString_00241604 += "|";
						}
						_0024tempInt_00241591 = (int)_0024self__00241605.legends[_0024i_00241595];
						_0024legendString_00241604 = _0024legendString_00241604 + _0024tempInt_00241591.ToString() + "|";
						_0024tempInt_00241591 = _0024self__00241605.money[_0024i_00241595];
						_0024legendString_00241604 = _0024legendString_00241604 + _0024tempInt_00241591.ToString() + "|";
						_0024tempInt_00241591 = _0024self__00241605.teams[_0024i_00241595];
						_0024legendString_00241604 = _0024legendString_00241604 + _0024tempInt_00241591.ToString() + "|";
						_0024tempInt_00241591 = (int)_0024self__00241605.players[_0024i_00241595];
						_0024legendString_00241604 = _0024legendString_00241604 + _0024tempInt_00241591.ToString() + "|";
						_0024tempInt_00241591 = _0024self__00241605.handicap[_0024i_00241595];
						_0024legendString_00241604 += _0024tempInt_00241591.ToString();
					}
					_0024tempTerrainString_00241588 += _0024legendString_00241604;
					_0024tempTerrainString_00241588 += "*";
					_0024tempTerrainString_00241588 = _0024tempTerrainString_00241588 + _0024self__00241605.DB.levelToLoad.ToString() + "|" + _0024self__00241605.currentRound.ToString() + "|" + _0024self__00241605.activeFaction.ToString() + "|" + _0024self__00241605.killsByPlayer.ToString() + "|" + _0024self__00241605.deathsByPlayer.ToString() + "|" + _0024self__00241605.DB.activeStoryChapter.ToString() + "|" + _0024self__00241605.DB.activeChallengeChapter.ToString() + "*";
					_0024self__00241605.DB.editorMap = _0024tempTerrainString_00241588;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241606;

		public _0024saveMap_00241587(MotherBrain self_)
		{
			_0024self__00241606 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241606);
		}
	}

	[Serializable]
	internal sealed class _0024endTurn_00241607 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024tempDelay_00241608;

			internal int _0024previousFaction_00241609;

			internal GameObject[] _0024units_00241610;

			internal int _0024i_00241611;

			internal Unit _0024tempUnit_00241612;

			internal bool _0024AItriggered_00241613;

			internal MotherBrain _0024self__00241614;

			public _0024(bool AItriggered, MotherBrain self_)
			{
				_0024AItriggered_00241613 = AItriggered;
				_0024self__00241614 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024AItriggered_00241613)
					{
						_0024self__00241614.turnEnding = true;
						result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0050;
				case 2:
					_0024self__00241614.turnEnding = false;
					goto IL_0050;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0050:
					_0024self__00241614.purchaseDelay = 0f;
					_0024self__00241614.AIpurchaseMode = false;
					_0024self__00241614.showTopLeft = false;
					_0024self__00241614.lastLook[_0024self__00241614.activeFaction - 1] = _0024self__00241614.cameraTransform.position;
					_0024self__00241614.roundStartAnimationPlaying = false;
					_0024self__00241614.clearSteps();
					_0024self__00241614.attackTextEffect.Stop();
					_0024self__00241614.selectedUnit = null;
					_0024self__00241614.selectedTile = null;
					_0024self__00241614.soundPool.Play(3);
					_0024tempDelay_00241608 = 0.1f;
					_0024previousFaction_00241609 = _0024self__00241614.activeFaction;
					_0024self__00241614.activeFaction++;
					if (_0024self__00241614.activeFaction == 5)
					{
						_0024tempDelay_00241608 = 2.1f;
						_0024self__00241614.StartCoroutine_Auto(_0024self__00241614.crossFade());
						_0024self__00241614.activeFaction = 1;
						_0024self__00241614.currentRound++;
						_0024self__00241614.currentRoundText.text = _0024self__00241614.currentRound.ToString();
					}
					while (_0024self__00241614.players[_0024self__00241614.activeFaction - 1] == PlayerStatus.empty || _0024self__00241614.players[_0024self__00241614.activeFaction - 1] == PlayerStatus.defeated)
					{
						_0024self__00241614.activeFaction++;
						if (_0024self__00241614.activeFaction == 5)
						{
							_0024tempDelay_00241608 = 2.1f;
							_0024self__00241614.StartCoroutine_Auto(_0024self__00241614.crossFade());
							_0024self__00241614.activeFaction = 1;
							_0024self__00241614.currentRound++;
							_0024self__00241614.currentRoundText.text = _0024self__00241614.currentRound.ToString();
						}
					}
					if (_0024self__00241614.players[_0024self__00241614.activeFaction - 1] == PlayerStatus.player && !(Time.timeScale <= 1f) && !(Time.timeScale >= 2.6f))
					{
						Time.timeScale = 1f;
					}
					_0024self__00241614.StartCoroutine_Auto(_0024self__00241614.oilDecay(_0024tempDelay_00241608));
					if (_0024self__00241614.legends[_0024self__00241614.activeFaction - 1] != LegendEnum.empty && _0024self__00241614.DB.legends[(int)_0024self__00241614.legends[_0024self__00241614.activeFaction - 1]].music != _0024self__00241614.lastLoadedMusic)
					{
						_0024self__00241614.fadeMusic = true;
					}
					_0024units_00241610 = null;
					_0024units_00241610 = GameObject.FindGameObjectsWithTag("Unit");
					for (_0024i_00241611 = 0; _0024i_00241611 < Extensions.get_length((Array)_0024units_00241610); _0024i_00241611++)
					{
						_0024tempUnit_00241612 = (Unit)_0024units_00241610[_0024i_00241611].GetComponent(typeof(Unit));
						if ((bool)_0024tempUnit_00241612)
						{
							_0024tempUnit_00241612.thaw();
						}
					}
					if (_0024self__00241614.players[_0024self__00241614.activeFaction - 1] != PlayerStatus.AI && _0024self__00241614.lastLook[_0024self__00241614.activeFaction - 1] != new Vector3(-1f, -1f, -1f))
					{
						_0024self__00241614.cameraCenter(_0024self__00241614.lastLook[_0024self__00241614.activeFaction - 1]);
					}
					_0024self__00241614.aggroDefenders = true;
					_0024self__00241614.turnWarmup = true;
					_0024self__00241614.turnWarmupTimer = 1.75f;
					_0024self__00241614.nextUnitDelay = 1.5f;
					// Reset the AI's per-turn bookkeeping. currentAIPass is only ever
					// advanced inside AISelectUnit and was never cleared between turns,
					// so once it reached 20 the AI could no longer select any unit and
					// the turn never ended. AIpurchaseMode is cleared here too so a
					// purchase that never resolved cannot wedge the next turn.
					_0024self__00241614.currentAIPass = 0;
					_0024self__00241614.AIpurchaseMode = false;
					_0024self__00241614.purchaseDelay = 0f;
					_0024self__00241614.aiStallTimer = 0f;
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal bool _0024AItriggered_00241615;

		internal MotherBrain _0024self__00241616;

		public _0024endTurn_00241607(bool AItriggered, MotherBrain self_)
		{
			_0024AItriggered_00241615 = AItriggered;
			_0024self__00241616 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024AItriggered_00241615, _0024self__00241616);
		}
	}

	[Serializable]
	internal sealed class _0024capture_00241617 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024damageDone_00241618;

			internal Unit _0024attacker_00241619;

			internal Building _0024defender_00241620;

			internal bool _0024AItriggered_00241621;

			internal MotherBrain _0024self__00241622;

			public _0024(Unit attacker, Building defender, bool AItriggered, MotherBrain self_)
			{
				_0024attacker_00241619 = attacker;
				_0024defender_00241620 = defender;
				_0024AItriggered_00241621 = AItriggered;
				_0024self__00241622 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241622.combatTutorial = true;
					_0024self__00241622.showBottomRight = false;
					if (_0024AItriggered_00241621)
					{
						_0024self__00241622.cameraCenter(_0024attacker_00241619.myTransform.position);
						_0024attacker_00241619.calculateCaptureDamage(_0024defender_00241620);
					}
					_0024self__00241622.combatInProgress = true;
					_0024self__00241622.undoAvailable = false;
					_0024self__00241622.clearSteps();
					_0024self__00241622.attackTextEffect.Stop();
					_0024self__00241622.damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
					if (_0024attacker_00241619.vampireTransformEffect != -1)
					{
						_0024self__00241622.globalEffects[_0024attacker_00241619.vampireTransformEffect].Play(_0024attacker_00241619.myTransform.position + new Vector3(0f, 3f, 0f));
					}
					_0024attacker_00241619.popUp();
					if (!(Vector3.Angle(_0024defender_00241620.myTransform.position - _0024attacker_00241619.myTransform.position, new Vector3(0f, 0f, 1f)) > 45f))
					{
						_0024attacker_00241619.jiggle("attackN");
						_0024attacker_00241619.facingDirection = FacingDirection.north;
					}
					else if (!(Vector3.Angle(_0024defender_00241620.myTransform.position - _0024attacker_00241619.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241620.myTransform.position.x <= _0024attacker_00241619.myTransform.position.x))
					{
						_0024attacker_00241619.jiggle("attackE");
						_0024attacker_00241619.facingDirection = FacingDirection.east;
					}
					else if (!(Vector3.Angle(_0024defender_00241620.myTransform.position - _0024attacker_00241619.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241620.myTransform.position.x >= _0024attacker_00241619.myTransform.position.x))
					{
						_0024attacker_00241619.jiggle("attackW");
						_0024attacker_00241619.facingDirection = FacingDirection.west;
					}
					else
					{
						_0024attacker_00241619.jiggle("attackS");
						_0024attacker_00241619.facingDirection = FacingDirection.south;
					}
					_0024attacker_00241619.updateFacingArt();
					result = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 2:
					_0024defender_00241620.jiggle("pulse");
					_0024self__00241622.soundPool.Play(7);
					_0024damageDone_00241618 = _0024attacker_00241619.minPotential;
					_0024defender_00241620.health -= _0024damageDone_00241618;
					_0024defender_00241620.updateHealthBar();
					_0024self__00241622.damageNumbersText[0].text = _0024damageDone_00241618.ToString();
					_0024self__00241622.damageNumbersText[1].text = _0024damageDone_00241618.ToString();
					_0024self__00241622.damageNumbers.Play(_0024defender_00241620.myTransform.position);
					result = (Yield(3, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 3:
					_0024attacker_00241619.popDown();
					if (_0024defender_00241620.health <= 0)
					{
						_0024self__00241622.captureCompleteTutorial = true;
						result = (Yield(4, new WaitForSeconds(0.35f)) ? 1 : 0);
						break;
					}
					goto IL_047b;
				case 4:
					_0024defender_00241620.jiggle("pulse");
					_0024defender_00241620.faction = _0024attacker_00241619.faction;
					_0024defender_00241620.updateFactionArt();
					_0024defender_00241620.health = 100;
					_0024defender_00241620.showHealthBar(false);
					_0024self__00241622.captureEffect.Play(_0024defender_00241620.myTransform.position);
					_0024self__00241622.soundPool.Play(8);
					if (_0024AItriggered_00241621)
					{
						_0024self__00241622.nextUnitDelay = 1f;
					}
					goto IL_047b;
				case 1:
					{
						result = 0;
						break;
					}
					IL_047b:
					_0024self__00241622.combatInProgress = false;
					_0024attacker_00241619.facingDirection = _0024attacker_00241619.restingFacing;
					_0024attacker_00241619.updateFacingArt();
					if (_0024attacker_00241619.vampireTransformEffect != -1)
					{
						_0024self__00241622.globalEffects[_0024attacker_00241619.vampireTransformEffect].Play(_0024attacker_00241619.myTransform.position + new Vector3(0f, 3f, 0f));
					}
					_0024attacker_00241619.turnDone = true;
					_0024self__00241622.StartCoroutine_Auto(_0024attacker_00241619.freeze(0f));
					if (_0024AItriggered_00241621)
					{
						_0024self__00241622.selectedUnit = null;
						if (!(_0024self__00241622.nextUnitDelay >= 0.35f))
						{
							_0024self__00241622.nextUnitDelay = 0.35f;
						}
					}
					else
					{
						_0024self__00241622.updateAvailableUnitCount();
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal Unit _0024attacker_00241623;

		internal Building _0024defender_00241624;

		internal bool _0024AItriggered_00241625;

		internal MotherBrain _0024self__00241626;

		public _0024capture_00241617(Unit attacker, Building defender, bool AItriggered, MotherBrain self_)
		{
			_0024attacker_00241623 = attacker;
			_0024defender_00241624 = defender;
			_0024AItriggered_00241625 = AItriggered;
			_0024self__00241626 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024attacker_00241623, _0024defender_00241624, _0024AItriggered_00241625, _0024self__00241626);
		}
	}

	[Serializable]
	internal sealed class _0024combat_00241627 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal bool _0024hamedoTriggered_00241628;

			internal Unit _0024tempUnit_00241629;

			internal bool _0024weKilledSomeone_00241630;

			internal int _0024factionArtSet_00241631;

			internal int _0024whichAttackAnimation_00241632;

			internal int _0024damageDone_00241633;

			internal int _0024tempMoneyGain_00241634;

			internal int _0024healAmount_00241635;

			internal Unit _0024attacker_00241636;

			internal Unit _0024defender_00241637;

			internal bool _0024AItriggered_00241638;

			internal MotherBrain _0024self__00241639;

			public _0024(Unit attacker, Unit defender, bool AItriggered, MotherBrain self_)
			{
				_0024attacker_00241636 = attacker;
				_0024defender_00241637 = defender;
				_0024AItriggered_00241638 = AItriggered;
				_0024self__00241639 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024AItriggered_00241638 && !_0024attacker_00241636.canAttack)
					{
						_0024attacker_00241636.turnDone = true;
						_0024self__00241639.StartCoroutine_Auto(_0024attacker_00241636.freeze(0f));
						_0024self__00241639.selectedUnit = null;
						if (!(_0024self__00241639.nextUnitDelay >= 0.1f))
						{
							_0024self__00241639.nextUnitDelay = 0.1f;
						}
						goto IL_1328;
					}
					if (_0024AItriggered_00241638)
					{
						_0024attacker_00241636.calculateDamage(_0024defender_00241637, false);
					}
					_0024self__00241639.combatTutorial = true;
					_0024self__00241639.showBottomRight = false;
					_0024hamedoTriggered_00241628 = false;
					if (_0024defender_00241637.hamedoChance > 0 && UnityEngine.Random.Range(0, 101) <= _0024defender_00241637.hamedoChance && _0024defender_00241637.canCounter && _0024attacker_00241636.isCounterable && _0024self__00241639.validTarget(_0024defender_00241637, _0024attacker_00241636))
					{
						_0024defender_00241637.calculateDamage(_0024attacker_00241636, false);
						_0024tempUnit_00241629 = _0024attacker_00241636;
						_0024attacker_00241636 = _0024defender_00241637;
						_0024defender_00241637 = _0024tempUnit_00241629;
						_0024hamedoTriggered_00241628 = true;
					}
					_0024self__00241639.hitEffectPosition = _0024defender_00241637.myTransform.position + new Vector3(0f, 3.2f, 0f);
					if (_0024AItriggered_00241638)
					{
						_0024self__00241639.cameraCenter(_0024attacker_00241636.myTransform.position);
					}
					_0024weKilledSomeone_00241630 = false;
					_0024self__00241639.combatInProgress = true;
					_0024self__00241639.undoAvailable = false;
					_0024self__00241639.clearSteps();
					_0024self__00241639.attackTextEffect.Stop();
					_0024self__00241639.damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
					_0024attacker_00241636.hideFacingArt();
					if (_0024attacker_00241636.attackFactionArt == -1)
					{
						_0024factionArtSet_00241631 = _0024attacker_00241636.faction;
					}
					else
					{
						_0024factionArtSet_00241631 = _0024attacker_00241636.attackFactionArt;
					}
					if (!(Vector3.Angle(_0024defender_00241637.myTransform.position - _0024attacker_00241636.myTransform.position, new Vector3(0f, 0f, 1f)) > 45f))
					{
						_0024attacker_00241636.facingDirection = FacingDirection.north;
						_0024whichAttackAnimation_00241632 = _0024attacker_00241636.facings[1].attackAnimation;
						_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024attacker_00241636.myTransform.position, _0024factionArtSet_00241631, false);
					}
					else if (!(Vector3.Angle(_0024defender_00241637.myTransform.position - _0024attacker_00241636.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241637.myTransform.position.x <= _0024attacker_00241636.myTransform.position.x))
					{
						_0024attacker_00241636.facingDirection = FacingDirection.east;
						_0024whichAttackAnimation_00241632 = _0024attacker_00241636.facings[2].attackAnimation;
						_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024attacker_00241636.myTransform.position, _0024factionArtSet_00241631, true);
					}
					else if (!(Vector3.Angle(_0024defender_00241637.myTransform.position - _0024attacker_00241636.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241637.myTransform.position.x >= _0024attacker_00241636.myTransform.position.x))
					{
						_0024attacker_00241636.facingDirection = FacingDirection.west;
						_0024whichAttackAnimation_00241632 = _0024attacker_00241636.facings[2].attackAnimation;
						_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024attacker_00241636.myTransform.position, _0024factionArtSet_00241631, false);
					}
					else
					{
						_0024attacker_00241636.facingDirection = FacingDirection.south;
						_0024whichAttackAnimation_00241632 = _0024attacker_00241636.facings[0].attackAnimation;
						_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024attacker_00241636.myTransform.position, _0024factionArtSet_00241631, false);
					}
					result = (Yield(2, new WaitForSeconds(_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].damageDelay)) ? 1 : 0);
					break;
				case 2:
					_0024defender_00241637.jiggle("pulse");
					_0024damageDone_00241633 = UnityEngine.Random.Range(_0024attacker_00241636.minPotential, _0024attacker_00241636.maxPotential + 1);
					if (_0024attacker_00241636.instantKillChance > 0 && UnityEngine.Random.Range(1, 101) <= _0024attacker_00241636.instantKillChance)
					{
						_0024damageDone_00241633 = _0024defender_00241637.health;
					}
					_0024defender_00241637.health -= _0024damageDone_00241633;
					if (!(_0024attacker_00241636.moneyOnHit <= 0f))
					{
						_0024tempMoneyGain_00241634 = (int)((float)_0024damageDone_00241633 * _0024attacker_00241636.moneyOnHit);
						_0024self__00241639.money[_0024attacker_00241636.faction - 1] = _0024self__00241639.money[_0024attacker_00241636.faction - 1] + _0024tempMoneyGain_00241634;
					}
					if (!(_0024attacker_00241636.healOnHit <= 0f))
					{
						_0024healAmount_00241635 = (int)((float)_0024damageDone_00241633 * _0024attacker_00241636.healOnHit);
						_0024attacker_00241636.health += _0024healAmount_00241635;
						_0024attacker_00241636.updateHealthBar();
					}
					if (_0024defender_00241637.health <= 0)
					{
						_0024defender_00241637.freezeAnimations();
					}
					_0024defender_00241637.updateHealthBar();
					_0024self__00241639.damageNumbersText[0].text = _0024damageDone_00241633.ToString();
					_0024self__00241639.damageNumbersText[1].text = _0024damageDone_00241633.ToString();
					_0024self__00241639.damageNumbers.Play(_0024defender_00241637.myTransform.position);
					result = (Yield(3, new WaitForSeconds(_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].finishDelay)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Stop();
					if (_0024attacker_00241636.restPoseAfterAttack)
					{
						_0024attacker_00241636.facingDirection = _0024attacker_00241636.restingFacing;
					}
					_0024attacker_00241636.updateFacingArt();
					if (_0024defender_00241637.health > 0 && _0024defender_00241637.canCounter && _0024attacker_00241636.isCounterable && _0024self__00241639.validTarget(_0024defender_00241637, _0024attacker_00241636) && _0024self__00241639.validCounter(_0024attacker_00241636, _0024defender_00241637))
					{
						_0024self__00241639.hitEffectPosition = _0024attacker_00241636.myTransform.position + new Vector3(0f, 3.2f, 0f);
						_0024defender_00241637.calculateDamage(_0024attacker_00241636, true);
						_0024defender_00241637.hideFacingArt();
						if (_0024defender_00241637.attackFactionArt == -1)
						{
							_0024factionArtSet_00241631 = _0024defender_00241637.faction;
						}
						else
						{
							_0024factionArtSet_00241631 = _0024defender_00241637.attackFactionArt;
						}
						if (!(Vector3.Angle(_0024attacker_00241636.myTransform.position - _0024defender_00241637.myTransform.position, new Vector3(0f, 0f, 1f)) > 45f))
						{
							_0024defender_00241637.facingDirection = FacingDirection.north;
							_0024whichAttackAnimation_00241632 = _0024defender_00241637.facings[1].attackAnimation;
							_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024defender_00241637.myTransform.position, _0024factionArtSet_00241631, false);
						}
						else if (!(Vector3.Angle(_0024attacker_00241636.myTransform.position - _0024defender_00241637.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024attacker_00241636.myTransform.position.x <= _0024defender_00241637.myTransform.position.x))
						{
							_0024defender_00241637.facingDirection = FacingDirection.east;
							_0024whichAttackAnimation_00241632 = _0024defender_00241637.facings[2].attackAnimation;
							_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024defender_00241637.myTransform.position, _0024factionArtSet_00241631, true);
						}
						else if (!(Vector3.Angle(_0024attacker_00241636.myTransform.position - _0024defender_00241637.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024attacker_00241636.myTransform.position.x >= _0024defender_00241637.myTransform.position.x))
						{
							_0024defender_00241637.facingDirection = FacingDirection.west;
							_0024whichAttackAnimation_00241632 = _0024defender_00241637.facings[2].attackAnimation;
							_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024defender_00241637.myTransform.position, _0024factionArtSet_00241631, false);
						}
						else
						{
							_0024defender_00241637.facingDirection = FacingDirection.south;
							_0024whichAttackAnimation_00241632 = _0024defender_00241637.facings[0].attackAnimation;
							_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Play(_0024defender_00241637.myTransform.position, _0024factionArtSet_00241631, false);
						}
						result = (Yield(4, new WaitForSeconds(_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].damageDelay)) ? 1 : 0);
						break;
					}
					if (_0024defender_00241637.health <= 0)
					{
						_0024weKilledSomeone_00241630 = true;
						if (_0024attacker_00241636.faction == 1)
						{
							_0024self__00241639.killsByPlayer++;
						}
						else if (_0024defender_00241637.faction == 1)
						{
							_0024self__00241639.deathsByPlayer++;
						}
						result = (((!_0024attacker_00241636.stealMachines || !_0024defender_00241637.isMechanical) ? Yield(8, new WaitForSeconds(0.35f)) : Yield(7, new WaitForSeconds(0.35f))) ? 1 : 0);
						break;
					}
					goto IL_1187;
				case 4:
					_0024attacker_00241636.jiggle("pulse");
					_0024damageDone_00241633 = UnityEngine.Random.Range(_0024defender_00241637.minPotential, _0024defender_00241637.maxPotential + 1);
					if (_0024defender_00241637.instantKillChance > 0 && UnityEngine.Random.Range(1, 101) <= _0024defender_00241637.instantKillChance)
					{
						_0024damageDone_00241633 = _0024attacker_00241636.health;
					}
					_0024attacker_00241636.health -= _0024damageDone_00241633;
					if (!(_0024defender_00241637.moneyOnHit <= 0f))
					{
						_0024tempMoneyGain_00241634 = (int)((float)_0024damageDone_00241633 * _0024defender_00241637.moneyOnHit);
						_0024self__00241639.money[_0024defender_00241637.faction - 1] = _0024self__00241639.money[_0024defender_00241637.faction - 1] + _0024tempMoneyGain_00241634;
					}
					if (!(_0024defender_00241637.healOnHit <= 0f))
					{
						_0024healAmount_00241635 = (int)((float)_0024damageDone_00241633 * _0024defender_00241637.healOnHit);
						_0024defender_00241637.health += _0024healAmount_00241635;
						_0024defender_00241637.updateHealthBar();
					}
					if (_0024attacker_00241636.health <= 0)
					{
						_0024attacker_00241636.freezeAnimations();
					}
					_0024attacker_00241636.updateHealthBar();
					_0024self__00241639.damageNumbersText[0].text = _0024damageDone_00241633.ToString();
					_0024self__00241639.damageNumbersText[1].text = _0024damageDone_00241633.ToString();
					_0024self__00241639.damageNumbers.Play(_0024attacker_00241636.myTransform.position);
					result = (Yield(5, new WaitForSeconds(_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].finishDelay)) ? 1 : 0);
					break;
				case 5:
					_0024self__00241639.attackAnimationList[_0024whichAttackAnimation_00241632].Stop();
					_0024defender_00241637.updateFacingArt();
					if (_0024attacker_00241636.health <= 0)
					{
						result = (Yield(6, new WaitForSeconds(0.35f)) ? 1 : 0);
						break;
					}
					goto IL_1187;
				case 6:
					if (_0024attacker_00241636.faction == 1)
					{
						_0024self__00241639.deathsByPlayer++;
					}
					else if (_0024defender_00241637.faction == 1)
					{
						_0024self__00241639.killsByPlayer++;
					}
					if (_0024defender_00241637.gatheringPower)
					{
						_0024defender_00241637.gatheringPowerStacks++;
					}
					if (_0024defender_00241637.healOnKill > 0)
					{
						_0024defender_00241637.health += _0024defender_00241637.healOnKill;
						_0024defender_00241637.updateHealthBar();
					}
					if (_0024defender_00241637.bountyValue > 0)
					{
						_0024self__00241639.StartCoroutine_Auto(_0024self__00241639.gainMoney(_0024defender_00241637.bountyValue, _0024defender_00241637.faction));
					}
					if (_0024defender_00241637.unitType == UnitType.ghast || _0024defender_00241637.unitType == UnitType.warlock || (_0024defender_00241637.conversion > 0 && UnityEngine.Random.Range(1, 101) <= _0024defender_00241637.conversion))
					{
						_0024self__00241639.StartCoroutine_Auto(_0024attacker_00241636.die(_0024defender_00241637));
					}
					else
					{
						_0024self__00241639.StartCoroutine_Auto(_0024attacker_00241636.die(null));
					}
					if (_0024AItriggered_00241638)
					{
						_0024self__00241639.nextUnitDelay = 1.3f;
					}
					goto IL_1187;
				case 7:
					_0024defender_00241637.faction = _0024attacker_00241636.faction;
					_0024defender_00241637.health = 30;
					_0024defender_00241637.updateFactionArt();
					_0024defender_00241637.updateHealthBar();
					_0024defender_00241637.thawAnimations();
					goto IL_116c;
				case 8:
					if (_0024attacker_00241636.gatheringPower)
					{
						_0024attacker_00241636.gatheringPowerStacks++;
					}
					if (_0024attacker_00241636.healOnKill > 0)
					{
						_0024attacker_00241636.health += _0024attacker_00241636.healOnKill;
						_0024attacker_00241636.updateHealthBar();
					}
					if (_0024attacker_00241636.bountyValue > 0)
					{
						_0024self__00241639.StartCoroutine_Auto(_0024self__00241639.gainMoney(_0024attacker_00241636.bountyValue, _0024attacker_00241636.faction));
					}
					if (_0024attacker_00241636.airBountyValue > 0 && (_0024defender_00241637.unitType == UnitType.biplane || _0024defender_00241637.unitType == UnitType.zeppelin || _0024defender_00241637.unitType == UnitType.gyrocopter || _0024defender_00241637.unitType == UnitType.dutch))
					{
						_0024self__00241639.StartCoroutine_Auto(_0024self__00241639.gainMoney(_0024attacker_00241636.airBountyValue, _0024attacker_00241636.faction));
					}
					if (_0024attacker_00241636.unitType == UnitType.ghast || _0024attacker_00241636.unitType == UnitType.warlock || (_0024attacker_00241636.conversion > 0 && UnityEngine.Random.Range(1, 101) <= _0024attacker_00241636.conversion))
					{
						_0024self__00241639.StartCoroutine_Auto(_0024defender_00241637.die(_0024attacker_00241636));
					}
					else
					{
						_0024self__00241639.StartCoroutine_Auto(_0024defender_00241637.die(null));
					}
					goto IL_116c;
				case 1:
					{
						result = 0;
						break;
					}
					IL_1328:
					YieldDefault(1);
					goto case 1;
					IL_116c:
					if (_0024AItriggered_00241638)
					{
						_0024self__00241639.nextUnitDelay = 1.3f;
					}
					goto IL_1187;
					IL_1187:
					_0024self__00241639.combatInProgress = false;
					if (_0024hamedoTriggered_00241628)
					{
						_0024tempUnit_00241629 = _0024attacker_00241636;
						_0024attacker_00241636 = _0024defender_00241637;
						_0024defender_00241637 = _0024tempUnit_00241629;
					}
					if ((bool)_0024attacker_00241636)
					{
						_0024attacker_00241636.facingDirection = _0024attacker_00241636.restingFacing;
						_0024attacker_00241636.updateFacingArt();
						if (_0024attacker_00241636.valentine && _0024attacker_00241636.bonusTurns > 0)
						{
							_0024attacker_00241636.canAttack = false;
							_0024attacker_00241636.bonusTurns = 0;
						}
						else if (_0024weKilledSomeone_00241630 && _0024attacker_00241636.multikill && _0024attacker_00241636.bonusTurns > 0)
						{
							_0024attacker_00241636.bonusTurns--;
						}
						else
						{
							_0024attacker_00241636.turnDone = true;
							_0024self__00241639.StartCoroutine_Auto(_0024attacker_00241636.freeze(0f));
						}
					}
					if ((bool)_0024defender_00241637)
					{
						_0024defender_00241637.facingDirection = _0024defender_00241637.restingFacing;
						_0024defender_00241637.updateFacingArt();
					}
					if (_0024AItriggered_00241638)
					{
						_0024self__00241639.selectedUnit = null;
						if (!(_0024self__00241639.nextUnitDelay >= 0.35f))
						{
							_0024self__00241639.nextUnitDelay = 0.35f;
						}
					}
					else
					{
						_0024self__00241639.updateAvailableUnitCount();
					}
					_0024self__00241639.showTurnEnd();
					goto IL_1328;
				}
				return (byte)result != 0;
			}
		}

		internal Unit _0024attacker_00241640;

		internal Unit _0024defender_00241641;

		internal bool _0024AItriggered_00241642;

		internal MotherBrain _0024self__00241643;

		public _0024combat_00241627(Unit attacker, Unit defender, bool AItriggered, MotherBrain self_)
		{
			_0024attacker_00241640 = attacker;
			_0024defender_00241641 = defender;
			_0024AItriggered_00241642 = AItriggered;
			_0024self__00241643 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024attacker_00241640, _0024defender_00241641, _0024AItriggered_00241642, _0024self__00241643);
		}
	}

	[Serializable]
	internal sealed class _0024destroyCliff_00241644 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024whichAttackAnimation_00241645;

			internal Unit _0024attacker_00241646;

			internal Tile _0024defender_00241647;

			internal MotherBrain _0024self__00241648;

			public _0024(Unit attacker, Tile defender, MotherBrain self_)
			{
				_0024attacker_00241646 = attacker;
				_0024defender_00241647 = defender;
				_0024self__00241648 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241648.showBottomRight = false;
					_0024self__00241648.hitEffectPosition = _0024defender_00241647.myTransform.position + new Vector3(0f, 3.2f, 0f);
					_0024self__00241648.combatInProgress = true;
					_0024self__00241648.undoAvailable = false;
					_0024self__00241648.clearSteps();
					_0024self__00241648.attackTextEffect.Stop();
					_0024self__00241648.damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
					_0024attacker_00241646.hideFacingArt();
					if (!(Vector3.Angle(_0024defender_00241647.myTransform.position - _0024attacker_00241646.myTransform.position, new Vector3(0f, 0f, 1f)) > 45f))
					{
						_0024attacker_00241646.facingDirection = FacingDirection.north;
						_0024whichAttackAnimation_00241645 = _0024attacker_00241646.facings[1].attackAnimation;
						_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].Play(_0024attacker_00241646.myTransform.position, _0024attacker_00241646.faction, false);
					}
					else if (!(Vector3.Angle(_0024defender_00241647.myTransform.position - _0024attacker_00241646.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241647.myTransform.position.x <= _0024attacker_00241646.myTransform.position.x))
					{
						_0024attacker_00241646.facingDirection = FacingDirection.east;
						_0024whichAttackAnimation_00241645 = _0024attacker_00241646.facings[2].attackAnimation;
						_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].Play(_0024attacker_00241646.myTransform.position, _0024attacker_00241646.faction, true);
					}
					else if (!(Vector3.Angle(_0024defender_00241647.myTransform.position - _0024attacker_00241646.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241647.myTransform.position.x >= _0024attacker_00241646.myTransform.position.x))
					{
						_0024attacker_00241646.facingDirection = FacingDirection.west;
						_0024whichAttackAnimation_00241645 = _0024attacker_00241646.facings[2].attackAnimation;
						_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].Play(_0024attacker_00241646.myTransform.position, _0024attacker_00241646.faction, false);
					}
					else
					{
						_0024attacker_00241646.facingDirection = FacingDirection.south;
						_0024whichAttackAnimation_00241645 = _0024attacker_00241646.facings[0].attackAnimation;
						_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].Play(_0024attacker_00241646.myTransform.position, _0024attacker_00241646.faction, false);
					}
					result = (Yield(2, new WaitForSeconds(_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].damageDelay)) ? 1 : 0);
					break;
				case 2:
					_0024defender_00241647.terrain = TerrainType.rubble;
					_0024self__00241648.drawTerrain();
					result = (Yield(3, new WaitForSeconds(_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].finishDelay)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241648.attackAnimationList[_0024whichAttackAnimation_00241645].Stop();
					if (_0024attacker_00241646.restPoseAfterAttack)
					{
						_0024attacker_00241646.facingDirection = _0024attacker_00241646.restingFacing;
					}
					_0024attacker_00241646.updateFacingArt();
					_0024self__00241648.combatInProgress = false;
					if ((bool)_0024attacker_00241646)
					{
						_0024attacker_00241646.facingDirection = _0024attacker_00241646.restingFacing;
						_0024attacker_00241646.updateFacingArt();
						_0024attacker_00241646.turnDone = true;
						_0024self__00241648.StartCoroutine_Auto(_0024attacker_00241646.freeze(0f));
					}
					_0024self__00241648.updateAvailableUnitCount();
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Unit _0024attacker_00241649;

		internal Tile _0024defender_00241650;

		internal MotherBrain _0024self__00241651;

		public _0024destroyCliff_00241644(Unit attacker, Tile defender, MotherBrain self_)
		{
			_0024attacker_00241649 = attacker;
			_0024defender_00241650 = defender;
			_0024self__00241651 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024attacker_00241649, _0024defender_00241650, _0024self__00241651);
		}
	}

	[Serializable]
	internal sealed class _0024heal_00241652 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241653;

			internal int _0024i2_00241654;

			internal int _0024damageDone_00241655;

			internal Unit _0024attacker_00241656;

			internal Unit _0024defender_00241657;

			internal bool _0024AItriggered_00241658;

			internal MotherBrain _0024self__00241659;

			public _0024(Unit attacker, Unit defender, bool AItriggered, MotherBrain self_)
			{
				_0024attacker_00241656 = attacker;
				_0024defender_00241657 = defender;
				_0024AItriggered_00241658 = AItriggered;
				_0024self__00241659 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241659.showBottomRight = false;
					_0024self__00241659.hitEffectPosition = _0024defender_00241657.myTransform.position + new Vector3(0f, 3.2f, 0f);
					if (_0024AItriggered_00241658)
					{
						_0024self__00241659.cameraCenter(_0024attacker_00241656.myTransform.position);
						_0024attacker_00241656.calculateHealing(_0024defender_00241657);
					}
					_0024self__00241659.combatInProgress = true;
					_0024self__00241659.undoAvailable = false;
					_0024self__00241659.clearSteps();
					_0024self__00241659.assistTextEffect.Stop();
					_0024self__00241659.damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
					_0024attacker_00241656.popUp();
					for (_0024i_00241653 = 0; _0024i_00241653 < Extensions.get_length((Array)_0024attacker_00241656.facings); _0024i_00241653++)
					{
						for (_0024i2_00241654 = 0; _0024i2_00241654 < Extensions.get_length((Array)_0024attacker_00241656.facings[_0024i_00241653].animator); _0024i2_00241654++)
						{
							_0024attacker_00241656.facings[_0024i_00241653].animator[_0024i2_00241654].speed = 2f;
						}
					}
					if (!(Vector3.Angle(_0024defender_00241657.myTransform.position - _0024attacker_00241656.myTransform.position, new Vector3(0f, 0f, 1f)) > 45f))
					{
						_0024attacker_00241656.jiggle("assistN");
						_0024attacker_00241656.facingDirection = FacingDirection.north;
					}
					else if (!(Vector3.Angle(_0024defender_00241657.myTransform.position - _0024attacker_00241656.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241657.myTransform.position.x <= _0024attacker_00241656.myTransform.position.x))
					{
						_0024attacker_00241656.jiggle("assistE");
						_0024attacker_00241656.facingDirection = FacingDirection.east;
					}
					else if (!(Vector3.Angle(_0024defender_00241657.myTransform.position - _0024attacker_00241656.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241657.myTransform.position.x >= _0024attacker_00241656.myTransform.position.x))
					{
						_0024attacker_00241656.jiggle("assistW");
						_0024attacker_00241656.facingDirection = FacingDirection.west;
					}
					else
					{
						_0024attacker_00241656.jiggle("assistS");
						_0024attacker_00241656.facingDirection = FacingDirection.south;
					}
					_0024attacker_00241656.updateFacingArt();
					result = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					if (_0024defender_00241657.isMechanical)
					{
						_0024self__00241659.soundPool.Play(37);
					}
					else
					{
						_0024self__00241659.soundPool.Play(9);
					}
					_0024self__00241659.globalEffects[12].Play(_0024defender_00241657.myTransform.position);
					result = (Yield(3, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 3:
					_0024defender_00241657.jiggle("pulse");
					_0024damageDone_00241655 = UnityEngine.Random.Range(_0024attacker_00241656.minPotential, _0024attacker_00241656.maxPotential + 1);
					if (_0024attacker_00241656.instantHealChance > 0 && UnityEngine.Random.Range(1, 101) <= _0024attacker_00241656.instantHealChance)
					{
						_0024damageDone_00241655 = 100 - _0024defender_00241657.health;
					}
					_0024defender_00241657.health += _0024damageDone_00241655;
					_0024defender_00241657.updateHealthBar();
					if (_0024attacker_00241656.snakeOilOnHeal)
					{
						if (_0024defender_00241657.snakeOilTurns == 0 && _0024defender_00241657.bonusMovementWhileOiled > 0)
						{
							_0024defender_00241657.movementRange += _0024defender_00241657.bonusMovementWhileOiled;
						}
						_0024defender_00241657.snakeOilTurns = _0024attacker_00241656.snakeOilBaseTurns;
						_0024defender_00241657.snakeOilPower = _0024attacker_00241656.snakeOilBasePower;
					}
					if (!(_0024attacker_00241656.bonusSelfHeal <= 0f))
					{
						_0024attacker_00241656.health = (int)((float)_0024attacker_00241656.health + (float)_0024damageDone_00241655 * _0024attacker_00241656.bonusSelfHeal);
						_0024attacker_00241656.updateHealthBar();
					}
					_0024self__00241659.healingNumbersText[0].text = _0024damageDone_00241655.ToString();
					_0024self__00241659.healingNumbersText[1].text = _0024damageDone_00241655.ToString();
					_0024self__00241659.healingNumbers.Play(_0024defender_00241657.myTransform.position);
					result = (Yield(4, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 4:
					_0024attacker_00241656.popDown();
					for (_0024i_00241653 = 0; _0024i_00241653 < Extensions.get_length((Array)_0024attacker_00241656.facings); _0024i_00241653++)
					{
						for (_0024i2_00241654 = 0; _0024i2_00241654 < Extensions.get_length((Array)_0024attacker_00241656.facings[_0024i_00241653].animator); _0024i2_00241654++)
						{
							_0024attacker_00241656.facings[_0024i_00241653].animator[_0024i2_00241654].speed = 1f;
						}
					}
					_0024self__00241659.combatInProgress = false;
					if ((bool)_0024attacker_00241656)
					{
						_0024attacker_00241656.facingDirection = _0024attacker_00241656.restingFacing;
						_0024attacker_00241656.updateFacingArt();
						if (_0024attacker_00241656.valentine && _0024attacker_00241656.bonusTurns > 0)
						{
							_0024attacker_00241656.canAssistHumans = false;
							_0024attacker_00241656.healer = false;
							_0024attacker_00241656.bonusTurns = 0;
						}
						else
						{
							_0024attacker_00241656.turnDone = true;
							_0024self__00241659.StartCoroutine_Auto(_0024attacker_00241656.freeze(0f));
						}
					}
					if ((bool)_0024defender_00241657)
					{
						_0024defender_00241657.facingDirection = _0024defender_00241657.restingFacing;
						_0024defender_00241657.updateFacingArt();
					}
					if (_0024AItriggered_00241658)
					{
						_0024self__00241659.selectedUnit = null;
						if (!(_0024self__00241659.nextUnitDelay >= 0.35f))
						{
							_0024self__00241659.nextUnitDelay = 0.35f;
						}
					}
					else
					{
						_0024self__00241659.updateAvailableUnitCount();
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

		internal Unit _0024attacker_00241660;

		internal Unit _0024defender_00241661;

		internal bool _0024AItriggered_00241662;

		internal MotherBrain _0024self__00241663;

		public _0024heal_00241652(Unit attacker, Unit defender, bool AItriggered, MotherBrain self_)
		{
			_0024attacker_00241660 = attacker;
			_0024defender_00241661 = defender;
			_0024AItriggered_00241662 = AItriggered;
			_0024self__00241663 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024attacker_00241660, _0024defender_00241661, _0024AItriggered_00241662, _0024self__00241663);
		}
	}

	[Serializable]
	internal sealed class _0024buff_00241664 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241665;

			internal int _0024i2_00241666;

			internal Unit _0024attacker_00241667;

			internal Unit _0024defender_00241668;

			internal bool _0024AItriggered_00241669;

			internal MotherBrain _0024self__00241670;

			public _0024(Unit attacker, Unit defender, bool AItriggered, MotherBrain self_)
			{
				_0024attacker_00241667 = attacker;
				_0024defender_00241668 = defender;
				_0024AItriggered_00241669 = AItriggered;
				_0024self__00241670 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241670.showBottomRight = false;
					_0024self__00241670.hitEffectPosition = _0024defender_00241668.myTransform.position + new Vector3(0f, 3.2f, 0f);
					if (_0024AItriggered_00241669)
					{
						_0024self__00241670.cameraCenter(_0024attacker_00241667.myTransform.position);
					}
					_0024self__00241670.combatInProgress = true;
					_0024self__00241670.undoAvailable = false;
					_0024self__00241670.clearSteps();
					_0024self__00241670.assistTextEffect.Stop();
					_0024self__00241670.damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
					_0024attacker_00241667.popUp();
					for (_0024i_00241665 = 0; _0024i_00241665 < Extensions.get_length((Array)_0024attacker_00241667.facings); _0024i_00241665++)
					{
						for (_0024i2_00241666 = 0; _0024i2_00241666 < Extensions.get_length((Array)_0024attacker_00241667.facings[_0024i_00241665].animator); _0024i2_00241666++)
						{
							_0024attacker_00241667.facings[_0024i_00241665].animator[_0024i2_00241666].speed = 2f;
						}
					}
					if (!(Vector3.Angle(_0024defender_00241668.myTransform.position - _0024attacker_00241667.myTransform.position, new Vector3(0f, 0f, 1f)) > 45f))
					{
						_0024attacker_00241667.jiggle("assistN");
						_0024attacker_00241667.facingDirection = FacingDirection.north;
					}
					else if (!(Vector3.Angle(_0024defender_00241668.myTransform.position - _0024attacker_00241667.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241668.myTransform.position.x <= _0024attacker_00241667.myTransform.position.x))
					{
						_0024attacker_00241667.jiggle("assistE");
						_0024attacker_00241667.facingDirection = FacingDirection.east;
					}
					else if (!(Vector3.Angle(_0024defender_00241668.myTransform.position - _0024attacker_00241667.myTransform.position, new Vector3(0f, 0f, 1f)) > 135f) && !(_0024defender_00241668.myTransform.position.x >= _0024attacker_00241667.myTransform.position.x))
					{
						_0024attacker_00241667.jiggle("assistW");
						_0024attacker_00241667.facingDirection = FacingDirection.west;
					}
					else
					{
						_0024attacker_00241667.jiggle("assistS");
						_0024attacker_00241667.facingDirection = FacingDirection.south;
					}
					_0024attacker_00241667.updateFacingArt();
					result = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241670.soundPool.Play(38);
					_0024self__00241670.globalEffects[13].Play(_0024defender_00241668.myTransform.position);
					result = (Yield(3, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 3:
					_0024defender_00241668.jiggle("pulse");
					if (_0024defender_00241668.snakeOilTurns == 0 && _0024defender_00241668.bonusMovementWhileOiled > 0)
					{
						_0024defender_00241668.movementRange += _0024defender_00241668.bonusMovementWhileOiled;
					}
					_0024defender_00241668.snakeOilTurns = _0024attacker_00241667.snakeOilBaseTurns;
					_0024defender_00241668.snakeOilPower = _0024attacker_00241667.snakeOilBasePower;
					if (_0024attacker_00241667.snakeOilHealing > 0)
					{
						_0024defender_00241668.health += _0024attacker_00241667.snakeOilHealing;
						_0024defender_00241668.updateHealthBar();
					}
					result = (Yield(4, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 4:
					_0024attacker_00241667.popDown();
					for (_0024i_00241665 = 0; _0024i_00241665 < Extensions.get_length((Array)_0024attacker_00241667.facings); _0024i_00241665++)
					{
						for (_0024i2_00241666 = 0; _0024i2_00241666 < Extensions.get_length((Array)_0024attacker_00241667.facings[_0024i_00241665].animator); _0024i2_00241666++)
						{
							_0024attacker_00241667.facings[_0024i_00241665].animator[_0024i2_00241666].speed = 1f;
						}
					}
					_0024self__00241670.combatInProgress = false;
					if ((bool)_0024attacker_00241667)
					{
						_0024attacker_00241667.facingDirection = _0024attacker_00241667.restingFacing;
						_0024attacker_00241667.updateFacingArt();
						_0024attacker_00241667.turnDone = true;
						_0024self__00241670.StartCoroutine_Auto(_0024attacker_00241667.freeze(0f));
					}
					if ((bool)_0024defender_00241668)
					{
						_0024defender_00241668.facingDirection = _0024defender_00241668.restingFacing;
						_0024defender_00241668.updateFacingArt();
					}
					if (_0024AItriggered_00241669)
					{
						_0024self__00241670.selectedUnit = null;
						if (!(_0024self__00241670.nextUnitDelay >= 0.35f))
						{
							_0024self__00241670.nextUnitDelay = 0.35f;
						}
					}
					else
					{
						_0024self__00241670.updateAvailableUnitCount();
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

		internal Unit _0024attacker_00241671;

		internal Unit _0024defender_00241672;

		internal bool _0024AItriggered_00241673;

		internal MotherBrain _0024self__00241674;

		public _0024buff_00241664(Unit attacker, Unit defender, bool AItriggered, MotherBrain self_)
		{
			_0024attacker_00241671 = attacker;
			_0024defender_00241672 = defender;
			_0024AItriggered_00241673 = AItriggered;
			_0024self__00241674 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024attacker_00241671, _0024defender_00241672, _0024AItriggered_00241673, _0024self__00241674);
		}
	}

	[Serializable]
	internal sealed class _0024finalizePurchase_00241675 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MotherBrain _0024self__00241676;

			public _0024(MotherBrain self_)
			{
				_0024self__00241676 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241676.clearSteps();
					_0024self__00241676.money[_0024self__00241676.activeFaction - 1] = _0024self__00241676.money[_0024self__00241676.activeFaction - 1] - _0024self__00241676.truePrice;
					_0024self__00241676.soundPool.Play(39);
					_0024self__00241676.selectedUnit.myTile.building.jiggle("pulse");
					_0024self__00241676.selectedUnit.myTile.unit = null;
					_0024self__00241676.lockInput = true;
					_0024self__00241676.UpdateMasterUnitArray();
					_0024self__00241676.selectedUnit.myTransform.position = _0024self__00241676.selectedUnit.myTile.myTransform.position;
					result = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241676.moveInProgress = true;
					_0024self__00241676.selectedUnit.animationPath[0] = _0024self__00241676.selectedTile;
					_0024self__00241676.selectedUnit.walkPath();
					_0024self__00241676.selectedTile.unit = _0024self__00241676.selectedUnit;
					_0024self__00241676.selectedUnit.myTile = _0024self__00241676.selectedTile;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241677;

		public _0024finalizePurchase_00241675(MotherBrain self_)
		{
			_0024self__00241677 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241677);
		}
	}

	[Serializable]
	internal sealed class _0024finalizeAIPurchase_00241678 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Unit _0024theUnit_00241679;

			internal Tile _0024tileToWalkTo_00241680;

			internal MotherBrain _0024self__00241681;

			public _0024(Unit theUnit, Tile tileToWalkTo, MotherBrain self_)
			{
				_0024theUnit_00241679 = theUnit;
				_0024tileToWalkTo_00241680 = tileToWalkTo;
				_0024self__00241681 = self_;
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
					_0024self__00241681.moveInProgress = true;
					_0024theUnit_00241679.animationPath[0] = _0024tileToWalkTo_00241680;
					_0024theUnit_00241679.walkPath();
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Unit _0024theUnit_00241682;

		internal Tile _0024tileToWalkTo_00241683;

		internal MotherBrain _0024self__00241684;

		public _0024finalizeAIPurchase_00241678(Unit theUnit, Tile tileToWalkTo, MotherBrain self_)
		{
			_0024theUnit_00241682 = theUnit;
			_0024tileToWalkTo_00241683 = tileToWalkTo;
			_0024self__00241684 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024theUnit_00241682, _0024tileToWalkTo_00241683, _0024self__00241684);
		}
	}

	[Serializable]
	internal sealed class _0024openUnitPurchaseUI_00241685 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024nextSlot_00241686;

			internal int _0024i_00241687;

			internal bool _0024havePermission_00241688;

			internal int _0024i2_00241689;

			internal int _0024whichPreview_00241690;

			internal LegendEnum _0024activeLegend_00241691;

			internal float _0024_00241215_00241692;

			internal Vector3 _0024_00241216_00241693;

			internal float _0024_00241217_00241694;

			internal Vector3 _0024_00241218_00241695;

			internal float _0024_00241219_00241696;

			internal Vector3 _0024_00241220_00241697;

			internal float _0024_00241221_00241698;

			internal Vector3 _0024_00241222_00241699;

			internal float _0024_00241223_00241700;

			internal Vector3 _0024_00241224_00241701;

			internal Building _0024whichBuilding_00241702;

			internal MotherBrain _0024self__00241703;

			public _0024(Building whichBuilding, MotherBrain self_)
			{
				_0024whichBuilding_00241702 = whichBuilding;
				_0024self__00241703 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241703.consideringPurchase = null;
					_0024nextSlot_00241686 = 0;
					_0024self__00241703.soundPool.Play(2);
					_0024whichBuilding_00241702.jiggle("pulse");
					_0024self__00241703.unitPurchaseMode = true;
					_0024self__00241703.showBottomRight = false;
					_0024self__00241703.cameraCenter(_0024self__00241703.selectedTile.myTransform.position);
					result = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241703.showCancelButton = true;
					_0024self__00241703.unitPurchaseAnchor.localScale = new Vector3(0.8f, 0.8f, 0.8f);
					for (_0024i_00241687 = 0; _0024i_00241687 < Extensions.get_length((Array)_0024whichBuilding_00241702.buildableUnits); _0024i_00241687++)
					{
						_0024havePermission_00241688 = false;
						for (_0024i2_00241689 = 0; _0024i2_00241689 < Extensions.get_length((Array)_0024self__00241703.unitPermissions); _0024i2_00241689++)
						{
							if (_0024whichBuilding_00241702.buildableUnits[_0024i_00241687] == _0024self__00241703.unitPermissions[_0024i2_00241689].whichUnit && _0024self__00241703.unitPermissions[_0024i2_00241689].allowed[_0024self__00241703.activeFaction - 1])
							{
								_0024havePermission_00241688 = true;
							}
						}
						if (_0024havePermission_00241688)
						{
							_0024whichPreview_00241690 = (int)_0024whichBuilding_00241702.buildableUnits[_0024i_00241687];
							if (_0024whichPreview_00241690 == 30)
							{
								_0024activeLegend_00241691 = _0024self__00241703.legends[_0024self__00241703.activeFaction - 1];
								if ((int)_0024activeLegend_00241691 < 0 || (int)_0024activeLegend_00241691 >= Extensions.get_length((Array)_0024self__00241703.DB.legends))
								{
									_0024havePermission_00241688 = false;
								}
								else
								{
									_0024whichPreview_00241690 = _0024self__00241703.DB.legends[(int)_0024activeLegend_00241691].unitPrefab;
								}
								if (_0024whichBuilding_00241702.buildingType != _0024self__00241703.unitPreviews[_0024whichPreview_00241690].buildsAt)
								{
									_0024havePermission_00241688 = false;
								}
								for (_0024i2_00241689 = 0; _0024i2_00241689 < Extensions.get_length((Array)_0024self__00241703.masterUnitArray); _0024i2_00241689++)
								{
									if ((bool)_0024self__00241703.masterUnitArray[_0024i2_00241689] && _0024self__00241703.masterUnitArray[_0024i2_00241689].faction == _0024self__00241703.activeFaction && _0024self__00241703.masterUnitArray[_0024i2_00241689].legend)
									{
										_0024havePermission_00241688 = false;
									}
								}
							}
							if (_0024havePermission_00241688)
							{
								_0024self__00241703.unitPurchaseSlots[_0024nextSlot_00241686].claimPreview(_0024self__00241703.unitPreviews[_0024whichPreview_00241690], _0024self__00241703.activeFaction);
								_0024nextSlot_00241686++;
							}
						}
					}
					if (_0024nextSlot_00241686 > 6)
					{
						float num = (_0024_00241219_00241696 = 1.274999f);
						Vector3 vector = (_0024_00241220_00241697 = _0024self__00241703.firstRow.localPosition);
						float num2 = (_0024_00241220_00241697.z = _0024_00241219_00241696);
						Vector3 vector2 = (_0024self__00241703.firstRow.localPosition = _0024_00241220_00241697);
						float num3 = (_0024_00241221_00241698 = -3.75f);
						Vector3 vector4 = (_0024_00241222_00241699 = _0024self__00241703.firstRow.localPosition);
						float num4 = (_0024_00241222_00241699.x = _0024_00241221_00241698);
						Vector3 vector5 = (_0024self__00241703.firstRow.localPosition = _0024_00241222_00241699);
						float num5 = (_0024_00241223_00241700 = 0f - (float)(_0024nextSlot_00241686 - 7) * 0.75f);
						Vector3 vector7 = (_0024_00241224_00241701 = _0024self__00241703.secondRow.localPosition);
						float num6 = (_0024_00241224_00241701.x = _0024_00241223_00241700);
						Vector3 vector8 = (_0024self__00241703.secondRow.localPosition = _0024_00241224_00241701);
					}
					else
					{
						float num7 = (_0024_00241215_00241692 = 0.69f);
						Vector3 vector10 = (_0024_00241216_00241693 = _0024self__00241703.firstRow.localPosition);
						float num8 = (_0024_00241216_00241693.z = _0024_00241215_00241692);
						Vector3 vector11 = (_0024self__00241703.firstRow.localPosition = _0024_00241216_00241693);
						float num9 = (_0024_00241217_00241694 = 0f - (float)(_0024nextSlot_00241686 - 1) * 0.75f);
						Vector3 vector13 = (_0024_00241218_00241695 = _0024self__00241703.firstRow.localPosition);
						float num10 = (_0024_00241218_00241695.x = _0024_00241217_00241694);
						Vector3 vector14 = (_0024self__00241703.firstRow.localPosition = _0024_00241218_00241695);
					}
					_0024self__00241703.unitPurchaseAnchor.localScale = new Vector3(0f, 0f, 0f);
					_0024self__00241703.showUnitPurchaseWindow = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Building _0024whichBuilding_00241704;

		internal MotherBrain _0024self__00241705;

		public _0024openUnitPurchaseUI_00241685(Building whichBuilding, MotherBrain self_)
		{
			_0024whichBuilding_00241704 = whichBuilding;
			_0024self__00241705 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024whichBuilding_00241704, _0024self__00241705);
		}
	}

	[Serializable]
	internal sealed class _0024closeUnitPurchaseUI_00241706 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MotherBrain _0024self__00241707;

			public _0024(MotherBrain self_)
			{
				_0024self__00241707 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241707.soundPool.Play(1);
					_0024self__00241707.recruitTextEffect.Stop();
					_0024self__00241707.showCancelButton = false;
					_0024self__00241707.showUnitPurchaseWindow = false;
					_0024self__00241707.showUnitPrice = false;
					_0024self__00241707.showDescriptionWindow = false;
					result = (Yield(2, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 2:
					if (!(_0024self__00241707.unitPurchaseAnchor.localScale.x <= 0f))
					{
						_0024self__00241707.unitPurchaseAnchor.localScale = new Vector3(0.0001f, 0.0001f, 0.0001f);
					}
					_0024self__00241707.unitPurchaseMode = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241708;

		public _0024closeUnitPurchaseUI_00241706(MotherBrain self_)
		{
			_0024self__00241708 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241708);
		}
	}

	[Serializable]
	internal sealed class _0024hitEndTurn_00241709 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MotherBrain _0024self__00241710;

			public _0024(MotherBrain self_)
			{
				_0024self__00241710 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241710.lockInput = true;
					_0024self__00241710.soundPool.Play(0);
					_0024self__00241710.menuButtons[0].press();
					result = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241710.lockInput = false;
					_0024self__00241710.StartCoroutine_Auto(_0024self__00241710.endTurn(false));
					_0024self__00241710.cornerMenuOpen = false;
					_0024self__00241710.showObjectives = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241711;

		public _0024hitEndTurn_00241709(MotherBrain self_)
		{
			_0024self__00241711 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241711);
		}
	}

	[Serializable]
	internal sealed class _0024hitSaveAndExit_00241712 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MotherBrain _0024self__00241713;

			public _0024(MotherBrain self_)
			{
				_0024self__00241713 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241713.lockInput = true;
					_0024self__00241713.soundPool.Play(2);
					_0024self__00241713.menuButtons[1].press();
					_0024self__00241713.fade = true;
					_0024self__00241713.fadeMusic = true;
					_0024self__00241713.StartCoroutine_Auto(_0024self__00241713.saveMap());
					result = (Yield(2, new WaitForSeconds(1.2f)) ? 1 : 0);
					break;
				case 2:
					if (_0024self__00241713.DB.activeStoryChapter != -1)
					{
						PlayerPrefs.SetString("SuspendStory", _0024self__00241713.DB.editorMap);
					}
					else if (_0024self__00241713.DB.activeChallengeChapter != -1)
					{
						PlayerPrefs.SetString("SuspendChallenge", _0024self__00241713.DB.editorMap);
					}
					else
					{
						PlayerPrefs.SetString("SuspendCustom", _0024self__00241713.DB.editorMap);
					}
					PlayerPrefs.Save();
					result = (Yield(3, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 3:
					SceneManager.LoadScene("goToMain");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241714;

		public _0024hitSaveAndExit_00241712(MotherBrain self_)
		{
			_0024self__00241714 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241714);
		}
	}

	[Serializable]
	internal sealed class _0024hitSurrender_00241715 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MotherBrain _0024self__00241716;

			public _0024(MotherBrain self_)
			{
				_0024self__00241716 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024self__00241716.DB.activeStoryChapter == -1 && _0024self__00241716.DB.activeChallengeChapter == -1)
					{
						_0024self__00241716.menuButtons[2].press();
						_0024self__00241716.lockInput = true;
						_0024self__00241716.soundPool.Play(2);
						_0024self__00241716.fade = true;
						_0024self__00241716.fadeMusic = true;
						_0024self__00241716.cornerMenuOpen = false;
						_0024self__00241716.showObjectives = false;
						PlayerPrefs.DeleteKey("SuspendCustom");
						result = (Yield(2, new WaitForSeconds(1.1f)) ? 1 : 0);
						break;
					}
					_0024self__00241716.lockInput = true;
					_0024self__00241716.soundPool.Play(2);
					_0024self__00241716.menuButtons[2].press();
					_0024self__00241716.defeat = true;
					_0024self__00241716.cornerMenuOpen = false;
					_0024self__00241716.showObjectives = false;
					goto IL_0124;
				case 2:
					SceneManager.LoadScene("goToMain");
					goto IL_0124;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0124:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MotherBrain _0024self__00241717;

		public _0024hitSurrender_00241715(MotherBrain self_)
		{
			_0024self__00241717 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241717);
		}
	}

	[Serializable]
	internal sealed class _0024victoryScreen_00241718 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024tempScore_00241719;

			internal int _0024earnedXP_00241720;

			internal Dictionary<string, object> _0024params_00241721;

			internal int _0024tempInt_00241722;

			internal string _0024eventName_00241723;

			internal AudioClip _0024theClip_00241724;

			internal int _0024_00241273_00241725;

			internal Vector3 _0024_00241274_00241726;

			internal int _0024_00241275_00241727;

			internal Vector3 _0024_00241276_00241728;

			internal int _0024_00241277_00241729;

			internal Vector3 _0024_00241278_00241730;

			internal int _0024_00241279_00241731;

			internal Vector3 _0024_00241280_00241732;

			internal int _0024_00241281_00241733;

			internal Vector3 _0024_00241282_00241734;

			internal int _0024_00241283_00241735;

			internal Vector3 _0024_00241284_00241736;

			internal float _0024_00241285_00241737;

			internal Vector3 _0024_00241286_00241738;

			internal float _0024_00241287_00241739;

			internal Vector3 _0024_00241288_00241740;

			internal float _0024_00241289_00241741;

			internal Vector3 _0024_00241290_00241742;

			internal int _0024_00241291_00241743;

			internal Vector3 _0024_00241292_00241744;

			internal float _0024_00241293_00241745;

			internal Vector3 _0024_00241294_00241746;

			internal float _0024_00241295_00241747;

			internal Vector3 _0024_00241296_00241748;

			internal float _0024_00241297_00241749;

			internal Vector3 _0024_00241298_00241750;

			internal float _0024_00241299_00241751;

			internal Vector3 _0024_00241300_00241752;

			internal int _0024_00241301_00241753;

			internal Vector3 _0024_00241302_00241754;

			internal bool _0024win_00241755;

			internal MotherBrain _0024self__00241756;

			public _0024(bool win, MotherBrain self_)
			{
				_0024win_00241755 = win;
				_0024self__00241756 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
				{
					if (_0024self__00241756.DB.activeStoryChapter != -1 && _0024win_00241755)
					{
						if (_0024self__00241756.DB.activeStoryChapter == 3)
						{
							_0024self__00241756.DB.unlockLegend = 3;
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 5)
						{
							_0024self__00241756.DB.unlockLegend = 5;
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 7)
						{
							_0024self__00241756.DB.unlockLegend = 4;
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 17)
						{
							_0024self__00241756.DB.unlockLegend = 6;
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 18)
						{
							_0024self__00241756.DB.unlockLegend = 7;
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 24)
						{
							_0024self__00241756.DB.unlockLegend = 8;
							if (!PlayerPrefs.HasKey("storyvictory"))
							{
								PlayerPrefs.SetInt("storyvictory", 1);
								_0024self__00241756.DB.thanksforplaying = true;
							}
						}
						if (_0024self__00241756.DB.activeStoryChapter == 1)
						{
							int num13 = (_0024_00241273_00241725 = 1);
							Vector3 vector19 = (_0024_00241274_00241726 = _0024self__00241756.achievementCommunication.position);
							float num14 = (_0024_00241274_00241726.x = _0024_00241273_00241725);
							Vector3 vector20 = (_0024self__00241756.achievementCommunication.position = _0024_00241274_00241726);
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 10)
						{
							int num15 = (_0024_00241275_00241727 = 2);
							Vector3 vector22 = (_0024_00241276_00241728 = _0024self__00241756.achievementCommunication.position);
							float num16 = (_0024_00241276_00241728.x = _0024_00241275_00241727);
							Vector3 vector23 = (_0024self__00241756.achievementCommunication.position = _0024_00241276_00241728);
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 14)
						{
							int num17 = (_0024_00241277_00241729 = 3);
							Vector3 vector25 = (_0024_00241278_00241730 = _0024self__00241756.achievementCommunication.position);
							float num18 = (_0024_00241278_00241730.x = _0024_00241277_00241729);
							Vector3 vector26 = (_0024self__00241756.achievementCommunication.position = _0024_00241278_00241730);
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 21)
						{
							int num19 = (_0024_00241279_00241731 = 4);
							Vector3 vector28 = (_0024_00241280_00241732 = _0024self__00241756.achievementCommunication.position);
							float num20 = (_0024_00241280_00241732.x = _0024_00241279_00241731);
							Vector3 vector29 = (_0024self__00241756.achievementCommunication.position = _0024_00241280_00241732);
						}
						else if (_0024self__00241756.DB.activeStoryChapter == 24)
						{
							int num21 = (_0024_00241281_00241733 = 5);
							Vector3 vector31 = (_0024_00241282_00241734 = _0024self__00241756.achievementCommunication.position);
							float num22 = (_0024_00241282_00241734.x = _0024_00241281_00241733);
							Vector3 vector32 = (_0024self__00241756.achievementCommunication.position = _0024_00241282_00241734);
						}
					}
					else if (_0024self__00241756.DB.activeChallengeChapter != -1 && _0024win_00241755)
					{
						int num23 = (_0024_00241283_00241735 = 6);
						Vector3 vector34 = (_0024_00241284_00241736 = _0024self__00241756.achievementCommunication.position);
						float num24 = (_0024_00241284_00241736.x = _0024_00241283_00241735);
						Vector3 vector35 = (_0024self__00241756.achievementCommunication.position = _0024_00241284_00241736);
					}
					if (_0024self__00241756.DB.activeStoryChapter != -1)
					{
						PlayerPrefs.DeleteKey("SuspendStory");
					}
					else if (_0024self__00241756.DB.activeChallengeChapter != -1)
					{
						PlayerPrefs.DeleteKey("SuspendChallenge");
					}
					else
					{
						PlayerPrefs.DeleteKey("SuspendCustom");
					}
					_0024tempScore_00241719 = 0;
					_0024earnedXP_00241720 = 0;
					if (_0024win_00241755 && (_0024self__00241756.DB.activeStoryChapter != -1 || _0024self__00241756.DB.activeChallengeChapter != -1))
					{
						_0024tempScore_00241719 = 1;
						if (_0024self__00241756.deathsByPlayer <= _0024self__00241756.DB.maps[_0024self__00241756.DB.levelToLoad].allowedDeaths)
						{
							_0024tempScore_00241719++;
						}
						if (_0024self__00241756.currentRound <= _0024self__00241756.DB.maps[_0024self__00241756.DB.levelToLoad].allowedTurns)
						{
							_0024tempScore_00241719++;
						}
					}
					if (_0024self__00241756.DB.activeStoryChapter != -1 || _0024self__00241756.DB.activeChallengeChapter != -1)
					{
						_0024earnedXP_00241720 = _0024self__00241756.killsByPlayer * 5;
					}
					if (_0024tempScore_00241719 == 0)
					{
						_0024self__00241756.starHoles[0].enabled = false;
						_0024self__00241756.starHoles[1].enabled = false;
						_0024self__00241756.starHoles[2].enabled = false;
					}
					else if (_0024self__00241756.DB.activeStoryChapter != -1)
					{
						if (_0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].storyMissions[_0024self__00241756.DB.activeStoryChapter - 1].score < _0024tempScore_00241719)
						{
							if (_0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].storyMissions[_0024self__00241756.DB.activeStoryChapter - 1].score == 0)
							{
								_0024self__00241756.DB.firstClear = true;
								_0024earnedXP_00241720 += 100;
								_0024params_00241721 = new Dictionary<string, object>();
								_0024params_00241721.Add("Deaths", _0024self__00241756.deathsByPlayer);
								_0024params_00241721.Add("TurnsTaken", _0024self__00241756.currentRound);
								_0024tempInt_00241722 = (int)_0024self__00241756.legends[0];
								_0024params_00241721.Add("Legend", _0024tempInt_00241722);
								_0024tempInt_00241722 = _0024self__00241756.DB.activeStoryChapter;
								_0024eventName_00241723 = "Story_" + _0024self__00241756.DB.activeStoryChapter.ToString();
								LegacyAnalytics.CustomEvent(_0024eventName_00241723, _0024params_00241721);
							}
							_0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].storyMissions[_0024self__00241756.DB.activeStoryChapter - 1].score = _0024tempScore_00241719;
						}
					}
					else if (_0024self__00241756.DB.activeChallengeChapter != -1 && _0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].challengeMissions[_0024self__00241756.DB.activeChallengeChapter - 1].score < _0024tempScore_00241719)
					{
						if (_0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].challengeMissions[_0024self__00241756.DB.activeChallengeChapter - 1].score == 0)
						{
							_0024self__00241756.DB.firstClear = true;
							_0024earnedXP_00241720 += 100;
							_0024params_00241721 = new Dictionary<string, object>();
							_0024params_00241721.Add("Deaths", _0024self__00241756.deathsByPlayer);
							_0024params_00241721.Add("TurnsTaken", _0024self__00241756.currentRound);
							_0024tempInt_00241722 = (int)_0024self__00241756.legends[0];
							_0024params_00241721.Add("Legend", _0024tempInt_00241722);
							_0024tempInt_00241722 = _0024self__00241756.DB.activeChallengeChapter;
							_0024eventName_00241723 = "Challenge_" + _0024self__00241756.DB.activeChallengeChapter.ToString();
							LegacyAnalytics.CustomEvent(_0024eventName_00241723, _0024params_00241721);
						}
						_0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].challengeMissions[_0024self__00241756.DB.activeChallengeChapter - 1].score = _0024tempScore_00241719;
					}
					if (_0024win_00241755)
					{
						_0024self__00241756.victoryText[0].text = "Victory!";
						_0024theClip_00241724 = (AudioClip)Resources.Load("Music/win");
					}
					else
					{
						_0024self__00241756.victoryText[0].text = "Defeat";
						float num25 = (_0024_00241285_00241737 = _0024self__00241756.victoryText[0].transform.localPosition.y - 0.4f);
						Vector3 vector37 = (_0024_00241286_00241738 = _0024self__00241756.victoryText[0].transform.localPosition);
						float num26 = (_0024_00241286_00241738.y = _0024_00241285_00241737);
						Vector3 vector38 = (_0024self__00241756.victoryText[0].transform.localPosition = _0024_00241286_00241738);
						float num27 = (_0024_00241287_00241739 = _0024self__00241756.victoryText[1].transform.localPosition.y - 0.4f);
						Vector3 vector40 = (_0024_00241288_00241740 = _0024self__00241756.victoryText[1].transform.localPosition);
						float num28 = (_0024_00241288_00241740.y = _0024_00241287_00241739);
						Vector3 vector41 = (_0024self__00241756.victoryText[1].transform.localPosition = _0024_00241288_00241740);
						_0024theClip_00241724 = (AudioClip)Resources.Load("Music/lose");
					}
					_0024self__00241756.victoryText[1].text = _0024self__00241756.victoryText[0].text;
					_0024self__00241756.showTopLeft = false;
					_0024self__00241756.showBottomRight = false;
					_0024self__00241756.musicSpeaker.Stop();
					_0024self__00241756.musicSpeaker.loop = false;
					_0024self__00241756.musicSpeaker.clip = _0024theClip_00241724;
					_0024self__00241756.musicSpeaker.volume = 1f * _0024self__00241756.DB.masterVolume * _0024self__00241756.DB.musicVolume * 0.35f;
					_0024self__00241756.musicSpeaker.Play();
					float num29 = (_0024_00241289_00241741 = 0.32f);
					Vector3 vector43 = (_0024_00241290_00241742 = _0024self__00241756.victoryScreenRoot.localPosition);
					float num30 = (_0024_00241290_00241742.y = _0024_00241289_00241741);
					Vector3 vector44 = (_0024self__00241756.victoryScreenRoot.localPosition = _0024_00241290_00241742);
					_0024self__00241756.victoryScreenAnimation.Play("start", 0, 0f);
					result = (Yield(2, new WaitForSeconds(0.38f)) ? 1 : 0);
					break;
				}
				case 2:
					_0024self__00241756.soundPool.Play(4);
					result = (Yield(3, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241756.soundPool.Play(41);
					result = (Yield(4, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 4:
					_0024self__00241756.soundPool.Play(13);
					result = (Yield(5, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 5:
					_0024self__00241756.soundPool.Play(42);
					result = (Yield(6, new WaitForSeconds(0.05f)) ? 1 : 0);
					break;
				case 6:
					_0024self__00241756.soundPool.Play(4);
					result = (Yield(7, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 7:
					_0024self__00241756.soundPool.Play(43);
					result = (Yield(8, new WaitForSeconds(0.8f)) ? 1 : 0);
					break;
				case 8:
					if (_0024tempScore_00241719 > 0)
					{
						_0024self__00241756.soundPool.Play(44);
						_0024self__00241756.stars[0].enabled = true;
						_0024self__00241756.starGlows[0].enabled = true;
						result = (Yield(9, new WaitForSeconds(0.2f)) ? 1 : 0);
						break;
					}
					goto case 9;
				case 9:
					if (_0024tempScore_00241719 > 1)
					{
						_0024self__00241756.soundPool.Play(44);
						_0024self__00241756.stars[1].enabled = true;
						_0024self__00241756.starGlows[1].enabled = true;
						result = (Yield(10, new WaitForSeconds(0.2f)) ? 1 : 0);
						break;
					}
					goto case 10;
				case 10:
					if (_0024tempScore_00241719 > 2)
					{
						_0024self__00241756.soundPool.Play(44);
						_0024self__00241756.stars[2].enabled = true;
						_0024self__00241756.starGlows[2].enabled = true;
					}
					if (_0024earnedXP_00241720 > 0 && _0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].level < _0024self__00241756.DB.maxLevel)
					{
						result = (Yield(11, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					_0024self__00241756.StartCoroutine_Auto(_0024self__00241756.releaseToMenu(2f));
					goto IL_12d5;
				case 11:
				{
					_0024self__00241756.showXPBar = true;
					_0024self__00241756.currentXP = _0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].xp;
					_0024self__00241756.neededXP = _0024self__00241756.DB.levelUpTable[_0024self__00241756.DB.legends[(int)_0024self__00241756.legends[0]].level - 1];
					int num9 = (_0024_00241291_00241743 = 0);
					Vector3 vector13 = (_0024_00241292_00241744 = _0024self__00241756.xpBars[1].localScale);
					float num10 = (_0024_00241292_00241744.x = _0024_00241291_00241743);
					Vector3 vector14 = (_0024self__00241756.xpBars[1].localScale = _0024_00241292_00241744);
					float num11 = (_0024_00241293_00241745 = _0024self__00241756.currentXP / _0024self__00241756.neededXP);
					Vector3 vector16 = (_0024_00241294_00241746 = _0024self__00241756.xpBars[0].localScale);
					float num12 = (_0024_00241294_00241746.x = _0024_00241293_00241745);
					Vector3 vector17 = (_0024self__00241756.xpBars[0].localScale = _0024_00241294_00241746);
					result = (Yield(12, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				}
				case 12:
				{
					_0024self__00241756.soundPool.Play(44);
					_0024self__00241756.currentXP += (float)_0024earnedXP_00241720;
					float num3 = (_0024_00241295_00241747 = _0024self__00241756.currentXP / _0024self__00241756.neededXP);
					Vector3 vector4 = (_0024_00241296_00241748 = _0024self__00241756.xpBars[1].localScale);
					float num4 = (_0024_00241296_00241748.x = _0024_00241295_00241747);
					Vector3 vector5 = (_0024self__00241756.xpBars[1].localScale = _0024_00241296_00241748);
					if (!(_0024self__00241756.xpBars[1].localScale.x <= 1f))
					{
						float num5 = (_0024_00241297_00241749 = 1f);
						Vector3 vector7 = (_0024_00241298_00241750 = _0024self__00241756.xpBars[1].localScale);
						float num6 = (_0024_00241298_00241750.x = _0024_00241297_00241749);
						Vector3 vector8 = (_0024self__00241756.xpBars[1].localScale = _0024_00241298_00241750);
					}
					_0024self__00241756.animateXPBar = true;
					_0024self__00241756.xpGainTextTran.localScale = new Vector3(0.2f, 0.2f, 0.2f);
					float num7 = (_0024_00241299_00241751 = 0.57f);
					Vector3 vector10 = (_0024_00241300_00241752 = _0024self__00241756.xpGainTextTran.localPosition);
					float num8 = (_0024_00241300_00241752.y = _0024_00241299_00241751);
					Vector3 vector11 = (_0024self__00241756.xpGainTextTran.localPosition = _0024_00241300_00241752);
					_0024self__00241756.xpGainText[0].text = "+" + _0024earnedXP_00241720.ToString() + "xp";
					_0024self__00241756.xpGainText[1].text = _0024self__00241756.xpGainText[0].text;
					result = (Yield(13, new WaitForSeconds(0.8f)) ? 1 : 0);
					break;
				}
				case 13:
				{
					int num = (_0024_00241301_00241753 = -3);
					Vector3 vector = (_0024_00241302_00241754 = _0024self__00241756.xpGainTextTran.localPosition);
					float num2 = (_0024_00241302_00241754.y = _0024_00241301_00241753);
					Vector3 vector2 = (_0024self__00241756.xpGainTextTran.localPosition = _0024_00241302_00241754);
					goto IL_12d5;
				}
				case 1:
					{
						result = 0;
						break;
					}
					IL_12d5:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal bool _0024win_00241757;

		internal MotherBrain _0024self__00241758;

		public _0024victoryScreen_00241718(bool win, MotherBrain self_)
		{
			_0024win_00241757 = win;
			_0024self__00241758 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024win_00241757, _0024self__00241758);
		}
	}

	[Serializable]
	internal sealed class _0024releaseToMenu_00241759 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024timeDelay_00241760;

			internal MotherBrain _0024self__00241761;

			public _0024(float timeDelay, MotherBrain self_)
			{
				_0024timeDelay_00241760 = timeDelay;
				_0024self__00241761 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(_0024timeDelay_00241760)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241761.fade = true;
					result = (Yield(3, new WaitForSeconds(1.2f)) ? 1 : 0);
					break;
				case 3:
					if (_0024self__00241761.DB.activeStoryChapter != -1)
					{
						_0024self__00241761.DB.returningFromStoryMode = true;
					}
					else if (_0024self__00241761.DB.activeChallengeChapter != -1)
					{
						_0024self__00241761.DB.returningFromChallengeMode = true;
					}
					if (_0024self__00241761.DB.thanksforplaying)
					{
						SceneManager.LoadScene("thanks");
					}
					else
					{
						SceneManager.LoadScene("goToMain");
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

		internal float _0024timeDelay_00241762;

		internal MotherBrain _0024self__00241763;

		public _0024releaseToMenu_00241759(float timeDelay, MotherBrain self_)
		{
			_0024timeDelay_00241762 = timeDelay;
			_0024self__00241763 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024timeDelay_00241762, _0024self__00241763);
		}
	}

	public Renderer menuIcon;

	public Renderer ffIcon;

	public TextMesh unitCountText;

	public bool showNextButton;

	public Transform nextButtonRoot;

	public bool showObjectives;

	public Transform[] objectiveStars;

	public Renderer[] bonusStars;

	public TextMesh[] objectiveText;

	public Transform UIBottomLeft;

	public Transform[] xpBars;

	public Transform levelUpText;

	public Renderer levelUpGlow;

	public bool showXPBar;

	public Transform xpBarRoot;

	public Renderer xpPortrait;

	public Animator victoryScreenAnimation;

	public Transform victoryScreenRoot;

	public int killsByPlayer;

	public int deathsByPlayer;

	public Transform tutorialArrow;

	public GameObject DBPrefab;

	public Transform roundStartTextAnchor;

	public MyButton[] menuButtons;

	public AttackAnimation[] attackAnimationList;

	public UnitPermission[] unitPermissions;

	public TextMesh[] unitInfoText;

	public TextMesh[] cashText;

	public Renderer[] cashRenderers;

	public Animator cashAnimator;

	public Transform cornerMenuAnchor;

	public Transform cornerMenuButtonAnchor;

	public Transform descriptionWindowAnchor;

	public Transform unitPurchaseAnchor;

	public Renderer unitPurchaseBG;

	public Transform unitPriceAnchor;

	public Transform shopCancelAnchor;

	public bool showCancelButton;

	public bool showUnitPrice;

	public bool showUnitPurchaseWindow;

	public bool showDescriptionWindow;

	public bool showTopLeft;

	public bool showBottomRight;

	public Texture2D[] flagColors;

	public Renderer flagRenderer;

	public Transform topLeftUIAnimator;

	public Transform bottomRightUIAnimator;

	public Effect[] globalEffects;

	public float unitMoveSpeed;

	public int activeFaction;

	public int currentRound;

	public TextMesh currentRoundText;

	public PlayerStatus[] players;

	public int[] teams;

	public int[] money;

	public LegendEnum[] legends;

	public LegendPowerSetting[] legendPowers;

	public int[] handicap;

	public float[] dayIncome;

	public float[] nightIncome;

	public int[] wagonHealingPower;

	public bool[] resupplyFromStructures;

	public float[] structureShields;

	public int[] graveyardHeals;

	public float[] graveyardArmor;

	public Transform portraitSpriteOpacity;

	public Renderer portraitSpriteRenderer;

	public Vector3[] lastLook;

	public Tile selectedTile;

	public bool editorMode;

	public Animator roundStartAnimation;

	public bool day;

	public Database DB;

	public TerrainType terrainBrush;

	public DoodadType doodadBrush;

	public BuildingType buildingBrush;

	public UnitType unitBrush;

	public PaintMode paintMode;

	public LayerMask neighborSearchMask;

	public GameObject[] doodadPrefabs;

	public GameObject[] buildingPrefabs;

	public GameObject[] unitPrefabs;

	public PriceList[] priceLists;

	public BuildPositions[] buildPositions;

	public Unit[] unitPreviews;

	public TextMesh editorText;

	public GameObject tilePrefab;

	public Grid grid;

	public Transform worldBorderSW;

	public Transform worldBorderNE;

	public Camera cameraLens;

	public Camera cameraLensNight;

	public Transform cameraTransform;

	public Transform viewBorderSW;

	public Transform viewBorderNE;

	public Transform cameraBorderHelper;

	public Vector2 cameraBorderDistance;

	public Transform endTurnHelper;

	private GameObject tempGO;

	private Ray ray;

	public RaycastHit hit;

	private Tile tempTile;

	public LayerMask tileMask;

	public LayerMask doodadMask;

	public LayerMask UIMask;

	private float draggingThreshold;

	private float dragFactor;

	private float pixelsPerWorldUnit;

	public Transform UIBottomRight;

	public Transform UITopLeft;

	public Transform UITopRight;

	public Transform UIBottomMid;

	public Effect tileSelectEffect;

	public Effect tombstoneEffect;

	public AudioListener audioListener;

	public Effect waitTextEffect;

	public Effect undoTextEffect;

	public Effect attackTextEffect;

	public Effect assistTextEffect;

	public Effect moveTextEffect;

	public Effect recruitTextEffect;

	public Renderer fader;

	public bool fade;

	public float fadeSpeed;

	public bool turnWarmup;

	private float turnWarmupTimer;

	private bool roundStartAnimationPlaying;

	private bool lockInput;

	private int currentCinematicStep;

	private bool triggeredCinematicAlready;

	public bool fireFirstCinematic;

	public Vector2 restrictInputToTile;

	private bool victoryScreenEnabled;

	private bool resuming;

	public Unit[] masterUnitArray;

	public int cashDisplayCurrent;

	private int availableUnitCount;

	private bool resupplyActive;

	private Texture tex;

	private RenderTexture renderTex;

	private float fadeAlpha;

	private bool transitionsOff;

	private Transform draggingDoodad;

	private float scrollSpeed;

	public LayerMask unitPurchaseMask;

	public LayerMask menuMask;

	public LayerMask absorbMask;

	private int TouchCount;

	private int previousFrameTouchCount;

	private Vector2 TouchPosition;

	private Vector2 contactPosition;

	private bool dragMode;

	private Vector3 cameraStartPosition;

	private Vector3 cameraTargetPosition;

	public bool moveInProgress;

	private Unit attackingUnit;

	public Unit consideringPurchase;

	private bool cornerMenuOpen;

	public Tile lastTappedTile;

	public bool purchaseTutorial;

	public bool advanceCinematicOnFingerDown;

	public bool attackMode;

	private bool autoConHeal;

	private bool autoConBuff;

	private bool autoConCliff;

	public bool selectingEnemy;

	public AudioSource[] movementSound;

	private Unit selectedUnit;

	public Tile[] tilesToTest;

	public Tile[] tilesToTestNext;

	public Tile[] tempPath;

	private bool undoAvailable;

	public bool moveSoundFade;

	private bool autoCon;

	private bool autoConBuilding;

	private bool cinematicMoveInProgress;

	public bool finalizePurchaseTutorial;

	private string lastLoadedMusic;

	private bool turnEnding;

	public AudioSource[] speakers;

	private int nextSpeaker;

	public SoundMachine soundPool;

	public Transform damagePreviewWindow;

	public Transform damagePreviewTextGroup;

	public Animator damagePreviewAnimator;

	public TextMesh[] damagePreviewText;

	public Transform damagePreviewTextCenter;

	public SpriteRenderer damagePreviewRenderer;

	public Sprite[] damagePreviewBackdrops;

	public Renderer[] damageNumberRenderers;

	public Material[] damageNumberMaterials;

	public bool conTutorial;

	private Tile conningCliff;

	public Building attackingBuilding;

	private float damagePreviewFlashTimer;

	public Renderer damagePreviewFlash;

	private bool combatInProgress;

	public Effect damageNumbers;

	public TextMesh[] damageNumbersText;

	public Effect healingNumbers;

	public TextMesh[] healingNumbersText;

	public Effect captureEffect;

	public Sprite[] blueGlowSprites;

	public Sprite[] yellowGlowSprites;

	public Sprite[] redGlowSprites;

	public Sprite[] greenGlowSprites;

	public Sprite[] clearGlowSprites;

	public bool combatTutorial;

	public bool captureCompleteTutorial;

	public Vector3 hitEffectPosition;

	private int currentAIPass;

	private float nextUnitDelay;

	private float purchaseDelay;

	private bool AIpurchaseMode;

	// Watchdog for the AI turn. If the AI makes no progress for this many seconds
	// (no unit selected, no purchase, nothing acting) the turn is force-ended so a
	// single stuck unit can never freeze the whole match.
	private float aiStallTimer;

	private bool aggroDefenders;

	public bool riflemanTutorial;

	public Unit bestTarget;

	public Tile bestTile;

	public int storedComparisonScore;

	public Tile bestCapture;

	public bool considerOccupiedSlots;

	public Transform targetMarker;

	public Transform tileMarker;

	public AudioSource musicSpeaker;

	private float mostRecentAdjust;

	private bool fadeMusic;

	public Transform infoPanelIconRoot;

	public Renderer[] infoPanelSnakeOilArrow;

	public Animator infoPanelSnakeOilAnimator;

	public TextMesh infoPanelSnakeOilText;

	private bool unitPurchaseMode;

	public UnitPurchaseSlot[] unitPurchaseSlots;

	public Transform firstRow;

	public Transform secondRow;

	public Transform[] unitBuyName;

	public TextMesh[] unitBuyNameText;

	public Renderer unitBuyNameTextRenderer;

	public Renderer priceTextRenderer;

	public Material[] priceMaterials;

	public TextMesh unitBuyDescriptionText;

	public int truePrice;

	public bool finalizingPurchase;

	public TextPrint dialogText;

	public LayerMask cancelMask;

	private int bestStoredComparisonScore;

	public bool cinematicMode;

	public int activeCinematic;

	private float cinematicDelay;

	public PortraitSlotBits[] portraitSlots;

	public Texture2D[] portraitTextures;

	public Vector2[] cinematicTiles;

	public Transform[] cinematicTileLabels;

	public bool playingFinalCinematic;

	public bool victory;

	public bool defeat;

	public Renderer[] stars;

	public Renderer[] starGlows;

	public Renderer[] starHoles;

	public TextMesh[] victoryText;

	public Transform achievementCommunication;

	private bool animateXPBar;

	private float currentXP;

	private float neededXP;

	public Transform xpGainTextTran;

	public TextMesh[] xpGainText;

	public int lastSelectedArrayMember;

	public bool[] countedTeams;

	public MotherBrain()
	{
		unitMoveSpeed = 1f;
		activeFaction = 1;
		currentRound = 1;
		editorMode = true;
		day = true;
		dragFactor = 0.016f;
		fadeSpeed = 1f;
		turnWarmup = true;
		turnWarmupTimer = 1.75f;
		fireFirstCinematic = true;
		scrollSpeed = 9f;
		nextUnitDelay = 1.5f;
		aggroDefenders = true;
		mostRecentAdjust = 0.35f;
		bestStoredComparisonScore = -10000;
		activeCinematic = -1;
	}

	public virtual void updateObjectives()
	{
		objectiveText[0].text = "- Defeat All Enemies";
		objectiveText[1].text = objectiveText[0].text;
		if (DB.maps[DB.levelToLoad].allowedDeaths == 0)
		{
			objectiveText[2].text = "- 0 Casualties";
		}
		else
		{
			objectiveText[2].text = "- Less Than " + (DB.maps[DB.levelToLoad].allowedDeaths + 1).ToString() + " Casualties";
		}
		objectiveText[3].text = objectiveText[2].text;
		objectiveText[4].text = "- Less Than " + (DB.maps[DB.levelToLoad].allowedTurns + 1).ToString() + " Rounds";
		objectiveText[5].text = objectiveText[4].text;
		if (DB.maps[DB.levelToLoad].allowedDeaths < deathsByPlayer)
		{
			bonusStars[0].enabled = false;
		}
		else
		{
			bonusStars[0].enabled = true;
		}
		if (DB.maps[DB.levelToLoad].allowedTurns < currentRound)
		{
			bonusStars[1].enabled = false;
		}
		else
		{
			bonusStars[1].enabled = true;
		}
	}

	public virtual void Awake()
	{
		// Any exception during map setup used to abort the rest of Awake
		// silently: the fader stayed black and only the IMGUI zoom buttons
		// were drawn. Log it and keep going so the failure is visible.
		try
		{
			AwakeInner();
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			MonoBehaviour.print("[MotherBrain] Awake failed: " + ex);
		}
	}

	public virtual void AwakeInner()
	{
		if ((bool)GameObject.Find("DATABASE"))
		{
			DB = (Database)GameObject.Find("DATABASE").GetComponent(typeof(Database));
		}
		else
		{
			tempGO = UnityEngine.Object.Instantiate(DBPrefab);
			tempGO.transform.name = "DATABASE";
			DB = (Database)tempGO.GetComponent(typeof(Database));
		}
		for (int i = 0; i < 4; i++)
		{
			legends[i] = DB.activeLegends[i];
			players[i] = DB.activePlayers[i];
			teams[i] = DB.activeTeams[i];
			legendPowers[i] = DB.legendPowers[i];
			handicap[i] = DB.handicap[i];
		}
		float num = Screen.height;
		float num2 = Screen.width;
		float num3 = num2 / num;
		float num4 = (num3 - 1.778706f) * -1f;
		if (!(num4 >= 0.001f))
		{
			num4 = 0f;
		}
		num4 /= 0.4446768f;
		cameraLens.orthographicSize = 3.5f + 1.2f * num4;
		cameraLensNight.orthographicSize = cameraLens.orthographicSize;
		// Zoom in/out for every in-game mode (campaign, challenge, custom, online).
		CameraZoom zoom = gameObject.GetComponent<CameraZoom>();
		if (zoom == null)
		{
			zoom = gameObject.AddComponent<CameraZoom>();
		}
		zoom.main = cameraLens;
		zoom.night = cameraLensNight;
		if (!editorMode)
		{
			UIBottomRight.position = cameraLens.ViewportToWorldPoint(new Vector3(1f, 0f, 4f));
			UIBottomLeft.position = cameraLens.ViewportToWorldPoint(new Vector3(0f, 0f, 3f));
			UITopLeft.position = cameraLens.ViewportToWorldPoint(new Vector3(0f, 1f, 3f));
			UITopRight.position = cameraLens.ViewportToWorldPoint(new Vector3(1f, 1f, 3f));
			UIBottomMid.position = cameraLens.ViewportToWorldPoint(new Vector3(0.5f, 0f, 3f));
			cameraBorderHelper.position = cameraLens.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
			cameraBorderDistance.x = cameraBorderHelper.position.x - cameraTransform.position.x;
			cameraBorderDistance.y = cameraBorderHelper.position.z - cameraTransform.position.z;
		}
		cameraTargetPosition = cameraTransform.position;
		draggingThreshold = num2 * 0.03f;
		dragFactor = 12.5f / num2;
		cameraConfig();
		if (editorMode)
		{
			((Renderer)editorText.GetComponent(typeof(Renderer))).enabled = true;
			editorText.text = terrainBrush.ToString();
		}
		if (DB.levelToLoad != -1)
		{
			loadMap(DB.levelToLoad, DB.loadingSuspendedMap);
		}
		else
		{
			generateGrid();
		}
		drawTerrain();
		preloadPortraits();
		if (legends[0] != LegendEnum.empty && !editorMode)
		{
			xpPortrait.material.mainTexture = portraitTextures[(int)DB.legends[(int)legends[0]].portrait];
		}
		if (!editorMode)
		{
			applyGlobalPerks(DB.allUpgradesActive);
		}
		if (DB.levelToLoad != 3 && (bool)endTurnHelper)
		{
			UnityEngine.Object.Destroy(endTurnHelper.gameObject);
		}
		if (!editorMode && DB.activeChallengeChapter == -1 && DB.activeStoryChapter == -1)
		{
			menuButtons[2].myText[0].text = "Quit Game";
			menuButtons[2].myText[1].text = menuButtons[2].myText[0].text;
			menuButtons[2].readyString = menuButtons[2].myText[0].text;
			menuButtons[2].confirmedString = menuButtons[2].myText[0].text;
		}
	}

	public virtual void cameraConfig()
	{
		viewBorderSW.position = cameraLens.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
		viewBorderNE.position = cameraLens.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
	}

	public virtual void loadMap(int whichMap, bool suspendedMap)
	{
		try
		{
			loadMapInner(whichMap, suspendedMap);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			MonoBehaviour.print("[MotherBrain] loadMap failed: " + ex);
		}
	}

	public virtual void loadMapInner(int whichMap, bool suspendedMap)
	{
		string[] array;
		string[] array2;
		if (suspendedMap)
		{
			DB.loadingSuspendedMap = false;
			resuming = true;
			array = DB.suspendedMap.Split("*"[0]);
			array2 = array[10].Split("|"[0]);
			DB.levelToLoad = UnityBuiltins.parseInt(array2[0]);
			currentRound = UnityBuiltins.parseInt(array2[1]);
			currentRoundText.text = currentRound.ToString();
			activeFaction = UnityBuiltins.parseInt(array2[2]);
			killsByPlayer = UnityBuiltins.parseInt(array2[3]);
			deathsByPlayer = UnityBuiltins.parseInt(array2[4]);
			DB.activeStoryChapter = UnityBuiltins.parseInt(array2[5]);
			DB.activeChallengeChapter = UnityBuiltins.parseInt(array2[6]);
			array2 = array[9].Split("|"[0]);
			for (int i = 0; i < 4; i++)
			{
				legends[i] = (LegendEnum)UnityBuiltins.parseInt(array2[0 + 5 * i]);
				money[i] = UnityBuiltins.parseInt(array2[1 + 5 * i]);
				teams[i] = UnityBuiltins.parseInt(array2[2 + 5 * i]);
				players[i] = (PlayerStatus)UnityBuiltins.parseInt(array2[3 + 5 * i]);
				handicap[i] = UnityBuiltins.parseInt(array2[4 + 5 * i]);
			}
			if (DB.activeStoryChapter != -1 || DB.activeChallengeChapter != -1)
			{
				DB.soloLegend = legends[0];
			}
		}
		else
		{
			array = DB.maps[whichMap].terrain.Split("*"[0]);
		}
		array2 = array[1].Split("|"[0]);
		float x = UnityBuiltins.parseFloat(array2[0]);
		Vector3 position = worldBorderSW.position;
		float num = (position.x = x);
		Vector3 vector = (worldBorderSW.position = position);
		float z = UnityBuiltins.parseFloat(array2[1]);
		Vector3 position2 = worldBorderSW.position;
		float num2 = (position2.z = z);
		Vector3 vector3 = (worldBorderSW.position = position2);
		float x2 = UnityBuiltins.parseFloat(array2[2]);
		Vector3 position3 = worldBorderNE.position;
		float num3 = (position3.x = x2);
		Vector3 vector5 = (worldBorderNE.position = position3);
		float z2 = UnityBuiltins.parseFloat(array2[3]);
		Vector3 position4 = worldBorderNE.position;
		float num4 = (position4.z = z2);
		Vector3 vector7 = (worldBorderNE.position = position4);
		generateGrid();
		string text = array[0];
		string empty = string.Empty;
		int num5 = 0;
		for (int j = 0; j < Extensions.get_length((Array)grid.row); j++)
		{
			for (int k = 0; k < Extensions.get_length((Array)grid.row[j].column); k++)
			{
				if ((bool)grid.row[j].column[k])
				{
					tempTile = grid.row[j].column[k];
					int num6 = 0;
					empty = string.Empty + text[num5];
					num6 = UnityBuiltins.parseInt(empty);
					tempTile.terrain = (TerrainType)num6;
					num5++;
					empty = string.Empty + text[num5];
					num6 = UnityBuiltins.parseInt(empty);
					tempTile.variant = num6;
					num5++;
				}
				else
				{
					num5 += 2;
				}
			}
		}
		if (array[5] == "1")
		{
			day = true;
		}
		else if (array[5] == "0")
		{
			day = false;
			cameraLensNight.enabled = true;
			cameraLens.enabled = false;
		}
		if (array[2] != string.Empty)
		{
			array2 = array[2].Split("|"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array2); i += 3)
			{
				tempGO = UnityEngine.Object.Instantiate(doodadPrefabs[UnityBuiltins.parseInt(array2[i])]);
				tempGO.transform.name = array2[i];
				float x3 = UnityBuiltins.parseFloat(array2[i + 1]);
				Vector3 position5 = tempGO.transform.position;
				float num7 = (position5.x = x3);
				Vector3 vector9 = (tempGO.transform.position = position5);
				float z3 = UnityBuiltins.parseFloat(array2[i + 2]);
				Vector3 position6 = tempGO.transform.position;
				float num8 = (position6.z = z3);
				Vector3 vector11 = (tempGO.transform.position = position6);
			}
		}
		if (array[3] != string.Empty)
		{
			array2 = array[3].Split("|"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array2); i += 5)
			{
				tempGO = UnityEngine.Object.Instantiate(buildingPrefabs[UnityBuiltins.parseInt(array2[i + 2])]);
				Building building = (Building)tempGO.GetComponent(typeof(Building));
				building.faction = UnityBuiltins.parseInt(array2[i + 3]);
				building.health = UnityBuiltins.parseInt(array2[i + 4]);
				building.updateHealthBar();
				tempTile = grid.row[UnityBuiltins.parseInt(array2[i])].column[UnityBuiltins.parseInt(array2[i + 1])];
				tempTile.building = building;
				building.myTile = tempTile;
				tempGO.transform.position = tempTile.myTransform.position;
			}
		}
		if (array[4] != string.Empty)
		{
			array2 = array[4].Split("|"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array2); i += 6)
			{
				int num9 = UnityBuiltins.parseInt(array2[i + 2]);
				int num10 = UnityBuiltins.parseInt(array2[i + 3]);
				if (num9 == 30 && !editorMode)
				{
					int legendIdx = (int)legends[num10 - 1];
					if (legendIdx >= 0 && legendIdx < Extensions.get_length((Array)DB.legends))
					{
						num9 = DB.legends[legendIdx].unitPrefab;
					}
				}
				tempGO = UnityEngine.Object.Instantiate(unitPrefabs[num9]);
				Unit unit = (Unit)tempGO.GetComponent(typeof(Unit));
				unit.DB = DB;
				unit.faction = num10;
				unit.health = UnityBuiltins.parseInt(array2[i + 4]);
				unit.updateHealthBar();
				tempTile = grid.row[UnityBuiltins.parseInt(array2[i])].column[UnityBuiltins.parseInt(array2[i + 1])];
				tempTile.unit = unit;
				unit.myTile = tempTile;
				unit.updateFactionArt();
				tempGO.transform.position = tempTile.myTransform.position;
				if (!editorMode)
				{
					unit.applyPerks((int)legends[unit.faction - 1], DB.allUpgradesActive);
					if (array2[i + 5] == "1")
					{
						unit.turnDone = true;
						StartCoroutine_Auto(unit.freeze(0.1f));
					}
				}
			}
		}
		if (array[6] != string.Empty)
		{
			array2 = array[6].Split("|"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array2); i += 3)
			{
				int num11 = UnityBuiltins.parseInt(array2[i]);
				cinematicTiles[num11].x = UnityBuiltins.parseInt(array2[i + 1]);
				cinematicTiles[num11].y = UnityBuiltins.parseInt(array2[i + 2]);
			}
		}
		if (array[7] != string.Empty)
		{
			array2 = array[7].Split("|"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array2); i += 2)
			{
				Unit unit = grid.row[UnityBuiltins.parseInt(array2[i])].column[UnityBuiltins.parseInt(array2[i + 1])].unit;
				unit.defending = true;
			}
		}
		if (array[8] != string.Empty)
		{
			array2 = array[8].Split("|"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array2); i += 4)
			{
				Unit unit = grid.row[UnityBuiltins.parseInt(array2[i])].column[UnityBuiltins.parseInt(array2[i + 1])].unit;
				unit.snakeOilTurns = UnityBuiltins.parseInt(array2[i + 2]);
				unit.snakeOilPower = UnityBuiltins.parseFloat(array2[i + 3]);
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)unitPermissions); i++)
		{
			unitPermissions[i].whichUnit = DB.maps[DB.levelToLoad].unitPermissions[i].whichUnit;
			for (int l = 0; l < Extensions.get_length((Array)unitPermissions[i].allowed); l++)
			{
				unitPermissions[i].allowed[l] = DB.maps[DB.levelToLoad].unitPermissions[i].allowed[l];
			}
		}
		if (cinematicTiles[0].x != -1f)
		{
			cameraCenter(grid.row[(int)cinematicTiles[0].x].column[(int)cinematicTiles[0].y].myTransform.position);
			cameraTransform.position = cameraTargetPosition;
		}
		UpdateMasterUnitArray();
		evaluateDayNightEffects(false, null);
	}

	public virtual void generateGrid()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (editorMode || (!((float)j <= worldBorderSW.position.x - 1f) && !((float)i <= worldBorderSW.position.z - 1f) && !((float)j >= worldBorderNE.position.x + 1f) && !((float)i >= worldBorderNE.position.z + 1f)))
				{
					tempGO = (GameObject)UnityEngine.Object.Instantiate(tilePrefab, new Vector3(j, 0f, i), Quaternion.identity);
					Tile tile = (Tile)tempGO.GetComponent(typeof(Tile));
					tile.motherBrain = this;
					grid.row[i].column[j] = tile;
					tile.r = i;
					tile.c = j;
				}
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					grid.row[i].column[j].findNeighbors();
				}
			}
		}
	}

	public virtual void drawTerrain()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (!grid.row[i].column[j])
				{
					continue;
				}
				tempTile = grid.row[i].column[j];
				if ((bool)tempTile.myArt)
				{
					UnityEngine.Object.Destroy(tempTile.myArt);
					UnityEngine.Object.Destroy(tempTile.myArtNight);
					tempTile.myAnimator = null;
					tempTile.myAnimatorNight = null;
				}
				if (tempTile.terrain == TerrainType.cliffs)
				{
					if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_4WayPinch");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.north.west && tempTile.north.west.terrain != TerrainType.cliffs && (bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_2WayPinch_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.north.west && tempTile.north.west.terrain != TerrainType.cliffs && (bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_2WayPinch_SE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.south.west && tempTile.south.west.terrain != TerrainType.cliffs && (bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_2WayPinch_NW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.south.west && tempTile.south.west.terrain != TerrainType.cliffs && (bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_2WayPinch_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_T_W");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_T_E");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs && (bool)tempTile.north.west && tempTile.north.west.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_T_N");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs && (bool)tempTile.south.west && tempTile.south.west.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_T_S");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Solo");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner2_NW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner2_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner2_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner2_SE");
					}
					else if ((bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_W");
					}
					else if ((bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_WS");
					}
					else if ((bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_WN");
					}
					else if ((bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_E");
					}
					else if ((bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.east.south && tempTile.east.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_ES");
					}
					else if ((bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.east.north && tempTile.east.north.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_EN");
					}
					else if ((bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.north.west && tempTile.north.west.terrain != TerrainType.cliffs && (bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_N");
					}
					else if ((bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.north.west && tempTile.north.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_NW");
					}
					else if ((bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.south.west && tempTile.south.west.terrain != TerrainType.cliffs && (bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_S");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.south.west && tempTile.south.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Pinch_SE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs)
					{
						if ((bool)tempTile.west.south && tempTile.west.south.terrain != TerrainType.cliffs && (bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs)
						{
							setTileArt("Cliff_Bowtie_SW2NE");
						}
						else if ((bool)tempTile.west.north && tempTile.west.north.terrain != TerrainType.cliffs && (bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs)
						{
							setTileArt("Cliff_Bowtie_NW2SE");
						}
						else if ((bool)tempTile.south.west && tempTile.south.west.terrain != TerrainType.cliffs)
						{
							setTileArt("Cliff_Concave_SW");
						}
						else if ((bool)tempTile.south.east && tempTile.south.east.terrain != TerrainType.cliffs)
						{
							setTileArt("Cliff_Concave_SE");
						}
						else if ((bool)tempTile.north.east && tempTile.north.east.terrain != TerrainType.cliffs)
						{
							setTileArt("Cliff_Concave_NE");
						}
						else if ((bool)tempTile.north.west && tempTile.north.west.terrain != TerrainType.cliffs)
						{
							setTileArt("Cliff_Concave_NW");
						}
						else
						{
							setTileArt("Rock");
						}
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Nub_S");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Nub_E");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Nub_W");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Nub_N");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Horizontal_Narrow");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Vertical_Narrow");
					}
					else if (((bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs) || (!tempTile.west && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs) || (!tempTile.east && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs))
					{
						setTileArt("Cliff_Horizontal_S");
					}
					else if (((bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs) || (!tempTile.west && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs) || (!tempTile.east && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs))
					{
						setTileArt("Cliff_Horizontal_N");
					}
					else if (((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs) || (!tempTile.south && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs) || (!tempTile.north && (bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs))
					{
						setTileArt("Cliff_Vertical_W");
					}
					else if (((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs) || (!tempTile.south && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs) || (!tempTile.north && (bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs))
					{
						setTileArt("Cliff_Vertical_E");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain != TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain == TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner_NW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain != TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != TerrainType.cliffs && (bool)tempTile.north && tempTile.north.terrain == TerrainType.cliffs && (bool)tempTile.west && tempTile.west.terrain == TerrainType.cliffs && (bool)tempTile.east && tempTile.east.terrain != TerrainType.cliffs)
					{
						setTileArt("Cliff_Corner_SE");
					}
					else
					{
						setTileArt("Rock");
					}
				}
				else if (tempTile.terrain == TerrainType.road)
				{
					if ((bool)tempTile.north && validRoadConnection(tempTile.north) && (bool)tempTile.west && validRoadConnection(tempTile.west) && (bool)tempTile.east && validRoadConnection(tempTile.east) && (bool)tempTile.south && validRoadConnection(tempTile.south))
					{
						setTileArt("Road_4Way");
					}
					else if ((bool)tempTile.north && !validRoadConnection(tempTile.north) && (bool)tempTile.west && !validRoadConnection(tempTile.west) && (bool)tempTile.east && !validRoadConnection(tempTile.east) && (bool)tempTile.south && !validRoadConnection(tempTile.south))
					{
						setTileArt("Road_Solo");
					}
					else if ((bool)tempTile.north && validRoadConnection(tempTile.north) && (bool)tempTile.west && validRoadConnection(tempTile.west) && (bool)tempTile.east && validRoadConnection(tempTile.east))
					{
						setTileArt("Road_T_N");
					}
					else if ((bool)tempTile.south && validRoadConnection(tempTile.south) && (bool)tempTile.west && validRoadConnection(tempTile.west) && (bool)tempTile.east && validRoadConnection(tempTile.east))
					{
						setTileArt("Road_T_S");
					}
					else if ((bool)tempTile.south && validRoadConnection(tempTile.south) && (bool)tempTile.west && validRoadConnection(tempTile.west) && (bool)tempTile.north && validRoadConnection(tempTile.north))
					{
						setTileArt("Road_T_W");
					}
					else if ((bool)tempTile.south && validRoadConnection(tempTile.south) && (bool)tempTile.east && validRoadConnection(tempTile.east) && (bool)tempTile.north && validRoadConnection(tempTile.north))
					{
						setTileArt("Road_T_E");
					}
					else if ((bool)tempTile.north && validRoadConnection(tempTile.north) && (bool)tempTile.east && validRoadConnection(tempTile.east))
					{
						setTileArt("Road_Corner_SW");
					}
					else if ((bool)tempTile.north && validRoadConnection(tempTile.north) && (bool)tempTile.west && validRoadConnection(tempTile.west))
					{
						setTileArt("Road_Corner_SE");
					}
					else if ((bool)tempTile.south && validRoadConnection(tempTile.south) && (bool)tempTile.west && validRoadConnection(tempTile.west))
					{
						setTileArt("Road_Corner_NE");
					}
					else if ((bool)tempTile.south && validRoadConnection(tempTile.south) && (bool)tempTile.east && validRoadConnection(tempTile.east))
					{
						setTileArt("Road_Corner_NW");
					}
					else if (((bool)tempTile.north && validRoadConnection(tempTile.north) && (bool)tempTile.south && validRoadConnection(tempTile.south)) || (!tempTile.north && (bool)tempTile.south && validRoadConnection(tempTile.south)) || (!tempTile.south && (bool)tempTile.north && validRoadConnection(tempTile.north)))
					{
						setTileArt("Road_Vertical");
					}
					else if (((bool)tempTile.west && validRoadConnection(tempTile.west) && (bool)tempTile.east && validRoadConnection(tempTile.east)) || (!tempTile.west && (bool)tempTile.east && validRoadConnection(tempTile.east)) || (!tempTile.east && (bool)tempTile.west && validRoadConnection(tempTile.west)))
					{
						setTileArt("Road_Horizontal");
					}
					else if ((bool)tempTile.south && validRoadConnection(tempTile.south))
					{
						setTileArt("Road_Butt_N");
					}
					else if ((bool)tempTile.north && validRoadConnection(tempTile.north))
					{
						setTileArt("Road_Butt_S");
					}
					else if ((bool)tempTile.east && validRoadConnection(tempTile.east))
					{
						setTileArt("Road_Butt_W");
					}
					else if ((bool)tempTile.west && validRoadConnection(tempTile.west))
					{
						setTileArt("Road_Butt_E");
					}
				}
				else if (tempTile.terrain == TerrainType.water)
				{
					if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_4WayPinch");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.north.west && tempTile.north.west.terrain != tempTile.terrain && (bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_2WayPinch_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.north.west && tempTile.north.west.terrain != tempTile.terrain && (bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_2WayPinch_SE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.south.west && tempTile.south.west.terrain != tempTile.terrain && (bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_2WayPinch_NW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.south.west && tempTile.south.west.terrain != tempTile.terrain && (bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_2WayPinch_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain)
					{
						setTileArt("Water_T_W");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain)
					{
						setTileArt("Water_T_E");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain && (bool)tempTile.north.west && tempTile.north.west.terrain != tempTile.terrain)
					{
						setTileArt("Water_T_N");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain && (bool)tempTile.south.west && tempTile.south.west.terrain != tempTile.terrain)
					{
						setTileArt("Water_T_S");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						setTileArt("Water_Solo");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain)
					{
						setTileArt("Water_Corner2_NW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain)
					{
						setTileArt("Water_Corner2_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_Corner2_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain)
					{
						setTileArt("Water_Corner2_SE");
					}
					else if ((bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_W");
					}
					else if ((bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_WS");
					}
					else if ((bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain != tempTile.terrain)
					{
						setTileArt("Water_Pinch_WN");
					}
					else if ((bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_E");
					}
					else if ((bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.east.south && tempTile.east.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_ES");
					}
					else if ((bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.east.north && tempTile.east.north.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain != tempTile.terrain)
					{
						setTileArt("Water_Pinch_EN");
					}
					else if ((bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.north.west && tempTile.north.west.terrain != tempTile.terrain && (bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_N");
					}
					else if ((bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.north.west && tempTile.north.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_NW");
					}
					else if ((bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain)
					{
						setTileArt("Water_Pinch_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.south.west && tempTile.south.west.terrain != tempTile.terrain && (bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_S");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.south.west && tempTile.south.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain)
					{
						setTileArt("Water_Pinch_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain)
					{
						setTileArt("Water_Pinch_SE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain)
					{
						if ((bool)tempTile.west.south && tempTile.west.south.terrain != tempTile.terrain && (bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain)
						{
							setTileArt("Water_Bowtie_SW2NE");
						}
						else if ((bool)tempTile.west.north && tempTile.west.north.terrain != tempTile.terrain && (bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain)
						{
							setTileArt("Water_Bowtie_NW2SE");
						}
						else if ((bool)tempTile.south.west && tempTile.south.west.terrain != tempTile.terrain)
						{
							setTileArt("Water_Concave_SW");
						}
						else if ((bool)tempTile.south.east && tempTile.south.east.terrain != tempTile.terrain)
						{
							setTileArt("Water_Concave_SE");
						}
						else if ((bool)tempTile.north.east && tempTile.north.east.terrain != tempTile.terrain)
						{
							setTileArt("Water_Concave_NE");
						}
						else if ((bool)tempTile.north.west && tempTile.north.west.terrain != tempTile.terrain)
						{
							setTileArt("Water_Concave_NW");
						}
						else
						{
							setTileArt("Water");
						}
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						setTileArt("Water_Nub_S");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						setTileArt("Water_Nub_E");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain)
					{
						setTileArt("Water_Nub_W");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						setTileArt("Water_Nub_N");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain)
					{
						if (tempTile.variant == 2)
						{
							setTileArt("Bridge_NS");
						}
						else
						{
							setTileArt("Water_Horizontal_Narrow");
						}
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						if (tempTile.variant == 2)
						{
							setTileArt("Bridge_EW");
						}
						else
						{
							setTileArt("Water_Vertical_Narrow");
						}
					}
					else if (((bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain != tempTile.terrain) || (!tempTile.west && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain != tempTile.terrain) || (!tempTile.east && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.south && tempTile.south.terrain != tempTile.terrain))
					{
						setTileArt("Water_Horizontal_S");
					}
					else if (((bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain) || (!tempTile.west && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain) || (!tempTile.east && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain))
					{
						setTileArt("Water_Horizontal_N");
					}
					else if (((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain) || (!tempTile.south && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain) || (!tempTile.north && (bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain))
					{
						setTileArt("Water_Vertical_W");
					}
					else if (((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain) || (!tempTile.south && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain) || (!tempTile.north && (bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain))
					{
						setTileArt("Water_Vertical_E");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain)
					{
						setTileArt("Water_Corner_SW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain != tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain == tempTile.terrain)
					{
						setTileArt("Water_Corner_NW");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain == tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain != tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						setTileArt("Water_Corner_NE");
					}
					else if ((bool)tempTile.south && tempTile.south.terrain != tempTile.terrain && (bool)tempTile.north && tempTile.north.terrain == tempTile.terrain && (bool)tempTile.west && tempTile.west.terrain == tempTile.terrain && (bool)tempTile.east && tempTile.east.terrain != tempTile.terrain)
					{
						setTileArt("Water_Corner_SE");
					}
					else
					{
						setTileArt("Water");
					}
				}
				else if (tempTile.terrain == TerrainType.cover)
				{
					if (tempTile.variant == 2)
					{
						setTileArt("Cover_2");
					}
					else if (tempTile.variant == 3)
					{
						setTileArt("Cover_3");
					}
					else if (tempTile.variant == 4)
					{
						setTileArt("Cover_4");
					}
					else
					{
						setTileArt("Cover_1");
					}
				}
				else if (tempTile.terrain == TerrainType.rubble)
				{
					setTileArt("Rubble");
				}
				else if (tempTile.variant == 2)
				{
					setTileArt("Sand_2");
				}
				else if (tempTile.variant == 3)
				{
					setTileArt("Sand_3");
				}
				else if (tempTile.variant == 4)
				{
					setTileArt("Sand_4");
				}
				else
				{
					setTileArt("Sand");
				}
			}
		}
		if (day)
		{
			toggleWaterAnimation(true, true);
			toggleWaterAnimation(false, false);
		}
		else
		{
			toggleWaterAnimation(true, false);
			toggleWaterAnimation(false, true);
		}
		if (editorMode)
		{
			StartCoroutine_Auto(saveMap());
		}
	}

	public virtual void preloadPortraits()
	{
		if (editorMode)
		{
			return;
		}
		int whichCinematic;
		for (int i = 0; i < Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics); i++)
		{
			whichCinematic = DB.maps[DB.levelToLoad].cinematics[i].whichCinematic;
			for (int j = 0; j < Extensions.get_length((Array)DB.cinematics[whichCinematic].steps); j++)
			{
				for (int k = 0; k < Extensions.get_length((Array)DB.cinematics[whichCinematic].steps[j].portraitCommands); k++)
				{
					if (DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait != CharacterPortraitEnum.empty && portraitTextures[(int)DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait] == null)
					{
						portraitTextures[(int)DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait] = (Texture2D)Resources.Load(DB.portraits[(int)DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait].texturePath);
					}
				}
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)legends); i++)
		{
			if (legends[i] != LegendEnum.empty)
			{
				CharacterPortraitEnum portrait = DB.legends[(int)legends[i]].portrait;
				if (portraitTextures[(int)portrait] == null)
				{
					portraitTextures[(int)portrait] = (Texture2D)Resources.Load(DB.portraits[(int)portrait].texturePath);
				}
			}
		}
		if (DB.maps[DB.levelToLoad].firstCinematic == -1)
		{
			return;
		}
		whichCinematic = DB.maps[DB.levelToLoad].firstCinematic;
		for (int j = 0; j < Extensions.get_length((Array)DB.cinematics[whichCinematic].steps); j++)
		{
			for (int k = 0; k < Extensions.get_length((Array)DB.cinematics[whichCinematic].steps[j].portraitCommands); k++)
			{
				if (DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait != CharacterPortraitEnum.empty && portraitTextures[(int)DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait] == null)
				{
					portraitTextures[(int)DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait] = (Texture2D)Resources.Load(DB.portraits[(int)DB.cinematics[whichCinematic].steps[j].portraitCommands[k].whichPortrait].texturePath);
				}
			}
		}
	}

	public virtual void applyGlobalPerks(bool forceUnlock)
	{
		for (int i = 0; i < Extensions.get_length((Array)legends); i++)
		{
			int num = (int)legends[i];
			if (num == 999 || legendPowers[i] == LegendPowerSetting.off)
			{
				continue;
			}
			for (int j = 0; j < Extensions.get_length((Array)DB.legends[num].perkList); j++)
			{
				if (!DB.legends[num].perkList[j].unlocked && !forceUnlock)
				{
					continue;
				}
				for (int k = 0; k < Extensions.get_length((Array)DB.legends[num].perkList[j].effects); k++)
				{
					if (!DB.legends[num].perkList[j].effects[k].globalEffect)
					{
						continue;
					}
					if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.wagonPower)
					{
						wagonHealingPower[i] = (int)((float)wagonHealingPower[i] + DB.legends[num].perkList[j].effects[k].power);
					}
					else if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.dayIncome)
					{
						dayIncome[i] += DB.legends[num].perkList[j].effects[k].power;
					}
					else if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.nightIncome)
					{
						nightIncome[i] += DB.legends[num].perkList[j].effects[k].power;
					}
					else if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.chuckBuildings)
					{
						resupplyFromStructures[i] = true;
					}
					else if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.structureShielding)
					{
						structureShields[i] -= DB.legends[num].perkList[j].effects[k].power;
					}
					else if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.healingGraveyards)
					{
						graveyardHeals[i] = (int)((float)graveyardHeals[i] + DB.legends[num].perkList[j].effects[k].power);
					}
					else if (DB.legends[num].perkList[j].effects[k].buffType == BuffType.graveyardArmor)
					{
						graveyardArmor[i] -= DB.legends[num].perkList[j].effects[k].power;
					}
					else
					{
						if (DB.legends[num].perkList[j].effects[k].buffType != BuffType.price)
						{
							continue;
						}
						if (DB.legends[num].perkList[j].effects[k].effectAllUnits)
						{
							for (int l = 0; l < Extensions.get_length((Array)priceLists[i].priceMod); l++)
							{
								priceLists[i].priceMod[l] = priceLists[i].priceMod[l] - DB.legends[num].perkList[j].effects[k].power;
							}
						}
						else
						{
							UnitType unitType = DB.legends[num].perkList[j].effects[k].unitType;
							priceLists[i].priceMod[(int)unitType] = priceLists[i].priceMod[(int)unitType] - DB.legends[num].perkList[j].effects[k].power;
						}
					}
				}
			}
		}
	}

	public virtual void Update()
	{
		if (editorMode)
		{
			editorControls();
		}
		else
		{
			if (Input.GetKeyDown("v"))
			{
				victory = true;
				victoryScreenEnabled = true;
				lockInput = true;
				StartCoroutine_Auto(victoryScreen(true));
			}
			if (Input.GetKey("d"))
			{
				cameraTargetPosition.x += 1f * Time.deltaTime;
			}
			if (!victory && !turnWarmup)
			{
				checkForVictory();
			}
			if (!(cinematicDelay <= 0f))
			{
				if (!moveInProgress)
				{
					cinematicDelay -= Time.deltaTime;
				}
				if (!(cinematicDelay > 0f))
				{
					cinematicDelay = 0f;
					currentCinematicStep++;
					executeCinematicStep();
				}
			}
			else if (cinematicMode)
			{
				PlayerInput();
			}
			else if (victory && !victoryScreenEnabled)
			{
				victoryScreenEnabled = true;
				lockInput = true;
				StartCoroutine_Auto(victoryScreen(true));
			}
			else if (defeat && !victoryScreenEnabled)
			{
				victoryScreenEnabled = true;
				lockInput = true;
				StartCoroutine_Auto(victoryScreen(false));
			}
			else if (!turnWarmup && !defeat && !victory)
			{
				if (players[activeFaction - 1] == PlayerStatus.AI)
				{
					// An exception anywhere in the AI (a null tile, a missing target,
					// a bad path) used to abort Update for that frame and leave the
					// turn half-finished, which reads as "the AI never ends its turn".
					// Catch it, log it, and let the watchdog in AI() end the turn
					// instead of freezing the match.
					try
					{
						AggroDefenders();
						AI();
						FastForwardCommand();
					}
					catch (Exception ex)
					{
						MonoBehaviour.print("AI exception, ending turn: " + ex);
						selectedUnit = null;
						selectedTile = null;
						AIpurchaseMode = false;
						purchaseDelay = 0f;
						currentAIPass = 0;
						if (!turnEnding)
						{
							StartCoroutine_Auto(endTurn(true));
						}
					}
				}
				else if (players[activeFaction - 1] == PlayerStatus.defeated)
				{
					StartCoroutine_Auto(endTurn(false));
				}
				else if (!lockInput)
				{
					PlayerInput();
				}
			}
			else if (turnWarmup && !fader.enabled)
			{
				if (!resuming && fireFirstCinematic && currentRound == 1 && activeFaction == 1 && DB.maps[DB.levelToLoad].firstCinematic != -1)
				{
					startMusic();
					fireFirstCinematic = false;
					cinematicMode = true;
					currentCinematicStep = 0;
					activeCinematic = DB.maps[DB.levelToLoad].firstCinematic;
					executeCinematicStep();
				}
				else
				{
					turnWarmupTimer -= Time.deltaTime;
					if (!roundStartAnimationPlaying)
					{
						roundStartAnimation.Play("effect", 0, 0f);
						roundStartAnimationPlaying = true;
						if (legends[activeFaction - 1] != LegendEnum.empty)
						{
							portraitSpriteRenderer.material.mainTexture = portraitTextures[(int)DB.legends[(int)legends[activeFaction - 1]].portrait];
							roundStartTextAnchor.localPosition = new Vector3(0f, -0.6f, 4f);
						}
						else
						{
							portraitSpriteRenderer.material.mainTexture = null;
							roundStartTextAnchor.localPosition = new Vector3(-1f, 0f, 4f);
						}
					}
					if (!(turnWarmupTimer > 0f) && !cinematicMode && !triggeredCinematicAlready)
					{
						startMusic();
						if (!resuming)
						{
							currentCinematicStep = 0;
							startCinematic();
							if (cinematicMode)
							{
								triggeredCinematicAlready = true;
								executeCinematicStep();
							}
						}
					}
					if (!(turnWarmupTimer > 0f) && !cinematicMode && !resupplyActive)
					{
						flagRenderer.material.mainTexture = flagColors[activeFaction - 1];
						showTopLeft = true;
						if (players[activeFaction - 1] == PlayerStatus.player)
						{
							menuIcon.enabled = true;
							ffIcon.enabled = false;
						}
						else
						{
							menuIcon.enabled = false;
							ffIcon.enabled = true;
						}
						if (!resuming)
						{
							updateAvailableUnitCount();
							StartCoroutine_Auto(resupply());
						}
						else
						{
							updateAvailableUnitCount();
							turnWarmup = false;
							resuming = false;
							fireFirstCinematic = false;
						}
						turnWarmupTimer = 0f;
					}
				}
			}
		}
		if (!editorMode)
		{
			misc();
		}
		FadeMusic();
		crossFadeAnimation();
		cameraAnimation();
		UIAnimation();
		for (int i = 0; i < Extensions.get_length((Array)masterUnitArray); i++)
		{
			if ((bool)masterUnitArray[i])
			{
				masterUnitArray[i].RemoteUpdate();
			}
		}
	}

	public virtual void editorControls()
	{
		int num = 0;
		if (Input.GetKey(KeyCode.LeftShift) && 4 != 0)
		{
			num = 10;
		}
		if (Input.GetKeyDown("f"))
		{
			StartCoroutine_Auto(crossFade());
		}
		if (Input.GetKeyDown("-"))
		{
			Time.timeScale = 0.1f;
		}
		else if (Input.GetKeyDown("="))
		{
			Time.timeScale = 1f;
		}
		if (Input.GetKey("d"))
		{
			float x = cameraTransform.position.x + scrollSpeed * Time.deltaTime;
			Vector3 position = cameraTransform.position;
			float num2 = (position.x = x);
			Vector3 vector = (cameraTransform.position = position);
		}
		else if (Input.GetKey("a"))
		{
			float x2 = cameraTransform.position.x - scrollSpeed * Time.deltaTime;
			Vector3 position2 = cameraTransform.position;
			float num3 = (position2.x = x2);
			Vector3 vector3 = (cameraTransform.position = position2);
		}
		else if (Input.GetKey("w"))
		{
			float z = cameraTransform.position.z + scrollSpeed * Time.deltaTime;
			Vector3 position3 = cameraTransform.position;
			float num4 = (position3.z = z);
			Vector3 vector5 = (cameraTransform.position = position3);
		}
		else if (Input.GetKey("s"))
		{
			float z2 = cameraTransform.position.z - scrollSpeed * Time.deltaTime;
			Vector3 position4 = cameraTransform.position;
			float num5 = (position4.z = z2);
			Vector3 vector7 = (cameraTransform.position = position4);
		}
		else if (Input.GetKeyDown("1"))
		{
			if (paintMode == PaintMode.terrain)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (tempTile.variant != 1)
					{
						tempTile.variant = 1;
						drawTerrain();
					}
				}
			}
			else if (paintMode == PaintMode.buildings)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.building)
					{
						tempTile.building.faction = 1;
					}
				}
			}
			else if (paintMode == PaintMode.units)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.unit)
					{
						tempTile.unit.faction = 1;
						tempTile.unit.updateFactionArt();
					}
				}
			}
			else if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[1 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[1 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[1 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
			StartCoroutine_Auto(saveMap());
		}
		else if (Input.GetKeyDown("2"))
		{
			if (paintMode == PaintMode.terrain)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (tempTile.variant != 2)
					{
						tempTile.variant = 2;
						drawTerrain();
					}
				}
			}
			else if (paintMode == PaintMode.buildings)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.building)
					{
						tempTile.building.faction = 2;
					}
				}
			}
			else if (paintMode == PaintMode.units)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.unit)
					{
						tempTile.unit.faction = 2;
						tempTile.unit.updateFactionArt();
					}
				}
			}
			else if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[2 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[2 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[2 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
			StartCoroutine_Auto(saveMap());
		}
		else if (Input.GetKeyDown("3"))
		{
			if (paintMode == PaintMode.terrain)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (tempTile.variant != 3)
					{
						tempTile.variant = 3;
						drawTerrain();
					}
				}
			}
			else if (paintMode == PaintMode.buildings)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.building)
					{
						tempTile.building.faction = 3;
					}
				}
			}
			else if (paintMode == PaintMode.units)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.unit)
					{
						tempTile.unit.faction = 3;
						tempTile.unit.updateFactionArt();
					}
				}
			}
			else if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[3 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[3 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[3 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
			StartCoroutine_Auto(saveMap());
		}
		else if (Input.GetKeyDown("4"))
		{
			if (paintMode == PaintMode.terrain)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (tempTile.variant != 4)
					{
						tempTile.variant = 4;
						drawTerrain();
					}
				}
			}
			else if (paintMode == PaintMode.buildings)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.building)
					{
						tempTile.building.faction = 4;
					}
				}
			}
			else if (paintMode == PaintMode.units)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.unit)
					{
						tempTile.unit.faction = 4;
						tempTile.unit.updateFactionArt();
					}
				}
			}
			else if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[4 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[4 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[4 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
			StartCoroutine_Auto(saveMap());
		}
		else if (Input.GetKeyDown("5"))
		{
			if (paintMode == PaintMode.terrain)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (tempTile.variant != 5)
					{
						tempTile.variant = 5;
						drawTerrain();
					}
				}
			}
			else if (paintMode == PaintMode.buildings)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tempTile.building)
					{
						tempTile.building.faction = 0;
					}
				}
			}
			else if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[5 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[5 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[5 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
			StartCoroutine_Auto(saveMap());
		}
		else if (Input.GetKeyDown("6"))
		{
			if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[6 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[6 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[6 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
		}
		else if (Input.GetKeyDown("7"))
		{
			if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[7 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[7 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[7 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
		}
		else if (Input.GetKeyDown("8"))
		{
			if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[8 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[8 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[8 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
		}
		else if (Input.GetKeyDown("9"))
		{
			if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[9 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[9 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[9 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
		}
		else if (Input.GetKeyDown("0"))
		{
			if (paintMode == PaintMode.cinematicTiles)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if (cinematicTiles[0 + num] != new Vector2(tempTile.r, tempTile.c))
					{
						cinematicTiles[0 + num] = new Vector2(tempTile.r, tempTile.c);
					}
					else
					{
						cinematicTiles[0 + num] = new Vector2(-1f, -1f);
					}
					updateCinematicTileLabels(true);
				}
			}
		}
		else if (Input.GetKeyDown("[") && !Input.GetKey(KeyCode.LeftShift))
		{
			ray = cameraLens.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out hit, 10f, tileMask))
			{
				tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
				worldBorderSW.position = tempTile.myTransform.position - new Vector3(0.5f, 0f, 0.5f);
				StartCoroutine_Auto(saveMap());
			}
		}
		else if (Input.GetKeyDown("[") && Input.GetKey(KeyCode.LeftShift))
		{
			worldBorderSW.position = new Vector3(-0.5f, 0f, -0.5f);
			StartCoroutine_Auto(saveMap());
		}
		else if (Input.GetKeyDown("]") && !Input.GetKey(KeyCode.LeftShift))
		{
			ray = cameraLens.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out hit, 10f, tileMask))
			{
				tempTile = (Tile)hit.transform.GetComponent(typeof(Tile));
				worldBorderNE.position = tempTile.myTransform.position + new Vector3(0.5f, 0f, 0.5f);
				StartCoroutine_Auto(saveMap());
			}
		}
		else if (Input.GetKeyDown("]") && Input.GetKey(KeyCode.LeftShift))
		{
			worldBorderNE.position = new Vector3(39.5f, 0f, 39.5f);
			StartCoroutine_Auto(saveMap());
		}
		if (Input.GetKeyDown("e"))
		{
			if (paintMode == PaintMode.doodads)
			{
				doodadBrush++;
				if (doodadBrush == DoodadType.total)
				{
					doodadBrush = DoodadType.dust_large;
				}
				editorText.text = doodadBrush.ToString();
			}
			else if (paintMode == PaintMode.buildings)
			{
				buildingBrush++;
				if (buildingBrush == BuildingType.total)
				{
					buildingBrush = BuildingType.saloon;
				}
				editorText.text = buildingBrush.ToString();
			}
			else if (paintMode == PaintMode.units)
			{
				unitBrush++;
				if (unitBrush == UnitType.total)
				{
					unitBrush = UnitType.gunslinger;
				}
				editorText.text = unitBrush.ToString();
			}
			else
			{
				terrainBrush++;
				if (terrainBrush == TerrainType.total)
				{
					terrainBrush = TerrainType.desert;
				}
				editorText.text = terrainBrush.ToString();
			}
		}
		else if (Input.GetKeyDown("q"))
		{
			if (paintMode == PaintMode.doodads)
			{
				doodadBrush--;
				if (doodadBrush < DoodadType.dust_large)
				{
					doodadBrush = DoodadType.dust_small;
				}
				editorText.text = doodadBrush.ToString();
			}
			else if (paintMode == PaintMode.buildings)
			{
				buildingBrush--;
				if (buildingBrush < BuildingType.saloon)
				{
					buildingBrush = BuildingType.mine;
				}
				editorText.text = buildingBrush.ToString();
			}
			else if (paintMode == PaintMode.units)
			{
				unitBrush--;
				if (unitBrush < UnitType.gunslinger)
				{
					unitBrush = UnitType.LEGEND;
				}
				editorText.text = unitBrush.ToString();
			}
			else
			{
				terrainBrush--;
				if (terrainBrush < TerrainType.desert)
				{
					terrainBrush = TerrainType.cover;
				}
				editorText.text = terrainBrush.ToString();
			}
		}
		else if (Input.GetKeyDown(KeyCode.Tab))
		{
			if (paintMode == PaintMode.terrain)
			{
				paintMode = PaintMode.doodads;
				editorText.text = doodadBrush.ToString();
			}
			else if (paintMode == PaintMode.doodads)
			{
				paintMode = PaintMode.buildings;
				editorText.text = buildingBrush.ToString();
			}
			else if (paintMode == PaintMode.buildings)
			{
				paintMode = PaintMode.units;
				editorText.text = unitBrush.ToString();
			}
			else if (paintMode == PaintMode.units)
			{
				paintMode = PaintMode.cinematicTiles;
				editorText.text = "Cinematic Tiles";
				updateCinematicTileLabels(true);
			}
			else if (paintMode == PaintMode.cinematicTiles)
			{
				paintMode = PaintMode.defend;
				editorText.text = "Mark Defenders";
				updateCinematicTileLabels(false);
				displayDefenders();
			}
			else
			{
				paintMode = PaintMode.terrain;
				displayDefenders();
				editorText.text = terrainBrush.ToString();
			}
		}
		if (paintMode == PaintMode.cinematicTiles)
		{
			return;
		}
		if (paintMode == PaintMode.doodads)
		{
			if ((bool)draggingDoodad)
			{
				Vector3 vector9 = cameraLens.ScreenToWorldPoint(Input.mousePosition);
				float x3 = vector9.x;
				Vector3 position5 = draggingDoodad.position;
				float num6 = (position5.x = x3);
				Vector3 vector10 = (draggingDoodad.position = position5);
				float z3 = vector9.z;
				Vector3 position6 = draggingDoodad.position;
				float num7 = (position6.z = z3);
				Vector3 vector12 = (draggingDoodad.position = position6);
			}
			if (Input.GetMouseButtonDown(0) && draggingDoodad == null)
			{
				tempGO = UnityEngine.Object.Instantiate(doodadPrefabs[(int)doodadBrush]);
				Vector3 vector9 = cameraLens.ScreenToWorldPoint(Input.mousePosition);
				draggingDoodad = tempGO.transform;
				int num8 = (int)doodadBrush;
				draggingDoodad.name = num8.ToString();
				float x4 = vector9.x;
				Vector3 position7 = draggingDoodad.position;
				float num9 = (position7.x = x4);
				Vector3 vector14 = (draggingDoodad.position = position7);
				float z4 = vector9.z;
				Vector3 position8 = draggingDoodad.position;
				float num10 = (position8.z = z4);
				Vector3 vector16 = (draggingDoodad.position = position8);
			}
			if (Input.GetMouseButtonUp(0))
			{
				draggingDoodad = null;
				StartCoroutine_Auto(saveMap());
			}
			if (Input.GetMouseButtonUp(1))
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, doodadMask))
				{
					UnityEngine.Object.Destroy(hit.transform.parent.gameObject);
					StartCoroutine_Auto(saveMap());
				}
			}
			if (Input.GetMouseButton(2) && draggingDoodad == null)
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, doodadMask))
				{
					draggingDoodad = hit.transform.parent;
				}
			}
		}
		else if (paintMode == PaintMode.buildings)
		{
			if (Input.GetMouseButtonDown(0))
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					Tile tile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tile.building)
					{
						UnityEngine.Object.Destroy(tile.building.gameObject);
					}
					tempGO = UnityEngine.Object.Instantiate(buildingPrefabs[(int)buildingBrush]);
					tempGO.transform.position = tile.myTransform.position;
					Building building = (Building)tempGO.GetComponent(typeof(Building));
					tile.building = building;
					StartCoroutine_Auto(saveMap());
				}
			}
			else
			{
				if (!Input.GetMouseButtonDown(1))
				{
					return;
				}
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					Tile tile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tile.building)
					{
						UnityEngine.Object.Destroy(tile.building.gameObject);
					}
					StartCoroutine_Auto(saveMap());
				}
			}
		}
		else if (paintMode == PaintMode.defend)
		{
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			ray = cameraLens.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(ray, out hit, 10f, tileMask))
			{
				return;
			}
			Tile tile = (Tile)hit.transform.GetComponent(typeof(Tile));
			if ((bool)tile.unit)
			{
				if (!tile.unit.defending)
				{
					tile.unit.defending = true;
				}
				else
				{
					tile.unit.defending = false;
				}
				displayDefenders();
				StartCoroutine_Auto(saveMap());
			}
		}
		else if (paintMode == PaintMode.units)
		{
			if (Input.GetMouseButtonDown(0))
			{
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					Tile tile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tile.unit)
					{
						UnityEngine.Object.Destroy(tile.unit.gameObject);
					}
					tempGO = UnityEngine.Object.Instantiate(unitPrefabs[(int)unitBrush]);
					tempGO.transform.position = tile.myTransform.position;
					(tile.unit = (Unit)tempGO.GetComponent(typeof(Unit))).myTile = tile;
					StartCoroutine_Auto(saveMap());
				}
			}
			else
			{
				if (!Input.GetMouseButtonDown(1))
				{
					return;
				}
				ray = cameraLens.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, 10f, tileMask))
				{
					Tile tile = (Tile)hit.transform.GetComponent(typeof(Tile));
					if ((bool)tile.unit)
					{
						UnityEngine.Object.Destroy(tile.unit.gameObject);
					}
					StartCoroutine_Auto(saveMap());
				}
			}
		}
		else
		{
			if (!Input.GetMouseButton(0))
			{
				return;
			}
			ray = cameraLens.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(ray, out hit, 10f, tileMask))
			{
				return;
			}
			Tile tile = (Tile)hit.transform.GetComponent(typeof(Tile));
			if (tile.terrain != terrainBrush)
			{
				tile.terrain = terrainBrush;
				if (terrainBrush == TerrainType.cover)
				{
					tile.variant = UnityEngine.Random.Range(1, 5);
				}
				drawTerrain();
			}
		}
	}

	public virtual IEnumerator victoryScreen(bool win)
	{
		return new _0024victoryScreen_00241718(win, this).GetEnumerator();
	}

	public virtual void checkForVictory()
	{
		if (DB.victoryCondition == VictoryCondition.soloMission)
		{
			if (players[1] == PlayerStatus.defeated)
			{
				victory = true;
				for (int i = 0; i < Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics); i++)
				{
					if (DB.maps[DB.levelToLoad].cinematics[i].onVictory)
					{
						currentCinematicStep = 0;
						playingFinalCinematic = true;
						cinematicMode = true;
						activeCinematic = DB.maps[DB.levelToLoad].cinematics[i].whichCinematic;
						executeCinematicStep();
						i = Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics);
					}
				}
			}
			else if (players[0] == PlayerStatus.defeated)
			{
				defeat = true;
			}
		}
		else if (DB.victoryCondition == VictoryCondition.defeat2and4)
		{
			if (players[1] == PlayerStatus.defeated && players[3] == PlayerStatus.defeated)
			{
				victory = true;
				for (int i = 0; i < Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics); i++)
				{
					if (DB.maps[DB.levelToLoad].cinematics[i].onVictory)
					{
						currentCinematicStep = 0;
						playingFinalCinematic = true;
						cinematicMode = true;
						activeCinematic = DB.maps[DB.levelToLoad].cinematics[i].whichCinematic;
						executeCinematicStep();
						i = Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics);
					}
				}
			}
			else if (players[0] == PlayerStatus.defeated)
			{
				defeat = true;
			}
		}
		else if (DB.victoryCondition == VictoryCondition.defeatAll)
		{
			if (players[1] == PlayerStatus.defeated && players[2] == PlayerStatus.defeated && players[3] == PlayerStatus.defeated)
			{
				victory = true;
				for (int i = 0; i < Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics); i++)
				{
					if (DB.maps[DB.levelToLoad].cinematics[i].onVictory)
					{
						currentCinematicStep = 0;
						playingFinalCinematic = true;
						cinematicMode = true;
						activeCinematic = DB.maps[DB.levelToLoad].cinematics[i].whichCinematic;
						executeCinematicStep();
						i = Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics);
					}
				}
			}
			else if (players[0] == PlayerStatus.defeated)
			{
				defeat = true;
			}
		}
		else
		{
			if (DB.victoryCondition != VictoryCondition.lastTeamStanding)
			{
				return;
			}
			for (int i = 0; i < Extensions.get_length((Array)countedTeams); i++)
			{
				countedTeams[i] = false;
			}
			for (int i = 0; i < Extensions.get_length((Array)players); i++)
			{
				if (players[i] == PlayerStatus.player || players[i] == PlayerStatus.AI)
				{
					countedTeams[teams[i] - 1] = true;
				}
			}
			int num = 0;
			for (int i = 0; i < Extensions.get_length((Array)countedTeams); i++)
			{
				if (countedTeams[i])
				{
					num++;
				}
			}
			if (num == 1)
			{
				victory = true;
			}
		}
	}

	public virtual void executeCinematicStep()
	{
		if (currentCinematicStep >= Extensions.get_length((Array)DB.cinematics[activeCinematic].steps))
		{
			showDescriptionWindow = false;
			cinematicMode = false;
			for (int i = 0; i < Extensions.get_length((Array)portraitSlots); i++)
			{
				portraitSlots[i].activePortrait = CharacterPortraitEnum.empty;
				portraitSlots[i].active = false;
			}
			tileSelectEffect.looping = false;
			tileSelectEffect.Stop();
			return;
		}
		if (DB.cinematics[activeCinematic].steps[currentCinematicStep].soundTrigger != -1)
		{
			soundPool.Play(DB.cinematics[activeCinematic].steps[currentCinematicStep].soundTrigger);
		}
		if (DB.cinematics[activeCinematic].steps[currentCinematicStep].dialogString != string.Empty)
		{
			showDescriptionWindow = true;
			dialogText.printText(DB.cinematics[activeCinematic].steps[currentCinematicStep].dialogString);
			if (DB.cinematics[activeCinematic].steps[currentCinematicStep].soundTrigger != -1)
			{
				soundPool.Play(DB.cinematics[activeCinematic].steps[currentCinematicStep].soundTrigger);
			}
		}
		else
		{
			if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.closeDialog)
			{
				showDescriptionWindow = false;
				for (int i = 0; i < Extensions.get_length((Array)portraitSlots); i++)
				{
					portraitSlots[i].activePortrait = CharacterPortraitEnum.empty;
					portraitSlots[i].active = false;
				}
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.centerCamera)
			{
				int num = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].x;
				int num2 = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].y;
				cameraCenter(grid.row[num].column[num2].myTransform.position);
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.flashTile)
			{
				int num = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].x;
				int num2 = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].y;
				tileSelectEffect.looping = false;
				tileSelectEffect.Play(grid.row[num].column[num2].myTransform.position);
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.restrictInput)
			{
				if (DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x == -1f)
				{
					restrictInputToTile = new Vector2(-1f, -1f);
				}
				else
				{
					int num = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].x;
					int num2 = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].y;
					restrictInputToTile = new Vector2(num, num2);
				}
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.advanceCinematicOnFingerDown)
			{
				advanceCinematicOnFingerDown = true;
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.tutorialArrow)
			{
				if (DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x == -1f)
				{
					tutorialArrow.position = new Vector3(-10f, 0f, -10f);
				}
				else
				{
					int num = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].x;
					int num2 = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].y;
					tutorialArrow.position = grid.row[num].column[num2].myTransform.position;
				}
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.constantFlash)
			{
				int num = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].x;
				int num2 = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].y;
				tileSelectEffect.looping = true;
				tileSelectEffect.Play(grid.row[num].column[num2].myTransform.position);
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.stopFlashing)
			{
				tileSelectEffect.looping = false;
				tileSelectEffect.Stop();
			}
			else if (DB.cinematics[activeCinematic].steps[currentCinematicStep].tileAction == TileAction.moveUnit)
			{
				int num = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].x;
				int num2 = (int)cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.x].y;
				float x = cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.y].x;
				float y = cinematicTiles[(int)DB.cinematics[activeCinematic].steps[currentCinematicStep].cinematicTile.y].y;
				if ((bool)grid.row[num].column[num2].unit)
				{
					selectedUnit = grid.row[num].column[num2].unit;
					selectedTile = grid.row[num].column[num2];
					selectedUnit.tileOfOrigin = selectedTile;
					Tile toWhichTile = grid.row[(int)x].column[(int)y];
					calculateSteps(40, false, false);
					moveCommand(toWhichTile);
					cinematicMoveInProgress = true;
				}
			}
			if (!(DB.cinematics[activeCinematic].steps[currentCinematicStep].stepDelay <= 0f))
			{
				cinematicDelay = DB.cinematics[activeCinematic].steps[currentCinematicStep].stepDelay;
			}
			else
			{
				cinematicDelay = 0.01f;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands); i++)
		{
			int whichSlot;
			if (DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait == CharacterPortraitEnum.empty)
			{
				whichSlot = (int)DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichSlot;
				portraitSlots[whichSlot].activePortrait = CharacterPortraitEnum.empty;
				continue;
			}
			whichSlot = (int)DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichSlot;
			if (portraitSlots[whichSlot].activePortrait != DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait)
			{
				portraitSlots[whichSlot].activePortrait = DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait;
				portraitSlots[whichSlot].rend.material.mainTexture = portraitTextures[(int)portraitSlots[whichSlot].activePortrait];
				if (!(portraitSlots[whichSlot].tran.localScale.x >= 0f))
				{
					float x2 = portraitSlots[whichSlot].defaultPosition + 1.5f;
					Vector3 localPosition = portraitSlots[whichSlot].tran.localPosition;
					float num3 = (localPosition.x = x2);
					Vector3 vector = (portraitSlots[whichSlot].tran.localPosition = localPosition);
				}
				else
				{
					float x3 = portraitSlots[whichSlot].defaultPosition - 1.5f;
					Vector3 localPosition2 = portraitSlots[whichSlot].tran.localPosition;
					float num4 = (localPosition2.x = x3);
					Vector3 vector3 = (portraitSlots[whichSlot].tran.localPosition = localPosition2);
				}
				if (whichSlot == 0 && portraitSlots[1].activePortrait == DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait)
				{
					portraitSlots[1].activePortrait = CharacterPortraitEnum.empty;
					int num5 = 0;
					Color color = portraitSlots[1].rend.material.color;
					float num6 = (color.a = num5);
					Color color2 = (portraitSlots[1].rend.material.color = color);
					portraitSlots[1].rend.enabled = false;
					if (!(portraitSlots[whichSlot].tran.localScale.x >= 0f))
					{
						float x4 = portraitSlots[whichSlot].defaultPosition - 1.5f;
						Vector3 localPosition3 = portraitSlots[whichSlot].tran.localPosition;
						float num7 = (localPosition3.x = x4);
						Vector3 vector5 = (portraitSlots[whichSlot].tran.localPosition = localPosition3);
					}
					else
					{
						float x5 = portraitSlots[whichSlot].defaultPosition + 1.5f;
						Vector3 localPosition4 = portraitSlots[whichSlot].tran.localPosition;
						float num8 = (localPosition4.x = x5);
						Vector3 vector7 = (portraitSlots[whichSlot].tran.localPosition = localPosition4);
					}
				}
				else if (whichSlot == 3 && portraitSlots[2].activePortrait == DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait)
				{
					portraitSlots[2].activePortrait = CharacterPortraitEnum.empty;
					int num9 = 0;
					Color color4 = portraitSlots[2].rend.material.color;
					float num10 = (color4.a = num9);
					Color color5 = (portraitSlots[2].rend.material.color = color4);
					portraitSlots[2].rend.enabled = false;
					if (!(portraitSlots[whichSlot].tran.localScale.x >= 0f))
					{
						float x6 = portraitSlots[whichSlot].defaultPosition - 1.5f;
						Vector3 localPosition5 = portraitSlots[whichSlot].tran.localPosition;
						float num11 = (localPosition5.x = x6);
						Vector3 vector9 = (portraitSlots[whichSlot].tran.localPosition = localPosition5);
					}
					else
					{
						float x7 = portraitSlots[whichSlot].defaultPosition + 1.5f;
						Vector3 localPosition6 = portraitSlots[whichSlot].tran.localPosition;
						float num12 = (localPosition6.x = x7);
						Vector3 vector11 = (portraitSlots[whichSlot].tran.localPosition = localPosition6);
					}
				}
				else
				{
					portraitSlots[whichSlot].rend.material.color = new Color(1f, 1f, 1f, 0f);
				}
			}
			for (int j = 0; j < Extensions.get_length((Array)portraitSlots); j++)
			{
				portraitSlots[j].active = false;
			}
			portraitSlots[whichSlot].active = true;
		}
	}

	public virtual void PlayerInput()
	{
                // Online: only the player whose turn it is may act. Single-player
                // and hotseat are unaffected (NetCanAct is always true there).
                if (!NetCanAct())
                {
                        return;
                }
		bool flag = false;
		if (TouchCount > 0)
		{
			flag = true;
		}
		previousFrameTouchCount = TouchCount;
		TouchCount = 0;
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
		{
			if (Input.GetMouseButton(0))
			{
				TouchCount = 1;
			}
			TouchPosition = Input.mousePosition;
		}
		else
		{
			TouchCount = Input.touchCount;
		}
		bool flag2 = false;
		if (flag && TouchCount == 0)
		{
			flag2 = true;
		}
		if (TouchCount > 0)
		{
			if (Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.OSXPlayer)
			{
				TouchPosition = Input.GetTouch(0).position;
			}
			if (previousFrameTouchCount == 0)
			{
				contactPosition = TouchPosition;
				cameraStartPosition = cameraTransform.position;
				if (cinematicMode && advanceCinematicOnFingerDown)
				{
					advanceCinematicOnFingerDown = false;
					currentCinematicStep++;
					executeCinematicStep();
				}
			}
			if (!unitPurchaseMode && !cinematicMode && !(Vector2.Distance(TouchPosition, contactPosition) <= draggingThreshold))
			{
				dragMode = true;
			}
			if (dragMode)
			{
				Vector2 vector = TouchPosition - contactPosition;
				cameraTargetPosition = cameraStartPosition - new Vector3(vector.x, 0f, vector.y) * dragFactor;
			}
		}
		else
		{
			if (TouchCount != 0 || !flag2)
			{
				return;
			}
			if (cinematicMode)
			{
				currentCinematicStep++;
				executeCinematicStep();
				soundPool.Play(0);
			}
			else if (dragMode)
			{
				dragMode = false;
			}
			else
			{
				if (moveInProgress || combatInProgress)
				{
					return;
				}
				ray = cameraLens.ScreenPointToRay(TouchPosition);
				if (cornerMenuOpen)
				{
					if (Physics.Raycast(ray, out hit, 10f, menuMask))
					{
						Transform transform = hit.transform;
						if (transform.name == "EndTurn")
						{
							StartCoroutine_Auto(hitEndTurn());
							menuButtons[1].reset();
							menuButtons[2].reset();
						}
						else if (transform.name == "SaveAndExit")
						{
							if (menuButtons[1].state == ButtonState.ready)
							{
								soundPool.Play(0);
								menuButtons[1].press();
								menuButtons[2].reset();
							}
							else if (menuButtons[1].state == ButtonState.primed)
							{
								StartCoroutine_Auto(hitSaveAndExit());
							}
						}
						else if (transform.name == "Surrender")
						{
							if (menuButtons[2].state == ButtonState.ready)
							{
								soundPool.Play(0);
								menuButtons[2].press();
								menuButtons[1].reset();
							}
							else if (menuButtons[2].state == ButtonState.primed)
							{
								StartCoroutine_Auto(hitSurrender());
							}
						}
					}
					else if (menuButtons[1].state == ButtonState.primed || menuButtons[2].state == ButtonState.primed)
					{
						soundPool.Play(1);
						menuButtons[1].reset();
						menuButtons[2].reset();
					}
					else
					{
						soundPool.Play(1);
						cornerMenuOpen = false;
						showObjectives = false;
					}
				}
				else if (unitPurchaseMode)
				{
					if (Physics.Raycast(ray, out hit, 10f, unitPurchaseMask))
					{
						UnitPurchaseSlot unitPurchaseSlot = (UnitPurchaseSlot)hit.transform.GetComponent(typeof(UnitPurchaseSlot));
						unitPurchaseSlot.pulse();
						if (consideringPurchase != unitPurchaseSlot.myUnit)
						{
							considerPurchase(unitPurchaseSlot.myUnit);
						}
						else if (consideringPurchase == unitPurchaseSlot.myUnit && money[activeFaction - 1] >= truePrice)
						{
							purchaseTutorial = true;
							confirmPurchase();
						}
						else if (consideringPurchase == unitPurchaseSlot.myUnit)
						{
							soundPool.Play(40);
						}
					}
					else if (showCancelButton && Physics.Raycast(ray, out hit, 10f, cancelMask))
					{
						StartCoroutine_Auto(closeUnitPurchaseUI());
					}
					else if ((bool)consideringPurchase)
					{
						deselectPurchase();
					}
					else if (!Physics.Raycast(ray, out hit, 10f, absorbMask) && showCancelButton && consideringPurchase == null)
					{
						StartCoroutine_Auto(closeUnitPurchaseUI());
					}
				}
				else if (!finalizingPurchase && !conningCliff && !attackingBuilding && !attackingUnit && !undoAvailable && Physics.Raycast(ray, out hit, 10f, menuMask))
				{
					Transform transform = hit.transform;
					if (transform.name == "next" && availableUnitCount > 0)
					{
						selectNextUnit();
					}
					else if (transform.name != "next")
					{
						if ((bool)selectedUnit)
						{
							deselect();
						}
						if ((bool)endTurnHelper)
						{
							int num = 2;
							Vector3 localPosition = endTurnHelper.localPosition;
							float num2 = (localPosition.y = num);
							Vector3 vector2 = (endTurnHelper.localPosition = localPosition);
						}
						soundPool.Play(2);
						cornerMenuOpen = true;
						menuButtons[0].reset();
						menuButtons[1].reset();
						menuButtons[2].reset();
						if (DB.activeStoryChapter != -1 || DB.activeChallengeChapter != -1)
						{
							showObjectives = true;
							updateObjectives();
						}
					}
				}
				else
				{
					if (!Physics.Raycast(ray, out hit, 10f, tileMask))
					{
						return;
					}
					bool flag3 = false;
					if (restrictInputToTile != new Vector2(-1f, -1f))
					{
						lastTappedTile = (Tile)hit.transform.GetComponent(typeof(Tile));
						if (grid.row[(int)restrictInputToTile.x].column[(int)restrictInputToTile.y] != lastTappedTile)
						{
							flag3 = true;
						}
					}
					else
					{
						lastTappedTile = null;
					}
					if (flag3)
					{
						return;
					}
					if ((bool)attackingBuilding)
					{
						selectedTile = (Tile)hit.transform.GetComponent(typeof(Tile));
						tileSelectEffect.Play(selectedTile.myTransform.position);
						if ((bool)selectedTile.building && selectedTile.building == attackingBuilding)
						{
							StartCoroutine_Auto(capture(selectedUnit, attackingBuilding, false));
							selectedUnit = null;
							attackingBuilding = null;
						}
						else if (selectedUnit.canAttack && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && selectedTile.unit != attackingUnit && !isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && !((float)selectedTile.pureDistance > selectedUnit.attackRange.y) && validTarget(selectedUnit, selectedTile.unit))
						{
							attackingBuilding = null;
							conEnemy();
						}
						else if (selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && selectedTile.unit != attackingUnit && isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && selectedTile.pureDistance == 1 && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							attackingBuilding = null;
							conHeal();
						}
						else if (selectedUnit.canCapture && (bool)selectedTile.building && selectedTile.building != attackingBuilding && !isAlly(selectedTile.building.faction, activeFaction) && selectedTile.pureDistance == 1)
						{
							attackingUnit = null;
							conBuilding();
						}
						else if (selectedUnit.canAttackCliffs && selectedTile.unit == null && selectedTile.pureDistance == 1 && selectedTile.terrain == TerrainType.cliffs)
						{
							attackingUnit = null;
							attackingBuilding = null;
							conCliff();
						}
						else if (undoAvailable)
						{
							waitTextEffect.Play(selectedUnit.moveToTile.myTransform.position);
							undoTextEffect.Play(selectedUnit.tileOfOrigin.myTransform.position);
							attackTextEffect.Stop();
							damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
							soundPool.Play(1);
							selectedUnit.tileOfOrigin.glow(0);
							attackingBuilding = null;
							attackingUnit = null;
						}
						else
						{
							attackTextEffect.Stop();
							damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
							soundPool.Play(1);
							attackingBuilding = null;
							attackingUnit = null;
							selectedTile = selectedUnit.myTile;
							selectUnitInTile(false);
						}
						return;
					}
					if ((bool)attackingUnit || conningCliff != null)
					{
						selectedTile = (Tile)hit.transform.GetComponent(typeof(Tile));
						tileSelectEffect.Play(selectedTile.myTransform.position);
						if ((bool)attackingUnit && (bool)selectedTile.unit && selectedTile.unit == attackingUnit && !isAlly(selectedTile.unit.faction, activeFaction))
						{
							StartCoroutine_Auto(combat(selectedUnit, attackingUnit, false));
							selectedUnit = null;
							attackingUnit = null;
						}
						else if ((bool)attackingUnit && selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit == attackingUnit && isAlly(selectedTile.unit.faction, activeFaction))
						{
							StartCoroutine_Auto(heal(selectedUnit, attackingUnit, false));
							selectedUnit = null;
							attackingUnit = null;
						}
						else if ((bool)attackingUnit && !selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit == attackingUnit && isAlly(selectedTile.unit.faction, activeFaction))
						{
							StartCoroutine_Auto(buff(selectedUnit, attackingUnit, false));
							selectedUnit = null;
							attackingUnit = null;
						}
						else if ((bool)conningCliff && selectedTile == conningCliff)
						{
							StartCoroutine_Auto(destroyCliff(selectedUnit, conningCliff));
							selectedUnit = null;
							conningCliff = null;
						}
						else if (selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && selectedTile.unit != attackingUnit && isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && selectedTile.pureDistance == 1 && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							attackingBuilding = null;
							conningCliff = null;
							conHeal();
						}
						else if (!selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && selectedTile.unit != attackingUnit && isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && selectedTile.pureDistance == 1 && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							attackingBuilding = null;
							conningCliff = null;
							conBuff();
						}
						else if (selectedUnit.canAttack && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && selectedTile.unit != attackingUnit && !isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && !((float)selectedTile.pureDistance > selectedUnit.attackRange.y) && validTarget(selectedUnit, selectedTile.unit))
						{
							attackingBuilding = null;
							conningCliff = null;
							conEnemy();
						}
						else if (selectedUnit.canCapture && (bool)selectedTile.building && selectedTile.building != attackingBuilding && !isAlly(selectedTile.building.faction, activeFaction) && selectedTile.pureDistance == 1)
						{
							conningCliff = null;
							attackingUnit = null;
							conBuilding();
						}
						else if (selectedUnit.canAttackCliffs && selectedTile.unit == null && selectedTile.pureDistance == 1 && selectedTile.terrain == TerrainType.cliffs)
						{
							attackingUnit = null;
							attackingBuilding = null;
							conCliff();
						}
						else if (undoAvailable)
						{
							waitTextEffect.Play(selectedUnit.moveToTile.myTransform.position);
							undoTextEffect.Play(selectedUnit.tileOfOrigin.myTransform.position);
							attackTextEffect.Stop();
							assistTextEffect.Stop();
							damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
							soundPool.Play(1);
							selectedUnit.tileOfOrigin.glow(0);
							attackingUnit = null;
							attackingBuilding = null;
							conningCliff = null;
						}
						else
						{
							attackTextEffect.Stop();
							assistTextEffect.Stop();
							damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
							soundPool.Play(1);
							attackingUnit = null;
							attackingBuilding = null;
							conningCliff = null;
							selectedTile = selectedUnit.myTile;
							selectUnitInTile(false);
						}
						return;
					}
					if (undoAvailable)
					{
						selectedTile = (Tile)hit.transform.GetComponent(typeof(Tile));
						tileSelectEffect.Play(selectedTile.myTransform.position);
						if ((bool)selectedTile.unit && selectedTile.unit == selectedUnit)
						{
							waitCommand();
							return;
						}
						if (selectedUnit.canAttack && selectedUnit.canMoveAndAct && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && !isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && !((float)selectedTile.pureDistance > selectedUnit.attackRange.y) && validTarget(selectedUnit, selectedTile.unit))
						{
							conEnemy();
							return;
						}
						if (selectedUnit.canCapture && (bool)selectedTile.building && !isAlly(selectedTile.building.faction, activeFaction) && selectedTile.pureDistance == 1)
						{
							conBuilding();
							return;
						}
						if (selectedUnit.healer && selectedUnit.canMoveAndAct && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && isAlly(selectedTile.unit.faction, activeFaction) && selectedTile.pureDistance == 1 && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							conHeal();
							return;
						}
						if (!selectedUnit.healer && selectedUnit.canMoveAndAct && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && isAlly(selectedTile.unit.faction, activeFaction) && selectedTile.pureDistance == 1 && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							conBuff();
							return;
						}
						if (selectedUnit.canAttackCliffs && selectedTile.unit == null && selectedTile.pureDistance == 1 && selectedTile.terrain == TerrainType.cliffs)
						{
							conCliff();
							return;
						}
						waitTextEffect.Stop();
						undoTextEffect.Stop();
						attackTextEffect.Stop();
						assistTextEffect.Stop();
						damagePreviewWindow.position = new Vector3(-10f, 0f, -10f);
						clearSteps();
						selectedUnit.myTransform.position = selectedUnit.tileOfOrigin.myTransform.position;
						selectedUnit.jiggle("pulse");
						selectedUnit.moveToTile.unit = null;
						selectedUnit.tileOfOrigin.unit = selectedUnit;
						selectedUnit.myTile = selectedUnit.tileOfOrigin;
						selectedUnit.moveToTile = null;
						selectedUnit.tileOfOrigin = null;
						undoAvailable = false;
						if ((bool)selectedTile.unit && selectedTile.unit.faction == activeFaction && !selectedTile.unit.turnDone)
						{
							selectUnitInTile(true);
							return;
						}
						soundPool.Play(1);
						selectedUnit = null;
						selectedTile = null;
						showBottomRight = false;
						return;
					}
					selectedTile = (Tile)hit.transform.GetComponent(typeof(Tile));
					tileSelectEffect.Play(selectedTile.myTransform.position);
					if (selectedUnit == null)
					{
						if ((bool)selectedTile.unit && selectedTile.unit.faction == activeFaction && !selectedTile.unit.turnDone)
						{
							selectUnitInTile(true);
						}
						else if ((bool)selectedTile.unit && selectedTile.unit.faction != activeFaction)
						{
							selectEnemyInTile();
						}
						else if ((bool)selectedTile.building && selectedTile.building.faction == activeFaction && selectedTile.building.buildingType != BuildingType.settlement)
						{
							StartCoroutine_Auto(openUnitPurchaseUI(selectedTile.building));
						}
						else if (selectingEnemy)
						{
							soundPool.Play(1);
							selectingEnemy = false;
							showBottomRight = false;
							clearSteps();
						}
					}
					else if (selectedUnit != null)
					{
						if (finalizingPurchase && selectedTile.validMoveTarget && selectedTile.unit == null && selectedTile.building == null && selectedTile.moveCost <= selectedUnit.movementRange && selectedTile.moveCost > 0)
						{
							StartCoroutine_Auto(finalizePurchase());
						}
						else if (finalizingPurchase)
						{
							soundPool.Play(1);
							selectedUnit.myTile.unit = null;
							UnityEngine.Object.Destroy(selectedUnit.gameObject);
							finalizingPurchase = false;
							selectedUnit = null;
							selectedTile = null;
							clearSteps();
						}
						else if (selectedTile.validMoveTarget && selectedTile.unit == null && selectedTile.building == null && selectedTile.moveCost <= selectedUnit.movementRange && selectedTile.moveCost > 0)
						{
							moveCommand(selectedTile);
						}
						else if ((bool)selectedTile.unit && selectedTile.unit == selectedUnit && !(selectedUnit.attackRange.y <= 0f) && !attackMode)
						{
							goToAttackMode(true, true);
						}
						else if ((bool)selectedTile.unit && selectedTile.unit == selectedUnit && selectedUnit.canAttack && attackMode)
						{
							selectedTile = selectedUnit.myTile;
							selectUnitInTile(true);
						}
						else if ((bool)selectedTile.unit && selectedUnit.canAttack && selectedTile.unit != selectedUnit && !isAlly(selectedTile.unit.faction, activeFaction) && !((float)selectedTile.pureDistance < selectedUnit.attackRange.x) && !((float)selectedTile.pureDistance > selectedUnit.attackRange.y) && attackMode && validTarget(selectedUnit, selectedTile.unit))
						{
							conEnemy();
						}
						else if (selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && isAlly(selectedTile.unit.faction, activeFaction) && selectedTile.pureDistance == 1 && attackMode && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							conHeal();
						}
						else if (!selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && isAlly(selectedTile.unit.faction, activeFaction) && selectedTile.pureDistance == 1 && attackMode && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							conBuff();
						}
						else if (selectedUnit.canCapture && (bool)selectedTile.building && !isAlly(selectedTile.building.faction, activeFaction) && selectedTile.pureDistance == 1 && attackMode)
						{
							conBuilding();
						}
						else if (selectedUnit.canAttackCliffs && selectedTile.unit == null && selectedTile.terrain == TerrainType.cliffs && selectedTile.pureDistance == 1 && attackMode)
						{
							conCliff();
						}
						else if (selectedUnit.canAttack && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && !isAlly(selectedTile.unit.faction, activeFaction) && validTarget(selectedUnit, selectedTile.unit))
						{
							attemptFastAttack();
						}
						else if (selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && isAlly(selectedTile.unit.faction, activeFaction) && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							attemptFastHeal();
						}
						else if (!selectedUnit.healer && (bool)selectedTile.unit && selectedTile.unit != selectedUnit && isAlly(selectedTile.unit.faction, activeFaction) && validAssistTarget(selectedUnit, selectedTile.unit))
						{
							attemptFastBuff();
						}
						else if (selectedUnit.canCapture && (bool)selectedTile.building && !isAlly(selectedTile.building.faction, activeFaction))
						{
							attemptFastCapture();
						}
						else if (selectedUnit.canAttackCliffs && selectedTile.unit == null && selectedTile.terrain == TerrainType.cliffs)
						{
							attemptFastCliffAttack();
						}
						else if ((bool)selectedTile.unit && selectedTile.unit.faction == activeFaction && !selectedTile.unit.turnDone)
						{
							selectUnitInTile(true);
						}
						else
						{
							deselect();
						}
					}
				}
			}
		}
	}

	public virtual void AggroDefenders()
	{
		if (!aggroDefenders)
		{
			return;
		}
		aggroDefenders = false;
		for (int i = 0; i < Extensions.get_length((Array)masterUnitArray); i++)
		{
			if (!masterUnitArray[i] || masterUnitArray[i].faction != activeFaction || !masterUnitArray[i].defending)
			{
				continue;
			}
			selectedUnit = masterUnitArray[i];
			selectedTile = selectedUnit.myTile;
			// The defender is about to be driven by the per-type AI below, which only
			// acts when the unit is in the "waiting" state. Without this the unit keeps
			// whatever state it ended the previous turn in (usually "acting"), every
			// AI branch falls through, selectedUnit is never cleared and the AI turn
			// never ends.
			selectedUnit.state = AIState.waiting;
			AIDetermineReachableTiles(selectedUnit.movementRange, (int)selectedUnit.attackRange.y, true);
			AIFindBestTarget(false);
			if (!bestTarget)
			{
				selectedUnit = null;
				selectedTile = null;
				continue;
			}
			selectedUnit.defending = false;
			for (int j = 0; j < Extensions.get_length((Array)grid.row); j++)
			{
				for (int k = 0; k < Extensions.get_length((Array)grid.row[j].column); k++)
				{
					if ((bool)grid.row[j].column[k] && grid.row[j].column[k].reachable && (bool)grid.row[j].column[k].unit && grid.row[j].column[k].unit.faction == selectedUnit.faction)
					{
						grid.row[j].column[k].unit.defending = false;
					}
				}
			}
		}
		selectedUnit = null;
		selectedTile = null;
	}

	public virtual void AI()
	{
		// Watchdog: if nothing has been selected, purchased or acted on for a while,
		// force the turn to end. This is the safety net for any AI path that leaves
		// selectedUnit set without ever marking it turnDone (which would otherwise
		// hang the match forever).
		if (selectedUnit == null && !AIpurchaseMode && !(nextUnitDelay > 0f))
		{
			aiStallTimer += Time.deltaTime;
			if (aiStallTimer >= 3f)
			{
				aiStallTimer = 0f;
				currentAIPass = 0;
				AIpurchaseMode = false;
				purchaseDelay = 0f;
				if (!turnEnding)
				{
					StartCoroutine_Auto(endTurn(true));
				}
				return;
			}
		}
		else
		{
			aiStallTimer = 0f;
		}
		if (AIpurchaseMode)
		{
			if (!(purchaseDelay > 0f))
			{
				AIPurchaseUnits();
			}
			else
			{
				purchaseDelay -= Time.deltaTime;
			}
		}
		else if (selectedUnit == null && !(nextUnitDelay > 0f))
		{
			AISelectUnit();
			if (selectedUnit == null)
			{
				AIpurchaseMode = true;
			}
		}
		if (selectedUnit == null && !(nextUnitDelay < 0f))
		{
			nextUnitDelay -= Time.deltaTime;
		}
		if (!AIpurchaseMode && (bool)selectedUnit)
		{
			if (selectedUnit.AI == AIType.standard)
			{
				standardAI();
				return;
			}
			if (selectedUnit.AI == AIType.doctor)
			{
				doctorAI();
				return;
			}
			if (selectedUnit.AI == AIType.snakeoil)
			{
				snakeOilAI();
				return;
			}
			if (selectedUnit.AI == AIType.wagon)
			{
				wagonAI();
				return;
			}
			if (selectedUnit.AI == AIType.engineer)
			{
				engineerAI();
				return;
			}
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			selectedUnit = null;
		}
	}

	public virtual void FastForwardCommand()
	{
		bool flag = false;
		if (TouchCount > 0)
		{
			flag = true;
		}
		previousFrameTouchCount = TouchCount;
		TouchCount = 0;
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
		{
			if (Input.GetMouseButton(0))
			{
				TouchCount = 1;
			}
			TouchPosition = Input.mousePosition;
		}
		else
		{
			TouchCount = Input.touchCount;
		}
		bool flag2 = false;
		if (flag && TouchCount == 0)
		{
			flag2 = true;
		}
		if (TouchCount > 0)
		{
			if (Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.OSXPlayer)
			{
				TouchPosition = Input.GetTouch(0).position;
			}
		}
		else
		{
			if (TouchCount != 0 || !flag2)
			{
				return;
			}
			ray = cameraLens.ScreenPointToRay(TouchPosition);
			if (!Physics.Raycast(ray, out hit, 10f, menuMask))
			{
				return;
			}
			Transform transform = hit.transform;
			if (transform.name != "next")
			{
				if (Time.timeScale == 1f)
				{
					soundPool.Play(0);
					Time.timeScale = 2.5f;
				}
				else if (Time.timeScale == 2.5f)
				{
					soundPool.Play(1);
					Time.timeScale = 1f;
				}
			}
		}
	}

	public virtual IEnumerator endTurn(bool AItriggered)
	{
                // Online: a human ending their turn goes through the host so every
                // peer advances the turn together. AI turns are host-only.
                if (NetSession.Active && !AItriggered && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null)
                        {
                                sync.Request(NetGameSync.Cmd.EndTurn, 0, 0, 0, 0);
                                return NetNoOp();
                        }
                }
		return new _0024endTurn_00241607(AItriggered, this).GetEnumerator();
	}

	public virtual void startMusic()
	{
		fadeMusic = false;
		LegendEnum legendEnum = legends[activeFaction - 1];
		if (legendEnum != LegendEnum.empty)
		{
			AudioClip audioClip = (AudioClip)Resources.Load(DB.legends[(int)legendEnum].music);
			if (musicSpeaker.clip != audioClip)
			{
				musicSpeaker.Stop();
				musicSpeaker.clip = audioClip;
				mostRecentAdjust = DB.legends[(int)legendEnum].musicVolumeAdjust;
				musicSpeaker.volume = 1f * DB.masterVolume * DB.musicVolume * DB.legends[(int)legendEnum].musicVolumeAdjust;
				musicSpeaker.Play();
				lastLoadedMusic = DB.legends[(int)legendEnum].music;
			}
		}
	}

	public virtual void startCinematic()
	{
		for (int i = 0; i < Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics); i++)
		{
			if (DB.maps[DB.levelToLoad].cinematics[i].round == currentRound && DB.maps[DB.levelToLoad].cinematics[i].faction == activeFaction && !DB.maps[DB.levelToLoad].cinematics[i].onVictory)
			{
				cinematicMode = true;
				activeCinematic = DB.maps[DB.levelToLoad].cinematics[i].whichCinematic;
				i = Extensions.get_length((Array)DB.maps[DB.levelToLoad].cinematics);
			}
		}
	}

	public virtual void updateAvailableUnitCount()
	{
		availableUnitCount = 0;
		for (int i = 0; i < Extensions.get_length((Array)masterUnitArray); i++)
		{
			if ((bool)masterUnitArray[i] && masterUnitArray[i].faction == activeFaction && !masterUnitArray[i].turnDone)
			{
				availableUnitCount++;
			}
		}
		unitCountText.text = availableUnitCount.ToString();
	}

	public virtual IEnumerator resupply()
	{
		return new _0024resupply_00241564(this).GetEnumerator();
	}

	public virtual void misc()
	{
		if (fade)
		{
			if (!fader.enabled)
			{
				fader.enabled = true;
			}
			if (!(fader.material.color.a >= 1f))
			{
				float a = fader.material.color.a + Time.deltaTime * fadeSpeed;
				Color color = fader.material.color;
				float num = (color.a = a);
				Color color2 = (fader.material.color = color);
			}
		}
		else if (!(fader.material.color.a <= 0f))
		{
			float a2 = fader.material.color.a - Time.deltaTime * fadeSpeed;
			Color color4 = fader.material.color;
			float num2 = (color4.a = a2);
			Color color5 = (fader.material.color = color4);
			if (!(fader.material.color.a > 0f))
			{
				fader.enabled = false;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)movementSound); i++)
		{
			if (moveSoundFade && !(movementSound[i].volume <= 0f))
			{
				movementSound[i].volume = movementSound[i].volume - Time.deltaTime * 5f * DB.masterVolume * DB.SFXVolume;
				if (!(movementSound[i].volume > 0f))
				{
					movementSound[i].Stop();
				}
			}
		}
		if (Input.GetKeyDown("-"))
		{
			if (Time.timeScale == 2.6f)
			{
				Time.timeScale = 1f;
			}
			else
			{
				Time.timeScale = 0.1f;
			}
		}
		else if (Input.GetKeyDown("="))
		{
			if (Time.timeScale == 1f)
			{
				Time.timeScale = 2.6f;
			}
			else
			{
				Time.timeScale = 1f;
			}
		}
		if (!(damagePreviewFlashTimer <= 0f))
		{
			float a3 = damagePreviewFlash.material.color.a - 5f * Time.deltaTime;
			Color color7 = damagePreviewFlash.material.color;
			float num3 = (color7.a = a3);
			Color color8 = (damagePreviewFlash.material.color = color7);
			damagePreviewFlashTimer -= Time.deltaTime;
			if (!(damagePreviewFlashTimer > 0f))
			{
				damagePreviewFlashTimer = 0.3f;
				float a4 = 1f;
				Color color10 = damagePreviewFlash.material.color;
				float num4 = (color10.a = a4);
				Color color11 = (damagePreviewFlash.material.color = color10);
			}
		}
	}

	public virtual void FadeMusic()
	{
		if (fadeMusic)
		{
			musicSpeaker.volume -= Time.deltaTime * DB.masterVolume * DB.musicVolume * mostRecentAdjust;
		}
	}

	public virtual void crossFadeAnimation()
	{
		if (!(fadeAlpha <= 0f))
		{
			fadeAlpha -= Time.deltaTime * 0.5f;
		}
	}

	public virtual void cameraAnimation()
	{
		if (!editorMode)
		{
			if (players[activeFaction - 1] == PlayerStatus.AI || resupplyActive || turnWarmup)
			{
				cameraTransform.position = Vector3.Lerp(cameraTransform.position, cameraTargetPosition, Time.deltaTime * 7f);
			}
			else
			{
				cameraTransform.position = Vector3.Lerp(cameraTransform.position, cameraTargetPosition, Time.deltaTime * 15f);
			}
		}
		if (!(viewBorderSW.position.x >= worldBorderSW.position.x))
		{
			float x = cameraTransform.position.x + (worldBorderSW.position.x - viewBorderSW.position.x);
			Vector3 position = cameraTransform.position;
			float num = (position.x = x);
			Vector3 vector = (cameraTransform.position = position);
		}
		if (!(viewBorderSW.position.z >= worldBorderSW.position.z))
		{
			float z = cameraTransform.position.z + (worldBorderSW.position.z - viewBorderSW.position.z);
			Vector3 position2 = cameraTransform.position;
			float num2 = (position2.z = z);
			Vector3 vector3 = (cameraTransform.position = position2);
		}
		if (!(viewBorderNE.position.x <= worldBorderNE.position.x))
		{
			float x2 = cameraTransform.position.x - (viewBorderNE.position.x - worldBorderNE.position.x);
			Vector3 position3 = cameraTransform.position;
			float num3 = (position3.x = x2);
			Vector3 vector5 = (cameraTransform.position = position3);
		}
		if (!(viewBorderNE.position.z <= worldBorderNE.position.z))
		{
			float z2 = cameraTransform.position.z - (viewBorderNE.position.z - worldBorderNE.position.z);
			Vector3 position4 = cameraTransform.position;
			float num4 = (position4.z = z2);
			Vector3 vector7 = (cameraTransform.position = position4);
		}
	}

	public virtual void UIAnimation()
	{
		if (editorMode)
		{
			return;
		}
		if (!showTopLeft || cinematicMode || cornerMenuOpen || availableUnitCount == 0 || players[activeFaction - 1] == PlayerStatus.AI)
		{
			if (nextButtonRoot.localPosition.y != -1.7f)
			{
				float y = Mathf.Lerp(nextButtonRoot.localPosition.y, -1.7f, Time.deltaTime * 10f);
				Vector3 localPosition = nextButtonRoot.localPosition;
				float num = (localPosition.y = y);
				Vector3 vector = (nextButtonRoot.localPosition = localPosition);
				if (!(nextButtonRoot.localPosition.y >= -1.69f))
				{
					float y2 = -1.7f;
					Vector3 localPosition2 = nextButtonRoot.localPosition;
					float num2 = (localPosition2.y = y2);
					Vector3 vector3 = (nextButtonRoot.localPosition = localPosition2);
				}
			}
		}
		else if (showTopLeft && nextButtonRoot.localPosition.y != 0f)
		{
			float y3 = Mathf.Lerp(nextButtonRoot.localPosition.y, 0f, Time.deltaTime * 15f);
			Vector3 localPosition3 = nextButtonRoot.localPosition;
			float num3 = (localPosition3.y = y3);
			Vector3 vector5 = (nextButtonRoot.localPosition = localPosition3);
			if (!(nextButtonRoot.localPosition.y <= -0.01f))
			{
				int num4 = 0;
				Vector3 localPosition4 = nextButtonRoot.localPosition;
				float num5 = (localPosition4.y = num4);
				Vector3 vector7 = (nextButtonRoot.localPosition = localPosition4);
			}
		}
		if (showObjectives)
		{
			if (!(objectiveStars[0].localPosition.x >= 0.41f))
			{
				float x = Mathf.Lerp(objectiveStars[0].localPosition.x, 0.41f, Time.deltaTime * 9f);
				Vector3 localPosition5 = objectiveStars[0].localPosition;
				float num6 = (localPosition5.x = x);
				Vector3 vector9 = (objectiveStars[0].localPosition = localPosition5);
				if (!(objectiveStars[0].localPosition.x <= 0.405f))
				{
					float x2 = 0.41f;
					Vector3 localPosition6 = objectiveStars[0].localPosition;
					float num7 = (localPosition6.x = x2);
					Vector3 vector11 = (objectiveStars[0].localPosition = localPosition6);
				}
			}
			if (!(objectiveStars[1].localPosition.x >= 0.41f))
			{
				float x3 = Mathf.Lerp(objectiveStars[1].localPosition.x, 0.41f, Time.deltaTime * 9f);
				Vector3 localPosition7 = objectiveStars[1].localPosition;
				float num8 = (localPosition7.x = x3);
				Vector3 vector13 = (objectiveStars[1].localPosition = localPosition7);
				if (!(objectiveStars[1].localPosition.x <= 0.405f))
				{
					float x4 = 0.41f;
					Vector3 localPosition8 = objectiveStars[1].localPosition;
					float num9 = (localPosition8.x = x4);
					Vector3 vector15 = (objectiveStars[1].localPosition = localPosition8);
				}
			}
			if (!(objectiveStars[2].localPosition.x >= 0.41f))
			{
				float x5 = Mathf.Lerp(objectiveStars[2].localPosition.x, 0.41f, Time.deltaTime * 9f);
				Vector3 localPosition9 = objectiveStars[2].localPosition;
				float num10 = (localPosition9.x = x5);
				Vector3 vector17 = (objectiveStars[2].localPosition = localPosition9);
				if (!(objectiveStars[2].localPosition.x <= 0.405f))
				{
					float x6 = 0.41f;
					Vector3 localPosition10 = objectiveStars[2].localPosition;
					float num11 = (localPosition10.x = x6);
					Vector3 vector19 = (objectiveStars[2].localPosition = localPosition10);
				}
			}
		}
		else if (!showObjectives)
		{
			if (!(objectiveStars[0].localPosition.x <= -7.6f))
			{
				float x7 = Mathf.Lerp(objectiveStars[0].localPosition.x, -7.6f, Time.deltaTime * 12f);
				Vector3 localPosition11 = objectiveStars[0].localPosition;
				float num12 = (localPosition11.x = x7);
				Vector3 vector21 = (objectiveStars[0].localPosition = localPosition11);
				if (!(objectiveStars[0].localPosition.x >= -7.59f))
				{
					float x8 = -7.6f;
					Vector3 localPosition12 = objectiveStars[0].localPosition;
					float num13 = (localPosition12.x = x8);
					Vector3 vector23 = (objectiveStars[0].localPosition = localPosition12);
				}
			}
			if (!(objectiveStars[1].localPosition.x <= -6.3f))
			{
				float x9 = Mathf.Lerp(objectiveStars[1].localPosition.x, -6.3f, Time.deltaTime * 12f);
				Vector3 localPosition13 = objectiveStars[1].localPosition;
				float num14 = (localPosition13.x = x9);
				Vector3 vector25 = (objectiveStars[1].localPosition = localPosition13);
				if (!(objectiveStars[1].localPosition.x >= -6.29f))
				{
					float x10 = -6.3f;
					Vector3 localPosition14 = objectiveStars[1].localPosition;
					float num15 = (localPosition14.x = x10);
					Vector3 vector27 = (objectiveStars[1].localPosition = localPosition14);
				}
			}
			if (!(objectiveStars[2].localPosition.x <= -5f))
			{
				float x11 = Mathf.Lerp(objectiveStars[2].localPosition.x, -5f, Time.deltaTime * 12f);
				Vector3 localPosition15 = objectiveStars[2].localPosition;
				float num16 = (localPosition15.x = x11);
				Vector3 vector29 = (objectiveStars[2].localPosition = localPosition15);
				if (!(objectiveStars[2].localPosition.x >= -4.99f))
				{
					float x12 = -5f;
					Vector3 localPosition16 = objectiveStars[2].localPosition;
					float num17 = (localPosition16.x = x12);
					Vector3 vector31 = (objectiveStars[2].localPosition = localPosition16);
				}
			}
		}
		if (animateXPBar)
		{
			float num18 = currentXP / neededXP;
			if (!(xpBars[0].localScale.x >= num18))
			{
				float x13 = xpBars[0].localScale.x + Time.deltaTime;
				Vector3 localScale = xpBars[0].localScale;
				float num19 = (localScale.x = x13);
				Vector3 vector33 = (xpBars[0].localScale = localScale);
				if (!(xpBars[0].localScale.x < 1f) && !(currentXP < neededXP))
				{
					soundPool.Play(45);
					float y4 = 0.74f;
					Vector3 localPosition17 = levelUpText.localPosition;
					float num20 = (localPosition17.y = y4);
					Vector3 vector35 = (levelUpText.localPosition = localPosition17);
					levelUpText.localScale = new Vector3(1.9f, 1.9f, 1.9f);
					float a = 1.5f;
					Color color = levelUpGlow.material.color;
					float num21 = (color.a = a);
					Color color2 = (levelUpGlow.material.color = color);
					levelUpGlow.enabled = true;
					float x14 = 0f;
					Vector3 localScale2 = xpBars[0].localScale;
					float num22 = (localScale2.x = x14);
					Vector3 vector37 = (xpBars[0].localScale = localScale2);
					DB.legends[(int)legends[0]].level = DB.legends[(int)legends[0]].level + 1;
					DB.levelsGained++;
					if (DB.legends[(int)legends[0]].level < DB.maxLevel)
					{
						currentXP -= neededXP;
						neededXP = DB.levelUpTable[DB.legends[(int)legends[0]].level - 1];
						if (!(currentXP <= 0f))
						{
							float x15 = currentXP / neededXP;
							Vector3 localScale3 = xpBars[1].localScale;
							float num23 = (localScale3.x = x15);
							Vector3 vector39 = (xpBars[1].localScale = localScale3);
							if (!(xpBars[1].localScale.x <= 1f))
							{
								float x16 = 1f;
								Vector3 localScale4 = xpBars[1].localScale;
								float num24 = (localScale4.x = x16);
								Vector3 vector41 = (xpBars[1].localScale = localScale4);
							}
						}
						else
						{
							int num25 = 0;
							Vector3 localScale5 = xpBars[0].localScale;
							float num26 = (localScale5.x = num25);
							Vector3 vector43 = (xpBars[0].localScale = localScale5);
							int num27 = 0;
							Vector3 localScale6 = xpBars[1].localScale;
							float num28 = (localScale6.x = num27);
							Vector3 vector45 = (xpBars[1].localScale = localScale6);
							animateXPBar = false;
							DB.legends[(int)legends[0]].xp = (int)currentXP;
							StartCoroutine_Auto(releaseToMenu(1f));
						}
					}
					else
					{
						currentXP = 0f;
						DB.legends[(int)legends[0]].xp = 0;
						int num29 = 1;
						Vector3 localScale7 = xpBars[0].localScale;
						float num30 = (localScale7.x = num29);
						Vector3 vector47 = (xpBars[0].localScale = localScale7);
						animateXPBar = false;
						StartCoroutine_Auto(releaseToMenu(1f));
					}
				}
				else if (!(xpBars[0].localScale.x < num18))
				{
					float x17 = num18;
					Vector3 localScale8 = xpBars[0].localScale;
					float num31 = (localScale8.x = x17);
					Vector3 vector49 = (xpBars[0].localScale = localScale8);
					animateXPBar = false;
					DB.legends[(int)legends[0]].xp = (int)currentXP;
					StartCoroutine_Auto(releaseToMenu(1f));
				}
			}
		}
		if (!(xpGainTextTran.localScale.x <= 0.13f))
		{
			float x18 = Mathf.Lerp(xpGainTextTran.localScale.x, 0.13f, Time.deltaTime * 10f);
			Vector3 localScale9 = xpGainTextTran.localScale;
			float num32 = (localScale9.x = x18);
			Vector3 vector51 = (xpGainTextTran.localScale = localScale9);
			float x19 = xpGainTextTran.localScale.x;
			Vector3 localScale10 = xpGainTextTran.localScale;
			float num33 = (localScale10.y = x19);
			Vector3 vector53 = (xpGainTextTran.localScale = localScale10);
			float x20 = xpGainTextTran.localScale.x;
			Vector3 localScale11 = xpGainTextTran.localScale;
			float num34 = (localScale11.z = x20);
			Vector3 vector55 = (xpGainTextTran.localScale = localScale11);
		}
		if (levelUpGlow.enabled)
		{
			float a2 = levelUpGlow.material.color.a - Time.deltaTime * 5f;
			Color color4 = levelUpGlow.material.color;
			float num35 = (color4.a = a2);
			Color color5 = (levelUpGlow.material.color = color4);
			if (!(levelUpGlow.material.color.a > 0f))
			{
				float a3 = 1.5f;
				Color color7 = levelUpGlow.material.color;
				float num36 = (color7.a = a3);
				Color color8 = (levelUpGlow.material.color = color7);
				levelUpGlow.enabled = false;
			}
		}
		if (!(levelUpText.localScale.x <= 1.3f))
		{
			float x21 = Mathf.Lerp(levelUpText.localScale.x, 1.3f, Time.deltaTime * 10f);
			Vector3 localScale12 = levelUpText.localScale;
			float num37 = (localScale12.x = x21);
			Vector3 vector57 = (levelUpText.localScale = localScale12);
			float x22 = levelUpText.localScale.x;
			Vector3 localScale13 = levelUpText.localScale;
			float num38 = (localScale13.y = x22);
			Vector3 vector59 = (levelUpText.localScale = localScale13);
			float x23 = levelUpText.localScale.x;
			Vector3 localScale14 = levelUpText.localScale;
			float num39 = (localScale14.z = x23);
			Vector3 vector61 = (levelUpText.localScale = localScale14);
		}
		if (showXPBar && !(xpBarRoot.localPosition.y >= 0.6f))
		{
			float y5 = Mathf.Lerp(xpBarRoot.localPosition.y, 0.6f, Time.deltaTime * 10f);
			Vector3 localPosition18 = xpBarRoot.localPosition;
			float num40 = (localPosition18.y = y5);
			Vector3 vector63 = (xpBarRoot.localPosition = localPosition18);
			if (!(xpBarRoot.localPosition.y < 0.595f))
			{
				float y6 = 0.6f;
				Vector3 localPosition19 = xpBarRoot.localPosition;
				float num41 = (localPosition19.y = y6);
				Vector3 vector65 = (xpBarRoot.localPosition = localPosition19);
			}
		}
		else if (!showXPBar && !(xpBarRoot.localPosition.y <= -0.6f))
		{
			float y7 = Mathf.Lerp(xpBarRoot.localPosition.y, -0.6f, Time.deltaTime * 10f);
			Vector3 localPosition20 = xpBarRoot.localPosition;
			float num42 = (localPosition20.y = y7);
			Vector3 vector67 = (xpBarRoot.localPosition = localPosition20);
			if (!(xpBarRoot.localPosition.y > -0.595f))
			{
				float y8 = -0.6f;
				Vector3 localPosition21 = xpBarRoot.localPosition;
				float num43 = (localPosition21.y = y8);
				Vector3 vector69 = (xpBarRoot.localPosition = localPosition21);
			}
		}
		if (showXPBar && !(xpPortrait.material.color.a >= 1f))
		{
			if (!xpPortrait.enabled)
			{
				xpPortrait.enabled = true;
			}
			float a4 = xpPortrait.material.color.a + Time.deltaTime * 4f;
			Color color10 = xpPortrait.material.color;
			float num44 = (color10.a = a4);
			Color color11 = (xpPortrait.material.color = color10);
			if (!(xpPortrait.material.color.a <= 1f))
			{
				int num45 = 1;
				Color color13 = xpPortrait.material.color;
				float num46 = (color13.a = num45);
				Color color14 = (xpPortrait.material.color = color13);
			}
		}
		else if (!showXPBar && !(xpPortrait.material.color.a <= 0f))
		{
			float a5 = xpPortrait.material.color.a - Time.deltaTime * 4f;
			Color color16 = xpPortrait.material.color;
			float num47 = (color16.a = a5);
			Color color17 = (xpPortrait.material.color = color16);
			if (!(xpPortrait.material.color.a >= 0f))
			{
				int num48 = 0;
				Color color19 = xpPortrait.material.color;
				float num49 = (color19.a = num48);
				Color color20 = (xpPortrait.material.color = color19);
			}
		}
		if (showTopLeft && !(topLeftUIAnimator.localPosition.y <= 0f))
		{
			float y9 = Mathf.Lerp(topLeftUIAnimator.localPosition.y, 0f, Time.deltaTime * 10f);
			Vector3 localPosition22 = topLeftUIAnimator.localPosition;
			float num50 = (localPosition22.y = y9);
			Vector3 vector71 = (topLeftUIAnimator.localPosition = localPosition22);
			if (!(topLeftUIAnimator.localPosition.y > 0.015f))
			{
				int num51 = 0;
				Vector3 localPosition23 = topLeftUIAnimator.localPosition;
				float num52 = (localPosition23.y = num51);
				Vector3 vector73 = (topLeftUIAnimator.localPosition = localPosition23);
			}
		}
		else if (!showTopLeft && !(topLeftUIAnimator.localPosition.y >= 2.25f))
		{
			float y10 = Mathf.Lerp(topLeftUIAnimator.localPosition.y, 2.25f, Time.deltaTime * 10f);
			Vector3 localPosition24 = topLeftUIAnimator.localPosition;
			float num53 = (localPosition24.y = y10);
			Vector3 vector75 = (topLeftUIAnimator.localPosition = localPosition24);
			if (!(topLeftUIAnimator.localPosition.y < 2.245f))
			{
				float y11 = 2.25f;
				Vector3 localPosition25 = topLeftUIAnimator.localPosition;
				float num54 = (localPosition25.y = y11);
				Vector3 vector77 = (topLeftUIAnimator.localPosition = localPosition25);
			}
		}
		if (showCancelButton)
		{
			float y12 = 2.25f;
			Vector3 localPosition26 = cornerMenuButtonAnchor.localPosition;
			float num55 = (localPosition26.y = y12);
			Vector3 vector79 = (cornerMenuButtonAnchor.localPosition = localPosition26);
		}
		else
		{
			float y13 = topLeftUIAnimator.localPosition.y;
			Vector3 localPosition27 = cornerMenuButtonAnchor.localPosition;
			float num56 = (localPosition27.y = y13);
			Vector3 vector81 = (cornerMenuButtonAnchor.localPosition = localPosition27);
		}
		if (showCancelButton && !(shopCancelAnchor.localPosition.y <= 0f))
		{
			float y14 = Mathf.Lerp(shopCancelAnchor.localPosition.y, 0f, Time.deltaTime * 10f);
			Vector3 localPosition28 = shopCancelAnchor.localPosition;
			float num57 = (localPosition28.y = y14);
			Vector3 vector83 = (shopCancelAnchor.localPosition = localPosition28);
			if (!(shopCancelAnchor.localPosition.y > 0.01f))
			{
				int num58 = 0;
				Vector3 localPosition29 = shopCancelAnchor.localPosition;
				float num59 = (localPosition29.y = num58);
				Vector3 vector85 = (shopCancelAnchor.localPosition = localPosition29);
			}
		}
		else if (!showCancelButton && !(shopCancelAnchor.localPosition.y >= 1f))
		{
			float y15 = Mathf.Lerp(shopCancelAnchor.localPosition.y, 1f, Time.deltaTime * 10f);
			Vector3 localPosition30 = shopCancelAnchor.localPosition;
			float num60 = (localPosition30.y = y15);
			Vector3 vector87 = (shopCancelAnchor.localPosition = localPosition30);
			if (!(shopCancelAnchor.localPosition.y < 0.99f))
			{
				float y16 = 1f;
				Vector3 localPosition31 = shopCancelAnchor.localPosition;
				float num61 = (localPosition31.y = y16);
				Vector3 vector89 = (shopCancelAnchor.localPosition = localPosition31);
			}
		}
		if (cornerMenuOpen && !(cornerMenuButtonAnchor.localPosition.x >= 1.5f))
		{
			float x24 = Mathf.Lerp(cornerMenuButtonAnchor.localPosition.x, 1.5f, Time.deltaTime * 10f);
			Vector3 localPosition32 = cornerMenuButtonAnchor.localPosition;
			float num62 = (localPosition32.x = x24);
			Vector3 vector91 = (cornerMenuButtonAnchor.localPosition = localPosition32);
			if (!(cornerMenuButtonAnchor.localPosition.x < 1.49f))
			{
				float x25 = 1.5f;
				Vector3 localPosition33 = cornerMenuButtonAnchor.localPosition;
				float num63 = (localPosition33.x = x25);
				Vector3 vector93 = (cornerMenuButtonAnchor.localPosition = localPosition33);
			}
		}
		else if (!cornerMenuOpen && !(cornerMenuButtonAnchor.localPosition.x <= 0f))
		{
			float x26 = Mathf.Lerp(cornerMenuButtonAnchor.localPosition.x, 0f, Time.deltaTime * 10f);
			Vector3 localPosition34 = cornerMenuButtonAnchor.localPosition;
			float num64 = (localPosition34.x = x26);
			Vector3 vector95 = (cornerMenuButtonAnchor.localPosition = localPosition34);
			if (!(cornerMenuButtonAnchor.localPosition.x > 0.01f))
			{
				int num65 = 0;
				Vector3 localPosition35 = cornerMenuButtonAnchor.localPosition;
				float num66 = (localPosition35.x = num65);
				Vector3 vector97 = (cornerMenuButtonAnchor.localPosition = localPosition35);
			}
		}
		if (cornerMenuOpen && !(cornerMenuAnchor.localPosition.x <= 0f))
		{
			float x27 = Mathf.Lerp(cornerMenuAnchor.localPosition.x, 0f, Time.deltaTime * 10f);
			Vector3 localPosition36 = cornerMenuAnchor.localPosition;
			float num67 = (localPosition36.x = x27);
			Vector3 vector99 = (cornerMenuAnchor.localPosition = localPosition36);
			if (!(cornerMenuAnchor.localPosition.x > 0.01f))
			{
				float x28 = 0f;
				Vector3 localPosition37 = cornerMenuAnchor.localPosition;
				float num68 = (localPosition37.x = x28);
				Vector3 vector101 = (cornerMenuAnchor.localPosition = localPosition37);
			}
		}
		else if (!cornerMenuOpen && !(cornerMenuAnchor.localPosition.x >= 4f))
		{
			float x29 = Mathf.Lerp(cornerMenuAnchor.localPosition.x, 4f, Time.deltaTime * 10f);
			Vector3 localPosition38 = cornerMenuAnchor.localPosition;
			float num69 = (localPosition38.x = x29);
			Vector3 vector103 = (cornerMenuAnchor.localPosition = localPosition38);
			if (!(cornerMenuAnchor.localPosition.x < 3.99f))
			{
				int num70 = 4;
				Vector3 localPosition39 = cornerMenuAnchor.localPosition;
				float num71 = (localPosition39.x = num70);
				Vector3 vector105 = (cornerMenuAnchor.localPosition = localPosition39);
			}
		}
		if (showBottomRight && !(bottomRightUIAnimator.localPosition.y >= 0f))
		{
			float y17 = Mathf.Lerp(bottomRightUIAnimator.localPosition.y, 0f, Time.deltaTime * 15f);
			Vector3 localPosition40 = bottomRightUIAnimator.localPosition;
			float num72 = (localPosition40.y = y17);
			Vector3 vector107 = (bottomRightUIAnimator.localPosition = localPosition40);
			if (!(bottomRightUIAnimator.localPosition.y < -0.015f))
			{
				int num73 = 0;
				Vector3 localPosition41 = bottomRightUIAnimator.localPosition;
				float num74 = (localPosition41.y = num73);
				Vector3 vector109 = (bottomRightUIAnimator.localPosition = localPosition41);
			}
		}
		else if (!showBottomRight && !(bottomRightUIAnimator.localPosition.y <= -1.7f))
		{
			float y18 = Mathf.Lerp(bottomRightUIAnimator.localPosition.y, -1.7f, Time.deltaTime * 10f);
			Vector3 localPosition42 = bottomRightUIAnimator.localPosition;
			float num75 = (localPosition42.y = y18);
			Vector3 vector111 = (bottomRightUIAnimator.localPosition = localPosition42);
			if (!(bottomRightUIAnimator.localPosition.y > -1.695f))
			{
				float y19 = -1.7f;
				Vector3 localPosition43 = bottomRightUIAnimator.localPosition;
				float num76 = (localPosition43.y = y19);
				Vector3 vector113 = (bottomRightUIAnimator.localPosition = localPosition43);
			}
		}
		if (showDescriptionWindow && !(descriptionWindowAnchor.localPosition.y >= 0f))
		{
			float y20 = Mathf.Lerp(descriptionWindowAnchor.localPosition.y, 0f, Time.deltaTime * 15f);
			Vector3 localPosition44 = descriptionWindowAnchor.localPosition;
			float num77 = (localPosition44.y = y20);
			Vector3 vector115 = (descriptionWindowAnchor.localPosition = localPosition44);
			if (!(descriptionWindowAnchor.localPosition.y < -0.015f))
			{
				int num78 = 0;
				Vector3 localPosition45 = descriptionWindowAnchor.localPosition;
				float num79 = (localPosition45.y = num78);
				Vector3 vector117 = (descriptionWindowAnchor.localPosition = localPosition45);
			}
		}
		else if (!showDescriptionWindow && !(descriptionWindowAnchor.localPosition.y <= -2.2f))
		{
			float y21 = Mathf.Lerp(descriptionWindowAnchor.localPosition.y, -2.2f, Time.deltaTime * 10f);
			Vector3 localPosition46 = descriptionWindowAnchor.localPosition;
			float num80 = (localPosition46.y = y21);
			Vector3 vector119 = (descriptionWindowAnchor.localPosition = localPosition46);
			if (!(descriptionWindowAnchor.localPosition.y > -2.19f))
			{
				float y22 = -2.2f;
				Vector3 localPosition47 = descriptionWindowAnchor.localPosition;
				float num81 = (localPosition47.y = y22);
				Vector3 vector121 = (descriptionWindowAnchor.localPosition = localPosition47);
			}
		}
		if (showUnitPurchaseWindow && !(unitPurchaseAnchor.localScale.x >= 0.8f))
		{
			if (unitPurchaseAnchor.localPosition.z != 0f)
			{
				int num82 = 0;
				Vector3 localPosition48 = unitPurchaseAnchor.localPosition;
				float num83 = (localPosition48.z = num82);
				Vector3 vector123 = (unitPurchaseAnchor.localPosition = localPosition48);
			}
			float x30 = Mathf.Lerp(unitPurchaseAnchor.localScale.x, 0.8f, Time.deltaTime * 20f);
			Vector3 localScale15 = unitPurchaseAnchor.localScale;
			float num84 = (localScale15.x = x30);
			Vector3 vector125 = (unitPurchaseAnchor.localScale = localScale15);
			if (!(unitPurchaseAnchor.localScale.x < 0.795f))
			{
				float x31 = 0.8f;
				Vector3 localScale16 = unitPurchaseAnchor.localScale;
				float num85 = (localScale16.x = x31);
				Vector3 vector127 = (unitPurchaseAnchor.localScale = localScale16);
			}
			float x32 = unitPurchaseAnchor.localScale.x;
			Vector3 localScale17 = unitPurchaseAnchor.localScale;
			float num86 = (localScale17.y = x32);
			Vector3 vector129 = (unitPurchaseAnchor.localScale = localScale17);
			float x33 = unitPurchaseAnchor.localScale.x;
			Vector3 localScale18 = unitPurchaseAnchor.localScale;
			float num87 = (localScale18.z = x33);
			Vector3 vector131 = (unitPurchaseAnchor.localScale = localScale18);
		}
		else if (!showUnitPurchaseWindow && !(unitPurchaseAnchor.localScale.x <= 0f))
		{
			float x34 = Mathf.Lerp(unitPurchaseAnchor.localScale.x, 0f, Time.deltaTime * 15f);
			Vector3 localScale19 = unitPurchaseAnchor.localScale;
			float num88 = (localScale19.x = x34);
			Vector3 vector133 = (unitPurchaseAnchor.localScale = localScale19);
			if (!(unitPurchaseAnchor.localScale.x > 0.01f))
			{
				releaseAllUnitPreviews();
				int num89 = 0;
				Vector3 localScale20 = unitPurchaseAnchor.localScale;
				float num90 = (localScale20.x = num89);
				Vector3 vector135 = (unitPurchaseAnchor.localScale = localScale20);
				float z = 5.2f;
				Vector3 localPosition49 = unitPurchaseAnchor.localPosition;
				float num91 = (localPosition49.z = z);
				Vector3 vector137 = (unitPurchaseAnchor.localPosition = localPosition49);
			}
			float x35 = unitPurchaseAnchor.localScale.x;
			Vector3 localScale21 = unitPurchaseAnchor.localScale;
			float num92 = (localScale21.z = x35);
			Vector3 vector139 = (unitPurchaseAnchor.localScale = localScale21);
			float x36 = unitPurchaseAnchor.localScale.x;
			Vector3 localScale22 = unitPurchaseAnchor.localScale;
			float num93 = (localScale22.y = x36);
			Vector3 vector141 = (unitPurchaseAnchor.localScale = localScale22);
		}
		if ((showUnitPurchaseWindow && unitPurchaseBG.material.color.a < 0.7f) || (cornerMenuOpen && !(unitPurchaseBG.material.color.a >= 0.7f)))
		{
			if (!unitPurchaseBG.enabled)
			{
				unitPurchaseBG.enabled = true;
			}
			float a6 = unitPurchaseBG.material.color.a + Time.deltaTime * 4f;
			Color color22 = unitPurchaseBG.material.color;
			float num94 = (color22.a = a6);
			Color color23 = (unitPurchaseBG.material.color = color22);
			if (!(unitPurchaseBG.material.color.a <= 0.7f))
			{
				float a7 = 0.7f;
				Color color25 = unitPurchaseBG.material.color;
				float num95 = (color25.a = a7);
				Color color26 = (unitPurchaseBG.material.color = color25);
			}
		}
		else if (!cornerMenuOpen && !showUnitPurchaseWindow && !(unitPurchaseBG.material.color.a <= 0f))
		{
			float a8 = unitPurchaseBG.material.color.a - Time.deltaTime * 4f;
			Color color28 = unitPurchaseBG.material.color;
			float num96 = (color28.a = a8);
			Color color29 = (unitPurchaseBG.material.color = color28);
			if (!(unitPurchaseBG.material.color.a > 0f))
			{
				int num97 = 0;
				Color color31 = unitPurchaseBG.material.color;
				float num98 = (color31.a = num97);
				Color color32 = (unitPurchaseBG.material.color = color31);
				unitPurchaseBG.enabled = false;
			}
		}
		if (showUnitPrice && !(unitPriceAnchor.localPosition.z <= -1.39f))
		{
			float z2 = Mathf.Lerp(unitPriceAnchor.localPosition.z, -1.39f, Time.deltaTime * 15f);
			Vector3 localPosition50 = unitPriceAnchor.localPosition;
			float num99 = (localPosition50.z = z2);
			Vector3 vector143 = (unitPriceAnchor.localPosition = localPosition50);
			if (!(unitPriceAnchor.localPosition.z > -1.385f))
			{
				float z3 = -1.39f;
				Vector3 localPosition51 = unitPriceAnchor.localPosition;
				float num100 = (localPosition51.z = z3);
				Vector3 vector145 = (unitPriceAnchor.localPosition = localPosition51);
			}
		}
		else if (!showUnitPrice && !(unitPriceAnchor.localPosition.z >= 0f))
		{
			float z4 = Mathf.Lerp(unitPriceAnchor.localPosition.z, 0f, Time.deltaTime * 10f);
			Vector3 localPosition52 = unitPriceAnchor.localPosition;
			float num101 = (localPosition52.z = z4);
			Vector3 vector147 = (unitPriceAnchor.localPosition = localPosition52);
			if (!(unitPriceAnchor.localPosition.z < -0.01f))
			{
				int num102 = 0;
				Vector3 localPosition53 = unitPriceAnchor.localPosition;
				float num103 = (localPosition53.z = num102);
				Vector3 vector149 = (unitPriceAnchor.localPosition = localPosition53);
			}
		}
		float num104 = 0f;
		if (cashDisplayCurrent < money[activeFaction - 1])
		{
			num104 = 400f + (float)(money[activeFaction - 1] - cashDisplayCurrent) * 0.6f;
			cashDisplayCurrent = (int)((float)cashDisplayCurrent + Time.deltaTime * num104);
			if (cashDisplayCurrent > money[activeFaction - 1])
			{
				cashDisplayCurrent = money[activeFaction - 1];
			}
		}
		if (cashDisplayCurrent > money[activeFaction - 1])
		{
			num104 = 400f + (float)(cashDisplayCurrent - money[activeFaction - 1]) * 0.6f;
			cashDisplayCurrent = (int)((float)cashDisplayCurrent - Time.deltaTime * num104);
			if (cashDisplayCurrent < money[activeFaction - 1])
			{
				cashDisplayCurrent = money[activeFaction - 1];
			}
		}
		cashText[0].text = "$" + cashDisplayCurrent.ToString();
		cashText[1].text = cashText[0].text;
		animatePortraits();
		if (turnWarmup)
		{
			if (legends[activeFaction - 1] != LegendEnum.empty && !(portraitSpriteOpacity.localScale.x <= 0f))
			{
				if (!portraitSpriteRenderer.enabled)
				{
					portraitSpriteRenderer.enabled = true;
				}
				float x37 = portraitSpriteOpacity.localScale.x;
				Color color34 = portraitSpriteRenderer.material.color;
				float num105 = (color34.a = x37);
				Color color35 = (portraitSpriteRenderer.material.color = color34);
			}
			else
			{
				portraitSpriteRenderer.enabled = false;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)starGlows); i++)
		{
			if (starGlows[i].enabled)
			{
				float a9 = starGlows[i].material.color.a - Time.deltaTime * 4f;
				Color color37 = starGlows[i].material.color;
				float num106 = (color37.a = a9);
				Color color38 = (starGlows[i].material.color = color37);
				if (!(starGlows[i].material.color.a > 0f))
				{
					starGlows[i].enabled = false;
				}
			}
		}
	}

	public virtual void UpdateMasterUnitArray()
	{
		GameObject[] array = null;
		array = GameObject.FindGameObjectsWithTag("Unit");
		masterUnitArray = new Unit[Extensions.get_length((Array)array)];
		for (int i = 0; i < Extensions.get_length((Array)array); i++)
		{
			masterUnitArray[i] = (Unit)array[i].GetComponent(typeof(Unit));
		}
	}

	public virtual void LateUpdate()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j] && grid.row[i].column[j].enabled)
				{
					grid.row[i].column[j].RemoteLateUpdate();
				}
			}
		}
	}

	public virtual IEnumerator releaseToMenu(float timeDelay)
	{
		return new _0024releaseToMenu_00241759(timeDelay, this).GetEnumerator();
	}

	public virtual void releaseAllUnitPreviews()
	{
		unitPurchaseAnchor.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		for (int i = 0; i < Extensions.get_length((Array)unitPreviews); i++)
		{
			if ((bool)unitPreviews[i])
			{
				unitPreviews[i].myTransform.parent = infoPanelIconRoot;
				unitPreviews[i].myTransform.localPosition = new Vector3(0f, 0.5f, -2f);
				unitPreviews[i].thaw();
				unitPreviews[i].stopAllAnimators();
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)unitPurchaseSlots); i++)
		{
			unitPurchaseSlots[i].wipe();
		}
	}

	public virtual void animatePortraits()
	{
		for (int i = 0; i < Extensions.get_length((Array)portraitSlots); i++)
		{
			if (portraitSlots[i].activePortrait == CharacterPortraitEnum.empty && portraitSlots[i].rend.enabled)
			{
				float a = portraitSlots[i].rend.material.color.a - Time.deltaTime * 3f;
				Color color = portraitSlots[i].rend.material.color;
				float num = (color.a = a);
				Color color2 = (portraitSlots[i].rend.material.color = color);
				if (!(portraitSlots[i].rend.material.color.a > 0f))
				{
					int num2 = 0;
					Color color4 = portraitSlots[i].rend.material.color;
					float num3 = (color4.a = num2);
					Color color5 = (portraitSlots[i].rend.material.color = color4);
					portraitSlots[i].rend.enabled = false;
				}
			}
			else if (portraitSlots[i].activePortrait != CharacterPortraitEnum.empty && !(portraitSlots[i].rend.material.color.a >= 1f))
			{
				if (!portraitSlots[i].rend.enabled)
				{
					portraitSlots[i].rend.enabled = true;
				}
				float a2 = portraitSlots[i].rend.material.color.a + Time.deltaTime * 3f;
				Color color7 = portraitSlots[i].rend.material.color;
				float num4 = (color7.a = a2);
				Color color8 = (portraitSlots[i].rend.material.color = color7);
				if (!(portraitSlots[i].rend.material.color.a < 1f))
				{
					float a3 = 1f;
					Color color10 = portraitSlots[i].rend.material.color;
					float num5 = (color10.a = a3);
					Color color11 = (portraitSlots[i].rend.material.color = color10);
				}
			}
			if (!portraitSlots[i].active && !(portraitSlots[i].rend.material.color.r <= 0.5f))
			{
				float r = portraitSlots[i].rend.material.color.r - Time.deltaTime * 3f;
				Color color13 = portraitSlots[i].rend.material.color;
				float num6 = (color13.r = r);
				Color color14 = (portraitSlots[i].rend.material.color = color13);
				if (!(portraitSlots[i].rend.material.color.r >= 0.5f))
				{
					float r2 = 0.5f;
					Color color16 = portraitSlots[i].rend.material.color;
					float num7 = (color16.r = r2);
					Color color17 = (portraitSlots[i].rend.material.color = color16);
				}
				float r3 = portraitSlots[i].rend.material.color.r;
				Color color19 = portraitSlots[i].rend.material.color;
				float num8 = (color19.g = r3);
				Color color20 = (portraitSlots[i].rend.material.color = color19);
				float r4 = portraitSlots[i].rend.material.color.r;
				Color color22 = portraitSlots[i].rend.material.color;
				float num9 = (color22.b = r4);
				Color color23 = (portraitSlots[i].rend.material.color = color22);
			}
			else if (portraitSlots[i].active && !(portraitSlots[i].rend.material.color.r >= 1f))
			{
				float r5 = portraitSlots[i].rend.material.color.r + Time.deltaTime * 3f;
				Color color25 = portraitSlots[i].rend.material.color;
				float num10 = (color25.r = r5);
				Color color26 = (portraitSlots[i].rend.material.color = color25);
				if (!(portraitSlots[i].rend.material.color.r <= 1f))
				{
					int num11 = 1;
					Color color28 = portraitSlots[i].rend.material.color;
					float num12 = (color28.r = num11);
					Color color29 = (portraitSlots[i].rend.material.color = color28);
				}
				float r6 = portraitSlots[i].rend.material.color.r;
				Color color31 = portraitSlots[i].rend.material.color;
				float num13 = (color31.g = r6);
				Color color32 = (portraitSlots[i].rend.material.color = color31);
				float r7 = portraitSlots[i].rend.material.color.r;
				Color color34 = portraitSlots[i].rend.material.color;
				float num14 = (color34.b = r7);
				Color color35 = (portraitSlots[i].rend.material.color = color34);
			}
			if (portraitSlots[i].active && portraitSlots[i].tran.localPosition.y != 0.5f)
			{
				float y = 0.5f;
				Vector3 localPosition = portraitSlots[i].tran.localPosition;
				float num15 = (localPosition.y = y);
				Vector3 vector = (portraitSlots[i].tran.localPosition = localPosition);
			}
			else if (!portraitSlots[i].active && portraitSlots[i].tran.localPosition.y != 0f)
			{
				int num16 = 0;
				Vector3 localPosition2 = portraitSlots[i].tran.localPosition;
				float num17 = (localPosition2.y = num16);
				Vector3 vector3 = (portraitSlots[i].tran.localPosition = localPosition2);
			}
			if (portraitSlots[i].rend.enabled && portraitSlots[i].tran.localPosition.x != portraitSlots[i].defaultPosition)
			{
				float x = Mathf.Lerp(portraitSlots[i].tran.localPosition.x, portraitSlots[i].defaultPosition, Time.deltaTime * 12f);
				Vector3 localPosition3 = portraitSlots[i].tran.localPosition;
				float num18 = (localPosition3.x = x);
				Vector3 vector5 = (portraitSlots[i].tran.localPosition = localPosition3);
				if (!(Mathf.Abs(portraitSlots[i].defaultPosition - portraitSlots[i].tran.localPosition.x) > 0.01f))
				{
					float defaultPosition = portraitSlots[i].defaultPosition;
					Vector3 localPosition4 = portraitSlots[i].tran.localPosition;
					float num19 = (localPosition4.x = defaultPosition);
					Vector3 vector7 = (portraitSlots[i].tran.localPosition = localPosition4);
				}
			}
		}
	}

	public virtual IEnumerator gainMoney(int howMuch, int whichFaction)
	{
		return new _0024gainMoney_00241557(howMuch, whichFaction, this).GetEnumerator();
	}

	public virtual void OnGUI()
	{
		if (!(fadeAlpha <= 0f))
		{
			GUI.depth = -9999999;
			float a = fadeAlpha;
			Color color = GUI.color;
			float num = (color.a = a);
			Color color2 = (GUI.color = color);
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), tex);
		}
	}

	public virtual IEnumerator crossFade()
	{
		return new _0024crossFade_00241576(this).GetEnumerator();
	}

	public virtual void evaluateDayNightEffects(bool playPoofs, Unit specificUnit)
	{
		if (specificUnit != null)
		{
			Unit unit = specificUnit;
			if (day)
			{
				unit.movementRange = unit.baseMovementRange + unit.bonusMoveDay;
				if (unit.unitType == UnitType.werewolf)
				{
					unit.canAttack = false;
					unit.canCounter = false;
					unit.canCapture = false;
				}
			}
			else if (!day)
			{
				unit.movementRange = unit.baseMovementRange + unit.bonusMoveAtNight;
				if (unit.unitType == UnitType.werewolf)
				{
					unit.canAttack = true;
					unit.canCounter = true;
					unit.canCapture = true;
				}
			}
			return;
		}
		GameObject[] array = null;
		array = GameObject.FindGameObjectsWithTag("Unit");
		for (int i = 0; i < Extensions.get_length((Array)array); i++)
		{
			Unit unit = (Unit)array[i].GetComponent(typeof(Unit));
			if (!unit)
			{
				continue;
			}
			if ((bool)unit.transformEffect && playPoofs)
			{
				unit.transformEffect.Play(unit.myTransform.position + new Vector3(0f, 3f, 0.07f));
				unit.updateFacingArt();
			}
			if (day)
			{
				unit.movementRange = unit.baseMovementRange + unit.bonusMoveDay;
				if (unit.unitType == UnitType.werewolf)
				{
					unit.canAttack = false;
					unit.canCounter = false;
					unit.canCapture = false;
				}
			}
			else if (!day)
			{
				unit.movementRange = unit.baseMovementRange + unit.bonusMoveAtNight;
				if (unit.unitType == UnitType.werewolf)
				{
					unit.canAttack = true;
					unit.canCounter = true;
					unit.canCapture = true;
				}
			}
		}
	}

	public virtual IEnumerator oilDecay(float timeDelay)
	{
		return new _0024oilDecay_00241579(timeDelay, this).GetEnumerator();
	}

	public virtual void cameraCenter(Vector3 where)
	{
		where.y = 10f;
		if (!(where.x <= worldBorderNE.position.x - cameraBorderDistance.x))
		{
			where.x = worldBorderNE.position.x - cameraBorderDistance.x;
		}
		if (!(where.x >= worldBorderSW.position.x + cameraBorderDistance.x))
		{
			where.x = worldBorderSW.position.x + cameraBorderDistance.x;
		}
		if (!(where.z >= worldBorderSW.position.z + cameraBorderDistance.y))
		{
			where.z = worldBorderSW.position.z + cameraBorderDistance.y;
		}
		if (!(where.z <= worldBorderNE.position.z - cameraBorderDistance.y))
		{
			where.z = worldBorderNE.position.z - cameraBorderDistance.y;
		}
		cameraTargetPosition = where;
	}

	public virtual void toggleWaterAnimation(bool dayOrNight, bool enabledOrNot)
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (!grid.row[i].column[j])
				{
					continue;
				}
				if (dayOrNight)
				{
					if ((bool)grid.row[i].column[j].myAnimator)
					{
						grid.row[i].column[j].myAnimator.toggleAnimation(enabledOrNot);
					}
				}
				else if ((bool)grid.row[i].column[j].myAnimatorNight)
				{
					grid.row[i].column[j].myAnimatorNight.toggleAnimation(enabledOrNot);
				}
			}
		}
	}

	public virtual IEnumerator saveMap()
	{
		return new _0024saveMap_00241587(this).GetEnumerator();
	}

	public virtual void setTileArt(string whichArt)
	{
		if (!(tempTile.myTransform.position.x <= worldBorderSW.position.x) && !(tempTile.myTransform.position.x >= worldBorderNE.position.x) && !(tempTile.myTransform.position.z <= worldBorderSW.position.z) && !(tempTile.myTransform.position.z >= worldBorderNE.position.z))
		{
			tempGO = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("TileArt/" + whichArt));
			tempGO.transform.position = tempTile.myTransform.position;
			tempTile.myArt = tempGO;
			tempGO.transform.parent = tempTile.myTransform;
			if ((bool)(TileAnimationInfo)tempGO.GetComponent(typeof(TileAnimationInfo)))
			{
				tempTile.myAnimator = (TileAnimationInfo)tempGO.GetComponent(typeof(TileAnimationInfo));
			}
			tempGO = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("TileArtNight/" + whichArt));
			tempGO.transform.position = tempTile.myTransform.position;
			tempTile.myArtNight = tempGO;
			tempGO.transform.parent = tempTile.myTransform;
			if ((bool)(TileAnimationInfo)tempGO.GetComponent(typeof(TileAnimationInfo)))
			{
				tempTile.myAnimatorNight = (TileAnimationInfo)tempGO.GetComponent(typeof(TileAnimationInfo));
			}
			tempTile.makeCollider();
		}
	}

	public virtual bool validRoadConnection(Tile whichTile)
	{
		return (whichTile.terrain == TerrainType.road || (whichTile.terrain == TerrainType.water && whichTile.variant == 2)) ? true : false;
	}

	public virtual void updateCinematicTileLabels(bool show)
	{
		for (int i = 0; i < Extensions.get_length((Array)cinematicTiles); i++)
		{
			if (show)
			{
				if (cinematicTiles[i] == new Vector2(-1f, -1f))
				{
					cinematicTileLabels[i].position = new Vector3(-10f, 0f, -10f);
				}
				else
				{
					cinematicTileLabels[i].position = grid.row[(int)cinematicTiles[i].x].column[(int)cinematicTiles[i].y].myTransform.position;
				}
			}
			else
			{
				cinematicTileLabels[i].position = new Vector3(-10f, 0f, -10f);
			}
		}
	}

	public virtual void displayDefenders()
	{
		GameObject[] array = null;
		array = GameObject.FindGameObjectsWithTag("Unit");
		for (int i = 0; i < Extensions.get_length((Array)array); i++)
		{
			Unit unit = (Unit)array[i].GetComponent(typeof(Unit));
			if (unit.defending && paintMode == PaintMode.defend)
			{
				StartCoroutine_Auto(unit.freeze(0f));
			}
			else
			{
				unit.thaw();
			}
		}
	}

	public virtual IEnumerator hitEndTurn()
	{
		return new _0024hitEndTurn_00241709(this).GetEnumerator();
	}

	public virtual IEnumerator hitSaveAndExit()
	{
		return new _0024hitSaveAndExit_00241712(this).GetEnumerator();
	}

	public virtual IEnumerator hitSurrender()
	{
		return new _0024hitSurrender_00241715(this).GetEnumerator();
	}

	public virtual void considerPurchase(Unit whichUnit)
	{
		soundPool.Play(0);
		consideringPurchase = whichUnit;
		for (int i = 0; i < Extensions.get_length((Array)unitPreviews); i++)
		{
			if ((bool)unitPreviews[i])
			{
				StartCoroutine_Auto(unitPreviews[i].freeze(0f));
			}
		}
		whichUnit.thaw();
		showUnitPrice = true;
		showDescriptionWindow = true;
		truePrice = (int)((float)DB.baseUnitPrices[(int)whichUnit.unitType].price * priceLists[activeFaction - 1].priceMod[(int)whichUnit.unitType]);
		unitBuyNameText[0].text = whichUnit.displayName + ", $" + truePrice;
		float x = unitBuyNameTextRenderer.bounds.size.x;
		unitBuyNameText[0].text = whichUnit.displayName + ",";
		float num = (x - unitBuyNameTextRenderer.bounds.size.x) * 0.5f;
		float x2 = unitPurchaseAnchor.position.x - num;
		Vector3 position = unitBuyName[0].position;
		float num2 = (position.x = x2);
		Vector3 vector = (unitBuyName[0].position = position);
		float x3 = unitBuyName[0].position.x;
		Vector3 position2 = unitBuyName[1].position;
		float num3 = (position2.x = x3);
		Vector3 vector3 = (unitBuyName[1].position = position2);
		unitBuyNameText[1].text = unitBuyNameText[0].text;
		unitBuyNameText[2].text = " $" + truePrice.ToString();
		unitBuyNameText[3].text = unitBuyNameText[2].text;
		float x4 = unitBuyNameTextRenderer.bounds.max.x;
		Vector3 position3 = unitBuyName[2].position;
		float num4 = (position3.x = x4);
		Vector3 vector5 = (unitBuyName[2].position = position3);
		float x5 = unitBuyName[2].position.x;
		Vector3 position4 = unitBuyName[3].position;
		float num5 = (position4.x = x5);
		Vector3 vector7 = (unitBuyName[3].position = position4);
		if (truePrice <= money[activeFaction - 1])
		{
			priceTextRenderer.material = priceMaterials[0];
			recruitTextEffect.Play(whichUnit.myTransform.position);
		}
		else
		{
			priceTextRenderer.material = priceMaterials[1];
			recruitTextEffect.Stop();
		}
		dialogText.printText(whichUnit.description);
	}

	public virtual void confirmPurchase()
	{
                // Online: the host validates and broadcasts the purchase.
                if (NetSession.Active && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && consideringPurchase != null)
                        {
                                int idx = -1;
                                if (unitPreviews != null)
                                {
                                        for (int i = 0; i < unitPreviews.Length; i++)
                                        {
                                                if (unitPreviews[i] == consideringPurchase)
                                                {
                                                        idx = i;
                                                        break;
                                                }
                                        }
                                }
                                if (idx >= 0)
                                {
                                        sync.Request(NetGameSync.Cmd.Purchase, idx, 0, 0, 0);
                                        return;
                                }
                        }
                }
		soundPool.Play(2);
		StartCoroutine_Auto(closeUnitPurchaseUI());
		tempGO = UnityEngine.Object.Instantiate(unitPrefabs[(int)consideringPurchase.unitType]);
		selectedUnit = (Unit)tempGO.GetComponent(typeof(Unit));
		selectedUnit.faction = activeFaction;
		selectedUnit.updateFactionArt();
		tempGO.transform.position = new Vector3(-10f, 0f, -10f);
		if (!editorMode)
		{
			selectedUnit.applyPerks((int)legends[selectedUnit.faction - 1], DB.allUpgradesActive);
		}
		evaluateDayNightEffects(false, selectedUnit);
		selectedUnit.myTile = selectedTile;
		selectedTile.unit = selectedUnit;
		calculateSteps(1, true, false);
		finalizingPurchase = true;
	}

	public virtual IEnumerator closeUnitPurchaseUI()
	{
		return new _0024closeUnitPurchaseUI_00241706(this).GetEnumerator();
	}

	public virtual void deselectPurchase()
	{
		soundPool.Play(1);
		consideringPurchase = null;
		for (int i = 0; i < Extensions.get_length((Array)unitPreviews); i++)
		{
			if ((bool)unitPreviews[i])
			{
				unitPreviews[i].thaw();
			}
		}
		recruitTextEffect.Stop();
		showUnitPrice = false;
		showDescriptionWindow = false;
	}

	public virtual void selectNextUnit()
	{
		for (int i = 0; i < Extensions.get_length((Array)masterUnitArray); i++)
		{
			lastSelectedArrayMember++;
			if (lastSelectedArrayMember >= Extensions.get_length((Array)masterUnitArray))
			{
				lastSelectedArrayMember = 0;
			}
			if ((bool)masterUnitArray[lastSelectedArrayMember] && !masterUnitArray[lastSelectedArrayMember].turnDone && masterUnitArray[lastSelectedArrayMember].faction == activeFaction)
			{
				selectedTile = masterUnitArray[lastSelectedArrayMember].myTile;
				selectUnitInTile(true);
				cameraCenter(selectedTile.myTransform.position);
				tileSelectEffect.Play(selectedTile.myTransform.position);
				i = Extensions.get_length((Array)masterUnitArray);
			}
		}
	}

	public virtual void deselect()
	{
		attackTextEffect.Stop();
		moveTextEffect.Stop();
		assistTextEffect.Stop();
		soundPool.Play(1);
		selectedUnit = null;
		clearSteps();
		clearReachable();
		showBottomRight = false;
	}

	public virtual IEnumerator capture(Unit attacker, Building defender, bool AItriggered)
	{
                if (NetSession.Active && !AItriggered && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && attacker != null && defender != null && defender.myTile != null)
                        {
                                sync.Request(NetGameSync.Cmd.Capture, defender.myTile.r, defender.myTile.c, 0, 0);
                                return NetNoOp();
                        }
                }
		return new _0024capture_00241617(attacker, defender, AItriggered, this).GetEnumerator();
	}

	public virtual bool isAlly(int whichFaction, int myFaction)
	{
		return whichFaction != 0 && ((teams[whichFaction - 1] == teams[myFaction - 1]) ? true : false);
	}

	public virtual bool validTarget(Unit attacker, Unit defender)
	{
		return (attacker.attackValues[(int)defender.unitType].damage.y != 0f) ? true : false;
	}

	public virtual void conEnemy()
	{
		conTutorial = true;
		float x = 0.035f;
		Vector3 localPosition = damagePreviewTextCenter.localPosition;
		float num = (localPosition.x = x);
		Vector3 vector = (damagePreviewTextCenter.localPosition = localPosition);
		damagePreviewTextCenter.localScale = new Vector3(1f, 1f, 1f);
		attackingUnit = selectedTile.unit;
		assistTextEffect.Stop();
		waitTextEffect.Stop();
		undoTextEffect.Stop();
		moveTextEffect.Stop();
		attackTextEffect.Play(selectedTile.myTransform.position);
		soundPool.Play(2);
		damagePreviewWindow.position = selectedTile.myTransform.position;
		damagePreviewRenderer.sprite = damagePreviewBackdrops[0];
		damageNumberRenderers[0].material = damageNumberMaterials[0];
		damageNumberRenderers[1].material = damageNumberMaterials[2];
		damageNumberRenderers[2].material = damageNumberMaterials[4];
		bool flag = false;
		Vector3 vector3 = cameraLens.ViewportToWorldPoint(new Vector3(0.8f, 0f, 10f));
		if (!(attackingUnit.myTransform.position.x < vector3.x))
		{
			flag = true;
		}
		if (flag)
		{
			int num2 = -1;
			Vector3 localScale = damagePreviewWindow.localScale;
			float num3 = (localScale.x = num2);
			Vector3 vector4 = (damagePreviewWindow.localScale = localScale);
			int num4 = -1;
			Vector3 localScale2 = damagePreviewTextGroup.localScale;
			float num5 = (localScale2.x = num4);
			Vector3 vector6 = (damagePreviewTextGroup.localScale = localScale2);
		}
		else
		{
			int num6 = 1;
			Vector3 localScale3 = damagePreviewWindow.localScale;
			float num7 = (localScale3.x = num6);
			Vector3 vector8 = (damagePreviewWindow.localScale = localScale3);
			int num8 = 1;
			Vector3 localScale4 = damagePreviewTextGroup.localScale;
			float num9 = (localScale4.x = num8);
			Vector3 vector10 = (damagePreviewTextGroup.localScale = localScale4);
		}
		damagePreviewAnimator.Play("pulse", 0, 0f);
		selectedUnit.calculateDamage(attackingUnit, false);
		damagePreviewText[0].text = selectedUnit.minPotential.ToString() + "-" + selectedUnit.maxPotential.ToString();
		damagePreviewText[1].text = damagePreviewText[0].text;
		damagePreviewText[2].text = damagePreviewText[0].text;
		damagePreviewFlashTimer = 0.3f;
	}

	public virtual bool validAssistTarget(Unit attacker, Unit defender)
	{
		return ((attacker.canAssistHumans && defender.isHuman) || (attacker.canAssistMechanical && defender.isMechanical)) ? true : false;
	}

	public virtual void conHeal()
	{
		float x = 0.035f;
		Vector3 localPosition = damagePreviewTextCenter.localPosition;
		float num = (localPosition.x = x);
		Vector3 vector = (damagePreviewTextCenter.localPosition = localPosition);
		damagePreviewTextCenter.localScale = new Vector3(1f, 1f, 1f);
		attackingUnit = selectedTile.unit;
		waitTextEffect.Stop();
		undoTextEffect.Stop();
		moveTextEffect.Stop();
		attackTextEffect.Stop();
		assistTextEffect.Play(selectedTile.myTransform.position);
		soundPool.Play(2);
		damagePreviewWindow.position = selectedTile.myTransform.position;
		damagePreviewRenderer.sprite = damagePreviewBackdrops[1];
		damageNumberRenderers[0].material = damageNumberMaterials[1];
		damageNumberRenderers[1].material = damageNumberMaterials[3];
		damageNumberRenderers[2].material = damageNumberMaterials[5];
		bool flag = false;
		Vector3 vector3 = cameraLens.ViewportToWorldPoint(new Vector3(0.8f, 0f, 10f));
		if (!(attackingUnit.myTransform.position.x < vector3.x))
		{
			flag = true;
		}
		if (flag)
		{
			int num2 = -1;
			Vector3 localScale = damagePreviewWindow.localScale;
			float num3 = (localScale.x = num2);
			Vector3 vector4 = (damagePreviewWindow.localScale = localScale);
			int num4 = -1;
			Vector3 localScale2 = damagePreviewTextGroup.localScale;
			float num5 = (localScale2.x = num4);
			Vector3 vector6 = (damagePreviewTextGroup.localScale = localScale2);
		}
		else
		{
			int num6 = 1;
			Vector3 localScale3 = damagePreviewWindow.localScale;
			float num7 = (localScale3.x = num6);
			Vector3 vector8 = (damagePreviewWindow.localScale = localScale3);
			int num8 = 1;
			Vector3 localScale4 = damagePreviewTextGroup.localScale;
			float num9 = (localScale4.x = num8);
			Vector3 vector10 = (damagePreviewTextGroup.localScale = localScale4);
		}
		damagePreviewAnimator.Play("pulse", 0, 0f);
		selectedUnit.calculateHealing(attackingUnit);
		damagePreviewText[0].text = selectedUnit.minPotential.ToString() + "-" + selectedUnit.maxPotential.ToString();
		damagePreviewText[1].text = damagePreviewText[0].text;
		damagePreviewText[2].text = damagePreviewText[0].text;
		damagePreviewFlashTimer = 0.3f;
	}

	public virtual void conBuilding()
	{
		conTutorial = true;
		float x = 0.053f;
		Vector3 localPosition = damagePreviewTextCenter.localPosition;
		float num = (localPosition.x = x);
		Vector3 vector = (damagePreviewTextCenter.localPosition = localPosition);
		damagePreviewTextCenter.localScale = new Vector3(1f, 1f, 1f);
		attackingBuilding = selectedTile.building;
		waitTextEffect.Stop();
		undoTextEffect.Stop();
		moveTextEffect.Stop();
		attackTextEffect.Play(selectedTile.myTransform.position);
		soundPool.Play(2);
		damagePreviewWindow.position = selectedTile.myTransform.position;
		damagePreviewRenderer.sprite = damagePreviewBackdrops[0];
		damageNumberRenderers[0].material = damageNumberMaterials[0];
		damageNumberRenderers[1].material = damageNumberMaterials[2];
		damageNumberRenderers[2].material = damageNumberMaterials[4];
		bool flag = false;
		Vector3 vector3 = cameraLens.ViewportToWorldPoint(new Vector3(0.8f, 0f, 10f));
		if (!(attackingBuilding.myTransform.position.x < vector3.x))
		{
			flag = true;
		}
		if (flag)
		{
			int num2 = -1;
			Vector3 localScale = damagePreviewWindow.localScale;
			float num3 = (localScale.x = num2);
			Vector3 vector4 = (damagePreviewWindow.localScale = localScale);
			int num4 = -1;
			Vector3 localScale2 = damagePreviewTextGroup.localScale;
			float num5 = (localScale2.x = num4);
			Vector3 vector6 = (damagePreviewTextGroup.localScale = localScale2);
		}
		else
		{
			int num6 = 1;
			Vector3 localScale3 = damagePreviewWindow.localScale;
			float num7 = (localScale3.x = num6);
			Vector3 vector8 = (damagePreviewWindow.localScale = localScale3);
			int num8 = 1;
			Vector3 localScale4 = damagePreviewTextGroup.localScale;
			float num9 = (localScale4.x = num8);
			Vector3 vector10 = (damagePreviewTextGroup.localScale = localScale4);
		}
		damagePreviewAnimator.Play("pulse", 0, 0f);
		selectedUnit.calculateCaptureDamage(attackingBuilding);
		damagePreviewText[0].text = selectedUnit.minPotential.ToString() + "%";
		damagePreviewText[1].text = damagePreviewText[0].text;
		damagePreviewText[2].text = damagePreviewText[0].text;
		damagePreviewFlashTimer = 0.3f;
	}

	public virtual void conCliff()
	{
		float x = 0.02f;
		Vector3 localPosition = damagePreviewTextCenter.localPosition;
		float num = (localPosition.x = x);
		Vector3 vector = (damagePreviewTextCenter.localPosition = localPosition);
		damagePreviewTextCenter.localScale = new Vector3(0.92f, 0.92f, 0.92f);
		conningCliff = selectedTile;
		waitTextEffect.Stop();
		undoTextEffect.Stop();
		moveTextEffect.Stop();
		attackTextEffect.Play(selectedTile.myTransform.position);
		soundPool.Play(2);
		damagePreviewWindow.position = selectedTile.myTransform.position;
		damagePreviewRenderer.sprite = damagePreviewBackdrops[0];
		damageNumberRenderers[0].material = damageNumberMaterials[0];
		damageNumberRenderers[1].material = damageNumberMaterials[2];
		damageNumberRenderers[2].material = damageNumberMaterials[4];
		bool flag = false;
		Vector3 vector3 = cameraLens.ViewportToWorldPoint(new Vector3(0.8f, 0f, 10f));
		if (!(selectedTile.myTransform.position.x < vector3.x))
		{
			flag = true;
		}
		if (flag)
		{
			int num2 = -1;
			Vector3 localScale = damagePreviewWindow.localScale;
			float num3 = (localScale.x = num2);
			Vector3 vector4 = (damagePreviewWindow.localScale = localScale);
			float x2 = -0.92f;
			Vector3 localScale2 = damagePreviewTextGroup.localScale;
			float num4 = (localScale2.x = x2);
			Vector3 vector6 = (damagePreviewTextGroup.localScale = localScale2);
		}
		else
		{
			int num5 = 1;
			Vector3 localScale3 = damagePreviewWindow.localScale;
			float num6 = (localScale3.x = num5);
			Vector3 vector8 = (damagePreviewWindow.localScale = localScale3);
			float x3 = 0.92f;
			Vector3 localScale4 = damagePreviewTextGroup.localScale;
			float num7 = (localScale4.x = x3);
			Vector3 vector10 = (damagePreviewTextGroup.localScale = localScale4);
		}
		damagePreviewAnimator.Play("pulse", 0, 0f);
		damagePreviewText[0].text = "Destroy";
		damagePreviewText[1].text = damagePreviewText[0].text;
		damagePreviewText[2].text = damagePreviewText[0].text;
		damagePreviewFlashTimer = 0.3f;
	}

	public virtual void selectUnitInTile(bool triggerSound)
	{
		selectingEnemy = false;
		attackMode = false;
		attackTextEffect.Stop();
		assistTextEffect.Stop();
		moveTextEffect.Stop();
		selectedUnit = selectedTile.unit;
		updateInfoPanel(selectedUnit);
		if (triggerSound)
		{
			soundPool.Play(0);
			selectedUnit.jiggle("pulse");
		}
		if (selectedUnit.canAttack)
		{
		}
		selectedUnit.tileOfOrigin = selectedTile;
		initialSelection();
		highlightInteractableUnits();
	}

	public virtual IEnumerator combat(Unit attacker, Unit defender, bool AItriggered)
	{
                if (NetSession.Active && !AItriggered && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && attacker != null && defender != null && defender.myTile != null)
                        {
                                sync.Request(NetGameSync.Cmd.Attack, defender.myTile.r, defender.myTile.c, 0, 0);
                                return NetNoOp();
                        }
                }
                return new _0024combat_00241627(attacker, defender, AItriggered, this).GetEnumerator();
        }

        public virtual IEnumerator heal(Unit attacker, Unit defender, bool AItriggered)
        {
                if (NetSession.Active && !AItriggered && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && attacker != null && defender != null && defender.myTile != null)
                        {
                                sync.Request(NetGameSync.Cmd.Heal, defender.myTile.r, defender.myTile.c, 0, 0);
                                return NetNoOp();
                        }
                }
                return new _0024heal_00241652(attacker, defender, AItriggered, this).GetEnumerator();
        }

        public virtual IEnumerator buff(Unit attacker, Unit defender, bool AItriggered)
        {
                if (NetSession.Active && !AItriggered && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && attacker != null && defender != null && defender.myTile != null)
                        {
                                sync.Request(NetGameSync.Cmd.Buff, defender.myTile.r, defender.myTile.c, 0, 0);
                                return NetNoOp();
                        }
                }
                return new _0024buff_00241664(attacker, defender, AItriggered, this).GetEnumerator();
        }

        public virtual IEnumerator destroyCliff(Unit attacker, Tile defender)
        {
                if (NetSession.Active && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && attacker != null && defender != null)
                        {
                                sync.Request(NetGameSync.Cmd.CliffAttack, defender.r, defender.c, 0, 0);
                                return NetNoOp();
                        }
                }
		return new _0024destroyCliff_00241644(attacker, defender, this).GetEnumerator();
	}

	public virtual void conBuff()
	{
		float x = 0.035f;
		Vector3 localPosition = damagePreviewTextCenter.localPosition;
		float num = (localPosition.x = x);
		Vector3 vector = (damagePreviewTextCenter.localPosition = localPosition);
		damagePreviewTextCenter.localScale = new Vector3(0.92f, 0.92f, 1f);
		attackingUnit = selectedTile.unit;
		waitTextEffect.Stop();
		undoTextEffect.Stop();
		moveTextEffect.Stop();
		attackTextEffect.Stop();
		assistTextEffect.Play(selectedTile.myTransform.position);
		soundPool.Play(2);
		damagePreviewWindow.position = selectedTile.myTransform.position;
		damagePreviewRenderer.sprite = damagePreviewBackdrops[1];
		damageNumberRenderers[0].material = damageNumberMaterials[1];
		damageNumberRenderers[1].material = damageNumberMaterials[3];
		damageNumberRenderers[2].material = damageNumberMaterials[5];
		bool flag = false;
		Vector3 vector3 = cameraLens.ViewportToWorldPoint(new Vector3(0.8f, 0f, 10f));
		if (!(attackingUnit.myTransform.position.x < vector3.x))
		{
			flag = true;
		}
		if (flag)
		{
			int num2 = -1;
			Vector3 localScale = damagePreviewWindow.localScale;
			float num3 = (localScale.x = num2);
			Vector3 vector4 = (damagePreviewWindow.localScale = localScale);
			float x2 = -0.92f;
			Vector3 localScale2 = damagePreviewTextGroup.localScale;
			float num4 = (localScale2.x = x2);
			Vector3 vector6 = (damagePreviewTextGroup.localScale = localScale2);
		}
		else
		{
			int num5 = 1;
			Vector3 localScale3 = damagePreviewWindow.localScale;
			float num6 = (localScale3.x = num5);
			Vector3 vector8 = (damagePreviewWindow.localScale = localScale3);
			float x3 = 0.92f;
			Vector3 localScale4 = damagePreviewTextGroup.localScale;
			float num7 = (localScale4.x = x3);
			Vector3 vector10 = (damagePreviewTextGroup.localScale = localScale4);
		}
		damagePreviewAnimator.Play("pulse", 0, 0f);
		damagePreviewText[0].text = selectedUnit.snakeOilBaseTurns.ToString() + " Turns";
		damagePreviewText[1].text = damagePreviewText[0].text;
		damagePreviewText[2].text = damagePreviewText[0].text;
		damagePreviewFlashTimer = 0.3f;
	}

	public virtual void waitCommand()
	{
		waitTextEffect.Stop();
		undoTextEffect.Stop();
		soundPool.Play(2);
		selectedUnit.turnDone = true;
		StartCoroutine_Auto(selectedUnit.freeze(0f));
		undoAvailable = false;
		selectedUnit = null;
		selectedTile = null;
		showBottomRight = false;
		clearSteps();
		updateAvailableUnitCount();
		showTurnEnd();
	}

	public virtual void clearSteps()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					grid.row[i].column[j].moveCost = -1;
					grid.row[i].column[j].validMoveTarget = false;
					grid.row[i].column[j].inTheList = false;
					grid.row[i].column[j].disableGlow();
				}
			}
		}
	}

	public virtual void selectEnemyInTile()
	{
		selectingEnemy = true;
		selectedUnit = selectedTile.unit;
		updateInfoPanel(selectedUnit);
		soundPool.Play(0);
		selectedUnit.jiggle("pulse");
		initialSelection();
		highlightReachableTiles();
		selectedTile.glow(1);
		selectedUnit = null;
	}

	public virtual IEnumerator openUnitPurchaseUI(Building whichBuilding)
	{
		return new _0024openUnitPurchaseUI_00241685(whichBuilding, this).GetEnumerator();
	}

	public virtual IEnumerator finalizePurchase()
	{
		return new _0024finalizePurchase_00241675(this).GetEnumerator();
	}

	public virtual void moveCommand(Tile toWhichTile)
	{
                // Online: the host validates and broadcasts the move; clients only
                // replay it. Single-player / hotseat fall straight through.
                if (NetSession.Active && !NetGameSync.Replaying)
                {
                        NetGameSync sync = NetGameSync.Instance;
                        if (sync != null && selectedUnit != null && selectedUnit.myTile != null)
                        {
                                sync.Request(NetGameSync.Cmd.Move, selectedUnit.myTile.r, selectedUnit.myTile.c, 0, 0);
                                return;
                        }
                }
		attackTextEffect.Stop();
		moveInProgress = true;
		generatePath(toWhichTile, selectedUnit);
		selectedUnit.walkPath();
		selectedUnit.moveToTile = toWhichTile;
		selectedUnit.tileOfOrigin.unit = null;
		toWhichTile.unit = selectedUnit;
		selectedUnit.myTile = toWhichTile;
		clearSteps();
	}

	public virtual void goToAttackMode(bool playSound, bool lightAllTilesInRange)
	{
		attackMode = true;
		if (playSound)
		{
			soundPool.Play(0);
		}
		clearSteps();
		if (!(selectedUnit.attackRange.y <= 0f))
		{
			calculateAttackDistance((int)selectedUnit.attackRange.y, true, lightAllTilesInRange);
		}
		selectedUnit.myTile.glow(1);
	}

	public virtual void attemptFastAttack()
	{
		Tile tile = selectedTile;
		selectedTile = selectedUnit.myTile;
		AIDetermineReachableTiles(selectedUnit.movementRange, (int)selectedUnit.attackRange.y, true);
		if (tile.reachable)
		{
			bestTarget = tile.unit;
			if (selectedUnit.canMoveAndAct)
			{
				AIFindBestAttackPosition((int)selectedUnit.attackRange.y, 0);
			}
			else
			{
				bestTile = selectedUnit.myTile;
			}
			if (bestTile != selectedUnit.myTile)
			{
				autoCon = true;
				moveCommand(bestTile);
				selectedTile = bestTile;
			}
			else
			{
				goToAttackMode(false, false);
				selectedTile = tile;
				conEnemy();
			}
		}
		else
		{
			deselect();
		}
	}

	public virtual void attemptFastHeal()
	{
		Tile tile = selectedTile;
		selectedTile = selectedUnit.myTile;
		AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
		if (tile.reachable)
		{
			bestTarget = tile.unit;
			if (selectedUnit.canMoveAndAct)
			{
				AIFindBestAttackPosition(1, 0);
			}
			else
			{
				bestTile = selectedUnit.myTile;
			}
			if (bestTile != selectedUnit.myTile)
			{
				autoConHeal = true;
				moveCommand(bestTile);
				selectedTile = bestTile;
			}
			else
			{
				goToAttackMode(false, false);
				selectedTile = tile;
				conHeal();
			}
		}
		else
		{
			deselect();
		}
	}

	public virtual void attemptFastBuff()
	{
		Tile tile = selectedTile;
		selectedTile = selectedUnit.myTile;
		AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
		if (tile.reachable)
		{
			bestTarget = tile.unit;
			if (selectedUnit.canMoveAndAct)
			{
				AIFindBestAttackPosition(1, 0);
			}
			else
			{
				bestTile = selectedUnit.myTile;
			}
			if (bestTile != selectedUnit.myTile)
			{
				autoConBuff = true;
				moveCommand(bestTile);
				selectedTile = bestTile;
			}
			else
			{
				goToAttackMode(false, false);
				selectedTile = tile;
				conBuff();
			}
		}
		else
		{
			deselect();
		}
	}

	public virtual void attemptFastCapture()
	{
		Tile tile = selectedTile;
		selectedTile = selectedUnit.myTile;
		AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
		if (tile.reachable)
		{
			bestCapture = tile;
			AIFindBestCapturePosition(1);
			if (bestTile != selectedUnit.myTile)
			{
				autoConBuilding = true;
				moveCommand(bestTile);
				selectedTile = bestTile;
			}
			else
			{
				goToAttackMode(false, false);
				selectedTile = tile;
				conBuilding();
			}
		}
		else
		{
			deselect();
		}
	}

	public virtual void attemptFastCliffAttack()
	{
		Tile tile = selectedTile;
		selectedTile = selectedUnit.myTile;
		AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
		if (tile.reachable)
		{
			bestCapture = tile;
			AIFindBestCapturePosition(1);
			if (bestTile != selectedUnit.myTile)
			{
				autoConCliff = true;
				moveCommand(bestTile);
				selectedTile = bestTile;
			}
			else
			{
				goToAttackMode(false, false);
				selectedTile = tile;
				conCliff();
			}
		}
		else
		{
			deselect();
		}
	}

	public virtual void showTurnEnd()
	{
		if (players[activeFaction - 1] == PlayerStatus.player && availableUnitCount == 0 && (bool)endTurnHelper)
		{
			int num = 0;
			Vector3 localPosition = endTurnHelper.localPosition;
			float num2 = (localPosition.y = num);
			Vector3 vector = (endTurnHelper.localPosition = localPosition);
		}
	}

	public virtual void AIDetermineReachableTiles(int walkingDistance, int maxDistanceCheck, bool limitReach)
	{
		clearReachable();
		if (selectedUnit.canMoveAndAct || !limitReach)
		{
			calculateSteps(walkingDistance, false, limitReach);
			radiateReachability(selectedUnit.myTile, maxDistanceCheck);
			for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
			{
				for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
				{
					if ((bool)grid.row[i].column[j] && grid.row[i].column[j].validMoveTarget)
					{
						radiateReachability(grid.row[i].column[j], (int)selectedUnit.attackRange.y);
					}
				}
			}
		}
		else
		{
			radiateReachability(selectedUnit.myTile, (int)selectedUnit.attackRange.y);
		}
	}

	public virtual void AIFindBestAttackPosition(int iterations, int moveThreshold)
	{
		bestTile = null;
		clearPureDistance();
		for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
		{
			tilesToTest[i] = null;
			tilesToTestNext[i] = null;
		}
		bestTarget.myTile.pureDistance = 0;
		pushTileToList(bestTarget.myTile.north);
		pushTileToList(bestTarget.myTile.south);
		pushTileToList(bestTarget.myTile.east);
		pushTileToList(bestTarget.myTile.west);
		while (iterations > 0)
		{
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				if (tilesToTest[i] != null)
				{
					int num = 99;
					if ((bool)tilesToTest[i].south && tilesToTest[i].south.pureDistance < num && tilesToTest[i].south.pureDistance >= 0)
					{
						num = tilesToTest[i].south.pureDistance;
					}
					if ((bool)tilesToTest[i].west && tilesToTest[i].west.pureDistance < num && tilesToTest[i].west.pureDistance >= 0)
					{
						num = tilesToTest[i].west.pureDistance;
					}
					if ((bool)tilesToTest[i].east && tilesToTest[i].east.pureDistance < num && tilesToTest[i].east.pureDistance >= 0)
					{
						num = tilesToTest[i].east.pureDistance;
					}
					if ((bool)tilesToTest[i].north && tilesToTest[i].north.pureDistance < num && tilesToTest[i].north.pureDistance >= 0)
					{
						num = tilesToTest[i].north.pureDistance;
					}
					int num2 = num + 1;
					if (tilesToTest[i].pureDistance == -1 || tilesToTest[i].pureDistance > num2)
					{
						tilesToTest[i].pureDistance = num2;
						if (tilesToTest[i].validMoveTarget && !((float)tilesToTest[i].pureDistance < selectedUnit.attackRange.x) && !((float)tilesToTest[i].pureDistance > selectedUnit.attackRange.y))
						{
							if (bestTile == null)
							{
								bestTile = tilesToTest[i];
							}
							else if ((tilesToTest[i].pureDistance > bestTile.pureDistance && tilesToTest[i].moveCost <= bestTile.moveCost + moveThreshold) || (!(selectedUnit.defenseBonuses[(int)bestTile.terrain] <= selectedUnit.defenseBonuses[(int)tilesToTest[i].terrain]) && tilesToTest[i].moveCost <= bestTile.moveCost + moveThreshold) || (!(selectedUnit.defenseBonuses[(int)bestTile.terrain] > selectedUnit.defenseBonuses[(int)tilesToTest[i].terrain]) && tilesToTest[i].moveCost < bestTile.moveCost))
							{
								bestTile = tilesToTest[i];
							}
						}
					}
					if ((bool)tilesToTest[i].north)
					{
						pushTileToNextList(tilesToTest[i].north);
					}
					if ((bool)tilesToTest[i].west)
					{
						pushTileToNextList(tilesToTest[i].west);
					}
					if ((bool)tilesToTest[i].south)
					{
						pushTileToNextList(tilesToTest[i].south);
					}
					if ((bool)tilesToTest[i].east)
					{
						pushTileToNextList(tilesToTest[i].east);
					}
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTest);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				tilesToTest[i] = null;
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTestNext); i++)
			{
				if (tilesToTestNext[i] != null)
				{
					pushTileToList(tilesToTestNext[i]);
					tilesToTestNext[i] = null;
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTestNext);
				}
			}
			iterations--;
		}
	}

	public virtual void AIFindBestCapturePosition(int iterations)
	{
		bestTile = null;
		clearPureDistance();
		for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
		{
			tilesToTest[i] = null;
			tilesToTestNext[i] = null;
		}
		bestCapture.pureDistance = 0;
		pushTileToList(bestCapture.north);
		pushTileToList(bestCapture.south);
		pushTileToList(bestCapture.east);
		pushTileToList(bestCapture.west);
		while (iterations > 0)
		{
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				if (tilesToTest[i] != null)
				{
					int num = 99;
					if ((bool)tilesToTest[i].south && tilesToTest[i].south.pureDistance < num && tilesToTest[i].south.pureDistance >= 0)
					{
						num = tilesToTest[i].south.pureDistance;
					}
					if ((bool)tilesToTest[i].west && tilesToTest[i].west.pureDistance < num && tilesToTest[i].west.pureDistance >= 0)
					{
						num = tilesToTest[i].west.pureDistance;
					}
					if ((bool)tilesToTest[i].east && tilesToTest[i].east.pureDistance < num && tilesToTest[i].east.pureDistance >= 0)
					{
						num = tilesToTest[i].east.pureDistance;
					}
					if ((bool)tilesToTest[i].north && tilesToTest[i].north.pureDistance < num && tilesToTest[i].north.pureDistance >= 0)
					{
						num = tilesToTest[i].north.pureDistance;
					}
					int num2 = num + 1;
					if (tilesToTest[i].pureDistance == -1 || tilesToTest[i].pureDistance > num2)
					{
						tilesToTest[i].pureDistance = num2;
						if (tilesToTest[i].validMoveTarget && tilesToTest[i].pureDistance == 1)
						{
							if (bestTile == null)
							{
								bestTile = tilesToTest[i];
							}
							else if ((!(selectedUnit.defenseBonuses[(int)bestTile.terrain] <= selectedUnit.defenseBonuses[(int)tilesToTest[i].terrain]) && tilesToTest[i].moveCost <= bestTile.moveCost) || (!(selectedUnit.defenseBonuses[(int)bestTile.terrain] > selectedUnit.defenseBonuses[(int)tilesToTest[i].terrain]) && tilesToTest[i].moveCost < bestTile.moveCost))
							{
								bestTile = tilesToTest[i];
							}
						}
					}
					if ((bool)tilesToTest[i].north)
					{
						pushTileToNextList(tilesToTest[i].north);
					}
					if ((bool)tilesToTest[i].west)
					{
						pushTileToNextList(tilesToTest[i].west);
					}
					if ((bool)tilesToTest[i].south)
					{
						pushTileToNextList(tilesToTest[i].south);
					}
					if ((bool)tilesToTest[i].east)
					{
						pushTileToNextList(tilesToTest[i].east);
					}
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTest);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				tilesToTest[i] = null;
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTestNext); i++)
			{
				if (tilesToTestNext[i] != null)
				{
					pushTileToList(tilesToTestNext[i]);
					tilesToTestNext[i] = null;
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTestNext);
				}
			}
			iterations--;
		}
	}

	public virtual void updateInfoPanel(Unit theSelectedUnit)
	{
		showBottomRight = true;
		for (int i = 0; i < Extensions.get_length((Array)unitPreviews); i++)
		{
			if ((bool)unitPreviews[i])
			{
				unitPreviews[i].myTransform.parent = infoPanelIconRoot;
				unitPreviews[i].myTransform.localPosition = new Vector3(0f, 0.5f, -2f);
				unitPreviews[i].stopAllAnimators();
			}
		}
		if (theSelectedUnit.snakeOilTurns > 0)
		{
			infoPanelSnakeOilAnimator.enabled = true;
			infoPanelSnakeOilArrow[0].enabled = true;
			infoPanelSnakeOilArrow[1].enabled = true;
			infoPanelSnakeOilText.text = theSelectedUnit.snakeOilTurns.ToString();
		}
		else
		{
			infoPanelSnakeOilAnimator.enabled = false;
			infoPanelSnakeOilArrow[0].enabled = false;
			infoPanelSnakeOilArrow[1].enabled = false;
		}
		int num = 0;
		// A Legend is shown through its own unit prefab; unitPreviews[30]
		// (UnitType.LEGEND) is the generic token slot and may be empty.
		int previewIndex = (int)theSelectedUnit.unitType;
		if (previewIndex == 30 && legends[activeFaction - 1] != LegendEnum.empty)
		{
			previewIndex = DB.legends[(int)legends[activeFaction - 1]].unitPrefab;
		}
		if (previewIndex < 0 || previewIndex >= Extensions.get_length((Array)unitPreviews) || !(bool)unitPreviews[previewIndex])
		{
			previewIndex = -1;
		}
		if (previewIndex >= 0)
		{
			Vector3 localPosition = unitPreviews[previewIndex].myTransform.localPosition;
			float num2 = (localPosition.z = num);
			Vector3 vector = (unitPreviews[previewIndex].myTransform.localPosition = localPosition);
			if (theSelectedUnit.unitType == UnitType.mcgraw && theSelectedUnit.werewolfMode == WerewolfMode.nightOnly)
			{
				unitPreviews[previewIndex].facingDirection = FacingDirection.west;
				unitPreviews[previewIndex].werewolfMode = WerewolfMode.nightOnly;
			}
			unitPreviews[previewIndex].faction = theSelectedUnit.faction;
			unitPreviews[previewIndex].updateFacingArt();
			unitPreviews[previewIndex].updateFactionArt();
		}
		unitInfoText[0].text = theSelectedUnit.displayName;
		unitInfoText[1].text = unitInfoText[0].text;
		unitInfoText[2].text = "HP: " + theSelectedUnit.health.ToString() + "/100";
		unitInfoText[3].text = unitInfoText[2].text;
	}

	public virtual void initialSelection()
	{
		if (selectedUnit.unitType == UnitType.rifleman)
		{
			riflemanTutorial = true;
		}
		clearReachable();
		if (selectingEnemy)
		{
			calculateSteps(selectedUnit.movementRange, false, true);
		}
		else
		{
			calculateSteps(selectedUnit.movementRange, true, true);
		}
		if (selectedUnit.canMoveAndAct)
		{
			radiateReachability(selectedUnit.myTile, selectedUnit.movementRange);
			for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
			{
				for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
				{
					if ((bool)grid.row[i].column[j] && grid.row[i].column[j].validMoveTarget)
					{
						radiateReachability(grid.row[i].column[j], (int)selectedUnit.attackRange.y);
					}
				}
			}
		}
		else
		{
			radiateReachability(selectedUnit.myTile, (int)selectedUnit.attackRange.y);
		}
	}

	public virtual void highlightInteractableUnits()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (selectedUnit.canAttack && (bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && !isAlly(grid.row[i].column[j].unit.faction, activeFaction) && validTarget(selectedUnit, grid.row[i].column[j].unit))
				{
					grid.row[i].column[j].glow(2);
				}
				else if ((bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].building && !isAlly(grid.row[i].column[j].building.faction, activeFaction) && selectedUnit.canCapture)
				{
					grid.row[i].column[j].glow(2);
				}
				else if (selectedUnit.canAssistHumans && (bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && grid.row[i].column[j].unit != selectedUnit && isAlly(grid.row[i].column[j].unit.faction, activeFaction) && grid.row[i].column[j].unit.isHuman)
				{
					grid.row[i].column[j].glow(4);
				}
				else if (selectedUnit.canAssistMechanical && (bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && grid.row[i].column[j].unit != selectedUnit && isAlly(grid.row[i].column[j].unit.faction, activeFaction) && grid.row[i].column[j].unit.isMechanical)
				{
					grid.row[i].column[j].glow(4);
				}
				else if (selectedUnit.canAttackCliffs && (bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && grid.row[i].column[j].unit == null && grid.row[i].column[j].terrain == TerrainType.cliffs)
				{
					grid.row[i].column[j].glow(2);
				}
			}
		}
	}

	public virtual void highlightReachableTiles()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (selectedUnit.canAttack && (bool)grid.row[i].column[j] && grid.row[i].column[j].reachable)
				{
					grid.row[i].column[j].glow(2);
				}
				else if (!selectedUnit.canAttack && (bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && selectedUnit.canAssistHumans)
				{
					grid.row[i].column[j].glow(4);
				}
			}
		}
	}

	public virtual void calculateAttackDistance(int iterations, bool highlightSteps, bool lightAllTilesInRange)
	{
		clearPureDistance();
		for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
		{
			tilesToTest[i] = null;
			tilesToTestNext[i] = null;
		}
		selectedTile.pureDistance = 0;
		pushTileToList(selectedTile.north);
		pushTileToList(selectedTile.south);
		pushTileToList(selectedTile.east);
		pushTileToList(selectedTile.west);
		while (iterations > 0)
		{
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				if (tilesToTest[i] != null)
				{
					int num = 99;
					if ((bool)tilesToTest[i].south && tilesToTest[i].south.pureDistance < num && tilesToTest[i].south.pureDistance >= 0)
					{
						num = tilesToTest[i].south.pureDistance;
					}
					if ((bool)tilesToTest[i].west && tilesToTest[i].west.pureDistance < num && tilesToTest[i].west.pureDistance >= 0)
					{
						num = tilesToTest[i].west.pureDistance;
					}
					if ((bool)tilesToTest[i].east && tilesToTest[i].east.pureDistance < num && tilesToTest[i].east.pureDistance >= 0)
					{
						num = tilesToTest[i].east.pureDistance;
					}
					if ((bool)tilesToTest[i].north && tilesToTest[i].north.pureDistance < num && tilesToTest[i].north.pureDistance >= 0)
					{
						num = tilesToTest[i].north.pureDistance;
					}
					int num2 = num + 1;
					if (tilesToTest[i].pureDistance == -1 || tilesToTest[i].pureDistance > num2)
					{
						tilesToTest[i].pureDistance = num2;
						if (!((float)tilesToTest[i].pureDistance < selectedUnit.attackRange.x) && !((float)tilesToTest[i].pureDistance > selectedUnit.attackRange.y) && highlightSteps && tilesToTest[i] != selectedUnit.tileOfOrigin)
						{
							if (lightAllTilesInRange || (selectedUnit.canAttack && (bool)tilesToTest[i].unit && !isAlly(tilesToTest[i].unit.faction, activeFaction) && validTarget(selectedUnit, tilesToTest[i].unit)) || (selectedUnit.canCapture && (bool)tilesToTest[i].building && !isAlly(tilesToTest[i].building.faction, activeFaction)) || (selectedUnit.canAttackCliffs && tilesToTest[i].terrain == TerrainType.cliffs && tilesToTest[i].unit == null))
							{
								if (!selectedUnit.canAttack)
								{
									tilesToTest[i].glow(4);
								}
								else
								{
									tilesToTest[i].glow(2);
								}
							}
							else if (selectedUnit.canAssistHumans && (bool)tilesToTest[i].unit && isAlly(tilesToTest[i].unit.faction, activeFaction) && tilesToTest[i].unit.isHuman)
							{
								tilesToTest[i].glow(4);
							}
							else if (selectedUnit.canAssistMechanical && (bool)tilesToTest[i].unit && isAlly(tilesToTest[i].unit.faction, activeFaction) && tilesToTest[i].unit.isMechanical)
							{
								tilesToTest[i].glow(4);
							}
						}
					}
					if ((bool)tilesToTest[i].north)
					{
						pushTileToNextList(tilesToTest[i].north);
					}
					if ((bool)tilesToTest[i].west)
					{
						pushTileToNextList(tilesToTest[i].west);
					}
					if ((bool)tilesToTest[i].south)
					{
						pushTileToNextList(tilesToTest[i].south);
					}
					if ((bool)tilesToTest[i].east)
					{
						pushTileToNextList(tilesToTest[i].east);
					}
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTest);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				tilesToTest[i] = null;
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTestNext); i++)
			{
				if (tilesToTestNext[i] != null)
				{
					pushTileToList(tilesToTestNext[i]);
					tilesToTestNext[i] = null;
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTestNext);
				}
			}
			iterations--;
		}
	}

	public virtual void goToMoveMode()
	{
	}

	public virtual void clearReachable()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					grid.row[i].column[j].reachable = false;
					grid.row[i].column[j].longDistanceRange = -1;
				}
			}
		}
	}

	public virtual void generatePath(Tile end, Unit whatUnit)
	{
		for (int i = 0; i < Extensions.get_length((Array)tempPath); i++)
		{
			tempPath[i] = null;
		}
		int num = end.moveCost;
		int num2 = 0;
		tempPath[num2] = end;
		while (num > 0)
		{
			Tile tile = null;
			int num3 = 99;
			tile = null;
			if ((bool)tempPath[num2].north && tempPath[num2].north.moveCost != -1 && tempPath[num2].north.moveCost <= num3)
			{
				num3 = tempPath[num2].north.moveCost;
				tile = tempPath[num2].north;
			}
			if ((bool)tempPath[num2].east && tempPath[num2].east.moveCost != -1 && tempPath[num2].east.moveCost <= num3 && (!tile || tile.moveCost != tempPath[num2].east.moveCost || !(tile.unit == null) || !tempPath[num2].east.unit) && (!tile || tile.moveCost != tempPath[num2].east.moveCost || !(tile.building == null) || !tempPath[num2].east.building))
			{
				num3 = tempPath[num2].east.moveCost;
				tile = tempPath[num2].east;
			}
			if ((bool)tempPath[num2].west && tempPath[num2].west.moveCost != -1 && tempPath[num2].west.moveCost <= num3 && (!tile || tile.moveCost != tempPath[num2].west.moveCost || !(tile.unit == null) || !tempPath[num2].west.unit) && (!tile || tile.moveCost != tempPath[num2].west.moveCost || !(tile.building == null) || !tempPath[num2].west.building))
			{
				num3 = tempPath[num2].west.moveCost;
				tile = tempPath[num2].west;
			}
			if ((bool)tempPath[num2].south && tempPath[num2].south.moveCost != -1 && tempPath[num2].south.moveCost <= num3 && (!tile || tile.moveCost != tempPath[num2].south.moveCost || !(tile.unit == null) || !tempPath[num2].south.unit) && (!tile || tile.moveCost != tempPath[num2].south.moveCost || !(tile.building == null) || !tempPath[num2].south.building))
			{
				num3 = tempPath[num2].south.moveCost;
				tile = tempPath[num2].south;
			}
			num = num3;
			if (num3 != 0)
			{
				num2++;
				tempPath[num2] = tile;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)whatUnit.animationPath); i++)
		{
			whatUnit.animationPath[i] = null;
		}
		int num4 = 0;
		while (num2 >= 0)
		{
			whatUnit.animationPath[num4] = tempPath[num2];
			num2--;
			num4++;
		}
	}

	public virtual void clearPureDistance()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					grid.row[i].column[j].pureDistance = -1;
					grid.row[i].column[j].inTheList = false;
				}
			}
		}
	}

	public virtual void pushTileToList(Tile whichTile)
	{
		if (!whichTile || whichTile.inTheList)
		{
			return;
		}
		for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
		{
			if (tilesToTest[i] == null)
			{
				whichTile.inTheList = true;
				tilesToTest[i] = whichTile;
				i = Extensions.get_length((Array)tilesToTest);
			}
		}
	}

	public virtual void pushTileToNextList(Tile whichTile)
	{
		if (!whichTile || whichTile.inTheList)
		{
			return;
		}
		for (int i = 0; i < Extensions.get_length((Array)tilesToTestNext); i++)
		{
			if (tilesToTestNext[i] == null)
			{
				tilesToTestNext[i] = whichTile;
				i = Extensions.get_length((Array)tilesToTestNext);
			}
		}
	}

	public virtual void resolveMove()
	{
		moveInProgress = false;
		moveSoundFade = true;
		if (cinematicMode && cinematicMoveInProgress)
		{
			cinematicMoveInProgress = false;
			selectedUnit = null;
			selectedTile = null;
		}
		else if (players[activeFaction - 1] == PlayerStatus.AI && finalizingPurchase)
		{
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			finalizingPurchase = false;
			selectedUnit = null;
			selectedTile = null;
		}
		else
		{
			if (players[activeFaction - 1] != PlayerStatus.player)
			{
				return;
			}
			if (finalizingPurchase)
			{
				finalizePurchaseTutorial = true;
				soundPool.Play(2);
				selectedUnit.turnDone = true;
				StartCoroutine_Auto(selectedUnit.freeze(0f));
				undoAvailable = false;
				selectedUnit = null;
				selectedTile = null;
				showBottomRight = false;
				lockInput = false;
				finalizingPurchase = false;
				return;
			}
			undoAvailable = true;
			selectedUnit.tileOfOrigin.glow(0);
			selectedTile.glow(1);
			waitTextEffect.Play(selectedTile.myTransform.position);
			undoTextEffect.Play(selectedUnit.tileOfOrigin.myTransform.position);
			if (selectedUnit.canMoveAndAct && !(selectedUnit.attackRange.y <= 0f))
			{
				calculateAttackDistance((int)selectedUnit.attackRange.y, true, false);
			}
			if (autoCon)
			{
				selectedTile = bestTarget.myTile;
				autoCon = false;
				conEnemy();
			}
			else if (autoConHeal)
			{
				selectedTile = bestTarget.myTile;
				autoConHeal = false;
				conHeal();
			}
			else if (autoConBuff)
			{
				selectedTile = bestTarget.myTile;
				autoConBuff = false;
				conBuff();
			}
			else if (autoConBuilding)
			{
				selectedTile = bestCapture;
				autoConBuilding = false;
				conBuilding();
			}
			else if (autoConCliff)
			{
				selectedTile = bestCapture;
				autoConCliff = false;
				conCliff();
			}
		}
	}

	public virtual void calculateSteps(int iterations, bool highlightSteps, bool limitReach)
	{
		clearSteps();
		for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
		{
			tilesToTest[i] = null;
			tilesToTestNext[i] = null;
		}
		if (highlightSteps)
		{
			selectedTile.glow(1);
		}
		selectedTile.moveCost = 0;
		selectedTile.validMoveTarget = true;
		pushTileToList(selectedTile.north);
		pushTileToList(selectedTile.south);
		pushTileToList(selectedTile.east);
		pushTileToList(selectedTile.west);
		while (iterations > 0)
		{
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				if (tilesToTest[i] != null)
				{
					int num = (int)tilesToTest[i].terrain;
					bool flag = false;
					if (tilesToTest[i].terrain == TerrainType.water && tilesToTest[i].variant == 2)
					{
						num = 3;
						flag = true;
					}
					int num2 = selectedTile.unit.movementCosts[num];
					if (tilesToTest[i].myTransform.position.x < worldBorderSW.position.x || tilesToTest[i].myTransform.position.x > worldBorderNE.position.x || tilesToTest[i].myTransform.position.z < worldBorderSW.position.z || !(tilesToTest[i].myTransform.position.z <= worldBorderNE.position.z))
					{
						num2 = 99;
					}
					if (selectedUnit.flyOverTerrain && limitReach)
					{
						num2 = 1;
					}
					if ((!selectedUnit.ignoreEnemyUnitCollision && (bool)tilesToTest[i].unit && !isAlly(tilesToTest[i].unit.faction, selectedUnit.faction)) || (!selectedUnit.ignoreEnemyBuildingCollision && (bool)tilesToTest[i].building && !isAlly(tilesToTest[i].building.faction, selectedUnit.faction)))
					{
						num2 = 99;
					}
					if (num2 == 99)
					{
						continue;
					}
					int num3 = 99;
					if ((bool)tilesToTest[i].south && tilesToTest[i].south.moveCost < num3 && tilesToTest[i].south.moveCost >= 0)
					{
						num3 = tilesToTest[i].south.moveCost;
					}
					if ((bool)tilesToTest[i].west && tilesToTest[i].west.moveCost < num3 && tilesToTest[i].west.moveCost >= 0)
					{
						num3 = tilesToTest[i].west.moveCost;
					}
					if ((bool)tilesToTest[i].east && tilesToTest[i].east.moveCost < num3 && tilesToTest[i].east.moveCost >= 0)
					{
						num3 = tilesToTest[i].east.moveCost;
					}
					if ((bool)tilesToTest[i].north && tilesToTest[i].north.moveCost < num3 && tilesToTest[i].north.moveCost >= 0)
					{
						num3 = tilesToTest[i].north.moveCost;
					}
					int num4 = num3 + num2;
					if (tilesToTest[i].moveCost == -1 || tilesToTest[i].moveCost > num4)
					{
						tilesToTest[i].moveCost = num3 + num2;
						if (tilesToTest[i].moveCost <= selectedTile.unit.movementRange || !limitReach)
						{
							if (selectedUnit.movementCosts[(int)tilesToTest[i].terrain] == 99 && !flag)
							{
								if (highlightSteps)
								{
									tilesToTest[i].glow(3);
								}
							}
							else if ((bool)tilesToTest[i].unit || (bool)tilesToTest[i].building)
							{
								if (highlightSteps)
								{
									tilesToTest[i].glow(3);
								}
								if (!limitReach && (bool)tilesToTest[i].unit && considerOccupiedSlots)
								{
									tilesToTest[i].validMoveTarget = true;
								}
							}
							else
							{
								if (highlightSteps)
								{
									if (selectingEnemy && selectedUnit.canAttack)
									{
										tilesToTest[i].glow(2);
									}
									else if ((selectingEnemy && !selectedUnit.canAttack && selectedUnit.canAssistHumans) || (selectingEnemy && !selectedUnit.canAttack && selectedUnit.canAssistMechanical))
									{
										tilesToTest[i].glow(4);
									}
									else
									{
										tilesToTest[i].glow(0);
									}
								}
								tilesToTest[i].validMoveTarget = true;
							}
						}
					}
					if ((bool)tilesToTest[i].north)
					{
						pushTileToNextList(tilesToTest[i].north);
					}
					if ((bool)tilesToTest[i].west)
					{
						pushTileToNextList(tilesToTest[i].west);
					}
					if ((bool)tilesToTest[i].south)
					{
						pushTileToNextList(tilesToTest[i].south);
					}
					if ((bool)tilesToTest[i].east)
					{
						pushTileToNextList(tilesToTest[i].east);
					}
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTest);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				tilesToTest[i] = null;
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTestNext); i++)
			{
				if (tilesToTestNext[i] != null)
				{
					pushTileToList(tilesToTestNext[i]);
					tilesToTestNext[i] = null;
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTestNext);
				}
			}
			iterations--;
		}
	}

	public virtual void PlaySound(AudioClip whichClip, float Volume, float Pitch)
	{
		speakers[nextSpeaker].pitch = Pitch;
		speakers[nextSpeaker].PlayOneShot(whichClip, Volume * DB.masterVolume * DB.SFXVolume * 0.85f);
		nextSpeaker++;
		if (nextSpeaker >= Extensions.get_length((Array)speakers))
		{
			nextSpeaker = 0;
		}
	}

	public virtual bool validCounter(Unit attacker, Unit defender)
	{
		return ((!attacker.immuneToUndeadCounters || defender.unitType != UnitType.ghoul) && (!attacker.immuneToUndeadCounters || defender.unitType != UnitType.ghoulpack) && (!attacker.immuneToUndeadCounters || defender.unitType != UnitType.vampire) && (!attacker.immuneToSlayerCounters || defender.unitType != UnitType.slayer)) ? true : false;
	}

	public virtual void AIFindBestTarget(bool considerRange)
	{
		bestTarget = null;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (!grid.row[i].column[j] || !grid.row[i].column[j].reachable || !grid.row[i].column[j].unit || isAlly(grid.row[i].column[j].unit.faction, activeFaction) || !validTarget(selectedUnit, grid.row[i].column[j].unit) || grid.row[i].column[j].unit.defending)
				{
					continue;
				}
				if (bestTarget == null)
				{
					bestTarget = grid.row[i].column[j].unit;
					num = (int)comparisonMachine(grid.row[i].column[j].unit, considerRange);
					continue;
				}
				float num3 = comparisonMachine(grid.row[i].column[j].unit, considerRange);
				if (!(num3 <= (float)num))
				{
					num = (int)num3;
					bestTarget = grid.row[i].column[j].unit;
				}
			}
		}
	}

	public virtual void AIPurchaseUnits()
	{
		int num = 0;
		for (int i = 0; i < Extensions.get_length((Array)masterUnitArray); i++)
		{
			if ((bool)masterUnitArray[i] && masterUnitArray[i].faction == activeFaction)
			{
				num++;
			}
		}
		purchaseDelay = 0.8f;
		for (int j = 0; j < Extensions.get_length((Array)unitPrefabs); j++)
		{
			Unit unit = (Unit)unitPrefabs[j].GetComponent(typeof(Unit));
			priceLists[activeFaction - 1].priority[j] = unit.priorityInfo.basePriority;
			for (int i = 0; i < Extensions.get_length((Array)unit.priorityInfo.adjustments); i++)
			{
				// A count-based adjustment ("fewer than N units") is a property of the
				// army, not of any one unit. It used to sit inside the per-unit loop
				// below, so it was added once for every unit on the board (Rifleman's
				// -10 at 2 units became -20). Apply it once and move on.
				if (unit.priorityInfo.adjustments[i].totalUnitCountLessThan > 0)
				{
					if (num < unit.priorityInfo.adjustments[i].totalUnitCountLessThan)
					{
						priceLists[activeFaction - 1].priority[j] = priceLists[activeFaction - 1].priority[j] + unit.priorityInfo.adjustments[i].adjustment;
					}
					continue;
				}
				for (int k = 0; k < Extensions.get_length((Array)masterUnitArray); k++)
				{
					if ((bool)masterUnitArray[k])
					{
						if (unit.priorityInfo.adjustments[i].whichUnit == masterUnitArray[k].unitType && ((unit.priorityInfo.adjustments[i].enemyHas && !isAlly(masterUnitArray[k].faction, activeFaction)) || (unit.priorityInfo.adjustments[i].alreadyHave && masterUnitArray[k].faction == activeFaction)))
						{
							priceLists[activeFaction - 1].priority[j] = priceLists[activeFaction - 1].priority[j] + unit.priorityInfo.adjustments[i].adjustment;
						}
					}
				}
			}
			for (int k = 0; k < Extensions.get_length((Array)masterUnitArray); k++)
			{
				if ((bool)masterUnitArray[k] && masterUnitArray[k].legend && masterUnitArray[k].faction == activeFaction && unit.legend)
				{
					priceLists[activeFaction - 1].priority[j] = -1000;
				}
			}
			if (legends[activeFaction - 1] != LegendEnum.empty && unit.legend && j != DB.legends[(int)legends[activeFaction - 1]].unitPrefab)
			{
				priceLists[activeFaction - 1].priority[j] = -1000;
			}
			if (money[activeFaction - 1] >= 2100)
			{
				priceLists[activeFaction - 1].priority[j] = priceLists[activeFaction - 1].priority[j] + 30;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)unitPermissions); i++)
		{
			if (unitPermissions[i].whichUnit != UnitType.LEGEND)
			{
				if (!unitPermissions[i].allowed[activeFaction - 1])
				{
					priceLists[activeFaction - 1].priority[(int)unitPermissions[i].whichUnit] = -1000;
				}
			}
			else if (legends[activeFaction - 1] != LegendEnum.empty && !unitPermissions[i].allowed[activeFaction - 1])
			{
				priceLists[activeFaction - 1].priority[DB.legends[(int)legends[activeFaction - 1]].unitPrefab] = -1000;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)buildPositions); i++)
		{
			for (int k = 0; k < Extensions.get_length((Array)buildPositions[i].validTiles); k++)
			{
				buildPositions[i].validTiles[k] = null;
			}
		}
		bool flag = false;
		GameObject[] array = null;
		array = GameObject.FindGameObjectsWithTag("Building");
		for (int i = 0; i < Extensions.get_length((Array)array); i++)
		{
			Building building = (Building)array[i].GetComponent(typeof(Building));
			if (!building || building.faction != activeFaction)
			{
				continue;
			}
			for (int j = 0; j < Extensions.get_length((Array)unitPrefabs); j++)
			{
				Unit unit = (Unit)unitPrefabs[j].GetComponent(typeof(Unit));
				if (unit.buildsAt == building.buildingType)
				{
					if ((bool)building.myTile.north && validStandingPosition(building.myTile.north, unit))
					{
						addBuildPosition(building.myTile.north, unit.unitType);
					}
					if ((bool)building.myTile.east && validStandingPosition(building.myTile.east, unit))
					{
						addBuildPosition(building.myTile.east, unit.unitType);
					}
					if ((bool)building.myTile.west && validStandingPosition(building.myTile.west, unit))
					{
						addBuildPosition(building.myTile.west, unit.unitType);
					}
					if ((bool)building.myTile.south && validStandingPosition(building.myTile.south, unit))
					{
						addBuildPosition(building.myTile.south, unit.unitType);
					}
					if (building.buildingType == BuildingType.steamworks)
					{
						flag = true;
					}
				}
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)buildPositions); i++)
		{
			if (buildPositions[i].validTiles[0] == null)
			{
				// No free tile next to a matching building: look wider before giving up.
				Unit fallbackUnit = (Unit)unitPrefabs[i].GetComponent(typeof(Unit));
				Tile fallbackTile = AIFindFallbackBuildTile(fallbackUnit.unitType, fallbackUnit.buildsAt);
				if ((bool)fallbackTile)
				{
					addBuildPosition(fallbackTile, fallbackUnit.unitType);
				}
				else
				{
					priceLists[activeFaction - 1].priority[i] = -1000;
				}
			}
		}
		int num2 = -1;
		for (int i = 0; i < Extensions.get_length((Array)priceLists[activeFaction - 1].priority); i++)
		{
			if (priceLists[activeFaction - 1].priority[i] > 0)
			{
				if (num2 == -1)
				{
					num2 = i;
				}
				else if (priceLists[activeFaction - 1].priority[num2] < priceLists[activeFaction - 1].priority[i])
				{
					num2 = i;
				}
			}
		}
		bool flag2 = false;
		if (num >= 8 && num2 != -1 && flag && (num2 == 5 || num2 == 6))
		{
			int num3 = 0;
			int num4 = 0;
			array = GameObject.FindGameObjectsWithTag("Building");
			for (int i = 0; i < Extensions.get_length((Array)array); i++)
			{
				Building building = (Building)array[i].GetComponent(typeof(Building));
				if ((bool)building && building.faction == activeFaction)
				{
					num4++;
				}
			}
			num4 += handicap[activeFaction - 1];
			if (num4 > 0)
			{
				num3 = ((!day) ? ((int)((float)(num4 * 100) * nightIncome[activeFaction - 1])) : ((int)((float)(num4 * 100) * dayIncome[activeFaction - 1])));
			}
			int num5 = (int)((float)DB.baseUnitPrices[num2].price * priceLists[activeFaction - 1].priceMod[num2]);
			int num6 = money[activeFaction - 1] + num3;
			if (num6 >= num5 && money[activeFaction - 1] < num5)
			{
				flag2 = true;
			}
		}
		// The "save up for a Steam Tank / Zeppelin" rule used to zero every priority
		// for the turn, so the AI banked its money indefinitely even when it could
		// already afford something. Only save when nothing affordable is available.
		if (flag2)
		{
			for (int j = 0; j < Extensions.get_length((Array)unitPrefabs); j++)
			{
				int affordable = (int)((float)DB.baseUnitPrices[j].price * priceLists[activeFaction - 1].priceMod[j]);
				if (affordable <= money[activeFaction - 1] && priceLists[activeFaction - 1].priority[j] > 0)
				{
					flag2 = false;
					break;
				}
			}
		}
		for (int j = 0; j < Extensions.get_length((Array)unitPrefabs); j++)
		{
			Unit unit = (Unit)unitPrefabs[j].GetComponent(typeof(Unit));
			int num5 = (int)((float)DB.baseUnitPrices[j].price * priceLists[activeFaction - 1].priceMod[j]);
			if (num5 > money[activeFaction - 1] || flag2)
			{
				priceLists[activeFaction - 1].priority[j] = -1000;
			}
		}
		num2 = -1;
		for (int i = 0; i < Extensions.get_length((Array)priceLists[activeFaction - 1].priority); i++)
		{
			if (priceLists[activeFaction - 1].priority[i] > 0)
			{
				if (num2 == -1)
				{
					num2 = i;
				}
				else if (priceLists[activeFaction - 1].priority[num2] < priceLists[activeFaction - 1].priority[i])
				{
					num2 = i;
				}
			}
		}
		if (num2 == -1)
		{
			// Every type scored zero or less. The per-unit "already have" deductions
			// (Gunslinger -1 per copy, Rifleman -3, ...) push the whole table negative
			// once the AI has a few of each, so the > 0 test above finds nothing and the
			// AI banks its money forever even though it can afford a unit and has a tile
			// to place it. Fall back to the cheapest affordable type that still has a
			// legal build tile (the -1000 entries are the ones already ruled out above).
			int cheapest = int.MaxValue;
			for (int i = 0; i < Extensions.get_length((Array)unitPrefabs); i++)
			{
				if (priceLists[activeFaction - 1].priority[i] <= -1000)
				{
					continue;
				}
				Unit fallbackUnit = (Unit)unitPrefabs[i].GetComponent(typeof(Unit));
				if (fallbackUnit.legend)
				{
					continue;
				}
				int cost = (int)((float)DB.baseUnitPrices[i].price * priceLists[activeFaction - 1].priceMod[i]);
				if (cost > money[activeFaction - 1])
				{
					continue;
				}
				if (cost < cheapest)
				{
					cheapest = cost;
					num2 = i;
				}
			}
		}
		if (num2 != -1)
		{
			tempGO = UnityEngine.Object.Instantiate(unitPrefabs[num2]);
			selectedUnit = (Unit)tempGO.GetComponent(typeof(Unit));
			selectedUnit.faction = activeFaction;
			selectedUnit.updateFactionArt();
			tempGO.transform.position = new Vector3(-10f, 0f, -10f);
			if (!editorMode)
			{
				selectedUnit.applyPerks((int)legends[selectedUnit.faction - 1], DB.allUpgradesActive);
			}
			bestStoredComparisonScore = -10000;
			Tile tile = null;
			int num7 = 0;
			for (int i = 0; i < Extensions.get_length((Array)buildPositions[num2].validTiles); i++)
			{
				if (buildPositions[num2].validTiles[i] != null)
				{
					if (tile == null)
					{
						tile = buildPositions[num2].validTiles[i];
						AIFindThreatsFromTile(tile);
					}
					else if (AIFindThreatsFromTile(buildPositions[num2].validTiles[i]))
					{
						tile = buildPositions[num2].validTiles[i];
					}
				}
			}
			cameraCenter(tile.myTransform.position);
			selectedUnit.myTile = tile;
			tile.unit = selectedUnit;
			if ((bool)tile.north && (bool)tile.north.building && tile.north.building.faction == activeFaction && tile.north.building.buildingType == selectedUnit.buildsAt)
			{
				tile.north.building.jiggle("pulse");
				selectedUnit.myTransform.position = tile.north.myTransform.position;
			}
			else if ((bool)tile.east && (bool)tile.east.building && tile.east.building.faction == activeFaction && tile.east.building.buildingType == selectedUnit.buildsAt)
			{
				tile.east.building.jiggle("pulse");
				selectedUnit.myTransform.position = tile.east.myTransform.position;
			}
			else if ((bool)tile.west && (bool)tile.west.building && tile.west.building.faction == activeFaction && tile.west.building.buildingType == selectedUnit.buildsAt)
			{
				tile.west.building.jiggle("pulse");
				selectedUnit.myTransform.position = tile.west.myTransform.position;
			}
			else if ((bool)tile.south && (bool)tile.south.building && tile.south.building.faction == activeFaction && tile.south.building.buildingType == selectedUnit.buildsAt)
			{
				tile.south.building.jiggle("pulse");
				selectedUnit.myTransform.position = tile.south.myTransform.position;
			}
			money[activeFaction - 1] = (int)((float)money[activeFaction - 1] - (float)DB.baseUnitPrices[(int)selectedUnit.unitType].price * priceLists[activeFaction - 1].priceMod[(int)selectedUnit.unitType]);
			finalizingPurchase = true;
			StartCoroutine_Auto(finalizeAIPurchase(selectedUnit, tile));
			UpdateMasterUnitArray();
		}
		else if (!turnEnding)
		{
			StartCoroutine_Auto(endTurn(true));
		}
	}

	public virtual void AISelectUnit()
	{
		selectedUnit = null;
		GameObject[] array = null;
		array = GameObject.FindGameObjectsWithTag("Unit");
		bool flag = true;
		while (flag)
		{
			for (int i = 0; i < Extensions.get_length((Array)array); i++)
			{
				Unit unit = (Unit)array[i].GetComponent(typeof(Unit));
				if ((bool)unit && unit.faction == activeFaction && !unit.turnDone && unit.AIPriority == currentAIPass)
				{
					selectedUnit = unit;
					flag = false;
					i = Extensions.get_length((Array)array);
				}
			}
			if (selectedUnit == null)
			{
				currentAIPass++;
			}
			if (currentAIPass >= 20)
			{
				flag = false;
				currentAIPass = 0;
			}
		}
		if ((bool)selectedUnit)
		{
			selectedTile = selectedUnit.myTile;
			selectedUnit.state = AIState.waiting;
		}
	}

	public virtual void standardAI()
	{
		if (selectedUnit.state == AIState.waiting)
		{
			bool flag = false;
			if (selectedUnit.health < selectedUnit.fleeThreshold)
			{
				AIDetermineReachableTiles(20, 1, false);
				AIFindMedic();
				if ((bool)bestTarget)
				{
					Vector2 attackRange = selectedUnit.attackRange;
					selectedUnit.attackRange = new Vector2(1f, 1f);
					AIFindBestAttackPosition(1, 0);
					selectedUnit.attackRange = attackRange;
					if ((bool)bestTile)
					{
						flag = true;
						generatePath(bestTile, selectedUnit);
						bestTile = selectedUnit.truncatePath();
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
				}
			}
			if (flag)
			{
				return;
			}
			AIDetermineReachableTiles(selectedUnit.movementRange, (int)selectedUnit.attackRange.y, true);
			AIFindBestTarget(false);
			if ((bool)bestTarget)
			{
				selectedUnit.defending = false;
				if (!selectedUnit.canMoveAndAct)
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(combat(selectedUnit, bestTarget, true));
					bestTarget = null;
					return;
				}
				AIFindBestAttackPosition((int)selectedUnit.attackRange.y, 3);
				if (bestTile == null)
				{
					MonoBehaviour.print("that bug showed up, bestTile was empty");
				}
				if ((bool)bestTile && bestTile != selectedUnit.myTile)
				{
					cameraCenter(bestTile.myTransform.position);
					generatePath(bestTile, selectedUnit);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(combat(selectedUnit, bestTarget, true));
					bestTarget = null;
				}
			}
			else
			{
				if (!(bestTarget == null))
				{
					return;
				}
				bestCapture = null;
				if (selectedUnit.canCapture)
				{
					if (!(selectedUnit.attackRange.y <= 1f))
					{
						AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
					}
					AIFindBestCapture();
				}
				if ((bool)bestCapture)
				{
					selectedUnit.defending = false;
					AIFindBestCapturePosition(1);
					if ((bool)bestTile && bestTile != selectedUnit.myTile)
					{
						cameraCenter(bestTile.myTransform.position);
						generatePath(bestTile, selectedUnit);
						selectedUnit.walkPath();
						selectedUnit.state = AIState.moving;
						selectedUnit.myTile.unit = null;
						selectedUnit.myTile = bestTile;
						bestTile.unit = selectedUnit;
					}
					else
					{
						selectedUnit.state = AIState.acting;
						StartCoroutine_Auto(capture(selectedUnit, bestCapture.building, true));
						bestCapture = null;
					}
				}
				else
				{
					if (!(bestCapture == null))
					{
						return;
					}
					if (!selectedUnit.defending)
					{
						AIDetermineReachableTiles(40, (int)selectedUnit.attackRange.y, false);
						AIFindClosestAnything();
						if (bestCapture == null && bestTarget == null)
						{
							considerOccupiedSlots = true;
							AIDetermineReachableTiles(40, (int)selectedUnit.attackRange.y, false);
							AIFindClosestAnything();
							considerOccupiedSlots = false;
						}
					}
					if (!selectedUnit.defending && (bool)bestCapture && selectedUnit.canCapture)
					{
						AIFindBestCapturePosition(1);
						if ((bool)bestTile)
						{
							generatePath(bestTile, selectedUnit);
							bestTile = selectedUnit.truncatePath();
						}
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
					else if (!selectedUnit.defending && (bool)bestTarget)
					{
						AIFindBestAttackPosition((int)selectedUnit.attackRange.y, 3);
						if ((bool)bestTile)
						{
							generatePath(bestTile, selectedUnit);
							bestTile = selectedUnit.truncatePath();
						}
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
					else
					{
						selectedUnit.turnDone = true;
						StartCoroutine_Auto(selectedUnit.freeze(0f));
						selectedUnit = null;
						if (!(nextUnitDelay >= 0.1f))
						{
							nextUnitDelay = 0.1f;
						}
					}
				}
			}
		}
		else
		{
			if (selectedUnit.state != AIState.moving || selectedUnit.walkingPath)
			{
				return;
			}
			if ((bool)bestTarget)
			{
				selectedUnit.state = AIState.acting;
				StartCoroutine_Auto(combat(selectedUnit, bestTarget, true));
				bestTarget = null;
				return;
			}
			if ((bool)bestCapture)
			{
				selectedUnit.state = AIState.acting;
				StartCoroutine_Auto(capture(selectedUnit, bestCapture.building, true));
				bestCapture = null;
				return;
			}
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			selectedUnit = null;
			if (!(nextUnitDelay >= 0.1f))
			{
				nextUnitDelay = 0.1f;
			}
		}
	}

	public virtual void doctorAI()
	{
		if (selectedUnit.state == AIState.waiting)
		{
			AIDetermineReachableTiles(selectedUnit.movementRange, (int)selectedUnit.attackRange.y, true);
			AIFindBestHealTarget(true);
			if ((bool)bestTarget)
			{
				selectedUnit.defending = false;
				selectedUnit.calculateHealing(bestTarget);
				if (!selectedUnit.canMoveAndAct)
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(heal(selectedUnit, bestTarget, true));
					bestTarget = null;
					return;
				}
				AIFindBestAttackPosition(1, 3);
				if (bestTile == null)
				{
					MonoBehaviour.print("that bug showed up, bestTile was empty");
				}
				if ((bool)bestTile && bestTile != selectedUnit.myTile)
				{
					cameraCenter(bestTile.myTransform.position);
					generatePath(bestTile, selectedUnit);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(heal(selectedUnit, bestTarget, true));
					bestTarget = null;
				}
			}
			else
			{
				if (!(bestTarget == null))
				{
					return;
				}
				if (!selectedUnit.defending)
				{
					AIDetermineReachableTiles(40, 1, false);
					AIFindBestTarget(true);
					if ((bool)bestTarget)
					{
						bool flag = false;
						AIFindBestAttackPosition(1, 3);
						if ((bool)bestTile)
						{
							if (bestTile.moveCost > 8)
							{
								generatePath(bestTile, selectedUnit);
								bestTile = selectedUnit.truncatePath();
								if ((bool)bestTile)
								{
									cameraCenter(bestTile.myTransform.position);
									selectedUnit.walkPath();
									selectedUnit.state = AIState.moving;
									selectedUnit.myTile.unit = null;
									selectedUnit.myTile = bestTile;
									bestTile.unit = selectedUnit;
								}
								else
								{
									selectedUnit.turnDone = true;
									StartCoroutine_Auto(selectedUnit.freeze(0f));
									selectedUnit = null;
									if (!(nextUnitDelay >= 0.1f))
									{
										nextUnitDelay = 0.1f;
									}
								}
								bestTarget = null;
								bestCapture = null;
							}
							else
							{
								flag = true;
							}
						}
						if (!flag)
						{
							return;
						}
						selectedUnit.attackRange.y = 5f;
						AIFindBestAttackPosition(5, 3);
						selectedUnit.attackRange.y = 1f;
						if ((bool)bestTile)
						{
							generatePath(bestTile, selectedUnit);
							bestTile = selectedUnit.truncatePath();
						}
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
					else
					{
						selectedUnit.turnDone = true;
						StartCoroutine_Auto(selectedUnit.freeze(0f));
						selectedUnit = null;
						if (!(nextUnitDelay >= 0.1f))
						{
							nextUnitDelay = 0.1f;
						}
					}
				}
				else
				{
					selectedUnit.turnDone = true;
					StartCoroutine_Auto(selectedUnit.freeze(0f));
					selectedUnit = null;
					if (!(nextUnitDelay >= 0.1f))
					{
						nextUnitDelay = 0.1f;
					}
				}
			}
		}
		else
		{
			if (selectedUnit.state != AIState.moving || selectedUnit.walkingPath)
			{
				return;
			}
			if ((bool)bestTarget)
			{
				selectedUnit.state = AIState.acting;
				StartCoroutine_Auto(heal(selectedUnit, bestTarget, true));
				bestTarget = null;
				return;
			}
			if ((bool)bestCapture)
			{
				selectedUnit.state = AIState.acting;
				StartCoroutine_Auto(capture(selectedUnit, bestCapture.building, true));
				bestCapture = null;
				return;
			}
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			selectedUnit = null;
			if (!(nextUnitDelay >= 0.1f))
			{
				nextUnitDelay = 0.1f;
			}
		}
	}

	public virtual void snakeOilAI()
	{
		if (selectedUnit.state == AIState.waiting)
		{
			AIDetermineReachableTiles(40, (int)selectedUnit.attackRange.y, false);
			selectedUnit.canCapture = true;
			AIFindClosestAnything();
			selectedUnit.canCapture = false;
			bestTile = null;
			if ((bool)bestCapture)
			{
				AIFindBestCapturePosition(1);
			}
			else if ((bool)bestTarget)
			{
				AIFindBestAttackPosition(1, 3);
			}
			bool flag = true;
			if ((bool)bestTile && bestTile.moveCost > 6)
			{
				flag = false;
				generatePath(bestTile, selectedUnit);
				bestTile = selectedUnit.truncatePath();
				if ((bool)bestTile)
				{
					cameraCenter(bestTile.myTransform.position);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.turnDone = true;
					StartCoroutine_Auto(selectedUnit.freeze(0f));
					selectedUnit = null;
					if (!(nextUnitDelay >= 0.1f))
					{
						nextUnitDelay = 0.1f;
					}
				}
				bestTarget = null;
				bestCapture = null;
			}
			if (!flag)
			{
				return;
			}
			AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
			AIFindBestBuffTarget();
			if ((bool)bestTarget)
			{
				if (!selectedUnit.canMoveAndAct)
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(buff(selectedUnit, bestTarget, true));
					bestTarget = null;
					return;
				}
				AIFindBestAttackPosition(1, 3);
				if (bestTile == null)
				{
					MonoBehaviour.print("that bug showed up, bestTile was empty");
				}
				if ((bool)bestTile && bestTile != selectedUnit.myTile)
				{
					cameraCenter(bestTile.myTransform.position);
					generatePath(bestTile, selectedUnit);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(buff(selectedUnit, bestTarget, true));
					bestTarget = null;
				}
			}
			else
			{
				if (!(bestTarget == null))
				{
					return;
				}
				bestCapture = null;
				if (!(bestCapture == null))
				{
					return;
				}
				AIDetermineReachableTiles(40, 1, false);
				AIFindBestBuffTarget();
				if ((bool)bestTarget)
				{
					AIFindBestAttackPosition(1, 3);
					if ((bool)bestTile)
					{
						generatePath(bestTile, selectedUnit);
						bestTile = selectedUnit.truncatePath();
					}
					if ((bool)bestTile)
					{
						cameraCenter(bestTile.myTransform.position);
						selectedUnit.walkPath();
						selectedUnit.state = AIState.moving;
						selectedUnit.myTile.unit = null;
						selectedUnit.myTile = bestTile;
						bestTile.unit = selectedUnit;
					}
					else
					{
						selectedUnit.turnDone = true;
						StartCoroutine_Auto(selectedUnit.freeze(0f));
						selectedUnit = null;
						if (!(nextUnitDelay >= 0.1f))
						{
							nextUnitDelay = 0.1f;
						}
					}
					bestTarget = null;
					bestCapture = null;
				}
				else
				{
					selectedUnit.turnDone = true;
					StartCoroutine_Auto(selectedUnit.freeze(0f));
					selectedUnit = null;
					if (!(nextUnitDelay >= 0.1f))
					{
						nextUnitDelay = 0.1f;
					}
				}
			}
		}
		else
		{
			if (selectedUnit.state != AIState.moving || selectedUnit.walkingPath)
			{
				return;
			}
			if ((bool)bestTarget)
			{
				selectedUnit.state = AIState.acting;
				StartCoroutine_Auto(buff(selectedUnit, bestTarget, true));
				bestTarget = null;
				return;
			}
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			selectedUnit = null;
			if (!(nextUnitDelay >= 0.1f))
			{
				nextUnitDelay = 0.1f;
			}
		}
	}

	public virtual void wagonAI()
	{
		if (selectedUnit.state == AIState.waiting)
		{
			selectedUnit.attackRange = new Vector2(1f, 1f);
			AIDetermineReachableTiles(40, 1, false);
			AIFindBestTarget(true);
			selectedUnit.attackRange = new Vector2(0f, 0f);
			if ((bool)bestTarget)
			{
				bool flag = false;
				selectedUnit.attackRange = new Vector2(1f, 1f);
				AIFindBestAttackPosition(1, 3);
				selectedUnit.attackRange = new Vector2(0f, 0f);
				if ((bool)bestTile)
				{
					if (bestTile.moveCost > 8)
					{
						generatePath(bestTile, selectedUnit);
						bestTile = selectedUnit.truncatePath();
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
					else
					{
						flag = true;
					}
				}
				if (!flag)
				{
					return;
				}
				selectedUnit.attackRange.y = 5f;
				AIFindBestAttackPosition(5, 3);
				selectedUnit.attackRange.y = 1f;
				if ((bool)bestTile)
				{
					generatePath(bestTile, selectedUnit);
					bestTile = selectedUnit.truncatePath();
				}
				if ((bool)bestTile)
				{
					cameraCenter(bestTile.myTransform.position);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.turnDone = true;
					StartCoroutine_Auto(selectedUnit.freeze(0f));
					selectedUnit = null;
					if (!(nextUnitDelay >= 0.1f))
					{
						nextUnitDelay = 0.1f;
					}
				}
				bestTarget = null;
				bestCapture = null;
			}
			else
			{
				selectedUnit.turnDone = true;
				StartCoroutine_Auto(selectedUnit.freeze(0f));
				selectedUnit = null;
				if (!(nextUnitDelay >= 0.1f))
				{
					nextUnitDelay = 0.1f;
				}
			}
		}
		else if (selectedUnit.state == AIState.moving && !selectedUnit.walkingPath)
		{
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			selectedUnit = null;
			if (!(nextUnitDelay >= 0.1f))
			{
				nextUnitDelay = 0.1f;
			}
		}
	}

	public virtual void engineerAI()
	{
		if (selectedUnit.state == AIState.waiting)
		{
			bool flag = false;
			if (selectedUnit.health < selectedUnit.fleeThreshold)
			{
				AIDetermineReachableTiles(20, 1, false);
				AIFindMedic();
				if ((bool)bestTarget)
				{
					flag = true;
					AIFindBestAttackPosition(1, 3);
					if ((bool)bestTile)
					{
						generatePath(bestTile, selectedUnit);
						bestTile = selectedUnit.truncatePath();
					}
					if ((bool)bestTile)
					{
						cameraCenter(bestTile.myTransform.position);
						selectedUnit.walkPath();
						selectedUnit.state = AIState.moving;
						selectedUnit.myTile.unit = null;
						selectedUnit.myTile = bestTile;
						bestTile.unit = selectedUnit;
					}
					else
					{
						selectedUnit.turnDone = true;
						StartCoroutine_Auto(selectedUnit.freeze(0f));
						selectedUnit = null;
						if (!(nextUnitDelay >= 0.1f))
						{
							nextUnitDelay = 0.1f;
						}
					}
					bestTarget = null;
					bestCapture = null;
				}
			}
			if (flag)
			{
				return;
			}
			bool flag2 = false;
			AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
			AIFindBestHealTarget(true);
			if ((bool)bestTarget)
			{
				flag2 = true;
				selectedUnit.calculateHealing(bestTarget);
				AIFindBestAttackPosition(1, 3);
				if (bestTile == null)
				{
					MonoBehaviour.print("that bug showed up, bestTile was empty");
				}
				if ((bool)bestTile && bestTile != selectedUnit.myTile)
				{
					cameraCenter(bestTile.myTransform.position);
					generatePath(bestTile, selectedUnit);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(heal(selectedUnit, bestTarget, true));
					bestTarget = null;
				}
			}
			if (flag || flag2)
			{
				return;
			}
			AIDetermineReachableTiles(selectedUnit.movementRange, (int)selectedUnit.attackRange.y, true);
			AIFindBestTarget(false);
			if ((bool)bestTarget)
			{
				selectedUnit.defending = false;
				if (!selectedUnit.canMoveAndAct)
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(combat(selectedUnit, bestTarget, true));
					bestTarget = null;
					return;
				}
				AIFindBestAttackPosition((int)selectedUnit.attackRange.y, 3);
				if (bestTile == null)
				{
					MonoBehaviour.print("that bug showed up, bestTile was empty");
				}
				if ((bool)bestTile && bestTile != selectedUnit.myTile)
				{
					cameraCenter(bestTile.myTransform.position);
					generatePath(bestTile, selectedUnit);
					selectedUnit.walkPath();
					selectedUnit.state = AIState.moving;
					selectedUnit.myTile.unit = null;
					selectedUnit.myTile = bestTile;
					bestTile.unit = selectedUnit;
				}
				else
				{
					selectedUnit.state = AIState.acting;
					StartCoroutine_Auto(combat(selectedUnit, bestTarget, true));
					bestTarget = null;
				}
			}
			else
			{
				if (!(bestTarget == null))
				{
					return;
				}
				bestCapture = null;
				if (selectedUnit.canCapture)
				{
					if (!(selectedUnit.attackRange.y <= 1f))
					{
						AIDetermineReachableTiles(selectedUnit.movementRange, 1, true);
					}
					AIFindBestCapture();
				}
				if ((bool)bestCapture)
				{
					selectedUnit.defending = false;
					AIFindBestCapturePosition(1);
					if ((bool)bestTile && bestTile != selectedUnit.myTile)
					{
						cameraCenter(bestTile.myTransform.position);
						generatePath(bestTile, selectedUnit);
						selectedUnit.walkPath();
						selectedUnit.state = AIState.moving;
						selectedUnit.myTile.unit = null;
						selectedUnit.myTile = bestTile;
						bestTile.unit = selectedUnit;
					}
					else
					{
						selectedUnit.state = AIState.acting;
						StartCoroutine_Auto(capture(selectedUnit, bestCapture.building, true));
						bestCapture = null;
					}
				}
				else
				{
					if (!(bestCapture == null))
					{
						return;
					}
					if (!selectedUnit.defending)
					{
						AIDetermineReachableTiles(40, (int)selectedUnit.attackRange.y, false);
						AIFindClosestAnything();
					}
					if (!selectedUnit.defending && (bool)bestCapture && selectedUnit.canCapture)
					{
						AIFindBestCapturePosition(1);
						if ((bool)bestTile)
						{
							generatePath(bestTile, selectedUnit);
							bestTile = selectedUnit.truncatePath();
						}
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
					else if (!selectedUnit.defending && (bool)bestTarget)
					{
						AIFindBestAttackPosition((int)selectedUnit.attackRange.y, 3);
						if ((bool)bestTile)
						{
							generatePath(bestTile, selectedUnit);
							bestTile = selectedUnit.truncatePath();
						}
						if ((bool)bestTile)
						{
							cameraCenter(bestTile.myTransform.position);
							selectedUnit.walkPath();
							selectedUnit.state = AIState.moving;
							selectedUnit.myTile.unit = null;
							selectedUnit.myTile = bestTile;
							bestTile.unit = selectedUnit;
						}
						else
						{
							selectedUnit.turnDone = true;
							StartCoroutine_Auto(selectedUnit.freeze(0f));
							selectedUnit = null;
							if (!(nextUnitDelay >= 0.1f))
							{
								nextUnitDelay = 0.1f;
							}
						}
						bestTarget = null;
						bestCapture = null;
					}
					else
					{
						selectedUnit.turnDone = true;
						StartCoroutine_Auto(selectedUnit.freeze(0f));
						selectedUnit = null;
						if (!(nextUnitDelay >= 0.1f))
						{
							nextUnitDelay = 0.1f;
						}
					}
				}
			}
		}
		else
		{
			if (selectedUnit.state != AIState.moving || selectedUnit.walkingPath)
			{
				return;
			}
			if ((bool)bestTarget)
			{
				selectedUnit.state = AIState.acting;
				if (isAlly(bestTarget.faction, activeFaction))
				{
					StartCoroutine_Auto(heal(selectedUnit, bestTarget, true));
				}
				else
				{
					StartCoroutine_Auto(combat(selectedUnit, bestTarget, true));
				}
				bestTarget = null;
				return;
			}
			if ((bool)bestCapture)
			{
				selectedUnit.state = AIState.acting;
				StartCoroutine_Auto(capture(selectedUnit, bestCapture.building, true));
				bestCapture = null;
				return;
			}
			selectedUnit.turnDone = true;
			StartCoroutine_Auto(selectedUnit.freeze(0f));
			selectedUnit = null;
			if (!(nextUnitDelay >= 0.1f))
			{
				nextUnitDelay = 0.1f;
			}
		}
	}

	public virtual void radiateReachability(Tile whichTile, int iterations)
	{
		clearPureDistance();
		for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
		{
			tilesToTest[i] = null;
			tilesToTestNext[i] = null;
		}
		whichTile.pureDistance = 0;
		pushTileToList(whichTile.north);
		pushTileToList(whichTile.south);
		pushTileToList(whichTile.east);
		pushTileToList(whichTile.west);
		if ((((bool)whichTile.north && (bool)whichTile.north.unit) || ((bool)whichTile.north && (bool)whichTile.north.building)) && (whichTile.north.longDistanceRange == -1 || whichTile.north.longDistanceRange > whichTile.moveCost + 1))
		{
			whichTile.north.longDistanceRange = whichTile.moveCost + 1;
		}
		if ((((bool)whichTile.east && (bool)whichTile.east.unit) || ((bool)whichTile.east && (bool)whichTile.east.building)) && (whichTile.east.longDistanceRange == -1 || whichTile.east.longDistanceRange > whichTile.moveCost + 1))
		{
			whichTile.east.longDistanceRange = whichTile.moveCost + 1;
		}
		if ((((bool)whichTile.west && (bool)whichTile.west.unit) || ((bool)whichTile.west && (bool)whichTile.west.building)) && (whichTile.west.longDistanceRange == -1 || whichTile.west.longDistanceRange > whichTile.moveCost + 1))
		{
			whichTile.west.longDistanceRange = whichTile.moveCost + 1;
		}
		if ((((bool)whichTile.south && (bool)whichTile.south.unit) || ((bool)whichTile.south && (bool)whichTile.south.building)) && (whichTile.south.longDistanceRange == -1 || whichTile.south.longDistanceRange > whichTile.moveCost + 1))
		{
			whichTile.south.longDistanceRange = whichTile.moveCost + 1;
		}
		while (iterations > 0)
		{
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				if (tilesToTest[i] != null)
				{
					int num = 99;
					if ((bool)tilesToTest[i].south && tilesToTest[i].south.pureDistance < num && tilesToTest[i].south.pureDistance >= 0)
					{
						num = tilesToTest[i].south.pureDistance;
					}
					if ((bool)tilesToTest[i].west && tilesToTest[i].west.pureDistance < num && tilesToTest[i].west.pureDistance >= 0)
					{
						num = tilesToTest[i].west.pureDistance;
					}
					if ((bool)tilesToTest[i].east && tilesToTest[i].east.pureDistance < num && tilesToTest[i].east.pureDistance >= 0)
					{
						num = tilesToTest[i].east.pureDistance;
					}
					if ((bool)tilesToTest[i].north && tilesToTest[i].north.pureDistance < num && tilesToTest[i].north.pureDistance >= 0)
					{
						num = tilesToTest[i].north.pureDistance;
					}
					int num2 = num + 1;
					if (tilesToTest[i].pureDistance == -1 || tilesToTest[i].pureDistance > num2)
					{
						tilesToTest[i].pureDistance = num2;
						if (!((float)tilesToTest[i].pureDistance < selectedUnit.attackRange.x) && !((float)tilesToTest[i].pureDistance > selectedUnit.attackRange.y))
						{
							tilesToTest[i].reachable = true;
							if (((bool)tilesToTest[i].unit || (bool)tilesToTest[i].building) && (tilesToTest[i].longDistanceRange == -1 || tilesToTest[i].longDistanceRange > whichTile.moveCost + tilesToTest[i].pureDistance))
							{
								tilesToTest[i].longDistanceRange = whichTile.moveCost + tilesToTest[i].pureDistance;
							}
						}
					}
					if ((bool)tilesToTest[i].north)
					{
						pushTileToNextList(tilesToTest[i].north);
					}
					if ((bool)tilesToTest[i].west)
					{
						pushTileToNextList(tilesToTest[i].west);
					}
					if ((bool)tilesToTest[i].south)
					{
						pushTileToNextList(tilesToTest[i].south);
					}
					if ((bool)tilesToTest[i].east)
					{
						pushTileToNextList(tilesToTest[i].east);
					}
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTest);
				}
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTest); i++)
			{
				tilesToTest[i] = null;
			}
			for (int i = 0; i < Extensions.get_length((Array)tilesToTestNext); i++)
			{
				if (tilesToTestNext[i] != null)
				{
					pushTileToList(tilesToTestNext[i]);
					tilesToTestNext[i] = null;
				}
				else
				{
					i = Extensions.get_length((Array)tilesToTestNext);
				}
			}
			iterations--;
		}
	}

	public virtual float comparisonMachine(Unit victim, bool considerRange)
	{
		float num = 0f;
		selectedUnit.calculateDamage(victim, false);
		num = (selectedUnit.minPotential + selectedUnit.maxPotential) / 2;
		if (!(num < (float)victim.health))
		{
			num -= num - (float)victim.health;
		}
		num *= selectedUnit.attackValues[(int)victim.unitType].AI_weight;
		if (selectedUnit.minPotential >= victim.health)
		{
			num += (float)(selectedUnit.attackValues[(int)victim.unitType].AI_killincentive + 25);
		}
		if (considerRange)
		{
			num -= (float)(victim.myTile.longDistanceRange * 25);
		}
		return num;
	}

	public virtual void AIFindBestHealTarget(bool ignoreFullHealth)
	{
		bestTarget = null;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (!grid.row[i].column[j] || !grid.row[i].column[j].reachable || !grid.row[i].column[j].unit || !isAlly(grid.row[i].column[j].unit.faction, activeFaction) || !validAssistTarget(selectedUnit, grid.row[i].column[j].unit) || !(grid.row[i].column[j].unit != selectedUnit) || (ignoreFullHealth && grid.row[i].column[j].unit.health == 100))
				{
					continue;
				}
				if (bestTarget == null)
				{
					bestTarget = grid.row[i].column[j].unit;
					num = (int)healingComparisonMachine(grid.row[i].column[j].unit, false);
					continue;
				}
				float num3 = healingComparisonMachine(grid.row[i].column[j].unit, false);
				if (!(num3 <= (float)num))
				{
					num = (int)num3;
					bestTarget = grid.row[i].column[j].unit;
				}
			}
		}
	}

	public virtual float healingComparisonMachine(Unit victim, bool considerRange)
	{
		float num = 0f;
		num = 100 - selectedUnit.health;
		if (considerRange)
		{
			num -= (float)(victim.myTile.longDistanceRange * 25);
		}
		return num;
	}

	public virtual void AIFindMedic()
	{
		bestTarget = null;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (((bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && isAlly(grid.row[i].column[j].unit.faction, activeFaction) && validAssistTarget(grid.row[i].column[j].unit, selectedUnit) && grid.row[i].column[j].unit != selectedUnit && grid.row[i].column[j].unit.unitType != UnitType.snakeoil && !grid.row[i].column[j].unit.defending) || ((bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && isAlly(grid.row[i].column[j].unit.faction, activeFaction) && selectedUnit.isHuman && grid.row[i].column[j].unit.unitType == UnitType.wagon && !grid.row[i].column[j].unit.defending))
				{
					if (bestTarget == null)
					{
						bestTarget = grid.row[i].column[j].unit;
					}
					else if ((grid.row[i].column[j].unit.unitType == UnitType.wagon && bestTarget.unitType != UnitType.wagon) || (grid.row[i].column[j].unit.unitType != UnitType.wagon && bestTarget.unitType != UnitType.wagon && grid.row[i].column[j].unit.health > bestTarget.health))
					{
						bestTarget = grid.row[i].column[j].unit;
					}
				}
			}
		}
	}

	public virtual void AIFindBestBuffTarget()
	{
		bestTarget = null;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && isAlly(grid.row[i].column[j].unit.faction, activeFaction) && validAssistTarget(selectedUnit, grid.row[i].column[j].unit) && grid.row[i].column[j].unit != selectedUnit)
				{
					if (bestTarget == null)
					{
						bestTarget = grid.row[i].column[j].unit;
					}
					else if (bestTarget.snakeOilTurns > grid.row[i].column[j].unit.snakeOilTurns)
					{
						bestTarget = grid.row[i].column[j].unit;
					}
					else if (bestTarget.snakeOilPriority < grid.row[i].column[j].unit.snakeOilPriority && grid.row[i].column[j].unit.snakeOilTurns <= bestTarget.snakeOilTurns)
					{
						bestTarget = grid.row[i].column[j].unit;
					}
				}
			}
		}
	}

	public virtual void AIFindBestCapture()
	{
		bestCapture = null;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if (!grid.row[i].column[j] || !grid.row[i].column[j].reachable || !grid.row[i].column[j].building || isAlly(grid.row[i].column[j].building.faction, activeFaction))
				{
					continue;
				}
				if (bestCapture == null)
				{
					bestCapture = grid.row[i].column[j];
					num = (int)comparisonMachineCapture(grid.row[i].column[j], false);
					continue;
				}
				float num3 = comparisonMachineCapture(grid.row[i].column[j], false);
				if (!(num3 <= (float)num))
				{
					num = (int)num3;
					bestCapture = grid.row[i].column[j];
				}
			}
		}
	}

	public virtual float comparisonMachineCapture(Tile victimTile, bool considerRange)
	{
		Building building = victimTile.building;
		float num = 0f;
		selectedUnit.calculateCaptureDamage(building);
		num += (float)(100 - building.health);
		if (!(num < (float)building.health))
		{
			num += 300f;
		}
		if (building.buildingType == BuildingType.settlement)
		{
			num -= 150f;
		}
		if (considerRange)
		{
			num -= (float)(victimTile.longDistanceRange * 25);
		}
		return num;
	}

	public virtual void AIFindClosestAnything()
	{
		bestTarget = null;
		bestCapture = null;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j] && grid.row[i].column[j].reachable && (bool)grid.row[i].column[j].unit && !isAlly(grid.row[i].column[j].unit.faction, activeFaction) && validTarget(selectedUnit, grid.row[i].column[j].unit))
				{
					if (bestTarget == null && bestCapture == null)
					{
						bestTarget = grid.row[i].column[j].unit;
						num = (storedComparisonScore = (int)comparisonMachine(grid.row[i].column[j].unit, true));
						continue;
					}
					float num3 = comparisonMachine(grid.row[i].column[j].unit, true);
					if (!(num3 <= (float)num))
					{
						num = (storedComparisonScore = (int)num3);
						bestTarget = grid.row[i].column[j].unit;
						bestCapture = null;
					}
				}
				else
				{
					if (!selectedUnit.canCapture || !grid.row[i].column[j] || !grid.row[i].column[j].reachable || !grid.row[i].column[j].building || isAlly(grid.row[i].column[j].building.faction, activeFaction))
					{
						continue;
					}
					if (bestCapture == null && bestTarget == null)
					{
						bestCapture = grid.row[i].column[j];
						num = (storedComparisonScore = (int)comparisonMachineCapture(grid.row[i].column[j], true));
						continue;
					}
					float num3 = comparisonMachineCapture(grid.row[i].column[j], true);
					if (!(num3 <= (float)num))
					{
						num = (storedComparisonScore = (int)num3);
						bestCapture = grid.row[i].column[j];
						bestTarget = null;
					}
				}
			}
		}
	}

	public virtual void showAIDebugInfo()
	{
		MonoBehaviour.print("Displaying tile info");
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					grid.row[i].column[j].showDebugInfo();
				}
			}
		}
	}

	public virtual void markBestTarget()
	{
		MonoBehaviour.print("Marking highest priority target");
		if ((bool)bestTarget)
		{
			targetMarker.position = bestTarget.myTransform.position;
		}
		else if ((bool)bestCapture)
		{
			targetMarker.position = bestCapture.myTransform.position;
		}
	}

	public virtual void markBestLocation()
	{
		MonoBehaviour.print("Marking best attack position");
		tileMarker.position = bestTile.myTransform.position;
	}

	public virtual IEnumerator finalizeAIPurchase(Unit theUnit, Tile tileToWalkTo)
	{
		return new _0024finalizeAIPurchase_00241678(theUnit, tileToWalkTo, this).GetEnumerator();
	}

	// Fallback placement search. The normal pass only looks at the four orthogonal
	// neighbours of a matching building, so once the AI's own units stand on those
	// tiles every candidate is null, the unit's priority is forced to -1000 and the
	// AI buys nothing while its money piles up. This scans the whole grid for a free
	// tile next to one of the AI's buildings (diagonals included), and if that finds
	// nothing, for any free tile next to any of its buildings.
	public virtual Tile AIFindFallbackBuildTile(UnitType whichUnit, BuildingType buildsAt)
	{
		Tile anyFree = null;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				Tile tile = grid.row[i].column[j];
				if (!(bool)tile || tile.building || tile.unit)
				{
					continue;
				}
				Tile[] neighbours = new Tile[8];
				neighbours[0] = tile.north;
				neighbours[1] = tile.south;
				neighbours[2] = tile.east;
				neighbours[3] = tile.west;
				neighbours[4] = (bool)tile.north ? tile.north.east : null;
				neighbours[5] = (bool)tile.north ? tile.north.west : null;
				neighbours[6] = (bool)tile.south ? tile.south.east : null;
				neighbours[7] = (bool)tile.south ? tile.south.west : null;
				for (int k = 0; k < 8; k++)
				{
					Tile n = neighbours[k];
					if (!(bool)n || !(bool)n.building || n.building.faction != activeFaction)
					{
						continue;
					}
					if (n.building.buildingType == buildsAt)
					{
						return tile;
					}
					if (anyFree == null)
					{
						anyFree = tile;
					}
				}
			}
		}
		return anyFree;
	}

	public virtual bool validStandingPosition(Tile theTile, Unit theUnit)
	{
		return (theUnit.movementCosts[(int)theTile.terrain] != 99 && !theTile.building && !theTile.unit) ? true : false;
	}

	public virtual void addBuildPosition(Tile theTile, UnitType unitType)
	{
		if ((int)unitType < 0 || (int)unitType >= Extensions.get_length((Array)buildPositions))
		{
			return;
		}
		for (int i = 0; i < Extensions.get_length((Array)buildPositions[(int)unitType].validTiles); i++)
		{
			if (buildPositions[(int)unitType].validTiles[i] == null)
			{
				buildPositions[(int)unitType].validTiles[i] = theTile;
				i = Extensions.get_length((Array)buildPositions[(int)unitType].validTiles);
			}
		}
	}

	public virtual bool AIFindThreatsFromTile(Tile whichTile)
	{
		selectedTile = whichTile;
		selectedUnit.myTile = whichTile;
		whichTile.unit = selectedUnit;
		bool canCapture = selectedUnit.canCapture;
		selectedUnit.canCapture = true;
		Vector2 attackRange = selectedUnit.attackRange;
		selectedUnit.attackRange = new Vector2(1f, 1f);
		AIDetermineReachableTiles(40, 1, false);
		AIFindClosestAnything();
		selectedUnit.canCapture = canCapture;
		selectedUnit.attackRange = attackRange;
		whichTile.unit = null;
		selectedUnit.myTile = null;
		selectedTile = null;
		int result;
		if (storedComparisonScore > bestStoredComparisonScore)
		{
			bestStoredComparisonScore = storedComparisonScore;
			result = 1;
		}
		else
		{
			result = 0;
		}
		return (byte)result != 0;
	}

	public virtual void forceCinematic(int whichOne)
	{
		cinematicMode = true;
		currentCinematicStep = 0;
		activeCinematic = whichOne;
		executeCinematicStep();
	}

	public virtual void checkForDefeat(int whichFaction)
	{
		bool flag = true;
		for (int i = 0; i < Extensions.get_length((Array)masterUnitArray); i++)
		{
			if ((bool)masterUnitArray[i] && masterUnitArray[i].faction == whichFaction && masterUnitArray[i].health > 0)
			{
				flag = false;
			}
		}
		if (flag)
		{
			players[whichFaction - 1] = PlayerStatus.defeated;
		}
	}

	public virtual void stopAllMovementSounds()
	{
		for (int i = 0; i < Extensions.get_length((Array)movementSound); i++)
		{
			movementSound[i].volume = 0f;
			movementSound[i].Stop();
		}
	}

        // ------------------------------------------------------------------
        // Online multiplayer (host-authoritative). See Assets/Scripts/Multiplayer.
        // ------------------------------------------------------------------

        /// <summary>
        /// Empty coroutine used when an online command is handed to the host and
        /// the local call must do nothing. Returning this keeps the surrounding
        /// method a plain method (not a C# iterator), so the generated
        /// state-machine enumerator can still be returned from it.
        /// </summary>
        private static IEnumerator NetNoOp()
        {
                yield break;
        }

        /// <summary>
        /// True when the local player may act right now. In single-player and
        /// hotseat (NetSession.Active == false) this is always true, so the
        /// original code paths are unchanged.
        /// </summary>
        public bool NetCanAct()
        {
                if (!NetSession.Active)
                {
                        return true;
                }
                if (NetGameSync.Replaying)
                {
                        return true;
                }
                NetGameSync sync = NetGameSync.Instance;
                if (sync == null)
                {
                        return false;
                }
                return sync.LocalOwns(activeFaction);
        }

        /// <summary>
        /// Replay a command that the host already validated and broadcast.
        /// Called on the host and on every client with the same arguments.
        /// </summary>
        public void NetPerformAction(int cmd, int a, int b, int c, int d)
        {
                switch ((NetGameSync.Cmd)cmd)
                {
                case NetGameSync.Cmd.Purchase:
                {
                        Unit preview = null;
                        if (unitPreviews != null && a >= 0 && a < unitPreviews.Length)
                        {
                                preview = unitPreviews[a];
                        }
                        if (preview != null)
                        {
                                considerPurchase(preview);
                                confirmPurchase();
                        }
                        break;
                }
                case NetGameSync.Cmd.Move:
                {
                        Tile t = NetTileAt(a, b);
                        if (t != null)
                        {
                                moveCommand(t);
                        }
                        break;
                }
                case NetGameSync.Cmd.Attack:
                {
                        Unit u = NetUnitAt(a, b);
                        if (u != null)
                        {
                                StartCoroutine_Auto(combat(selectedUnit, u, false));
                        }
                        break;
                }
                case NetGameSync.Cmd.Heal:
                {
                        Unit u = NetUnitAt(a, b);
                        if (u != null)
                        {
                                StartCoroutine_Auto(heal(selectedUnit, u, false));
                        }
                        break;
                }
                case NetGameSync.Cmd.Buff:
                {
                        Unit u = NetUnitAt(a, b);
                        if (u != null)
                        {
                                StartCoroutine_Auto(buff(selectedUnit, u, false));
                        }
                        break;
                }
                case NetGameSync.Cmd.Capture:
                {
                        Tile t = NetTileAt(a, b);
                        if (t != null && t.building != null)
                        {
                                StartCoroutine_Auto(capture(selectedUnit, t.building, false));
                        }
                        break;
                }
                case NetGameSync.Cmd.CliffAttack:
                {
                        Tile t = NetTileAt(a, b);
                        if (t != null)
                        {
                                StartCoroutine_Auto(destroyCliff(selectedUnit, t));
                        }
                        break;
                }
                case NetGameSync.Cmd.EndTurn:
                        StartCoroutine_Auto(endTurn(false));
                        break;
                case NetGameSync.Cmd.Surrender:
                        StartCoroutine_Auto(hitSurrender());
                        break;
                }
        }

        private Tile NetTileAt(int r, int c)
        {
                if (grid == null || grid.row == null || r < 0 || r >= grid.row.Length)
                {
                        return null;
                }
                Row row = grid.row[r];
                if (row == null || row.column == null || c < 0 || c >= row.column.Length)
                {
                        return null;
                }
                return row.column[c];
        }

        private Unit NetUnitAt(int r, int c)
        {
                Tile t = NetTileAt(r, c);
                return t == null ? null : t.unit;
        }

	public virtual void Main()
	{
	}
}
