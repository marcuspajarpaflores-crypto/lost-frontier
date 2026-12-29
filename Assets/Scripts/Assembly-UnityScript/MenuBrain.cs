using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityScript.Lang;

[Serializable]
public class MenuBrain : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024forceStoryMap_00241382 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024469_00241383;

			internal Vector3 _0024_0024470_00241384;

			internal int _0024_0024471_00241385;

			internal Vector3 _0024_0024472_00241386;

			internal MenuBrain _0024self__00241387;

			public _0024(MenuBrain self_)
			{
				_0024self__00241387 = self_;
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
				{
					_0024self__00241387.partialDim = true;
					_0024self__00241387.storyMode = true;
					_0024self__00241387.challengeMode = false;
					_0024self__00241387.generateValidLegendList();
					_0024self__00241387.selectedLegendSlot = _0024self__00241387.DB.lastStoryLegendSelected;
					if (_0024self__00241387.DB.firstClear && _0024self__00241387.DB.legends[(int)_0024self__00241387.DB.soloLegend].lastPlayedStoryMission < Extensions.get_length((Array)_0024self__00241387.DB.legends[(int)_0024self__00241387.DB.soloLegend].storyMissions) - 1)
					{
						_0024self__00241387.DB.legends[(int)_0024self__00241387.DB.soloLegend].lastPlayedStoryMission = _0024self__00241387.DB.legends[(int)_0024self__00241387.DB.soloLegend].lastPlayedStoryMission + 1;
						_0024self__00241387.DB.firstClear = false;
					}
					_0024self__00241387.showMissionSelect = true;
					int num = (_0024_0024469_00241383 = 0);
					Vector3 vector = (_0024_0024470_00241384 = _0024self__00241387.mapSelectMenuScaleRoot.localPosition);
					float num2 = (_0024_0024470_00241384.z = _0024_0024469_00241383);
					Vector3 vector2 = (_0024self__00241387.mapSelectMenuScaleRoot.localPosition = _0024_0024470_00241384);
					int num3 = (_0024_0024471_00241385 = 0);
					Vector3 vector4 = (_0024_0024472_00241386 = _0024self__00241387.mapDescriptionWindow.localPosition);
					float num4 = (_0024_0024472_00241386.x = _0024_0024471_00241385);
					Vector3 vector5 = (_0024self__00241387.mapDescriptionWindow.localPosition = _0024_0024472_00241386);
					_0024self__00241387.buildStoryModeMap((int)_0024self__00241387.validLegendList[_0024self__00241387.selectedLegendSlot]);
					YieldDefault(1);
					goto case 1;
				}
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241388;

		public _0024forceStoryMap_00241382(MenuBrain self_)
		{
			_0024self__00241388 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241388);
		}
	}

	[Serializable]
	internal sealed class _0024forceChallengeMap_00241389 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024473_00241390;

			internal Vector3 _0024_0024474_00241391;

			internal int _0024_0024475_00241392;

			internal Vector3 _0024_0024476_00241393;

			internal MenuBrain _0024self__00241394;

			public _0024(MenuBrain self_)
			{
				_0024self__00241394 = self_;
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
				{
					_0024self__00241394.partialDim = true;
					_0024self__00241394.storyMode = false;
					_0024self__00241394.challengeMode = true;
					_0024self__00241394.generateValidLegendList();
					_0024self__00241394.selectedLegendSlot = _0024self__00241394.DB.lastChallengeLegendSelected;
					if (_0024self__00241394.DB.firstClear && _0024self__00241394.DB.legends[(int)_0024self__00241394.DB.soloLegend].lastPlayedChallengeMission < Extensions.get_length((Array)_0024self__00241394.DB.legends[(int)_0024self__00241394.DB.soloLegend].challengeMissions) - 1)
					{
						_0024self__00241394.DB.legends[(int)_0024self__00241394.DB.soloLegend].lastPlayedChallengeMission = _0024self__00241394.DB.legends[(int)_0024self__00241394.DB.soloLegend].lastPlayedChallengeMission + 1;
						_0024self__00241394.DB.firstClear = false;
					}
					_0024self__00241394.showMissionSelect = true;
					int num = (_0024_0024473_00241390 = 0);
					Vector3 vector = (_0024_0024474_00241391 = _0024self__00241394.mapSelectMenuScaleRoot.localPosition);
					float num2 = (_0024_0024474_00241391.z = _0024_0024473_00241390);
					Vector3 vector2 = (_0024self__00241394.mapSelectMenuScaleRoot.localPosition = _0024_0024474_00241391);
					int num3 = (_0024_0024475_00241392 = 50);
					Vector3 vector4 = (_0024_0024476_00241393 = _0024self__00241394.mapDescriptionWindow.localPosition);
					float num4 = (_0024_0024476_00241393.x = _0024_0024475_00241392);
					Vector3 vector5 = (_0024self__00241394.mapDescriptionWindow.localPosition = _0024_0024476_00241393);
					_0024self__00241394.buildStoryModeMap((int)_0024self__00241394.validLegendList[_0024self__00241394.selectedLegendSlot]);
					YieldDefault(1);
					goto case 1;
				}
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241395;

		public _0024forceChallengeMap_00241389(MenuBrain self_)
		{
			_0024self__00241395 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241395);
		}
	}

	[Serializable]
	internal sealed class _0024endWarmup_00241396 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MenuBrain _0024self__00241397;

			public _0024(MenuBrain self_)
			{
				_0024self__00241397 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241397.lockInput = true;
					_0024self__00241397.warmupTimer = 10f;
					_0024self__00241397.showTapToContinue = false;
					_0024self__00241397.showLostFrontier = false;
					result = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241397.showMainMenu = true;
					_0024self__00241397.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241398;

		public _0024endWarmup_00241396(MenuBrain self_)
		{
			_0024self__00241398 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241398);
		}
	}

	[Serializable]
	internal sealed class _0024hitStoryMode_00241399 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MenuBrain _0024self__00241400;

			public _0024(MenuBrain self_)
			{
				_0024self__00241400 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241400.storyMode = true;
					_0024self__00241400.challengeMode = false;
					_0024self__00241400.legendMode = false;
					_0024self__00241400.lockInput = true;
					_0024self__00241400.soundPool.Play(0);
					_0024self__00241400.mainMenuButtons[0].press();
					if (PlayerPrefs.HasKey("SuspendStory"))
					{
						_0024self__00241400.DB.victoryCondition = VictoryCondition.soloMission;
						_0024self__00241400.DB.loadingSuspendedMap = true;
						_0024self__00241400.DB.suspendedMap = PlayerPrefs.GetString("SuspendStory");
						_0024self__00241400.DB.levelToLoad = 0;
						_0024self__00241400.wipe = true;
						_0024self__00241400.lockInput = true;
						_0024self__00241400.fadeMusic = true;
						result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					}
					else
					{
						result = (Yield(3, new WaitForSeconds(0.15f)) ? 1 : 0);
					}
					break;
				case 2:
					SceneManager.LoadScene("main");
					goto IL_01a4;
				case 3:
					_0024self__00241400.partialDim = true;
					_0024self__00241400.showMainMenu = false;
					result = (Yield(4, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 4:
					_0024self__00241400.generateValidLegendList();
					_0024self__00241400.selectedLegendSlot = _0024self__00241400.DB.lastStoryLegendSelected;
					_0024self__00241400.updateLegendSelect();
					_0024self__00241400.showLegendSelect = true;
					_0024self__00241400.lockInput = false;
					goto IL_01a4;
				case 1:
					{
						result = 0;
						break;
					}
					IL_01a4:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241401;

		public _0024hitStoryMode_00241399(MenuBrain self_)
		{
			_0024self__00241401 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241401);
		}
	}

	[Serializable]
	internal sealed class _0024hitChallengeMode_00241402 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MenuBrain _0024self__00241403;

			public _0024(MenuBrain self_)
			{
				_0024self__00241403 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241403.storyMode = false;
					_0024self__00241403.legendMode = false;
					_0024self__00241403.challengeMode = true;
					_0024self__00241403.lockInput = true;
					_0024self__00241403.soundPool.Play(0);
					_0024self__00241403.mainMenuButtons[1].press();
					if (PlayerPrefs.HasKey("SuspendChallenge"))
					{
						_0024self__00241403.DB.victoryCondition = VictoryCondition.soloMission;
						_0024self__00241403.DB.loadingSuspendedMap = true;
						_0024self__00241403.DB.suspendedMap = PlayerPrefs.GetString("SuspendChallenge");
						_0024self__00241403.DB.levelToLoad = 0;
						_0024self__00241403.wipe = true;
						_0024self__00241403.lockInput = true;
						_0024self__00241403.fadeMusic = true;
						result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					}
					else
					{
						result = (Yield(3, new WaitForSeconds(0.15f)) ? 1 : 0);
					}
					break;
				case 2:
					SceneManager.LoadScene("main");
					goto IL_01a4;
				case 3:
					_0024self__00241403.partialDim = true;
					_0024self__00241403.showMainMenu = false;
					result = (Yield(4, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 4:
					_0024self__00241403.generateValidLegendList();
					_0024self__00241403.selectedLegendSlot = _0024self__00241403.DB.lastChallengeLegendSelected;
					_0024self__00241403.updateLegendSelect();
					_0024self__00241403.showLegendSelect = true;
					_0024self__00241403.lockInput = false;
					goto IL_01a4;
				case 1:
					{
						result = 0;
						break;
					}
					IL_01a4:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241404;

		public _0024hitChallengeMode_00241402(MenuBrain self_)
		{
			_0024self__00241404 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241404);
		}
	}

	[Serializable]
	internal sealed class _0024hitLegends_00241405 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MenuBrain _0024self__00241406;

			public _0024(MenuBrain self_)
			{
				_0024self__00241406 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241406.legendMode = true;
					_0024self__00241406.storyMode = false;
					_0024self__00241406.challengeMode = false;
					_0024self__00241406.lockInput = true;
					_0024self__00241406.soundPool.Play(0);
					_0024self__00241406.mainMenuButtons[3].press();
					result = (Yield(2, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241406.partialDim = true;
					_0024self__00241406.showMainMenu = false;
					result = (Yield(3, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241406.generateValidLegendList();
					_0024self__00241406.selectedLegendSlot = _0024self__00241406.DB.lastChallengeLegendSelected;
					_0024self__00241406.updateLegendSelect();
					_0024self__00241406.showLegendSelect = true;
					_0024self__00241406.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241407;

		public _0024hitLegends_00241405(MenuBrain self_)
		{
			_0024self__00241407 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241407);
		}
	}

	[Serializable]
	internal sealed class _0024swipeRight_00241408 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241409;

			internal MenuBrain _0024self__00241410;

			public _0024(MenuBrain self_)
			{
				_0024self__00241410 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241410.lockInput = true;
					_0024self__00241410.swipingRight = true;
					result = (Yield(2, new WaitForSeconds(0.35f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241410.selectedLegendSlot--;
					if (_0024self__00241410.selectedLegendSlot < 0)
					{
						for (_0024i_00241409 = Extensions.get_length((Array)_0024self__00241410.validLegendList) - 1; _0024i_00241409 > 0; _0024i_00241409--)
						{
							if (_0024self__00241410.validLegendList[_0024i_00241409] != LegendEnum.empty)
							{
								_0024self__00241410.selectedLegendSlot = _0024i_00241409;
								_0024i_00241409 = 0;
							}
						}
					}
					_0024self__00241410.updateLegendSelect();
					_0024self__00241410.swipingRight = false;
					_0024self__00241410.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241411;

		public _0024swipeRight_00241408(MenuBrain self_)
		{
			_0024self__00241411 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241411);
		}
	}

	[Serializable]
	internal sealed class _0024swipeLeft_00241412 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MenuBrain _0024self__00241413;

			public _0024(MenuBrain self_)
			{
				_0024self__00241413 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241413.lockInput = true;
					_0024self__00241413.swipingLeft = true;
					result = (Yield(2, new WaitForSeconds(0.35f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241413.selectedLegendSlot++;
					if (_0024self__00241413.validLegendList[_0024self__00241413.selectedLegendSlot] == LegendEnum.empty)
					{
						_0024self__00241413.selectedLegendSlot = 0;
					}
					_0024self__00241413.updateLegendSelect();
					_0024self__00241413.swipingLeft = false;
					_0024self__00241413.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241414;

		public _0024swipeLeft_00241412(MenuBrain self_)
		{
			_0024self__00241414 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241414);
		}
	}

	[Serializable]
	internal sealed class _0024selectLegend_00241415 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024739_00241416;

			internal Vector3 _0024_0024740_00241417;

			internal int _0024_0024741_00241418;

			internal Vector3 _0024_0024742_00241419;

			internal float _0024_0024743_00241420;

			internal Vector3 _0024_0024744_00241421;

			internal int _0024_0024745_00241422;

			internal Vector3 _0024_0024746_00241423;

			internal int _0024_0024747_00241424;

			internal Vector3 _0024_0024748_00241425;

			internal int _0024_0024749_00241426;

			internal Vector3 _0024_0024750_00241427;

			internal float _0024_0024751_00241428;

			internal Vector3 _0024_0024752_00241429;

			internal int _0024_0024753_00241430;

			internal Vector3 _0024_0024754_00241431;

			internal int _0024_0024755_00241432;

			internal Vector3 _0024_0024756_00241433;

			internal int _0024_0024757_00241434;

			internal Vector3 _0024_0024758_00241435;

			internal int _0024_0024759_00241436;

			internal Vector3 _0024_0024760_00241437;

			internal float _0024_0024761_00241438;

			internal Vector3 _0024_0024762_00241439;

			internal int _0024_0024763_00241440;

			internal Vector3 _0024_0024764_00241441;

			internal float _0024_0024765_00241442;

			internal Vector3 _0024_0024766_00241443;

			internal MenuBrain _0024self__00241444;

			public _0024(MenuBrain self_)
			{
				_0024self__00241444 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
				{
					int num27 = (_0024_0024739_00241416 = -50);
					Vector3 vector40 = (_0024_0024740_00241417 = _0024self__00241444.boostButton.localPosition);
					float num28 = (_0024_0024740_00241417.y = _0024_0024739_00241416);
					Vector3 vector41 = (_0024self__00241444.boostButton.localPosition = _0024_0024740_00241417);
					_0024self__00241444.IAPbuttonState = 0;
					_0024self__00241444.lockInput = true;
					_0024self__00241444.soundPool.Play(2);
					_0024self__00241444.legendSelected = true;
					_0024self__00241444.legendSelectPortraitRenderers[2].material.color = new Color(1f, 1f, 1f, 1f);
					result = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				}
				case 2:
					_0024self__00241444.fadeMiddleLegend = true;
					result = (Yield(3, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 3:
					_0024self__00241444.showLegendSelect = false;
					if (_0024self__00241444.storyMode)
					{
						_0024self__00241444.legendSelectMenuScaleRoot.localScale = new Vector3(0f, 0f, 0f);
						int num = (_0024_0024741_00241418 = -15);
						Vector3 vector = (_0024_0024742_00241419 = _0024self__00241444.legendSelectMenuScaleRoot.localPosition);
						float num2 = (_0024_0024742_00241419.z = _0024_0024741_00241418);
						Vector3 vector2 = (_0024self__00241444.legendSelectMenuScaleRoot.localPosition = _0024_0024742_00241419);
						_0024self__00241444.DB.soloLegend = _0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot];
						_0024self__00241444.DB.lastStoryLegendSelected = _0024self__00241444.selectedLegendSlot;
						PlayerPrefs.SetInt("StoryLegend", _0024self__00241444.DB.lastStoryLegendSelected);
						PlayerPrefs.Save();
						_0024self__00241444.showMissionSelect = true;
						float num3 = (_0024_0024743_00241420 = 2.96f);
						Vector3 vector4 = (_0024_0024744_00241421 = _0024self__00241444.selectMissionText.localPosition);
						float num4 = (_0024_0024744_00241421.y = _0024_0024743_00241420);
						Vector3 vector5 = (_0024self__00241444.selectMissionText.localPosition = _0024_0024744_00241421);
						int num5 = (_0024_0024745_00241422 = 0);
						Vector3 vector7 = (_0024_0024746_00241423 = _0024self__00241444.mapDescriptionWindow.localPosition);
						float num6 = (_0024_0024746_00241423.x = _0024_0024745_00241422);
						Vector3 vector8 = (_0024self__00241444.mapDescriptionWindow.localPosition = _0024_0024746_00241423);
						int num7 = (_0024_0024747_00241424 = 0);
						Vector3 vector10 = (_0024_0024748_00241425 = _0024self__00241444.mapSelectMenuScaleRoot.localPosition);
						float num8 = (_0024_0024748_00241425.z = _0024_0024747_00241424);
						Vector3 vector11 = (_0024self__00241444.mapSelectMenuScaleRoot.localPosition = _0024_0024748_00241425);
						_0024self__00241444.buildStoryModeMap((int)_0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot]);
					}
					else if (_0024self__00241444.challengeMode)
					{
						_0024self__00241444.legendSelectMenuScaleRoot.localScale = new Vector3(0f, 0f, 0f);
						int num9 = (_0024_0024749_00241426 = -15);
						Vector3 vector13 = (_0024_0024750_00241427 = _0024self__00241444.legendSelectMenuScaleRoot.localPosition);
						float num10 = (_0024_0024750_00241427.z = _0024_0024749_00241426);
						Vector3 vector14 = (_0024self__00241444.legendSelectMenuScaleRoot.localPosition = _0024_0024750_00241427);
						_0024self__00241444.DB.soloLegend = _0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot];
						_0024self__00241444.DB.lastChallengeLegendSelected = _0024self__00241444.selectedLegendSlot;
						PlayerPrefs.SetInt("ChallengeLegend", _0024self__00241444.DB.lastChallengeLegendSelected);
						PlayerPrefs.Save();
						_0024self__00241444.showMissionSelect = true;
						float num11 = (_0024_0024751_00241428 = 2.96f);
						Vector3 vector16 = (_0024_0024752_00241429 = _0024self__00241444.selectMissionText.localPosition);
						float num12 = (_0024_0024752_00241429.y = _0024_0024751_00241428);
						Vector3 vector17 = (_0024self__00241444.selectMissionText.localPosition = _0024_0024752_00241429);
						int num13 = (_0024_0024753_00241430 = 50);
						Vector3 vector19 = (_0024_0024754_00241431 = _0024self__00241444.mapDescriptionWindow.localPosition);
						float num14 = (_0024_0024754_00241431.x = _0024_0024753_00241430);
						Vector3 vector20 = (_0024self__00241444.mapDescriptionWindow.localPosition = _0024_0024754_00241431);
						int num15 = (_0024_0024755_00241432 = 0);
						Vector3 vector22 = (_0024_0024756_00241433 = _0024self__00241444.mapSelectMenuScaleRoot.localPosition);
						float num16 = (_0024_0024756_00241433.z = _0024_0024755_00241432);
						Vector3 vector23 = (_0024self__00241444.mapSelectMenuScaleRoot.localPosition = _0024_0024756_00241433);
						_0024self__00241444.buildStoryModeMap((int)_0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot]);
					}
					else if (_0024self__00241444.legendMode)
					{
						int num17 = (_0024_0024757_00241434 = 0);
						Vector3 vector25 = (_0024_0024758_00241435 = _0024self__00241444.mapDescriptionWindow.localPosition);
						float num18 = (_0024_0024758_00241435.x = _0024_0024757_00241434);
						Vector3 vector26 = (_0024self__00241444.mapDescriptionWindow.localPosition = _0024_0024758_00241435);
						_0024self__00241444.legendSelectMenuScaleRoot.localScale = new Vector3(0f, 0f, 0f);
						int num19 = (_0024_0024759_00241436 = -15);
						Vector3 vector28 = (_0024_0024760_00241437 = _0024self__00241444.legendSelectMenuScaleRoot.localPosition);
						float num20 = (_0024_0024760_00241437.z = _0024_0024759_00241436);
						Vector3 vector29 = (_0024self__00241444.legendSelectMenuScaleRoot.localPosition = _0024_0024760_00241437);
						float num21 = (_0024_0024761_00241438 = 10f);
						Vector3 vector31 = (_0024_0024762_00241439 = _0024self__00241444.selectMissionText.localPosition);
						float num22 = (_0024_0024762_00241439.y = _0024_0024761_00241438);
						Vector3 vector32 = (_0024self__00241444.selectMissionText.localPosition = _0024_0024762_00241439);
						_0024self__00241444.showMissionSelect = true;
						int num23 = (_0024_0024763_00241440 = 0);
						Vector3 vector34 = (_0024_0024764_00241441 = _0024self__00241444.mapSelectMenuScaleRoot.localPosition);
						float num24 = (_0024_0024764_00241441.z = _0024_0024763_00241440);
						Vector3 vector35 = (_0024self__00241444.mapSelectMenuScaleRoot.localPosition = _0024_0024764_00241441);
						_0024self__00241444.buildStoryModeMap((int)_0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot]);
						if (_0024self__00241444.DB.legends[(int)_0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot]].level < _0024self__00241444.DB.maxLevel)
						{
							_0024self__00241444.IAPbuttonState = 1;
							float num25 = (_0024_0024765_00241442 = 2.91f);
							Vector3 vector37 = (_0024_0024766_00241443 = _0024self__00241444.boostButton.localPosition);
							float num26 = (_0024_0024766_00241443.y = _0024_0024765_00241442);
							Vector3 vector38 = (_0024self__00241444.boostButton.localPosition = _0024_0024766_00241443);
							_0024self__00241444.boostButton.name = _0024self__00241444.DB.legends[(int)_0024self__00241444.validLegendList[_0024self__00241444.selectedLegendSlot]].productID;
						}
					}
					_0024self__00241444.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241445;

		public _0024selectLegend_00241415(MenuBrain self_)
		{
			_0024self__00241445 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241445);
		}
	}

	[Serializable]
	internal sealed class _0024startMission_00241446 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241447;

			internal MenuBrain _0024self__00241448;

			public _0024(MenuBrain self_)
			{
				_0024self__00241448 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241448.wipe = true;
					_0024self__00241448.lockInput = true;
					_0024self__00241448.fadeMusic = true;
					_0024self__00241448.DB.levelToLoad = _0024self__00241448.selectedMapNode.myMap;
					if (_0024self__00241448.storyMode)
					{
						_0024self__00241448.DB.activeStoryChapter = _0024self__00241448.selectedMapNode.chapterNumber;
						_0024self__00241448.DB.activeChallengeChapter = -1;
						_0024self__00241448.DB.victoryCondition = VictoryCondition.soloMission;
					}
					else if (_0024self__00241448.challengeMode)
					{
						_0024self__00241448.DB.activeStoryChapter = -1;
						_0024self__00241448.DB.activeChallengeChapter = _0024self__00241448.selectedMapNode.chapterNumber;
						_0024self__00241448.DB.victoryCondition = VictoryCondition.soloMission;
					}
					for (_0024i_00241447 = 0; _0024i_00241447 < 4; _0024i_00241447++)
					{
						_0024self__00241448.DB.handicap[_0024i_00241447] = 0;
						_0024self__00241448.DB.activeLegends[_0024i_00241447] = _0024self__00241448.DB.maps[_0024self__00241448.DB.levelToLoad].activeLegends[_0024i_00241447];
						_0024self__00241448.DB.activePlayers[_0024i_00241447] = _0024self__00241448.DB.maps[_0024self__00241448.DB.levelToLoad].activePlayers[_0024i_00241447];
						_0024self__00241448.DB.activeTeams[_0024i_00241447] = _0024self__00241448.DB.maps[_0024self__00241448.DB.levelToLoad].activeTeams[_0024i_00241447];
						_0024self__00241448.DB.legendPowers[_0024i_00241447] = _0024self__00241448.DB.maps[_0024self__00241448.DB.levelToLoad].legendPowers[_0024i_00241447];
					}
					_0024self__00241448.DB.activeLegends[0] = _0024self__00241448.validLegendList[_0024self__00241448.selectedLegendSlot];
					result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 2:
					SceneManager.LoadScene("main");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241449;

		public _0024startMission_00241446(MenuBrain self_)
		{
			_0024self__00241449 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241449);
		}
	}

	[Serializable]
	internal sealed class _0024cancelToMain_00241450 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024825_00241451;

			internal Vector3 _0024_0024826_00241452;

			internal int _0024_0024827_00241453;

			internal Vector3 _0024_0024828_00241454;

			internal int _0024_0024829_00241455;

			internal Vector3 _0024_0024830_00241456;

			internal int _0024_0024831_00241457;

			internal Vector3 _0024_0024832_00241458;

			internal MenuBrain _0024self__00241459;

			public _0024(MenuBrain self_)
			{
				_0024self__00241459 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
				{
					_0024self__00241459.storyMode = false;
					_0024self__00241459.challengeMode = false;
					_0024self__00241459.legendMode = false;
					_0024self__00241459.lockInput = true;
					_0024self__00241459.soundPool.Play(1);
					_0024self__00241459.mainMenuButtons[0].reset();
					_0024self__00241459.mainMenuButtons[1].reset();
					_0024self__00241459.mainMenuButtons[2].reset();
					_0024self__00241459.mainMenuButtons[3].reset();
					_0024self__00241459.mainMenuButtons[4].reset();
					_0024self__00241459.partialDim = false;
					_0024self__00241459.showLegendSelect = false;
					if (_0024self__00241459.showOptionsMenu)
					{
						_0024self__00241459.DB.saveOptionsOnly();
					}
					_0024self__00241459.showOptionsMenu = false;
					int num = (_0024_0024825_00241451 = -100);
					Vector3 vector = (_0024_0024826_00241452 = _0024self__00241459.privacyPolicy.localPosition);
					float num2 = (_0024_0024826_00241452.z = _0024_0024825_00241451);
					Vector3 vector2 = (_0024self__00241459.privacyPolicy.localPosition = _0024_0024826_00241452);
					int num3 = (_0024_0024827_00241453 = -15);
					Vector3 vector4 = (_0024_0024828_00241454 = _0024self__00241459.customMapRoot.localPosition);
					float num4 = (_0024_0024828_00241454.z = _0024_0024827_00241453);
					Vector3 vector5 = (_0024self__00241459.customMapRoot.localPosition = _0024_0024828_00241454);
					int num5 = (_0024_0024829_00241455 = -50);
					Vector3 vector7 = (_0024_0024830_00241456 = _0024self__00241459.customMapParent.position);
					float num6 = (_0024_0024830_00241456.z = _0024_0024829_00241455);
					Vector3 vector8 = (_0024self__00241459.customMapParent.position = _0024_0024830_00241456);
					_0024self__00241459.settingUpCustomGame = false;
					int num7 = (_0024_0024831_00241457 = -50);
					Vector3 vector10 = (_0024_0024832_00241458 = _0024self__00241459.optionsRoot.localPosition);
					float num8 = (_0024_0024832_00241458.z = _0024_0024831_00241457);
					Vector3 vector11 = (_0024self__00241459.optionsRoot.localPosition = _0024_0024832_00241458);
					result = (Yield(2, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				}
				case 2:
					_0024self__00241459.showMainMenu = true;
					_0024self__00241459.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241460;

		public _0024cancelToMain_00241450(MenuBrain self_)
		{
			_0024self__00241460 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241460);
		}
	}

	[Serializable]
	internal sealed class _0024cancelToLegendSelect_00241461 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024833_00241462;

			internal Vector3 _0024_0024834_00241463;

			internal float _0024_0024835_00241464;

			internal Vector3 _0024_0024836_00241465;

			internal float _0024_0024837_00241466;

			internal Vector3 _0024_0024838_00241467;

			internal int _0024_0024839_00241468;

			internal Vector3 _0024_0024840_00241469;

			internal int _0024_0024841_00241470;

			internal Vector3 _0024_0024842_00241471;

			internal MenuBrain _0024self__00241472;

			public _0024(MenuBrain self_)
			{
				_0024self__00241472 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024self__00241472.IAPbuttonState == 2)
					{
						_0024self__00241472.soundPool.Play(1);
						_0024self__00241472.IAPbuttonState = 1;
						int num5 = (_0024_0024833_00241462 = -50);
						Vector3 vector7 = (_0024_0024834_00241463 = _0024self__00241472.priceRoot.localPosition);
						float num6 = (_0024_0024834_00241463.y = _0024_0024833_00241462);
						Vector3 vector8 = (_0024self__00241472.priceRoot.localPosition = _0024_0024834_00241463);
						float num7 = (_0024_0024835_00241464 = 0.7f);
						Vector3 vector10 = (_0024_0024836_00241465 = _0024self__00241472.missionMapRoot.localPosition);
						float num8 = (_0024_0024836_00241465.y = _0024_0024835_00241464);
						Vector3 vector11 = (_0024self__00241472.missionMapRoot.localPosition = _0024_0024836_00241465);
						float num9 = (_0024_0024837_00241466 = 0.41f);
						Vector3 vector13 = (_0024_0024838_00241467 = _0024self__00241472.chapterTextRoot.localPosition);
						float num10 = (_0024_0024838_00241467.y = _0024_0024837_00241466);
						Vector3 vector14 = (_0024self__00241472.chapterTextRoot.localPosition = _0024_0024838_00241467);
						_0024self__00241472.IAPCollisionC.enabled = false;
						if ((bool)_0024self__00241472.selectedMapNode)
						{
							_0024self__00241472.mapTextPrint.printText(_0024self__00241472.DB.legends[(int)_0024self__00241472.validLegendList[_0024self__00241472.selectedLegendSlot]].perkList[_0024self__00241472.selectedMapNode.myScore].description);
							_0024self__00241472.chapterText[0].text = "Level " + _0024self__00241472.selectedMapNode.chapterNumber;
							_0024self__00241472.chapterText[1].text = _0024self__00241472.chapterText[0].text;
						}
						goto IL_03df;
					}
					_0024self__00241472.soundPool.Play(1);
					_0024self__00241472.lockInput = true;
					_0024self__00241472.generateValidLegendList();
					if (_0024self__00241472.storyMode)
					{
						_0024self__00241472.selectedLegendSlot = _0024self__00241472.DB.lastStoryLegendSelected;
					}
					if (_0024self__00241472.challengeMode)
					{
						_0024self__00241472.selectedLegendSlot = _0024self__00241472.DB.lastChallengeLegendSelected;
					}
					result = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 2:
				{
					_0024self__00241472.showLegendSelect = true;
					_0024self__00241472.legendSelectMenuScaleRoot.localScale = new Vector3(1f, 1f, 1f);
					int num = (_0024_0024839_00241468 = 0);
					Vector3 vector = (_0024_0024840_00241469 = _0024self__00241472.legendSelectMenuScaleRoot.localPosition);
					float num2 = (_0024_0024840_00241469.z = _0024_0024839_00241468);
					Vector3 vector2 = (_0024self__00241472.legendSelectMenuScaleRoot.localPosition = _0024_0024840_00241469);
					_0024self__00241472.showMissionSelect = false;
					int num3 = (_0024_0024841_00241470 = -15);
					Vector3 vector4 = (_0024_0024842_00241471 = _0024self__00241472.mapSelectMenuScaleRoot.localPosition);
					float num4 = (_0024_0024842_00241471.z = _0024_0024841_00241470);
					Vector3 vector5 = (_0024self__00241472.mapSelectMenuScaleRoot.localPosition = _0024_0024842_00241471);
					_0024self__00241472.legendSelected = false;
					_0024self__00241472.fadeMiddleLegend = false;
					_0024self__00241472.updateLegendSelect();
					_0024self__00241472.lockInput = false;
					goto IL_03df;
				}
				case 1:
					{
						result = 0;
						break;
					}
					IL_03df:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241473;

		public _0024cancelToLegendSelect_00241461(MenuBrain self_)
		{
			_0024self__00241473 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241473);
		}
	}

	[Serializable]
	internal sealed class _0024centerIAPButton_00241474 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024_0024843_00241475;

			internal Vector3 _0024_0024844_00241476;

			internal int _0024_0024845_00241477;

			internal Vector3 _0024_0024846_00241478;

			internal int _0024_0024847_00241479;

			internal Vector3 _0024_0024848_00241480;

			internal int _0024_0024849_00241481;

			internal Vector3 _0024_0024850_00241482;

			internal int _0024_0024851_00241483;

			internal Vector3 _0024_0024852_00241484;

			internal float _0024_0024853_00241485;

			internal Vector3 _0024_0024854_00241486;

			internal MenuBrain _0024self__00241487;

			public _0024(MenuBrain self_)
			{
				_0024self__00241487 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
				{
					_0024self__00241487.chapterText[0].text = string.Empty;
					_0024self__00241487.chapterText[1].text = string.Empty;
					_0024self__00241487.soundPool.Play(0);
					if (_0024self__00241487.IAPbuttonState != 2)
					{
						float num = (_0024_0024843_00241475 = -0.497f);
						Vector3 vector = (_0024_0024844_00241476 = _0024self__00241487.priceRoot.localPosition);
						float num2 = (_0024_0024844_00241476.y = _0024_0024843_00241475);
						Vector3 vector2 = (_0024self__00241487.priceRoot.localPosition = _0024_0024844_00241476);
						int num3 = (_0024_0024845_00241477 = 50);
						Vector3 vector4 = (_0024_0024846_00241478 = _0024self__00241487.chapterTextRoot.localPosition);
						float num4 = (_0024_0024846_00241478.y = _0024_0024845_00241477);
						Vector3 vector5 = (_0024self__00241487.chapterTextRoot.localPosition = _0024_0024846_00241478);
						_0024self__00241487.IAPbuttonState = 2;
						int num5 = (_0024_0024847_00241479 = 50);
						Vector3 vector7 = (_0024_0024848_00241480 = _0024self__00241487.missionMapRoot.localPosition);
						float num6 = (_0024_0024848_00241480.y = _0024_0024847_00241479);
						Vector3 vector8 = (_0024self__00241487.missionMapRoot.localPosition = _0024_0024848_00241480);
						_0024self__00241487.mapTextPrint.printText("This is an@b In-App Purchase@n which will boost this character to@b maximum level@n instantly, unlocking all of their abilities.  Tap the button again to proceed with your purchase.");
						result = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
						break;
					}
					int num7 = (_0024_0024849_00241481 = 100);
					Vector3 vector10 = (_0024_0024850_00241482 = _0024self__00241487.cancelButtonRoot.localPosition);
					float num8 = (_0024_0024850_00241482.y = _0024_0024849_00241481);
					Vector3 vector11 = (_0024self__00241487.cancelButtonRoot.localPosition = _0024_0024850_00241482);
					int num9 = (_0024_0024851_00241483 = -50);
					Vector3 vector13 = (_0024_0024852_00241484 = _0024self__00241487.priceRoot.localPosition);
					float num10 = (_0024_0024852_00241484.y = _0024_0024851_00241483);
					Vector3 vector14 = (_0024self__00241487.priceRoot.localPosition = _0024_0024852_00241484);
					float num11 = (_0024_0024853_00241485 = -0.497f);
					Vector3 vector16 = (_0024_0024854_00241486 = _0024self__00241487.processingRoot.localPosition);
					float num12 = (_0024_0024854_00241486.y = _0024_0024853_00241485);
					Vector3 vector17 = (_0024self__00241487.processingRoot.localPosition = _0024_0024854_00241486);
					_0024self__00241487.purchaseProcessing = true;
					_0024self__00241487.IAPButtonAnimation.press();
					goto IL_0300;
				}
				case 2:
					_0024self__00241487.IAPCollisionC.enabled = true;
					goto IL_0300;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0300:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241488;

		public _0024centerIAPButton_00241474(MenuBrain self_)
		{
			_0024self__00241488 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241488);
		}
	}

	[Serializable]
	internal sealed class _0024executeIAP_00241489 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241490;

			internal int _0024_0024855_00241491;

			internal Vector3 _0024_0024856_00241492;

			internal float _0024_0024857_00241493;

			internal Vector3 _0024_0024858_00241494;

			internal int _0024_0024859_00241495;

			internal Vector3 _0024_0024860_00241496;

			internal float _0024_0024861_00241497;

			internal Vector3 _0024_0024862_00241498;

			internal float _0024_0024863_00241499;

			internal Vector3 _0024_0024864_00241500;

			internal float _0024_0024865_00241501;

			internal Color _0024_0024866_00241502;

			internal int _0024_0024867_00241503;

			internal Vector3 _0024_0024868_00241504;

			internal float _0024_0024869_00241505;

			internal Vector3 _0024_0024870_00241506;

			internal int _0024_0024871_00241507;

			internal Vector3 _0024_0024872_00241508;

			internal float _0024_0024873_00241509;

			internal Vector3 _0024_0024874_00241510;

			internal float _0024_0024875_00241511;

			internal Vector3 _0024_0024876_00241512;

			internal float _0024_0024877_00241513;

			internal Color _0024_0024878_00241514;

			internal MenuBrain _0024self__00241515;

			public _0024(MenuBrain self_)
			{
				_0024self__00241515 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024i_00241490 = 0;
					goto IL_07e6;
				case 2:
				{
					_0024self__00241515.soundPool.Play(4);
					float num11 = (_0024_0024857_00241493 = 2.990995f);
					Vector3 vector13 = (_0024_0024858_00241494 = _0024self__00241515.cancelButtonRoot.localPosition);
					float num12 = (_0024_0024858_00241494.y = _0024_0024857_00241493);
					Vector3 vector14 = (_0024self__00241515.cancelButtonRoot.localPosition = _0024_0024858_00241494);
					_0024self__00241515.IAPButtonAnimation.reset();
					_0024self__00241515.purchaseProcessing = false;
					_0024self__00241515.IAPbuttonState = 0;
					int num13 = (_0024_0024859_00241495 = -50);
					Vector3 vector16 = (_0024_0024860_00241496 = _0024self__00241515.processingRoot.localPosition);
					float num14 = (_0024_0024860_00241496.y = _0024_0024859_00241495);
					Vector3 vector17 = (_0024self__00241515.processingRoot.localPosition = _0024_0024860_00241496);
					float num15 = (_0024_0024861_00241497 = 0.7f);
					Vector3 vector19 = (_0024_0024862_00241498 = _0024self__00241515.missionMapRoot.localPosition);
					float num16 = (_0024_0024862_00241498.y = _0024_0024861_00241497);
					Vector3 vector20 = (_0024self__00241515.missionMapRoot.localPosition = _0024_0024862_00241498);
					float num17 = (_0024_0024863_00241499 = 0.41f);
					Vector3 vector22 = (_0024_0024864_00241500 = _0024self__00241515.chapterTextRoot.localPosition);
					float num18 = (_0024_0024864_00241500.y = _0024_0024863_00241499);
					Vector3 vector23 = (_0024self__00241515.chapterTextRoot.localPosition = _0024_0024864_00241500);
					_0024self__00241515.buildStoryModeMap((int)_0024self__00241515.validLegendList[_0024self__00241515.selectedLegendSlot]);
					_0024self__00241515.purchaseText.text = "Purchase Successful!";
					_0024self__00241515.purchaseSuccess.enabled = true;
					float num19 = (_0024_0024865_00241501 = 3f);
					Color color4 = (_0024_0024866_00241502 = _0024self__00241515.purchaseSuccess.material.color);
					float num20 = (_0024_0024866_00241502.a = _0024_0024865_00241501);
					Color color5 = (_0024self__00241515.purchaseSuccess.material.color = _0024_0024866_00241502);
					goto IL_07d8;
				}
				case 3:
					_0024self__00241515.soundPool.Play(4);
					_0024self__00241515.restoringPurchases = false;
					_0024self__00241515.spinny2Renderer.enabled = false;
					_0024self__00241515.restoreButtonAnimation.reset();
					_0024self__00241515.restorePurchaseCollider.enabled = true;
					goto IL_07d8;
				case 4:
				{
					_0024self__00241515.soundPool.Play(5);
					float num = (_0024_0024869_00241505 = 2.990995f);
					Vector3 vector = (_0024_0024870_00241506 = _0024self__00241515.cancelButtonRoot.localPosition);
					float num2 = (_0024_0024870_00241506.y = _0024_0024869_00241505);
					Vector3 vector2 = (_0024self__00241515.cancelButtonRoot.localPosition = _0024_0024870_00241506);
					_0024self__00241515.IAPButtonAnimation.reset();
					_0024self__00241515.purchaseProcessing = false;
					_0024self__00241515.IAPbuttonState = 1;
					int num3 = (_0024_0024871_00241507 = -50);
					Vector3 vector4 = (_0024_0024872_00241508 = _0024self__00241515.processingRoot.localPosition);
					float num4 = (_0024_0024872_00241508.y = _0024_0024871_00241507);
					Vector3 vector5 = (_0024self__00241515.processingRoot.localPosition = _0024_0024872_00241508);
					float num5 = (_0024_0024873_00241509 = 0.7f);
					Vector3 vector7 = (_0024_0024874_00241510 = _0024self__00241515.missionMapRoot.localPosition);
					float num6 = (_0024_0024874_00241510.y = _0024_0024873_00241509);
					Vector3 vector8 = (_0024self__00241515.missionMapRoot.localPosition = _0024_0024874_00241510);
					float num7 = (_0024_0024875_00241511 = 0.41f);
					Vector3 vector10 = (_0024_0024876_00241512 = _0024self__00241515.chapterTextRoot.localPosition);
					float num8 = (_0024_0024876_00241512.y = _0024_0024875_00241511);
					Vector3 vector11 = (_0024self__00241515.chapterTextRoot.localPosition = _0024_0024876_00241512);
					_0024self__00241515.purchaseText.text = "Purchase Failed";
					_0024self__00241515.purchaseSuccess.enabled = true;
					float num9 = (_0024_0024877_00241513 = 3f);
					Color color = (_0024_0024878_00241514 = _0024self__00241515.purchaseSuccess.material.color);
					float num10 = (_0024_0024878_00241514.a = _0024_0024877_00241513);
					Color color2 = (_0024self__00241515.purchaseSuccess.material.color = _0024_0024878_00241514);
					goto IL_07d8;
				}
				case 5:
					_0024self__00241515.soundPool.Play(5);
					_0024self__00241515.restoringPurchases = false;
					_0024self__00241515.spinny2Renderer.enabled = false;
					_0024self__00241515.restoreButtonAnimation.reset();
					_0024self__00241515.restorePurchaseCollider.enabled = true;
					goto IL_07d8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_07e6:
					if (_0024i_00241490 < Extensions.get_length((Array)_0024self__00241515.boosters))
					{
						if (!(_0024self__00241515.boosters[_0024i_00241490].position.x <= 0.5f))
						{
							int num21 = (_0024_0024855_00241491 = 0);
							Vector3 vector25 = (_0024_0024856_00241492 = _0024self__00241515.boosters[_0024i_00241490].position);
							float num22 = (_0024_0024856_00241492.x = _0024_0024855_00241491);
							Vector3 vector26 = (_0024self__00241515.boosters[_0024i_00241490].position = _0024_0024856_00241492);
							_0024self__00241515.DB.legends[_0024i_00241490].level = _0024self__00241515.DB.maxLevel;
							_0024self__00241515.DB.legends[_0024i_00241490].xp = 0;
							MonoBehaviour.print("Boosting " + _0024self__00241515.DB.legends[_0024i_00241490].shortName);
							_0024self__00241515.DB.unlockPerks();
							_0024self__00241515.saveAndUpdateCloud();
							if (_0024self__00241515.IAPbuttonState == 2)
							{
								result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
								break;
							}
							if (_0024self__00241515.restoringPurchases)
							{
								result = (Yield(3, new WaitForSeconds(0.5f)) ? 1 : 0);
								break;
							}
						}
						else if (!(_0024self__00241515.boosters[_0024i_00241490].position.x >= -0.5f))
						{
							int num23 = (_0024_0024867_00241503 = 0);
							Vector3 vector28 = (_0024_0024868_00241504 = _0024self__00241515.boosters[_0024i_00241490].position);
							float num24 = (_0024_0024868_00241504.x = _0024_0024867_00241503);
							Vector3 vector29 = (_0024self__00241515.boosters[_0024i_00241490].position = _0024_0024868_00241504);
							if (_0024self__00241515.IAPbuttonState == 2)
							{
								result = (Yield(4, new WaitForSeconds(0.5f)) ? 1 : 0);
								break;
							}
							if (_0024self__00241515.restoringPurchases)
							{
								result = (Yield(5, new WaitForSeconds(0.5f)) ? 1 : 0);
								break;
							}
						}
						goto IL_07d8;
					}
					YieldDefault(1);
					goto case 1;
					IL_07d8:
					_0024i_00241490++;
					goto IL_07e6;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241516;

		public _0024executeIAP_00241489(MenuBrain self_)
		{
			_0024self__00241516 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241516);
		}
	}

	[Serializable]
	internal sealed class _0024hitOptions_00241517 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024879_00241518;

			internal Vector3 _0024_0024880_00241519;

			internal int _0024_0024881_00241520;

			internal Vector3 _0024_0024882_00241521;

			internal MenuBrain _0024self__00241522;

			public _0024(MenuBrain self_)
			{
				_0024self__00241522 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241522.lockInput = true;
					_0024self__00241522.soundPool.Play(0);
					_0024self__00241522.mainMenuButtons[4].press();
					_0024self__00241522.DB.save(false);
					result = (Yield(2, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241522.partialDim = true;
					_0024self__00241522.showMainMenu = false;
					result = (Yield(3, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 3:
				{
					_0024self__00241522.updateOptionsMenu();
					_0024self__00241522.lockInput = false;
					_0024self__00241522.showOptionsMenu = true;
					int num = (_0024_0024879_00241518 = 0);
					Vector3 vector = (_0024_0024880_00241519 = _0024self__00241522.optionsRoot.localPosition);
					float num2 = (_0024_0024880_00241519.z = _0024_0024879_00241518);
					Vector3 vector2 = (_0024self__00241522.optionsRoot.localPosition = _0024_0024880_00241519);
					int num3 = (_0024_0024881_00241520 = 0);
					Vector3 vector4 = (_0024_0024882_00241521 = _0024self__00241522.privacyPolicy.localPosition);
					float num4 = (_0024_0024882_00241521.z = _0024_0024881_00241520);
					Vector3 vector5 = (_0024self__00241522.privacyPolicy.localPosition = _0024_0024882_00241521);
					YieldDefault(1);
					goto case 1;
				}
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241523;

		public _0024hitOptions_00241517(MenuBrain self_)
		{
			_0024self__00241523 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241523);
		}
	}

	[Serializable]
	internal sealed class _0024hitCustom_00241524 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024883_00241525;

			internal Vector3 _0024_0024884_00241526;

			internal MenuBrain _0024self__00241527;

			public _0024(MenuBrain self_)
			{
				_0024self__00241527 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241527.lockInput = true;
					_0024self__00241527.soundPool.Play(0);
					_0024self__00241527.mainMenuButtons[2].press();
					if (PlayerPrefs.HasKey("SuspendCustom"))
					{
						_0024self__00241527.DB.victoryCondition = VictoryCondition.lastTeamStanding;
						_0024self__00241527.DB.loadingSuspendedMap = true;
						_0024self__00241527.DB.suspendedMap = PlayerPrefs.GetString("SuspendCustom");
						_0024self__00241527.DB.levelToLoad = 0;
						_0024self__00241527.wipe = true;
						_0024self__00241527.lockInput = true;
						_0024self__00241527.fadeMusic = true;
						result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					}
					else
					{
						if (!_0024self__00241527.madeGrid)
						{
							_0024self__00241527.generateGrid();
							_0024self__00241527.madeGrid = true;
						}
						result = (Yield(3, new WaitForSeconds(0.15f)) ? 1 : 0);
					}
					break;
				case 2:
					SceneManager.LoadScene("main");
					goto IL_01d6;
				case 3:
					_0024self__00241527.partialDim = true;
					_0024self__00241527.showMainMenu = false;
					result = (Yield(4, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 4:
				{
					_0024self__00241527.lockInput = false;
					int num = (_0024_0024883_00241525 = 0);
					Vector3 vector = (_0024_0024884_00241526 = _0024self__00241527.customMapRoot.localPosition);
					float num2 = (_0024_0024884_00241526.z = _0024_0024883_00241525);
					Vector3 vector2 = (_0024self__00241527.customMapRoot.localPosition = _0024_0024884_00241526);
					_0024self__00241527.settingUpCustomGame = true;
					_0024self__00241527.displayMap();
					goto IL_01d6;
				}
				case 1:
					{
						result = 0;
						break;
					}
					IL_01d6:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241528;

		public _0024hitCustom_00241524(MenuBrain self_)
		{
			_0024self__00241528 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241528);
		}
	}

	[Serializable]
	internal sealed class _0024hitCloud_00241529 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MenuBrain _0024self__00241530;

			public _0024(MenuBrain self_)
			{
				_0024self__00241530 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241530.lockInput = true;
					_0024self__00241530.soundPool.Play(4);
					_0024self__00241530.iCloudButton.press();
					_0024self__00241530.grabCloudData();
					result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 2:
					_0024self__00241530.iCloudButton.reset();
					_0024self__00241530.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241531;

		public _0024hitCloud_00241529(MenuBrain self_)
		{
			_0024self__00241531 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241531);
		}
	}

	[Serializable]
	internal sealed class _0024levelUpToast_00241532 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal string _0024legendName_00241533;

			internal int _0024legendLevel_00241534;

			internal int _0024perkToAnnounce_00241535;

			internal int _0024perkOrder_00241536;

			internal string _0024perkDescription_00241537;

			internal float _0024initialDelay_00241538;

			internal MenuBrain _0024self__00241539;

			public _0024(float initialDelay, MenuBrain self_)
			{
				_0024initialDelay_00241538 = initialDelay;
				_0024self__00241539 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241539.lockInput = true;
					result = (Yield(2, new WaitForSeconds(_0024initialDelay_00241538)) ? 1 : 0);
					break;
				case 2:
					if (_0024self__00241539.DB.unlockLegend != -1 && _0024self__00241539.DB.legends[_0024self__00241539.DB.unlockLegend].level == 0)
					{
						_0024self__00241539.toastTitleText[0].text = "Unlock!";
						_0024self__00241539.toastTitleText[1].text = "Unlock!";
						_0024self__00241539.DB.legends[_0024self__00241539.DB.unlockLegend].level = 1;
						_0024self__00241539.soundPool.Play(4);
						_0024self__00241539.toastAnimator.localScale = new Vector3(0f, 0f, 0f);
						_0024self__00241539.showToastWindow = true;
						_0024legendName_00241533 = _0024self__00241539.DB.legends[_0024self__00241539.DB.unlockLegend].shortName;
						if (_0024self__00241539.DB.unlockLegend == 8)
						{
							_0024self__00241539.toastField.printText("@bAll Living Legends@n are now unlocked.  In addition, you can now@b play as any legend in Story Mode.");
						}
						else
						{
							_0024self__00241539.toastField.printText("@b" + _0024legendName_00241533 + "@n is now available to play in@b Challenge Mode@n and@b Custom Games.");
						}
						_0024self__00241539.DB.unlockLegend = -1;
						_0024self__00241539.DB.unlockPerks();
						_0024self__00241539.saveAndUpdateCloud();
					}
					else if (_0024self__00241539.DB.levelsGained > 0)
					{
						_0024self__00241539.toastTitleText[0].text = "Level Up!";
						_0024self__00241539.toastTitleText[1].text = "Level Up!";
						_0024self__00241539.soundPool.Play(4);
						_0024self__00241539.toastAnimator.localScale = new Vector3(0f, 0f, 0f);
						_0024self__00241539.showToastWindow = true;
						_0024legendLevel_00241534 = _0024self__00241539.DB.legends[(int)_0024self__00241539.DB.soloLegend].level;
						_0024perkToAnnounce_00241535 = _0024legendLevel_00241534 - _0024self__00241539.DB.levelsGained;
						_0024perkOrder_00241536 = _0024self__00241539.DB.legends[(int)_0024self__00241539.DB.soloLegend].perkOrder[_0024perkToAnnounce_00241535];
						_0024perkDescription_00241537 = _0024self__00241539.DB.legends[(int)_0024self__00241539.DB.soloLegend].perkList[_0024perkOrder_00241536].description;
						_0024self__00241539.toastField.printText(_0024perkDescription_00241537);
						_0024self__00241539.DB.levelsGained = _0024self__00241539.DB.levelsGained - 1;
					}
					if (_0024self__00241539.DB.unlockLegend != -1 && _0024self__00241539.DB.legends[_0024self__00241539.DB.unlockLegend].level != 0)
					{
						_0024self__00241539.DB.unlockLegend = -1;
					}
					_0024self__00241539.lockInput = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024initialDelay_00241540;

		internal MenuBrain _0024self__00241541;

		public _0024levelUpToast_00241532(float initialDelay, MenuBrain self_)
		{
			_0024initialDelay_00241540 = initialDelay;
			_0024self__00241541 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024initialDelay_00241540, _0024self__00241541);
		}
	}

	[Serializable]
	internal sealed class _0024hitSelectMap_00241542 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024_0024905_00241543;

			internal Vector3 _0024_0024906_00241544;

			internal int _0024_0024907_00241545;

			internal Vector3 _0024_0024908_00241546;

			internal int _0024_0024909_00241547;

			internal Vector3 _0024_0024910_00241548;

			internal MenuBrain _0024self__00241549;

			public _0024(MenuBrain self_)
			{
				_0024self__00241549 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241549.lockInput = true;
					_0024self__00241549.soundPool.Play(0);
					_0024self__00241549.selectMapButton.press();
					result = (Yield(2, new WaitForSeconds(0.15f)) ? 1 : 0);
					break;
				case 2:
				{
					_0024self__00241549.selectMapButton.reset();
					int num = (_0024_0024905_00241543 = -50);
					Vector3 vector = (_0024_0024906_00241544 = _0024self__00241549.customMapRoot.localPosition);
					float num2 = (_0024_0024906_00241544.z = _0024_0024905_00241543);
					Vector3 vector2 = (_0024self__00241549.customMapRoot.localPosition = _0024_0024906_00241544);
					int num3 = (_0024_0024907_00241545 = -50);
					Vector3 vector4 = (_0024_0024908_00241546 = _0024self__00241549.customMapParent.localPosition);
					float num4 = (_0024_0024908_00241546.z = _0024_0024907_00241545);
					Vector3 vector5 = (_0024self__00241549.customMapParent.localPosition = _0024_0024908_00241546);
					_0024self__00241549.lockInput = false;
					int num5 = (_0024_0024909_00241547 = 0);
					Vector3 vector7 = (_0024_0024910_00241548 = _0024self__00241549.customDetailsRoot.localPosition);
					float num6 = (_0024_0024910_00241548.z = _0024_0024909_00241547);
					Vector3 vector8 = (_0024self__00241549.customDetailsRoot.localPosition = _0024_0024910_00241548);
					_0024self__00241549.updateCustomDetails();
					YieldDefault(1);
					goto case 1;
				}
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241550;

		public _0024hitSelectMap_00241542(MenuBrain self_)
		{
			_0024self__00241550 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241550);
		}
	}

	[Serializable]
	internal sealed class _0024startCustomGame_00241551 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal bool _0024validGame_00241552;

			internal int _0024i_00241553;

			internal int _0024presentTeams_00241554;

			internal MenuBrain _0024self__00241555;

			public _0024(MenuBrain self_)
			{
				_0024self__00241555 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024validGame_00241552 = true;
					for (_0024i_00241553 = 0; _0024i_00241553 < Extensions.get_length((Array)_0024self__00241555.countedTeams); _0024i_00241553++)
					{
						_0024self__00241555.countedTeams[_0024i_00241553] = false;
					}
					for (_0024i_00241553 = 0; _0024i_00241553 < 4; _0024i_00241553++)
					{
						if (_0024i_00241553 < _0024self__00241555.customPlayerCount)
						{
							_0024self__00241555.countedTeams[_0024self__00241555.customGameLegends[_0024i_00241553].team - 1] = true;
						}
					}
					_0024presentTeams_00241554 = 0;
					for (_0024i_00241553 = 0; _0024i_00241553 < Extensions.get_length((Array)_0024self__00241555.countedTeams); _0024i_00241553++)
					{
						if (_0024self__00241555.countedTeams[_0024i_00241553])
						{
							_0024presentTeams_00241554++;
						}
					}
					if (_0024presentTeams_00241554 == 1)
					{
						_0024validGame_00241552 = false;
					}
					if (_0024validGame_00241552)
					{
                                                // Online: the host's Custom Game configuration is the
                                                // authoritative match config. Publish it to the lobby
                                                // instead of loading the scene locally; the lobby's
                                                // START MATCH broadcasts it and loads "main" on every peer.
                                                if (NetSession.Active)
                                                {
                                                        MatchConfig onlineCfg = MatchConfig.FromMenu(_0024self__00241555);
                                                        string onlineReason;
                                                        if (!onlineCfg.IsValid(_0024self__00241555, out onlineReason))
                                                        {
                                                                _0024self__00241555.invalidGameWarning = 1f;
                                                                _0024self__00241555.soundPool.Play(5);
                                                                goto IL_0412;
                                                        }
                                                        NetSession.Config = onlineCfg;
                                                        NetSession.Notify();
                                                        if (NetGameSync.Instance != null)
                                                        {
                                                                NetGameSync.Instance.HostPublishConfig(onlineCfg);
                                                        }
                                                        _0024self__00241555.soundPool.Play(4);
                                                        _0024self__00241555.startCustomGameButton.press();
                                                        _0024self__00241555.customMapRoot.localPosition = new Vector3(_0024self__00241555.customMapRoot.localPosition.x, _0024self__00241555.customMapRoot.localPosition.y, -50f);
                                                        _0024self__00241555.customDetailsRoot.localPosition = new Vector3(_0024self__00241555.customDetailsRoot.localPosition.x, _0024self__00241555.customDetailsRoot.localPosition.y, -50f);
                                                        _0024self__00241555.partialDim = false;
                                                        _0024self__00241555.showMainMenu = true;
                                                        if (NetLobby.Instance != null)
                                                        {
                                                                NetLobby.Instance.Current = NetLobby.Screen.Lobby;
                                                        }
                                                        goto IL_0412;
                                                }
						_0024self__00241555.soundPool.Play(4);
						_0024self__00241555.startCustomGameButton.press();
						if (_0024self__00241555.customPlayerCount == 2)
						{
							_0024self__00241555.DB.levelToLoad = _0024self__00241555.twoPlayerMaps[_0024self__00241555.selectedMap];
						}
						else if (_0024self__00241555.customPlayerCount == 3)
						{
							_0024self__00241555.DB.levelToLoad = _0024self__00241555.threePlayerMaps[_0024self__00241555.selectedMap];
						}
						else if (_0024self__00241555.customPlayerCount == 4)
						{
							_0024self__00241555.DB.levelToLoad = _0024self__00241555.fourPlayerMaps[_0024self__00241555.selectedMap];
						}
						_0024self__00241555.DB.activeStoryChapter = -1;
						_0024self__00241555.DB.activeChallengeChapter = -1;
						_0024self__00241555.DB.victoryCondition = VictoryCondition.lastTeamStanding;
						for (_0024i_00241553 = 0; _0024i_00241553 < 4; _0024i_00241553++)
						{
							_0024self__00241555.DB.activeLegends[_0024i_00241553] = _0024self__00241555.customGameLegends[_0024i_00241553].myLegend;
							if (_0024i_00241553 < _0024self__00241555.customPlayerCount)
							{
								_0024self__00241555.DB.activePlayers[_0024i_00241553] = _0024self__00241555.customGameLegends[_0024i_00241553].playerStatus;
							}
							else
							{
								_0024self__00241555.DB.activePlayers[_0024i_00241553] = PlayerStatus.empty;
							}
							_0024self__00241555.DB.activeTeams[_0024i_00241553] = _0024self__00241555.customGameLegends[_0024i_00241553].team;
							_0024self__00241555.DB.legendPowers[_0024i_00241553] = _0024self__00241555.customGameLegends[_0024i_00241553].legendPowers;
							_0024self__00241555.DB.handicap[_0024i_00241553] = _0024self__00241555.customGameLegends[_0024i_00241553].handicap;
						}
						_0024self__00241555.wipe = true;
						_0024self__00241555.lockInput = true;
						_0024self__00241555.fadeMusic = true;
						result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
						break;
					}
					_0024self__00241555.invalidGameWarning = 1f;
					_0024self__00241555.soundPool.Play(5);
					goto IL_0412;
				case 2:
					SceneManager.LoadScene("main");
					goto IL_0412;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0412:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal MenuBrain _0024self__00241556;

		public _0024startCustomGame_00241551(MenuBrain self_)
		{
			_0024self__00241556 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241556);
		}
	}

	public Transform privacyPolicy;

	public Transform bottomRight;

	public TextMesh CloudDataTransfer_Load;

	public GameObject[] iosOnlyButtons;

	public GameObject[] androidOnlyButtons;

	public TextMesh[] detailsText;

	public Transform detailButtonGroup;

	public Transform editDetailsText;

	public Transform startBattle;

	public TextMesh[] cancelText;

	public LayerMask customLegendMask;

	public int selectedMap;

	public int[] twoPlayerMaps;

	public int[] threePlayerMaps;

	public int[] fourPlayerMaps;

	public TextMesh[] playerCountText;

	public Transform customDetailsRoot;

	public Transform customDetailsScaleRoot;

	public Transform customMapRoot;

	public Transform customMapScaleRoot;

	public Transform mapDescriptionWindow;

	public Transform boostButton;

	public Unit[] miniHeroes;

	public Transform miniHeroGroup;

	public GameObject mapNodePrefab;

	public GameObject mapNodePrefab2;

	public GameObject mapLinePrefab;

	public GameObject mapLinePrefab2;

	public GameObject emptyGroupPrefab;

	public Transform missionMapRoot;

	public bool showLegendSelect;

	public Transform legendSelectMenuScaleRoot;

	public Transform legendSelectMenuRoot;

	public Transform mapSelectMenuRoot;

	public Transform mapSelectMenuScaleRoot;

	public Transform toastScaleRoot;

	public Transform side;

	public AudioSource music;

	public GameObject DBPrefab;

	public Database DB;

	public Database DB_Cloud;

	private float warmupTimer;

	public Camera cameraLens;

	public Transform lostFrontierText;

	public Renderer lostFrontierTextRenderer;

	public Transform lostFrontierTextAnchor;

	public Transform lostFrontierArtAnchor;

	public Renderer lostFrontierArt;

	private GameObject tempGO;

	private float dragFactor;

	public Transform spinny3;

	public Renderer spinny3Renderer;

	public bool showTapToContinue;

	public bool zoom;

	public bool showLostFrontier;

	public float defaultOrthoSize;

	public Renderer tapToContinueText;

	public bool showMainMenu;

	public Transform[] mainMenuTransforms;

	private float swipeSpeed;

	private bool legendSelected;

	private bool fadeMiddleLegend;

	public int IAPbuttonState;

	public SoundMachine soundPool;

	private float fadeSpeed;

	public bool fade;

	public bool wipe;

	public Renderer fader;

	public Transform wiper;

	public AudioSource[] speakers;

	private int nextSpeaker;

	private int TouchCount;

	private int previousFrameTouchCount;

	public LayerMask menuMask;

	public LayerMask mapMask;

	private Ray ray;

	public RaycastHit hit;

	private Vector2 contactPosition;

	private bool dragMode;

	private float draggingThreshold;

	private float swipeThreshold;

	private Vector2 TouchPosition;

	public bool partialDim;

	private bool performedSwipe;

	private bool showMissionSelect;

	private Vector3 mapStartPosition;

	private Vector3 mapTargetPosition;

	public Transform testObject;

	private bool editingLegendDetails;

	public CustomGameLegendSlot selectedCustomLegend;

	public MyButton[] mainMenuButtons;

	private bool lockInput;

	public Texture2D[] portraitArt;

	public LegendEnum[] validLegendList;

	public int selectedLegendSlot;

	public Transform[] legendSelectPortraits;

	public Renderer[] legendSelectPortraitRenderers;

	public TextMesh[] legendNameText;

	public bool swipingLeft;

	public bool swipingRight;

	public TextMesh legendLevelText;

	public TextPrint descriptionTextPrint;

	private bool storyMode;

	private bool challengeMode;

	private bool legendMode;

	public Transform boostButtonRoot;

	public Sprite lockedMapSprite;

	private int totalMapNodes;

	private MapNode selectedMapNode;

	public TextMesh[] chapterText;

	public TextPrint mapTextPrint;

	public bool cinematicMode;

	public int currentCinematicStep;

	public int activeCinematic;

	public PortraitSlotBits[] portraitSlots;

	public AudioSource musicSpeaker;

	public bool fadeMusic;

	public Transform selectMissionText;

	public Transform chapterTextRoot;

	public Transform mapCancelButtonRoot;

	public Collider IAPCollisionC;

	public Transform priceRoot;

	public Transform[] boosters;

	public MyButton IAPButtonAnimation;

	public bool purchaseProcessing;

	public Transform processingRoot;

	public Transform spinny;

	public Transform spinny2;

	public Renderer spinny2Renderer;

	private bool restoringPurchases;

	private bool showOptionsMenu;

	public int customPlayerCount;

	private bool settingUpCustomGame;

	private bool madeGrid;

	public TextMesh[] volumeText;

	public Transform optionsRoot;

	public Transform optionsScaleRoot;

	public Transform cancelButtonRoot;

	public Renderer purchaseSuccess;

	public TextMesh purchaseText;

	public Collider restorePurchaseCollider;

	public MyButton restoreButtonAnimation;

	public MyButton iCloudButton;

	public Renderer iCloudText;

	public bool showToastWindow;

	public Transform toastAnimator;

	public TextPrint toastField;

	public TextMesh[] toastTitleText;

	public Transform customMapParent;

	public GameObject tilePrefab;

	public Grid grid;

	public Transform worldBorderSW;

	public Transform worldBorderNE;

	public LayerMask neighborSearchMask;

	public GameObject[] buildingPrefabs;

	public Transform[] mapDisplayBounds;

	private Tile tempTile;

	public MyButton selectMapButton;

	public Transform previousMap;

	public Transform nextMap;

	public Transform legendSlotGroup;

	public CustomGameLegendSlot[] customGameLegends;

	public MyButton startCustomGameButton;

	public bool[] countedTeams;

	private float invalidGameWarning;

	public Transform invalidGameText;

	public MenuBrain()
	{
		dragFactor = 0.016f;
		defaultOrthoSize = 3.5f;
		swipeSpeed = 2f;
		fadeSpeed = 0.7f;
		activeCinematic = -1;
		customPlayerCount = 2;
	}

	public virtual void Awake()
	{
		if (Time.timeScale != 1f)
		{
			Time.timeScale = 1f;
		}
		UnityEngine.Object.Destroy(iosOnlyButtons[0]);
		UnityEngine.Object.Destroy(iosOnlyButtons[1]);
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
		if ((bool)GameObject.Find("DATABASE_CLOUD"))
		{
			DB_Cloud = (Database)GameObject.Find("DATABASE_CLOUD").GetComponent(typeof(Database));
		}
		cameraLens.orthographicSize = defaultOrthoSize - 1f;
		float num = Screen.width;
		float num2 = Screen.height;
		float num3 = num / num2;
		float num4 = (num3 - 1.778706f) * -1f;
		if (!(num4 >= 0.001f))
		{
			num4 = 0f;
		}
		num4 /= 0.4446768f;
		float x = -0.5f * num4;
		Vector3 localPosition = lostFrontierArtAnchor.localPosition;
		float num5 = (localPosition.x = x);
		Vector3 vector = (lostFrontierArtAnchor.localPosition = localPosition);
		float x2 = 2.9f * num4;
		Vector3 localPosition2 = lostFrontierTextAnchor.localPosition;
		float num6 = (localPosition2.x = x2);
		Vector3 vector3 = (lostFrontierTextAnchor.localPosition = localPosition2);
		float x3 = 1f - num4 * 0.26f;
		Vector3 localScale = legendSelectMenuRoot.localScale;
		float num7 = (localScale.x = x3);
		Vector3 vector5 = (legendSelectMenuRoot.localScale = localScale);
		float x4 = legendSelectMenuRoot.localScale.x;
		Vector3 localScale2 = legendSelectMenuRoot.localScale;
		float num8 = (localScale2.y = x4);
		Vector3 vector7 = (legendSelectMenuRoot.localScale = localScale2);
		float x5 = legendSelectMenuRoot.localScale.x;
		Vector3 localScale3 = legendSelectMenuRoot.localScale;
		float num9 = (localScale3.z = x5);
		Vector3 vector9 = (legendSelectMenuRoot.localScale = localScale3);
		mapSelectMenuRoot.localScale = legendSelectMenuRoot.localScale;
		optionsScaleRoot.localScale = legendSelectMenuRoot.localScale;
		toastScaleRoot.localScale = legendSelectMenuRoot.localScale;
		customMapScaleRoot.localScale = legendSelectMenuRoot.localScale;
		customDetailsScaleRoot.localScale = legendSelectMenuRoot.localScale;
		draggingThreshold = num * 0.03f;
		swipeThreshold = num * 0.08f;
		dragFactor = 12.5f / num;
		// Menu music. The "Music" AudioSource is serialized with a direct scene
		// reference to menu.mp3, but a direct reference to a Resources asset does not
		// always survive the AssetRipper reconstruction / player build. When it does
		// not, the clip is null and the main menu is silent, while the in-game legend
		// tracks (which go through Resources.Load) still play. Fall back to
		// Resources.Load, and make sure the volume is not zeroed by a stale options
		// value, so the menu soundtrack is always audible.
		if (!music)
		{
			music = GetComponent<AudioSource>();
		}
		if ((bool)music)
		{
			if (!music.clip)
			{
				music.clip = (AudioClip)Resources.Load("Music/menu");
			}
			if (!(DB.musicVolume > 0f))
			{
				DB.musicVolume = 1f;
			}
			if (!(DB.masterVolume > 0f))
			{
				DB.masterVolume = 1f;
			}
			music.volume = 0.35f * DB.musicVolume * DB.masterVolume;
			music.loop = true;
			music.Play();
		}
		legendSelectMenuScaleRoot.localScale = new Vector3(0f, 0f, 0f);
		int num10 = -15;
		Vector3 localPosition3 = legendSelectMenuScaleRoot.localPosition;
		float num11 = (localPosition3.z = num10);
		Vector3 vector11 = (legendSelectMenuScaleRoot.localPosition = localPosition3);
		side.position = cameraLens.ViewportToWorldPoint(new Vector3(0f, 0.5f, 0f));
		bottomRight.position = cameraLens.ViewportToWorldPoint(new Vector3(1f, 0f, 0f));
		if (DB.returningFromStoryMode)
		{
			DB.returningFromStoryMode = false;
			DB.unlockPerks();
			saveAndUpdateCloud();
			warmupTimer = 10f;
			cameraLens.orthographicSize = defaultOrthoSize;
			StartCoroutine_Auto(forceStoryMap());
			StartCoroutine_Auto(levelUpToast(1f));
		}
		else if (DB.returningFromChallengeMode)
		{
			DB.returningFromChallengeMode = false;
			DB.unlockPerks();
			saveAndUpdateCloud();
			warmupTimer = 10f;
			cameraLens.orthographicSize = defaultOrthoSize;
			StartCoroutine_Auto(forceChallengeMap());
			StartCoroutine_Auto(levelUpToast(1f));
		}
		DB.unlockStoryMode();
	}

	public virtual void saveAndUpdateCloud()
	{
		DB.save(false);
		if ((bool)DB_Cloud)
		{
			updateCloudDB();
		}
	}

	public virtual IEnumerator forceStoryMap()
	{
		return new _0024forceStoryMap_00241382(this).GetEnumerator();
	}

	public virtual IEnumerator levelUpToast(float initialDelay)
	{
		return new _0024levelUpToast_00241532(initialDelay, this).GetEnumerator();
	}

	public virtual IEnumerator forceChallengeMap()
	{
		return new _0024forceChallengeMap_00241389(this).GetEnumerator();
	}

	// Patch notes: the options menu is a 3D raycast UI with no EventSystem, so the
	// button and the scrollable panel are drawn with IMGUI on top of it.
	public virtual void OnGUI()
	{
		if (showOptionsMenu && !PatchNotes.IsOpen)
		{
			if (GUI.Button(new Rect(Screen.width - 190f, Screen.height - 90f, 170f, 60f), "Patch Notes"))
			{
				PatchNotes.Toggle();
			}
		}
		PatchNotes.Draw();

                // Online multiplayer entry point. Drawn with IMGUI so the existing
                // 3D menu scene needs no edits.
                if (showMainMenu && !NetSession.Active && NetLobby.Instance == null)
                {
                        if (GUI.Button(new Rect(Screen.width - 190f, Screen.height - 160f, 170f, 60f), "Online Multiplayer"))
                        {
                                NetLobby lobby = NetLobby.Ensure(this);
                                lobby.OpenMenu();
                        }
                }
        }

        /// <summary>
        /// Host: open the EXISTING Custom Game screen so the host configures the
        /// online match with the same map picker and parameters as hotseat.
        /// </summary>
        public void OpenCustomGameForOnline()
        {
                if (!madeGrid)
                {
                        generateGrid();
                        madeGrid = true;
                }
                partialDim = true;
                showMainMenu = false;
                customMapRoot.localPosition = new Vector3(customMapRoot.localPosition.x, customMapRoot.localPosition.y, 0f);
                settingUpCustomGame = true;
                displayMap();
	}

	public virtual void Update()
	{
		StartCoroutine_Auto(executeIAP());
		if (!(warmupTimer >= 5f))
		{
			warmupTimer += Time.deltaTime;
			if (!(warmupTimer <= 5f))
			{
				warmupTimer = 5f;
			}
		}
		if (!(warmupTimer <= 1.5f) && !(warmupTimer >= 10f))
		{
			showLostFrontier = true;
		}
		if (!(warmupTimer <= 4.5f) && !(warmupTimer >= 10f))
		{
			showTapToContinue = true;
		}
		if (!lockInput)
		{
			PlayerInput();
		}
		faderAnimation();
		UIAnimation();
		animatePortraits();
		FadeMusic();
		for (int i = 0; i < Extensions.get_length((Array)miniHeroes); i++)
		{
			miniHeroes[i].mapUpdate();
		}
		if ((bool)DB_Cloud && DB_Cloud.cloudReady && spinny3Renderer.enabled)
		{
			spinny3Renderer.enabled = false;
		}
		if (CloudDataTransfer_Load.text != "_")
		{
			string text = CloudDataTransfer_Load.text;
			DB.load(text);
			CloudDataTransfer_Load.text = "_";
		}
	}

	public virtual IEnumerator executeIAP()
	{
		return new _0024executeIAP_00241489(this).GetEnumerator();
	}

	public virtual void PlayerInput()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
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
				mapStartPosition = missionMapRoot.localPosition;
			}
			if (showLegendSelect && !performedSwipe && !(Mathf.Abs(contactPosition.x - TouchPosition.x) <= swipeThreshold))
			{
				performedSwipe = true;
				if (!(TouchPosition.x <= contactPosition.x))
				{
					StartCoroutine_Auto(swipeRight());
				}
				else if (!(TouchPosition.x >= contactPosition.x))
				{
					StartCoroutine_Auto(swipeLeft());
				}
			}
			if (!showToastWindow && IAPbuttonState != 2 && !cinematicMode && showMissionSelect && !(Vector2.Distance(TouchPosition, contactPosition) <= draggingThreshold))
			{
				dragMode = true;
				chapterText[0].text = string.Empty;
				chapterText[1].text = string.Empty;
				mapTextPrint.printText(string.Empty);
				if ((bool)selectedMapNode)
				{
					selectedMapNode.hideScore();
				}
			}
			if (dragMode)
			{
				Vector2 vector = TouchPosition - contactPosition;
				mapTargetPosition = mapStartPosition - new Vector3(0f - vector.x, 0f, vector.y) * dragFactor;
			}
		}
		else
		{
			if (TouchCount != 0 || !flag2)
			{
				return;
			}
			if (showToastWindow)
			{
				if (DB.levelsGained > 0)
				{
					StartCoroutine_Auto(levelUpToast(0f));
					return;
				}
				soundPool.Play(0);
				showToastWindow = false;
				return;
			}
			if (cinematicMode)
			{
				currentCinematicStep++;
				executeCinematicStep();
				soundPool.Play(0);
				return;
			}
			if (showMissionSelect && dragMode)
			{
				dragMode = false;
				if (!legendMode)
				{
					float f = mapTargetPosition.x / 3f;
					f = Mathf.Round(f);
					mapTargetPosition.x = f * 3f;
				}
				else
				{
					float f = mapTargetPosition.x / 2f;
					f = Mathf.Round(f);
					mapTargetPosition.x = f * 2f;
				}
				Vector3 origin = new Vector3(0f, 3f, 0f);
				origin.x = missionMapRoot.localPosition.x - mapTargetPosition.x;
				origin.z = missionMapRoot.localPosition.z;
				Vector3 direction = new Vector3(0f, -1f, 0f);
				if (Physics.Raycast(origin, direction, out hit, 10f, mapMask))
				{
					MapNode whichMapNode = (MapNode)hit.transform.GetComponent(typeof(MapNode));
					selectMapNode(whichMapNode, false);
				}
				return;
			}
			if (performedSwipe)
			{
				performedSwipe = false;
				return;
			}
			if (!(warmupTimer >= 10f))
			{
				StartCoroutine_Auto(endWarmup());
				return;
			}
			if (settingUpCustomGame)
			{
				ray = cameraLens.ScreenPointToRay(TouchPosition);
				if (editingLegendDetails)
				{
					if (Physics.Raycast(ray, out hit, 10f, menuMask))
					{
						Transform transform = hit.transform;
						if (transform.name == "BackToMap")
						{
							editingLegendDetails = false;
							selectedCustomLegend.selected = false;
							selectedCustomLegend.updateInfo();
							selectedCustomLegend = null;
							soundPool.Play(0);
							float y = 2.31f;
							Vector3 localPosition = editDetailsText.localPosition;
							float num = (localPosition.y = y);
							Vector3 vector2 = (editDetailsText.localPosition = localPosition);
							float y2 = -2.76f;
							Vector3 localPosition2 = startBattle.localPosition;
							float num2 = (localPosition2.y = y2);
							Vector3 vector4 = (startBattle.localPosition = localPosition2);
							cancelText[0].text = "Cancel";
							cancelText[1].text = "Cancel";
						}
						else if (transform.name == "RightArrow_1" || transform.name == "LeftArrow_1")
						{
							soundPool.Play(0);
							if (selectedCustomLegend.playerStatus == PlayerStatus.player)
							{
								selectedCustomLegend.playerStatus = PlayerStatus.AI;
							}
							else
							{
								selectedCustomLegend.playerStatus = PlayerStatus.player;
							}
							updateDetailText();
						}
						else if (transform.name == "RightArrow_3" || transform.name == "LeftArrow_3")
						{
							soundPool.Play(0);
							if (selectedCustomLegend.legendPowers == LegendPowerSetting.normal)
							{
								selectedCustomLegend.legendPowers = LegendPowerSetting.off;
							}
							else
							{
								selectedCustomLegend.legendPowers = LegendPowerSetting.normal;
							}
							updateDetailText();
						}
						else if (transform.name == "RightArrow_4")
						{
							soundPool.Play(0);
							if (selectedCustomLegend.handicap < 20)
							{
								selectedCustomLegend.handicap++;
							}
							updateDetailText();
						}
						else if (transform.name == "LeftArrow_4")
						{
							soundPool.Play(0);
							if (selectedCustomLegend.handicap > 0)
							{
								selectedCustomLegend.handicap--;
							}
							updateDetailText();
						}
						else if (transform.name == "RightArrow_2")
						{
							soundPool.Play(0);
							selectedCustomLegend.team++;
							if (selectedCustomLegend.team == 5)
							{
								selectedCustomLegend.team = 1;
							}
							updateDetailText();
						}
						else if (transform.name == "LeftArrow_2")
						{
							soundPool.Play(0);
							selectedCustomLegend.team--;
							if (selectedCustomLegend.team == 0)
							{
								selectedCustomLegend.team = 4;
							}
							updateDetailText();
						}
						else if (transform.name == "RightArrow_0")
						{
							soundPool.Play(0);
							selectedCustomLegend.myLegend++;
							if (selectedCustomLegend.myLegend == (LegendEnum)Extensions.get_length((Array)DB.legends))
							{
								selectedCustomLegend.myLegend = LegendEnum.Johnny;
							}
							bool flag3 = false;
							while (!flag3)
							{
								if (DB.legends[(int)selectedCustomLegend.myLegend].level == 0)
								{
									selectedCustomLegend.myLegend++;
									if (selectedCustomLegend.myLegend == (LegendEnum)Extensions.get_length((Array)DB.legends))
									{
										selectedCustomLegend.myLegend = LegendEnum.Johnny;
									}
								}
								else
								{
									flag3 = true;
								}
							}
							selectedCustomLegend.updateInfo();
						}
						else if (transform.name == "LeftArrow_0")
						{
							soundPool.Play(0);
							selectedCustomLegend.myLegend--;
							if (selectedCustomLegend.myLegend == (LegendEnum)(-1))
							{
								selectedCustomLegend.myLegend = (LegendEnum)(Extensions.get_length((Array)DB.legends) - 1);
							}
							bool flag3 = false;
							while (!flag3)
							{
								if (DB.legends[(int)selectedCustomLegend.myLegend].level == 0)
								{
									selectedCustomLegend.myLegend--;
									if (selectedCustomLegend.myLegend == (LegendEnum)(-1))
									{
										selectedCustomLegend.myLegend = (LegendEnum)(Extensions.get_length((Array)DB.legends) - 1);
									}
								}
								else
								{
									flag3 = true;
								}
							}
							selectedCustomLegend.updateInfo();
						}
					}
				}
				else if (!editingLegendDetails && Physics.Raycast(ray, out hit, 10f, customLegendMask))
				{
					editingLegendDetails = true;
					selectedCustomLegend = (CustomGameLegendSlot)hit.transform.GetComponent(typeof(CustomGameLegendSlot));
					selectedCustomLegend.selected = true;
					updateDetailText();
					soundPool.Play(2);
					int num3 = 50;
					Vector3 localPosition3 = editDetailsText.localPosition;
					float num4 = (localPosition3.y = num3);
					Vector3 vector6 = (editDetailsText.localPosition = localPosition3);
					int num5 = -50;
					Vector3 localPosition4 = startBattle.localPosition;
					float num6 = (localPosition4.y = num5);
					Vector3 vector8 = (startBattle.localPosition = localPosition4);
					cancelText[0].text = "Back";
					cancelText[1].text = "Back";
				}
				else if (Physics.Raycast(ray, out hit, 10f, menuMask))
				{
					Transform transform = hit.transform;
					if (transform.name == "Cancel")
					{
						StartCoroutine_Auto(cancelToMain());
					}
					else if (transform.name == "StartBattle")
					{
						StartCoroutine_Auto(startCustomGame());
					}
					else if (transform.name == "BackToMap")
					{
						backToMap();
					}
					else if (transform.name == "LeftArrow_Players")
					{
						// Online: the host fixed the player count when creating the room.
						if (NetSession.Active)
						{
							return;
						}
						soundPool.Play(0);
						customPlayerCount--;
						if (customPlayerCount == 1)
						{
							customPlayerCount = 4;
						}
						selectedMap = 0;
						displayMap();
						playerCountText[0].text = "Players : " + customPlayerCount.ToString();
						playerCountText[1].text = playerCountText[0].text;
					}
					else if (transform.name == "RightArrow_Players")
					{
						// Online: the host fixed the player count when creating the room.
						if (NetSession.Active)
						{
							return;
						}
						soundPool.Play(0);
						customPlayerCount++;
						if (customPlayerCount == 5)
						{
							customPlayerCount = 2;
						}
						selectedMap = 0;
						displayMap();
						playerCountText[0].text = "Players : " + customPlayerCount.ToString();
						playerCountText[1].text = playerCountText[0].text;
					}
					else if (transform.name == "LeftArrow_Map")
					{
						soundPool.Play(0);
						selectedMap--;
						if (selectedMap < 0)
						{
							if (customPlayerCount == 2)
							{
								selectedMap = Extensions.get_length((Array)twoPlayerMaps) - 1;
							}
							else if (customPlayerCount == 3)
							{
								selectedMap = Extensions.get_length((Array)threePlayerMaps) - 1;
							}
							else if (customPlayerCount == 4)
							{
								selectedMap = Extensions.get_length((Array)fourPlayerMaps) - 1;
							}
						}
						displayMap();
					}
					else if (transform.name == "RightArrow_Map")
					{
						soundPool.Play(0);
						selectedMap++;
						if (customPlayerCount == 2 && selectedMap == Extensions.get_length((Array)twoPlayerMaps))
						{
							selectedMap = 0;
						}
						else if (customPlayerCount == 3 && selectedMap == Extensions.get_length((Array)threePlayerMaps))
						{
							selectedMap = 0;
						}
						else if (customPlayerCount == 4 && selectedMap == Extensions.get_length((Array)fourPlayerMaps))
						{
							selectedMap = 0;
						}
						displayMap();
					}
					else if (transform.name == "ContinueButton")
					{
						StartCoroutine_Auto(hitSelectMap());
					}
				}
				if (Physics.Raycast(ray, out hit, 10f, mapMask))
				{
					MapNode whichMapNode = (MapNode)hit.transform.GetComponent(typeof(MapNode));
					selectMapNode(whichMapNode, true);
				}
				return;
			}
			if (showMissionSelect)
			{
				ray = cameraLens.ScreenPointToRay(TouchPosition);
				if (Physics.Raycast(ray, out hit, 10f, menuMask))
				{
					Transform transform = hit.transform;
					if (transform.name == "JSBoostButton")
					{
						StartCoroutine_Auto(centerIAPButton());
					}
					else
					{
						StartCoroutine_Auto(cancelToLegendSelect());
					}
				}
				if (Physics.Raycast(ray, out hit, 10f, mapMask))
				{
					MapNode whichMapNode = (MapNode)hit.transform.GetComponent(typeof(MapNode));
					selectMapNode(whichMapNode, true);
				}
				return;
			}
			if (showLegendSelect)
			{
				ray = cameraLens.ScreenPointToRay(TouchPosition);
				if (Physics.Raycast(ray, out hit, 10f, menuMask))
				{
					Transform transform = hit.transform;
					if (transform.name == "SwipeLeft")
					{
						StartCoroutine_Auto(swipeLeft());
					}
					else if (transform.name == "SwipeRight")
					{
						StartCoroutine_Auto(swipeRight());
					}
					else if (transform.name == "Select")
					{
						StartCoroutine_Auto(selectLegend());
					}
					else if (transform.name == "Cancel")
					{
						StartCoroutine_Auto(cancelToMain());
					}
				}
				return;
			}
			if (showOptionsMenu)
			{
				ray = cameraLens.ScreenPointToRay(TouchPosition);
				if (restoringPurchases || !Physics.Raycast(ray, out hit, 10f, menuMask))
				{
					return;
				}
				Transform transform = hit.transform;
				if (transform.name == "Cancel" && !restoringPurchases)
				{
					StartCoroutine_Auto(cancelToMain());
				}
				else if (transform.name == "LeftArrow")
				{
					soundPool.Play(0);
					if (!(DB.musicVolume <= 0f))
					{
						DB.musicVolume -= 0.1f;
						DB.musicVolume = Mathf.Round(DB.musicVolume * 10f) / 10f;
						music.volume = 0.35f * DB.musicVolume * DB.masterVolume;
					}
					updateOptionsMenu();
				}
				else if (transform.name == "RightArrow")
				{
					soundPool.Play(0);
					if (!(DB.musicVolume >= 1f))
					{
						DB.musicVolume += 0.1f;
						DB.musicVolume = Mathf.Round(DB.musicVolume * 10f) / 10f;
						music.volume = 0.35f * DB.musicVolume * DB.masterVolume;
					}
					updateOptionsMenu();
				}
				else if (transform.name == "RightArrow2")
				{
					if (!(DB.SFXVolume >= 1f))
					{
						DB.SFXVolume += 0.1f;
						DB.SFXVolume = Mathf.Round(DB.SFXVolume * 10f) / 10f;
					}
					soundPool.Play(0);
					updateOptionsMenu();
				}
				else if (transform.name == "LeftArrow2")
				{
					if (!(DB.SFXVolume <= 0f))
					{
						DB.SFXVolume -= 0.1f;
						DB.SFXVolume = Mathf.Round(DB.SFXVolume * 10f) / 10f;
					}
					soundPool.Play(0);
					updateOptionsMenu();
				}
				else if (transform.name == "RestoreIAP")
				{
					soundPool.Play(0);
					restoreButtonAnimation.press();
					restoringPurchases = true;
					spinny2Renderer.enabled = true;
				}
				else if (transform.name == "iCloud" && DB_Cloud.cloudReady)
				{
					StartCoroutine_Auto(hitCloud());
				}
				else if (transform.name == "Privacy")
				{
					MonoBehaviour.print("privacy");
					Application.OpenURL("http://www.mikamobile.com/privacy-policy/");
				}
				return;
			}
			ray = cameraLens.ScreenPointToRay(TouchPosition);
			if (Physics.Raycast(ray, out hit, 10f, menuMask))
			{
				Transform transform = hit.transform;
				if (transform.name == "StoryMode")
				{
					StartCoroutine_Auto(hitStoryMode());
				}
				else if (transform.name == "Challenge")
				{
					StartCoroutine_Auto(hitChallengeMode());
				}
				else if (transform.name == "Custom")
				{
					StartCoroutine_Auto(hitCustom());
				}
				else if (transform.name == "Legends")
				{
					StartCoroutine_Auto(hitLegends());
				}
				else if (transform.name == "Options")
				{
					StartCoroutine_Auto(hitOptions());
				}
			}
		}
	}

	public virtual void faderAnimation()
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
		if (wipe)
		{
			float x = wiper.position.x - Time.deltaTime * 70f;
			Vector3 position = wiper.position;
			float num3 = (position.x = x);
			Vector3 vector = (wiper.position = position);
			if (!(wiper.position.x >= 0f))
			{
				int num4 = 0;
				Vector3 position2 = wiper.position;
				float num5 = (position2.x = num4);
				Vector3 vector3 = (wiper.position = position2);
			}
		}
	}

	public virtual void UIAnimation()
	{
		if (!(invalidGameWarning <= 0f))
		{
			invalidGameWarning -= Time.deltaTime;
			float z = -2.09f;
			Vector3 localPosition = invalidGameText.localPosition;
			float num = (localPosition.z = z);
			Vector3 vector = (invalidGameText.localPosition = localPosition);
		}
		else if (!(invalidGameWarning > 0f) && invalidGameText.localPosition.z != -50f)
		{
			int num2 = -50;
			Vector3 localPosition2 = invalidGameText.localPosition;
			float num3 = (localPosition2.z = num2);
			Vector3 vector3 = (invalidGameText.localPosition = localPosition2);
		}
		if ((bool)selectedCustomLegend && !(detailButtonGroup.localPosition.y >= 0.1f))
		{
			float y = Mathf.Lerp(detailButtonGroup.localPosition.y, 0.1f, 14f * Time.deltaTime);
			Vector3 localPosition3 = detailButtonGroup.localPosition;
			float num4 = (localPosition3.y = y);
			Vector3 vector5 = (detailButtonGroup.localPosition = localPosition3);
		}
		else if (selectedCustomLegend == null && !(detailButtonGroup.localPosition.y <= -10f))
		{
			float y2 = Mathf.Lerp(detailButtonGroup.localPosition.y, -10f, 14f * Time.deltaTime);
			Vector3 localPosition4 = detailButtonGroup.localPosition;
			float num5 = (localPosition4.y = y2);
			Vector3 vector7 = (detailButtonGroup.localPosition = localPosition4);
		}
		if (showToastWindow)
		{
			if (toastScaleRoot.localPosition.z != 0f)
			{
				int num6 = 0;
				Vector3 localPosition5 = toastScaleRoot.localPosition;
				float num7 = (localPosition5.z = num6);
				Vector3 vector9 = (toastScaleRoot.localPosition = localPosition5);
			}
			if (!(toastAnimator.localScale.x >= 1f))
			{
				float x = Mathf.Lerp(toastAnimator.localScale.x, 1f, Time.deltaTime * 14f);
				Vector3 localScale = toastAnimator.localScale;
				float num8 = (localScale.x = x);
				Vector3 vector11 = (toastAnimator.localScale = localScale);
				float x2 = toastAnimator.localScale.x;
				Vector3 localScale2 = toastAnimator.localScale;
				float num9 = (localScale2.y = x2);
				Vector3 vector13 = (toastAnimator.localScale = localScale2);
				float x3 = toastAnimator.localScale.x;
				Vector3 localScale3 = toastAnimator.localScale;
				float num10 = (localScale3.z = x3);
				Vector3 vector15 = (toastAnimator.localScale = localScale3);
			}
		}
		else if (!showToastWindow)
		{
			if (toastScaleRoot.localPosition.z != -50f)
			{
				int num11 = -50;
				Vector3 localPosition6 = toastScaleRoot.localPosition;
				float num12 = (localPosition6.z = num11);
				Vector3 vector17 = (toastScaleRoot.localPosition = localPosition6);
			}
			if (!(toastAnimator.localScale.x <= 0f))
			{
				toastAnimator.localScale = new Vector3(0f, 0f, 0f);
			}
		}
		spinny.Rotate(new Vector3(0f, 0f, -360f * Time.deltaTime));
		if (spinny2 != null)
		{
			spinny2.Rotate(new Vector3(0f, 0f, -360f * Time.deltaTime));
		}
		if (spinny3 != null)
		{
			spinny3.Rotate(new Vector3(0f, 0f, -360f * Time.deltaTime));
		}
		if (purchaseSuccess.enabled)
		{
			float a = purchaseSuccess.material.color.a - Time.deltaTime * 4f;
			Color color = purchaseSuccess.material.color;
			float num13 = (color.a = a);
			Color color2 = (purchaseSuccess.material.color = color);
			if (!(purchaseSuccess.material.color.a > 0f))
			{
				int num14 = 0;
				Color color4 = purchaseSuccess.material.color;
				float num15 = (color4.a = num14);
				Color color5 = (purchaseSuccess.material.color = color4);
				purchaseSuccess.enabled = false;
			}
		}
		if (IAPbuttonState == 2)
		{
			boostButton.localPosition = Vector3.Lerp(boostButton.localPosition, new Vector3(0f, 0.7f, 0f), Time.deltaTime * 14f);
			boostButton.localScale = Vector3.Lerp(boostButton.localScale, new Vector3(1f, 1f, 1f), Time.deltaTime * 14f);
		}
		else if (IAPbuttonState == 1)
		{
			boostButton.localPosition = Vector3.Lerp(boostButton.localPosition, new Vector3(4.52f, 2.91f, 0f), Time.deltaTime * 14f);
			boostButton.localScale = Vector3.Lerp(boostButton.localScale, new Vector3(0.8f, 0.8f, 0.8f), Time.deltaTime * 14f);
		}
		else if (IAPbuttonState == 0)
		{
			boostButton.localPosition = new Vector3(4.52f, -50f, 0f);
			boostButton.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		}
		if (cinematicMode)
		{
			float x4 = Mathf.Lerp(chapterTextRoot.localScale.x, 1.4f, Time.deltaTime * 10f);
			Vector3 localScale4 = chapterTextRoot.localScale;
			float num16 = (localScale4.x = x4);
			Vector3 vector19 = (chapterTextRoot.localScale = localScale4);
			float x5 = chapterTextRoot.localScale.x;
			Vector3 localScale5 = chapterTextRoot.localScale;
			float num17 = (localScale5.y = x5);
			Vector3 vector21 = (chapterTextRoot.localScale = localScale5);
			float x6 = chapterTextRoot.localScale.x;
			Vector3 localScale6 = chapterTextRoot.localScale;
			float num18 = (localScale6.z = x6);
			Vector3 vector23 = (chapterTextRoot.localScale = localScale6);
		}
		if (showMissionSelect)
		{
			if (!(mapTargetPosition.x <= 0f))
			{
				mapTargetPosition.x = 0f;
			}
			if (legendMode)
			{
				if (!(mapTargetPosition.x >= (float)((DB.maxLevel - 1) * -2)))
				{
					mapTargetPosition.x = (DB.maxLevel - 1) * -2;
				}
			}
			else if (!(mapTargetPosition.x >= (float)((totalMapNodes - 1) * -3)))
			{
				mapTargetPosition.x = (totalMapNodes - 1) * -3;
			}
			float x7 = Mathf.Lerp(missionMapRoot.localPosition.x, mapTargetPosition.x, 15f * Time.deltaTime);
			Vector3 localPosition7 = missionMapRoot.localPosition;
			float num19 = (localPosition7.x = x7);
			Vector3 vector25 = (missionMapRoot.localPosition = localPosition7);
		}
		if (fadeMiddleLegend && !(legendSelectPortraitRenderers[2].material.color.a <= 0f))
		{
			float a2 = legendSelectPortraitRenderers[2].material.color.a - Time.deltaTime * 4f * swipeSpeed;
			Color color7 = legendSelectPortraitRenderers[2].material.color;
			float num20 = (color7.a = a2);
			Color color8 = (legendSelectPortraitRenderers[2].material.color = color7);
			if (!(legendSelectPortraitRenderers[2].material.color.a > 0f))
			{
				int num21 = 0;
				Color color10 = legendSelectPortraitRenderers[2].material.color;
				float num22 = (color10.a = num21);
				Color color11 = (legendSelectPortraitRenderers[2].material.color = color10);
				legendSelectPortraitRenderers[2].enabled = false;
			}
		}
		if (legendSelected)
		{
			if (!(legendSelectPortraitRenderers[1].material.color.a <= 0f))
			{
				float a3 = legendSelectPortraitRenderers[1].material.color.a - Time.deltaTime * 6f * swipeSpeed;
				Color color13 = legendSelectPortraitRenderers[1].material.color;
				float num23 = (color13.a = a3);
				Color color14 = (legendSelectPortraitRenderers[1].material.color = color13);
				if (!(legendSelectPortraitRenderers[1].material.color.a > 0f))
				{
					int num24 = 0;
					Color color16 = legendSelectPortraitRenderers[1].material.color;
					float num25 = (color16.a = num24);
					Color color17 = (legendSelectPortraitRenderers[1].material.color = color16);
					legendSelectPortraitRenderers[1].enabled = false;
				}
			}
			if (!(legendSelectPortraitRenderers[3].material.color.a <= 0f))
			{
				float a4 = legendSelectPortraitRenderers[3].material.color.a - Time.deltaTime * 6f * swipeSpeed;
				Color color19 = legendSelectPortraitRenderers[3].material.color;
				float num26 = (color19.a = a4);
				Color color20 = (legendSelectPortraitRenderers[3].material.color = color19);
				if (!(legendSelectPortraitRenderers[3].material.color.a > 0f))
				{
					int num27 = 0;
					Color color22 = legendSelectPortraitRenderers[3].material.color;
					float num28 = (color22.a = num27);
					Color color23 = (legendSelectPortraitRenderers[3].material.color = color22);
					legendSelectPortraitRenderers[3].enabled = false;
				}
			}
			if (!(legendSelectPortraitRenderers[2].material.color.r <= 0.5f))
			{
				float r = legendSelectPortraitRenderers[2].material.color.r - Time.deltaTime * 3f;
				Color color25 = legendSelectPortraitRenderers[2].material.color;
				float num29 = (color25.r = r);
				Color color26 = (legendSelectPortraitRenderers[2].material.color = color25);
				if (!(legendSelectPortraitRenderers[2].material.color.r >= 0.5f))
				{
					float r2 = 0.5f;
					Color color28 = legendSelectPortraitRenderers[2].material.color;
					float num30 = (color28.r = r2);
					Color color29 = (legendSelectPortraitRenderers[2].material.color = color28);
				}
				float r3 = legendSelectPortraitRenderers[2].material.color.r;
				Color color31 = legendSelectPortraitRenderers[2].material.color;
				float num31 = (color31.g = r3);
				Color color32 = (legendSelectPortraitRenderers[2].material.color = color31);
				float r4 = legendSelectPortraitRenderers[2].material.color.r;
				Color color34 = legendSelectPortraitRenderers[2].material.color;
				float num32 = (color34.b = r4);
				Color color35 = (legendSelectPortraitRenderers[2].material.color = color34);
			}
		}
		if (swipingLeft)
		{
			float x8 = Mathf.Lerp(legendSelectPortraits[4].localScale.x, 0.7f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale7 = legendSelectPortraits[4].localScale;
			float num33 = (localScale7.x = x8);
			Vector3 vector27 = (legendSelectPortraits[4].localScale = localScale7);
			float x9 = legendSelectPortraits[4].localScale.x;
			Vector3 localScale8 = legendSelectPortraits[4].localScale;
			float num34 = (localScale8.y = x9);
			Vector3 vector29 = (legendSelectPortraits[4].localScale = localScale8);
			float x10 = legendSelectPortraits[4].localScale.x;
			Vector3 localScale9 = legendSelectPortraits[4].localScale;
			float num35 = (localScale9.z = x10);
			Vector3 vector31 = (legendSelectPortraits[4].localScale = localScale9);
			float x11 = Mathf.Lerp(legendSelectPortraits[4].localPosition.x, 2.75f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition8 = legendSelectPortraits[4].localPosition;
			float num36 = (localPosition8.x = x11);
			Vector3 vector33 = (legendSelectPortraits[4].localPosition = localPosition8);
			float z2 = Mathf.Lerp(legendSelectPortraits[4].localPosition.z, 0.39f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition9 = legendSelectPortraits[4].localPosition;
			float num37 = (localPosition9.z = z2);
			Vector3 vector35 = (legendSelectPortraits[4].localPosition = localPosition9);
			float x12 = Mathf.Lerp(legendSelectPortraits[1].localScale.x, 0.4f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale10 = legendSelectPortraits[1].localScale;
			float num38 = (localScale10.x = x12);
			Vector3 vector37 = (legendSelectPortraits[1].localScale = localScale10);
			float x13 = legendSelectPortraits[1].localScale.x;
			Vector3 localScale11 = legendSelectPortraits[1].localScale;
			float num39 = (localScale11.y = x13);
			Vector3 vector39 = (legendSelectPortraits[1].localScale = localScale11);
			float x14 = legendSelectPortraits[1].localScale.x;
			Vector3 localScale12 = legendSelectPortraits[1].localScale;
			float num40 = (localScale12.z = x14);
			Vector3 vector41 = (legendSelectPortraits[1].localScale = localScale12);
			float x15 = Mathf.Lerp(legendSelectPortraits[1].localPosition.x, -3.5f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition10 = legendSelectPortraits[1].localPosition;
			float num41 = (localPosition10.x = x15);
			Vector3 vector43 = (legendSelectPortraits[1].localPosition = localPosition10);
			float z3 = Mathf.Lerp(legendSelectPortraits[1].localPosition.z, 0.5f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition11 = legendSelectPortraits[1].localPosition;
			float num42 = (localPosition11.z = z3);
			Vector3 vector45 = (legendSelectPortraits[1].localPosition = localPosition11);
			float x16 = Mathf.Lerp(legendSelectPortraits[2].localScale.x, 0.7f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale13 = legendSelectPortraits[2].localScale;
			float num43 = (localScale13.x = x16);
			Vector3 vector47 = (legendSelectPortraits[2].localScale = localScale13);
			float x17 = legendSelectPortraits[2].localScale.x;
			Vector3 localScale14 = legendSelectPortraits[2].localScale;
			float num44 = (localScale14.y = x17);
			Vector3 vector49 = (legendSelectPortraits[2].localScale = localScale14);
			float x18 = legendSelectPortraits[2].localScale.x;
			Vector3 localScale15 = legendSelectPortraits[2].localScale;
			float num45 = (localScale15.z = x18);
			Vector3 vector51 = (legendSelectPortraits[2].localScale = localScale15);
			float x19 = Mathf.Lerp(legendSelectPortraits[2].localPosition.x, -2.75f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition12 = legendSelectPortraits[2].localPosition;
			float num46 = (localPosition12.x = x19);
			Vector3 vector53 = (legendSelectPortraits[2].localPosition = localPosition12);
			float z4 = Mathf.Lerp(legendSelectPortraits[2].localPosition.z, 0.39f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition13 = legendSelectPortraits[2].localPosition;
			float num47 = (localPosition13.z = z4);
			Vector3 vector55 = (legendSelectPortraits[2].localPosition = localPosition13);
			float r5 = Mathf.Lerp(legendSelectPortraitRenderers[2].material.color.r, 0.25f, Time.deltaTime * 6f * swipeSpeed);
			Color color37 = legendSelectPortraitRenderers[2].material.color;
			float num48 = (color37.r = r5);
			Color color38 = (legendSelectPortraitRenderers[2].material.color = color37);
			float r6 = legendSelectPortraitRenderers[2].material.color.r;
			Color color40 = legendSelectPortraitRenderers[2].material.color;
			float num49 = (color40.g = r6);
			Color color41 = (legendSelectPortraitRenderers[2].material.color = color40);
			float r7 = legendSelectPortraitRenderers[2].material.color.r;
			Color color43 = legendSelectPortraitRenderers[2].material.color;
			float num50 = (color43.b = r7);
			Color color44 = (legendSelectPortraitRenderers[2].material.color = color43);
			float x20 = Mathf.Lerp(legendSelectPortraits[3].localScale.x, 0.82f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale16 = legendSelectPortraits[3].localScale;
			float num51 = (localScale16.x = x20);
			Vector3 vector57 = (legendSelectPortraits[3].localScale = localScale16);
			float x21 = legendSelectPortraits[3].localScale.x;
			Vector3 localScale17 = legendSelectPortraits[3].localScale;
			float num52 = (localScale17.y = x21);
			Vector3 vector59 = (legendSelectPortraits[3].localScale = localScale17);
			float x22 = legendSelectPortraits[3].localScale.x;
			Vector3 localScale18 = legendSelectPortraits[3].localScale;
			float num53 = (localScale18.z = x22);
			Vector3 vector61 = (legendSelectPortraits[3].localScale = localScale18);
			float x23 = Mathf.Lerp(legendSelectPortraits[3].localPosition.x, 0f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition14 = legendSelectPortraits[3].localPosition;
			float num54 = (localPosition14.x = x23);
			Vector3 vector63 = (legendSelectPortraits[3].localPosition = localPosition14);
			float z5 = Mathf.Lerp(legendSelectPortraits[3].localPosition.z, 0.16f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition15 = legendSelectPortraits[3].localPosition;
			float num55 = (localPosition15.z = z5);
			Vector3 vector65 = (legendSelectPortraits[3].localPosition = localPosition15);
			float r8 = Mathf.Lerp(legendSelectPortraitRenderers[3].material.color.r, 0.5f, Time.deltaTime * 6f * swipeSpeed);
			Color color46 = legendSelectPortraitRenderers[3].material.color;
			float num56 = (color46.r = r8);
			Color color47 = (legendSelectPortraitRenderers[3].material.color = color46);
			float r9 = legendSelectPortraitRenderers[3].material.color.r;
			Color color49 = legendSelectPortraitRenderers[3].material.color;
			float num57 = (color49.g = r9);
			Color color50 = (legendSelectPortraitRenderers[3].material.color = color49);
			float r10 = legendSelectPortraitRenderers[3].material.color.r;
			Color color52 = legendSelectPortraitRenderers[3].material.color;
			float num58 = (color52.b = r10);
			Color color53 = (legendSelectPortraitRenderers[3].material.color = color52);
			if (!(legendSelectPortraitRenderers[1].material.color.a <= 0f))
			{
				float a5 = legendSelectPortraitRenderers[1].material.color.a - Time.deltaTime * 6f * swipeSpeed;
				Color color55 = legendSelectPortraitRenderers[1].material.color;
				float num59 = (color55.a = a5);
				Color color56 = (legendSelectPortraitRenderers[1].material.color = color55);
				if (!(legendSelectPortraitRenderers[1].material.color.a > 0f))
				{
					int num60 = 0;
					Color color58 = legendSelectPortraitRenderers[1].material.color;
					float num61 = (color58.a = num60);
					Color color59 = (legendSelectPortraitRenderers[1].material.color = color58);
					legendSelectPortraitRenderers[1].enabled = false;
				}
			}
			if (!(legendSelectPortraitRenderers[4].material.color.a >= 1f))
			{
				if (!legendSelectPortraitRenderers[4].enabled)
				{
					legendSelectPortraitRenderers[4].enabled = true;
				}
				float a6 = legendSelectPortraitRenderers[4].material.color.a + Time.deltaTime * 6f * swipeSpeed;
				Color color61 = legendSelectPortraitRenderers[4].material.color;
				float num62 = (color61.a = a6);
				Color color62 = (legendSelectPortraitRenderers[4].material.color = color61);
				if (!(legendSelectPortraitRenderers[4].material.color.a <= 1f))
				{
					int num63 = 1;
					Color color64 = legendSelectPortraitRenderers[4].material.color;
					float num64 = (color64.a = num63);
					Color color65 = (legendSelectPortraitRenderers[4].material.color = color64);
				}
			}
		}
		else if (swipingRight)
		{
			float x24 = Mathf.Lerp(legendSelectPortraits[0].localScale.x, 0.7f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale19 = legendSelectPortraits[0].localScale;
			float num65 = (localScale19.x = x24);
			Vector3 vector67 = (legendSelectPortraits[0].localScale = localScale19);
			float x25 = legendSelectPortraits[0].localScale.x;
			Vector3 localScale20 = legendSelectPortraits[0].localScale;
			float num66 = (localScale20.y = x25);
			Vector3 vector69 = (legendSelectPortraits[0].localScale = localScale20);
			float x26 = legendSelectPortraits[0].localScale.x;
			Vector3 localScale21 = legendSelectPortraits[0].localScale;
			float num67 = (localScale21.z = x26);
			Vector3 vector71 = (legendSelectPortraits[0].localScale = localScale21);
			float x27 = Mathf.Lerp(legendSelectPortraits[0].localPosition.x, -2.75f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition16 = legendSelectPortraits[0].localPosition;
			float num68 = (localPosition16.x = x27);
			Vector3 vector73 = (legendSelectPortraits[0].localPosition = localPosition16);
			float z6 = Mathf.Lerp(legendSelectPortraits[0].localPosition.z, 0.39f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition17 = legendSelectPortraits[0].localPosition;
			float num69 = (localPosition17.z = z6);
			Vector3 vector75 = (legendSelectPortraits[0].localPosition = localPosition17);
			float x28 = Mathf.Lerp(legendSelectPortraits[3].localScale.x, 0.4f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale22 = legendSelectPortraits[3].localScale;
			float num70 = (localScale22.x = x28);
			Vector3 vector77 = (legendSelectPortraits[3].localScale = localScale22);
			float x29 = legendSelectPortraits[3].localScale.x;
			Vector3 localScale23 = legendSelectPortraits[3].localScale;
			float num71 = (localScale23.y = x29);
			Vector3 vector79 = (legendSelectPortraits[3].localScale = localScale23);
			float x30 = legendSelectPortraits[3].localScale.x;
			Vector3 localScale24 = legendSelectPortraits[3].localScale;
			float num72 = (localScale24.z = x30);
			Vector3 vector81 = (legendSelectPortraits[3].localScale = localScale24);
			float x31 = Mathf.Lerp(legendSelectPortraits[3].localPosition.x, 3.5f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition18 = legendSelectPortraits[3].localPosition;
			float num73 = (localPosition18.x = x31);
			Vector3 vector83 = (legendSelectPortraits[3].localPosition = localPosition18);
			float z7 = Mathf.Lerp(legendSelectPortraits[3].localPosition.z, 0.5f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition19 = legendSelectPortraits[3].localPosition;
			float num74 = (localPosition19.z = z7);
			Vector3 vector85 = (legendSelectPortraits[3].localPosition = localPosition19);
			float x32 = Mathf.Lerp(legendSelectPortraits[2].localScale.x, 0.7f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale25 = legendSelectPortraits[2].localScale;
			float num75 = (localScale25.x = x32);
			Vector3 vector87 = (legendSelectPortraits[2].localScale = localScale25);
			float x33 = legendSelectPortraits[2].localScale.x;
			Vector3 localScale26 = legendSelectPortraits[2].localScale;
			float num76 = (localScale26.y = x33);
			Vector3 vector89 = (legendSelectPortraits[2].localScale = localScale26);
			float x34 = legendSelectPortraits[2].localScale.x;
			Vector3 localScale27 = legendSelectPortraits[2].localScale;
			float num77 = (localScale27.z = x34);
			Vector3 vector91 = (legendSelectPortraits[2].localScale = localScale27);
			float x35 = Mathf.Lerp(legendSelectPortraits[2].localPosition.x, 2.75f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition20 = legendSelectPortraits[2].localPosition;
			float num78 = (localPosition20.x = x35);
			Vector3 vector93 = (legendSelectPortraits[2].localPosition = localPosition20);
			float z8 = Mathf.Lerp(legendSelectPortraits[2].localPosition.z, 0.39f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition21 = legendSelectPortraits[2].localPosition;
			float num79 = (localPosition21.z = z8);
			Vector3 vector95 = (legendSelectPortraits[2].localPosition = localPosition21);
			float r11 = Mathf.Lerp(legendSelectPortraitRenderers[2].material.color.r, 0.25f, Time.deltaTime * 6f * swipeSpeed);
			Color color67 = legendSelectPortraitRenderers[2].material.color;
			float num80 = (color67.r = r11);
			Color color68 = (legendSelectPortraitRenderers[2].material.color = color67);
			float r12 = legendSelectPortraitRenderers[2].material.color.r;
			Color color70 = legendSelectPortraitRenderers[2].material.color;
			float num81 = (color70.g = r12);
			Color color71 = (legendSelectPortraitRenderers[2].material.color = color70);
			float r13 = legendSelectPortraitRenderers[2].material.color.r;
			Color color73 = legendSelectPortraitRenderers[2].material.color;
			float num82 = (color73.b = r13);
			Color color74 = (legendSelectPortraitRenderers[2].material.color = color73);
			float x36 = Mathf.Lerp(legendSelectPortraits[1].localScale.x, 0.82f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localScale28 = legendSelectPortraits[1].localScale;
			float num83 = (localScale28.x = x36);
			Vector3 vector97 = (legendSelectPortraits[1].localScale = localScale28);
			float x37 = legendSelectPortraits[1].localScale.x;
			Vector3 localScale29 = legendSelectPortraits[1].localScale;
			float num84 = (localScale29.y = x37);
			Vector3 vector99 = (legendSelectPortraits[1].localScale = localScale29);
			float x38 = legendSelectPortraits[1].localScale.x;
			Vector3 localScale30 = legendSelectPortraits[1].localScale;
			float num85 = (localScale30.z = x38);
			Vector3 vector101 = (legendSelectPortraits[1].localScale = localScale30);
			float x39 = Mathf.Lerp(legendSelectPortraits[1].localPosition.x, 0f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition22 = legendSelectPortraits[1].localPosition;
			float num86 = (localPosition22.x = x39);
			Vector3 vector103 = (legendSelectPortraits[1].localPosition = localPosition22);
			float z9 = Mathf.Lerp(legendSelectPortraits[1].localPosition.z, 0.16f, Time.deltaTime * 8f * swipeSpeed);
			Vector3 localPosition23 = legendSelectPortraits[1].localPosition;
			float num87 = (localPosition23.z = z9);
			Vector3 vector105 = (legendSelectPortraits[1].localPosition = localPosition23);
			float r14 = Mathf.Lerp(legendSelectPortraitRenderers[1].material.color.r, 0.5f, Time.deltaTime * 6f * swipeSpeed);
			Color color76 = legendSelectPortraitRenderers[1].material.color;
			float num88 = (color76.r = r14);
			Color color77 = (legendSelectPortraitRenderers[1].material.color = color76);
			float r15 = legendSelectPortraitRenderers[1].material.color.r;
			Color color79 = legendSelectPortraitRenderers[1].material.color;
			float num89 = (color79.g = r15);
			Color color80 = (legendSelectPortraitRenderers[1].material.color = color79);
			float r16 = legendSelectPortraitRenderers[1].material.color.r;
			Color color82 = legendSelectPortraitRenderers[1].material.color;
			float num90 = (color82.b = r16);
			Color color83 = (legendSelectPortraitRenderers[1].material.color = color82);
			if (!(legendSelectPortraitRenderers[3].material.color.a <= 0f))
			{
				float a7 = legendSelectPortraitRenderers[3].material.color.a - Time.deltaTime * 6f * swipeSpeed;
				Color color85 = legendSelectPortraitRenderers[3].material.color;
				float num91 = (color85.a = a7);
				Color color86 = (legendSelectPortraitRenderers[3].material.color = color85);
				if (!(legendSelectPortraitRenderers[3].material.color.a > 0f))
				{
					int num92 = 0;
					Color color88 = legendSelectPortraitRenderers[3].material.color;
					float num93 = (color88.a = num92);
					Color color89 = (legendSelectPortraitRenderers[3].material.color = color88);
					legendSelectPortraitRenderers[3].enabled = false;
				}
			}
			if (!(legendSelectPortraitRenderers[0].material.color.a >= 1f))
			{
				if (!legendSelectPortraitRenderers[0].enabled)
				{
					legendSelectPortraitRenderers[0].enabled = true;
				}
				float a8 = legendSelectPortraitRenderers[0].material.color.a + Time.deltaTime * 6f * swipeSpeed;
				Color color91 = legendSelectPortraitRenderers[0].material.color;
				float num94 = (color91.a = a8);
				Color color92 = (legendSelectPortraitRenderers[0].material.color = color91);
				if (!(legendSelectPortraitRenderers[0].material.color.a <= 1f))
				{
					int num95 = 1;
					Color color94 = legendSelectPortraitRenderers[0].material.color;
					float num96 = (color94.a = num95);
					Color color95 = (legendSelectPortraitRenderers[0].material.color = color94);
				}
			}
		}
		if (showLegendSelect)
		{
			if (legendSelectMenuScaleRoot.localPosition.z != 0f)
			{
				int num97 = 0;
				Vector3 localPosition24 = legendSelectMenuScaleRoot.localPosition;
				float num98 = (localPosition24.z = num97);
				Vector3 vector107 = (legendSelectMenuScaleRoot.localPosition = localPosition24);
			}
			if (!(legendSelectMenuScaleRoot.localScale.x >= 1f))
			{
				float x40 = Mathf.Lerp(legendSelectMenuScaleRoot.localScale.x, 1f, Time.deltaTime * 15f);
				Vector3 localScale31 = legendSelectMenuScaleRoot.localScale;
				float num99 = (localScale31.x = x40);
				Vector3 vector109 = (legendSelectMenuScaleRoot.localScale = localScale31);
				if (!(legendSelectMenuScaleRoot.localScale.x < 0.999f))
				{
					float x41 = 1f;
					Vector3 localScale32 = legendSelectMenuScaleRoot.localScale;
					float num100 = (localScale32.x = x41);
					Vector3 vector111 = (legendSelectMenuScaleRoot.localScale = localScale32);
				}
				float x42 = legendSelectMenuScaleRoot.localScale.x;
				Vector3 localScale33 = legendSelectMenuScaleRoot.localScale;
				float num101 = (localScale33.y = x42);
				Vector3 vector113 = (legendSelectMenuScaleRoot.localScale = localScale33);
				float x43 = legendSelectMenuScaleRoot.localScale.x;
				Vector3 localScale34 = legendSelectMenuScaleRoot.localScale;
				float num102 = (localScale34.z = x43);
				Vector3 vector115 = (legendSelectMenuScaleRoot.localScale = localScale34);
			}
		}
		else if (!showLegendSelect && !(legendSelectMenuScaleRoot.localScale.x <= 0f))
		{
			float x44 = Mathf.Lerp(legendSelectMenuScaleRoot.localScale.x, 0f, Time.deltaTime * 22f);
			Vector3 localScale35 = legendSelectMenuScaleRoot.localScale;
			float num103 = (localScale35.x = x44);
			Vector3 vector117 = (legendSelectMenuScaleRoot.localScale = localScale35);
			if (!(legendSelectMenuScaleRoot.localScale.x > 0.15f))
			{
				float x45 = 0f;
				Vector3 localScale36 = legendSelectMenuScaleRoot.localScale;
				float num104 = (localScale36.x = x45);
				Vector3 vector119 = (legendSelectMenuScaleRoot.localScale = localScale36);
				int num105 = -15;
				Vector3 localPosition25 = legendSelectMenuScaleRoot.localPosition;
				float num106 = (localPosition25.z = num105);
				Vector3 vector121 = (legendSelectMenuScaleRoot.localPosition = localPosition25);
			}
			float x46 = legendSelectMenuScaleRoot.localScale.x;
			Vector3 localScale37 = legendSelectMenuScaleRoot.localScale;
			float num107 = (localScale37.y = x46);
			Vector3 vector123 = (legendSelectMenuScaleRoot.localScale = localScale37);
			float x47 = legendSelectMenuScaleRoot.localScale.x;
			Vector3 localScale38 = legendSelectMenuScaleRoot.localScale;
			float num108 = (localScale38.z = x47);
			Vector3 vector125 = (legendSelectMenuScaleRoot.localScale = localScale38);
		}
		if (showMainMenu)
		{
			for (int i = 0; i < Extensions.get_length((Array)mainMenuTransforms); i++)
			{
				if (!(mainMenuTransforms[i].localPosition.x >= 2.1f))
				{
					float x48 = Mathf.Lerp(mainMenuTransforms[i].localPosition.x, 2.1f, Time.deltaTime * 10f);
					Vector3 localPosition26 = mainMenuTransforms[i].localPosition;
					float num109 = (localPosition26.x = x48);
					Vector3 vector127 = (mainMenuTransforms[i].localPosition = localPosition26);
					if (!(mainMenuTransforms[i].localPosition.x < 2.098f))
					{
						float x49 = 2.1f;
						Vector3 localPosition27 = mainMenuTransforms[i].localPosition;
						float num110 = (localPosition27.x = x49);
						Vector3 vector129 = (mainMenuTransforms[i].localPosition = localPosition27);
					}
				}
			}
		}
		else if (!showMainMenu)
		{
			for (int i = 0; i < Extensions.get_length((Array)mainMenuTransforms); i++)
			{
				if (!(mainMenuTransforms[i].localPosition.x <= (float)(-2 - i)))
				{
					float x50 = Mathf.Lerp(mainMenuTransforms[i].localPosition.x, -2 - i, Time.deltaTime * 10f);
					Vector3 localPosition28 = mainMenuTransforms[i].localPosition;
					float num111 = (localPosition28.x = x50);
					Vector3 vector131 = (mainMenuTransforms[i].localPosition = localPosition28);
					if (!(mainMenuTransforms[i].localPosition.x > (float)(-2 - i) + 0.01f))
					{
						int num112 = -2 - i;
						Vector3 localPosition29 = mainMenuTransforms[i].localPosition;
						float num113 = (localPosition29.x = num112);
						Vector3 vector133 = (mainMenuTransforms[i].localPosition = localPosition29);
					}
				}
			}
		}
		if (showTapToContinue)
		{
			if (!(tapToContinueText.material.color.a >= 0.5f))
			{
				if (!tapToContinueText.enabled)
				{
					tapToContinueText.enabled = true;
				}
				float a9 = tapToContinueText.material.color.a + Time.deltaTime * 0.5f;
				Color color97 = tapToContinueText.material.color;
				float num114 = (color97.a = a9);
				Color color98 = (tapToContinueText.material.color = color97);
				if (!(tapToContinueText.material.color.a < 0.5f))
				{
					float a10 = 0.5f;
					Color color100 = tapToContinueText.material.color;
					float num115 = (color100.a = a10);
					Color color101 = (tapToContinueText.material.color = color100);
				}
			}
		}
		else if (!showTapToContinue && !(tapToContinueText.material.color.a <= 0f))
		{
			float a11 = tapToContinueText.material.color.a - Time.deltaTime;
			Color color103 = tapToContinueText.material.color;
			float num116 = (color103.a = a11);
			Color color104 = (tapToContinueText.material.color = color103);
			if (!(tapToContinueText.material.color.a > 0f))
			{
				int num117 = 0;
				Color color106 = tapToContinueText.material.color;
				float num118 = (color106.a = num117);
				Color color107 = (tapToContinueText.material.color = color106);
				tapToContinueText.enabled = false;
			}
		}
		if (partialDim)
		{
			if (!(lostFrontierArt.material.color.a <= 0.5f))
			{
				float a12 = lostFrontierArt.material.color.a - Time.deltaTime * 1.5f;
				Color color109 = lostFrontierArt.material.color;
				float num119 = (color109.a = a12);
				Color color110 = (lostFrontierArt.material.color = color109);
				if (!(lostFrontierArt.material.color.a >= 0.5f))
				{
					float a13 = 0.5f;
					Color color112 = lostFrontierArt.material.color;
					float num120 = (color112.a = a13);
					Color color113 = (lostFrontierArt.material.color = color112);
				}
			}
		}
		else if (!partialDim && !(lostFrontierArt.material.color.a >= 1f))
		{
			float a14 = lostFrontierArt.material.color.a + Time.deltaTime * 1.5f;
			Color color115 = lostFrontierArt.material.color;
			float num121 = (color115.a = a14);
			Color color116 = (lostFrontierArt.material.color = color115);
			if (!(lostFrontierArt.material.color.a <= 1f))
			{
				int num122 = 1;
				Color color118 = lostFrontierArt.material.color;
				float num123 = (color118.a = num122);
				Color color119 = (lostFrontierArt.material.color = color118);
			}
		}
		if (zoom)
		{
			cameraLens.orthographicSize = Mathf.Lerp(cameraLens.orthographicSize, defaultOrthoSize - 1f, Time.deltaTime * 2.1f);
		}
		else
		{
			cameraLens.orthographicSize = Mathf.Lerp(cameraLens.orthographicSize, defaultOrthoSize, Time.deltaTime * 2.1f);
		}
		side.position = cameraLens.ViewportToWorldPoint(new Vector3(0f, 0.5f, 0f));
		bottomRight.position = cameraLens.ViewportToWorldPoint(new Vector3(1f, 0f, 0f));
		if (showLostFrontier)
		{
			if (!(lostFrontierTextRenderer.material.color.a >= 1f))
			{
				float a15 = lostFrontierTextRenderer.material.color.a + Time.deltaTime;
				Color color121 = lostFrontierTextRenderer.material.color;
				float num124 = (color121.a = a15);
				Color color122 = (lostFrontierTextRenderer.material.color = color121);
				if (!lostFrontierTextRenderer.enabled)
				{
					lostFrontierTextRenderer.enabled = true;
				}
			}
			if (!(lostFrontierText.localPosition.x >= -3.55f))
			{
				float x51 = Mathf.Lerp(lostFrontierText.localPosition.x, -3.55f, Time.deltaTime * 4f);
				Vector3 localPosition30 = lostFrontierText.localPosition;
				float num125 = (localPosition30.x = x51);
				Vector3 vector135 = (lostFrontierText.localPosition = localPosition30);
				if (!(lostFrontierText.localPosition.x < -3.56f))
				{
					float x52 = -3.55f;
					Vector3 localPosition31 = lostFrontierText.localPosition;
					float num126 = (localPosition31.x = x52);
					Vector3 vector137 = (lostFrontierText.localPosition = localPosition31);
				}
			}
		}
		else
		{
			if (showLostFrontier)
			{
				return;
			}
			if (!(lostFrontierTextRenderer.material.color.a <= 0f))
			{
				float a16 = lostFrontierTextRenderer.material.color.a - Time.deltaTime * 2.5f;
				Color color124 = lostFrontierTextRenderer.material.color;
				float num127 = (color124.a = a16);
				Color color125 = (lostFrontierTextRenderer.material.color = color124);
				if (!(lostFrontierTextRenderer.material.color.a > 0f))
				{
					lostFrontierTextRenderer.enabled = false;
				}
			}
			if (!(lostFrontierText.localPosition.x <= -5f))
			{
				float x53 = Mathf.Lerp(lostFrontierText.localPosition.x, -5f, Time.deltaTime * 8f);
				Vector3 localPosition32 = lostFrontierText.localPosition;
				float num128 = (localPosition32.x = x53);
				Vector3 vector139 = (lostFrontierText.localPosition = localPosition32);
				if (!(lostFrontierText.localPosition.x > -4.99f))
				{
					float x54 = -5f;
					Vector3 localPosition33 = lostFrontierText.localPosition;
					float num129 = (localPosition33.x = x54);
					Vector3 vector141 = (lostFrontierText.localPosition = localPosition33);
				}
			}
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

	public virtual void FadeMusic()
	{
		if (fadeMusic)
		{
			music.volume -= Time.deltaTime * DB.masterVolume * DB.musicVolume * 0.35f;
			if (!(music.volume > 0f))
			{
				fadeMusic = false;
			}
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

	public virtual IEnumerator swipeRight()
	{
		return new _0024swipeRight_00241408(this).GetEnumerator();
	}

	public virtual IEnumerator swipeLeft()
	{
		return new _0024swipeLeft_00241412(this).GetEnumerator();
	}

	public virtual void executeCinematicStep()
	{
		if (currentCinematicStep >= Extensions.get_length((Array)DB.cinematics[activeCinematic].steps))
		{
			StartCoroutine_Auto(startMission());
			return;
		}
		if (DB.cinematics[activeCinematic].steps[currentCinematicStep].dialogString != string.Empty)
		{
			mapTextPrint.printText(DB.cinematics[activeCinematic].steps[currentCinematicStep].dialogString);
		}
		if (DB.cinematics[activeCinematic].steps[currentCinematicStep].soundTrigger != -1)
		{
			soundPool.Play(DB.cinematics[activeCinematic].steps[currentCinematicStep].soundTrigger);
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
				portraitSlots[whichSlot].rend.material.mainTexture = portraitArt[(int)portraitSlots[whichSlot].activePortrait];
				if (!(portraitSlots[whichSlot].tran.localScale.x >= 0f))
				{
					float x = portraitSlots[whichSlot].defaultPosition + 1.5f;
					Vector3 localPosition = portraitSlots[whichSlot].tran.localPosition;
					float num = (localPosition.x = x);
					Vector3 vector = (portraitSlots[whichSlot].tran.localPosition = localPosition);
				}
				else
				{
					float x2 = portraitSlots[whichSlot].defaultPosition - 1.5f;
					Vector3 localPosition2 = portraitSlots[whichSlot].tran.localPosition;
					float num2 = (localPosition2.x = x2);
					Vector3 vector3 = (portraitSlots[whichSlot].tran.localPosition = localPosition2);
				}
				if (whichSlot == 0 && portraitSlots[1].activePortrait == DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait)
				{
					portraitSlots[1].activePortrait = CharacterPortraitEnum.empty;
					int num3 = 0;
					Color color = portraitSlots[1].rend.material.color;
					float num4 = (color.a = num3);
					Color color2 = (portraitSlots[1].rend.material.color = color);
					portraitSlots[1].rend.enabled = false;
					if (!(portraitSlots[whichSlot].tran.localScale.x >= 0f))
					{
						float x3 = portraitSlots[whichSlot].defaultPosition - 1.5f;
						Vector3 localPosition3 = portraitSlots[whichSlot].tran.localPosition;
						float num5 = (localPosition3.x = x3);
						Vector3 vector5 = (portraitSlots[whichSlot].tran.localPosition = localPosition3);
					}
					else
					{
						float x4 = portraitSlots[whichSlot].defaultPosition + 1.5f;
						Vector3 localPosition4 = portraitSlots[whichSlot].tran.localPosition;
						float num6 = (localPosition4.x = x4);
						Vector3 vector7 = (portraitSlots[whichSlot].tran.localPosition = localPosition4);
					}
				}
				else if (whichSlot == 3 && portraitSlots[2].activePortrait == DB.cinematics[activeCinematic].steps[currentCinematicStep].portraitCommands[i].whichPortrait)
				{
					portraitSlots[2].activePortrait = CharacterPortraitEnum.empty;
					int num7 = 0;
					Color color4 = portraitSlots[2].rend.material.color;
					float num8 = (color4.a = num7);
					Color color5 = (portraitSlots[2].rend.material.color = color4);
					portraitSlots[2].rend.enabled = false;
					if (!(portraitSlots[whichSlot].tran.localScale.x >= 0f))
					{
						float x5 = portraitSlots[whichSlot].defaultPosition - 1.5f;
						Vector3 localPosition5 = portraitSlots[whichSlot].tran.localPosition;
						float num9 = (localPosition5.x = x5);
						Vector3 vector9 = (portraitSlots[whichSlot].tran.localPosition = localPosition5);
					}
					else
					{
						float x6 = portraitSlots[whichSlot].defaultPosition + 1.5f;
						Vector3 localPosition6 = portraitSlots[whichSlot].tran.localPosition;
						float num10 = (localPosition6.x = x6);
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

	public virtual void selectMapNode(MapNode whichMapNode, bool triggeredByTap)
	{
		if ((bool)selectedMapNode)
		{
			selectedMapNode.hideScore();
		}
		if (whichMapNode == null)
		{
			MonoBehaviour.print("fail");
		}
		if (selectedMapNode != whichMapNode || (selectedMapNode == whichMapNode && !triggeredByTap))
		{
			if (!legendMode && selectedMapNode != null && selectedMapNode != whichMapNode && !whichMapNode.locked)
			{
				if (!(whichMapNode.myTransform.position.x <= miniHeroes[(int)validLegendList[selectedLegendSlot]].myTransform.position.x))
				{
					miniHeroes[(int)validLegendList[selectedLegendSlot]].facingDirection = FacingDirection.east;
				}
				else
				{
					miniHeroes[(int)validLegendList[selectedLegendSlot]].facingDirection = FacingDirection.west;
				}
				miniHeroes[(int)validLegendList[selectedLegendSlot]].targetMapNode = whichMapNode.myTransform;
				miniHeroes[(int)validLegendList[selectedLegendSlot]].updateFacingArt();
			}
			selectedMapNode = whichMapNode;
			if (!legendMode)
			{
				selectedMapNode.showScore();
				mapTargetPosition.x = (selectedMapNode.chapterNumber - 1) * -3;
			}
			else
			{
				mapTargetPosition.x = (selectedMapNode.chapterNumber - 1) * -2;
			}
			if (storyMode)
			{
				chapterText[0].text = "Chapter " + selectedMapNode.chapterNumber;
			}
			else if (challengeMode)
			{
				chapterText[0].text = "Challenge " + selectedMapNode.chapterNumber;
			}
			else if (legendMode)
			{
				chapterText[0].text = "Level " + selectedMapNode.chapterNumber;
			}
			chapterText[1].text = chapterText[0].text;
			if (legendMode)
			{
				mapTextPrint.printText(DB.legends[(int)validLegendList[selectedLegendSlot]].perkList[whichMapNode.myScore].description);
			}
			else if (!whichMapNode.locked)
			{
				mapTextPrint.printText(DB.maps[whichMapNode.myMap].mapDescription);
			}
			else
			{
				mapTextPrint.printText("Complete previous chapters with this legend to unlock this mission.");
			}
		}
		else if (selectedMapNode == whichMapNode && triggeredByTap && !whichMapNode.locked && !legendMode)
		{
			soundPool.Play(2);
			int num = 20;
			Vector3 localPosition = mapCancelButtonRoot.localPosition;
			float num2 = (localPosition.y = num);
			Vector3 vector = (mapCancelButtonRoot.localPosition = localPosition);
			miniHeroes[(int)validLegendList[selectedLegendSlot]].jiggle("pulse");
			if (storyMode)
			{
				cinematicMode = true;
				currentCinematicStep = 0;
				activeCinematic = DB.maps[selectedMapNode.myMap].storyCinematic;
				executeCinematicStep();
				float y = 10f;
				Vector3 localPosition2 = selectMissionText.localPosition;
				float num3 = (localPosition2.y = y);
				Vector3 vector3 = (selectMissionText.localPosition = localPosition2);
				DB.legends[(int)validLegendList[selectedLegendSlot]].lastPlayedStoryMission = selectedMapNode.chapterNumber - 1;
				saveAndUpdateCloud();
			}
			else if (challengeMode)
			{
				DB.legends[(int)validLegendList[selectedLegendSlot]].lastPlayedChallengeMission = selectedMapNode.chapterNumber - 1;
				StartCoroutine_Auto(startMission());
				saveAndUpdateCloud();
			}
		}
	}

	public virtual IEnumerator endWarmup()
	{
		return new _0024endWarmup_00241396(this).GetEnumerator();
	}

	public virtual void updateDetailText()
	{
		if (selectedCustomLegend.playerStatus == PlayerStatus.player)
		{
			detailsText[0].text = "Human";
			detailsText[1].text = "Human";
		}
		else
		{
			detailsText[0].text = "AI";
			detailsText[1].text = "AI";
		}
		detailsText[2].text = "Team " + selectedCustomLegend.team.ToString();
		detailsText[3].text = detailsText[2].text;
		if (selectedCustomLegend.legendPowers == LegendPowerSetting.normal)
		{
			detailsText[4].text = "Perks On";
			detailsText[5].text = "Perks On";
		}
		else
		{
			detailsText[4].text = "Perks Off";
			detailsText[5].text = "Perks Off";
		}
		detailsText[6].text = "Handicap +" + selectedCustomLegend.handicap.ToString();
		detailsText[7].text = detailsText[6].text;
	}

	public virtual IEnumerator cancelToMain()
	{
		return new _0024cancelToMain_00241450(this).GetEnumerator();
	}

	public virtual IEnumerator startCustomGame()
	{
		return new _0024startCustomGame_00241551(this).GetEnumerator();
	}

	public virtual void backToMap()
	{
		soundPool.Play(0);
		int num = 0;
		Vector3 localPosition = customMapRoot.localPosition;
		float num2 = (localPosition.z = num);
		Vector3 vector = (customMapRoot.localPosition = localPosition);
		int num3 = -50;
		Vector3 localPosition2 = customDetailsRoot.localPosition;
		float num4 = (localPosition2.z = num3);
		Vector3 vector3 = (customDetailsRoot.localPosition = localPosition2);
		displayMap();
	}

	public virtual void displayMap()
	{
		if (customPlayerCount == 2)
		{
			loadMap(twoPlayerMaps[selectedMap]);
		}
		else if (customPlayerCount == 3)
		{
			loadMap(threePlayerMaps[selectedMap]);
		}
		else if (customPlayerCount == 4)
		{
			loadMap(fourPlayerMaps[selectedMap]);
		}
		float num = mapDisplayBounds[0].position.z - mapDisplayBounds[1].position.z;
		float num2 = worldBorderNE.position.z - worldBorderSW.position.z;
		float num3 = num / num2;
		customMapParent.localScale *= num3;
		float num4 = (worldBorderNE.position.x + worldBorderSW.position.x) / 2f;
		float x = customMapParent.position.x - num4;
		Vector3 position = customMapParent.position;
		float num5 = (position.x = x);
		Vector3 vector = (customMapParent.position = position);
		float num6 = (worldBorderNE.position.z + worldBorderSW.position.z) / 2f;
		float z = customMapParent.position.z - num6;
		Vector3 position2 = customMapParent.position;
		float num7 = (position2.z = z);
		Vector3 vector3 = (customMapParent.position = position2);
		float x2 = worldBorderNE.position.x + 0.4f;
		Vector3 position3 = nextMap.position;
		float num8 = (position3.x = x2);
		Vector3 vector5 = (nextMap.position = position3);
		float x3 = worldBorderSW.position.x - 0.4f;
		Vector3 position4 = previousMap.position;
		float num9 = (position4.x = x3);
		Vector3 vector7 = (previousMap.position = position4);
		if (!(nextMap.localPosition.x >= 4f))
		{
			int num10 = 4;
			Vector3 localPosition = nextMap.localPosition;
			float num11 = (localPosition.x = num10);
			Vector3 vector9 = (nextMap.localPosition = localPosition);
			int num12 = -4;
			Vector3 localPosition2 = previousMap.localPosition;
			float num13 = (localPosition2.x = num12);
			Vector3 vector11 = (previousMap.localPosition = localPosition2);
		}
		drawTerrain();
	}

	public virtual IEnumerator hitSelectMap()
	{
		return new _0024hitSelectMap_00241542(this).GetEnumerator();
	}

	public virtual IEnumerator centerIAPButton()
	{
		return new _0024centerIAPButton_00241474(this).GetEnumerator();
	}

	public virtual IEnumerator cancelToLegendSelect()
	{
		return new _0024cancelToLegendSelect_00241461(this).GetEnumerator();
	}

	public virtual IEnumerator selectLegend()
	{
		return new _0024selectLegend_00241415(this).GetEnumerator();
	}

	public virtual void updateOptionsMenu()
	{
		float num = 10f * DB.musicVolume;
		volumeText[0].text = ((int)num).ToString();
		volumeText[1].text = volumeText[0].text;
		num = 10f * DB.SFXVolume;
		volumeText[2].text = ((int)num).ToString();
		volumeText[3].text = volumeText[2].text;
	}

	public virtual IEnumerator hitCloud()
	{
		return new _0024hitCloud_00241529(this).GetEnumerator();
	}

	public virtual IEnumerator hitStoryMode()
	{
		return new _0024hitStoryMode_00241399(this).GetEnumerator();
	}

	public virtual IEnumerator hitChallengeMode()
	{
		return new _0024hitChallengeMode_00241402(this).GetEnumerator();
	}

	public virtual IEnumerator hitCustom()
	{
		return new _0024hitCustom_00241524(this).GetEnumerator();
	}

	public virtual IEnumerator hitLegends()
	{
		return new _0024hitLegends_00241405(this).GetEnumerator();
	}

	public virtual IEnumerator hitOptions()
	{
		return new _0024hitOptions_00241517(this).GetEnumerator();
	}

	public virtual void generateValidLegendList()
	{
		for (int i = 0; i < Extensions.get_length((Array)validLegendList); i++)
		{
			validLegendList[i] = LegendEnum.empty;
		}
		int num = 0;
		for (int i = 0; i < Extensions.get_length((Array)DB.legends); i++)
		{
			if (DB.legends[i].level > 0 && ((storyMode && Extensions.get_length((Array)DB.legends[i].storyMissions) > 0 && DB.legends[i].storyUnlocked) || !storyMode))
			{
				validLegendList[num] = (LegendEnum)i;
				num++;
			}
		}
	}

	public virtual void updateLegendSelect()
	{
		legendSelectPortraitRenderers[0].enabled = false;
		legendSelectPortraitRenderers[4].enabled = false;
		CharacterPortraitEnum portrait = DB.legends[(int)validLegendList[selectedLegendSlot]].portrait;
		legendSelectPortraitRenderers[2].material.mainTexture = portraitArt[(int)portrait];
		portrait = ((validLegendList[selectedLegendSlot + 1] == LegendEnum.empty) ? DB.legends[(int)validLegendList[0]].portrait : DB.legends[(int)validLegendList[selectedLegendSlot + 1]].portrait);
		legendSelectPortraitRenderers[3].material.mainTexture = portraitArt[(int)portrait];
		if (validLegendList[selectedLegendSlot + 2] != LegendEnum.empty)
		{
			portrait = DB.legends[(int)validLegendList[selectedLegendSlot + 2]].portrait;
		}
		else
		{
			portrait = ((validLegendList[selectedLegendSlot + 1] == LegendEnum.empty) ? DB.legends[(int)validLegendList[1]].portrait : DB.legends[(int)validLegendList[0]].portrait);
		}
		legendSelectPortraitRenderers[4].material.mainTexture = portraitArt[(int)portrait];
		if (selectedLegendSlot > 0)
		{
			portrait = DB.legends[(int)validLegendList[selectedLegendSlot - 1]].portrait;
		}
		else
		{
			for (int num = Extensions.get_length((Array)validLegendList) - 1; num > 0; num--)
			{
				if (validLegendList[num] != LegendEnum.empty)
				{
					portrait = DB.legends[(int)validLegendList[num]].portrait;
					num = 0;
				}
			}
		}
		legendSelectPortraitRenderers[1].material.mainTexture = portraitArt[(int)portrait];
		if (selectedLegendSlot > 1)
		{
			portrait = DB.legends[(int)validLegendList[selectedLegendSlot - 2]].portrait;
		}
		else if (selectedLegendSlot == 1)
		{
			for (int num = Extensions.get_length((Array)validLegendList) - 1; num > 0; num--)
			{
				if (validLegendList[num] != LegendEnum.empty)
				{
					portrait = DB.legends[(int)validLegendList[num]].portrait;
					num = 0;
				}
			}
		}
		else
		{
			for (int num = Extensions.get_length((Array)validLegendList) - 1; num > 0; num--)
			{
				if (validLegendList[num] != LegendEnum.empty)
				{
					portrait = DB.legends[(int)validLegendList[num - 1]].portrait;
					num = 0;
				}
			}
		}
		legendSelectPortraitRenderers[0].material.mainTexture = portraitArt[(int)portrait];
		legendNameText[0].text = DB.legends[(int)validLegendList[selectedLegendSlot]].shortName;
		legendNameText[1].text = legendNameText[0].text;
		legendLevelText.text = DB.legends[(int)validLegendList[selectedLegendSlot]].level.ToString();
		legendSelectPortraits[0].localScale = new Vector3(0.4f, 0.4f, 0.4f);
		legendSelectPortraits[1].localScale = new Vector3(0.7f, 0.7f, 0.7f);
		legendSelectPortraits[2].localScale = new Vector3(0.82f, 0.82f, 0.82f);
		legendSelectPortraits[3].localScale = new Vector3(0.7f, 0.7f, 0.7f);
		legendSelectPortraits[4].localScale = new Vector3(0.4f, 0.4f, 0.4f);
		float x = -3.5f;
		Vector3 localPosition = legendSelectPortraits[0].localPosition;
		float num2 = (localPosition.x = x);
		Vector3 vector = (legendSelectPortraits[0].localPosition = localPosition);
		float x2 = -2.75f;
		Vector3 localPosition2 = legendSelectPortraits[1].localPosition;
		float num3 = (localPosition2.x = x2);
		Vector3 vector3 = (legendSelectPortraits[1].localPosition = localPosition2);
		int num4 = 0;
		Vector3 localPosition3 = legendSelectPortraits[2].localPosition;
		float num5 = (localPosition3.x = num4);
		Vector3 vector5 = (legendSelectPortraits[2].localPosition = localPosition3);
		float x3 = 2.75f;
		Vector3 localPosition4 = legendSelectPortraits[3].localPosition;
		float num6 = (localPosition4.x = x3);
		Vector3 vector7 = (legendSelectPortraits[3].localPosition = localPosition4);
		float x4 = 3.5f;
		Vector3 localPosition5 = legendSelectPortraits[4].localPosition;
		float num7 = (localPosition5.x = x4);
		Vector3 vector9 = (legendSelectPortraits[4].localPosition = localPosition5);
		float z = 0.5f;
		Vector3 localPosition6 = legendSelectPortraits[0].localPosition;
		float num8 = (localPosition6.z = z);
		Vector3 vector11 = (legendSelectPortraits[0].localPosition = localPosition6);
		float z2 = 0.39f;
		Vector3 localPosition7 = legendSelectPortraits[1].localPosition;
		float num9 = (localPosition7.z = z2);
		Vector3 vector13 = (legendSelectPortraits[1].localPosition = localPosition7);
		float z3 = 0.16f;
		Vector3 localPosition8 = legendSelectPortraits[2].localPosition;
		float num10 = (localPosition8.z = z3);
		Vector3 vector15 = (legendSelectPortraits[2].localPosition = localPosition8);
		float z4 = 0.39f;
		Vector3 localPosition9 = legendSelectPortraits[3].localPosition;
		float num11 = (localPosition9.z = z4);
		Vector3 vector17 = (legendSelectPortraits[3].localPosition = localPosition9);
		float z5 = 0.5f;
		Vector3 localPosition10 = legendSelectPortraits[4].localPosition;
		float num12 = (localPosition10.z = z5);
		Vector3 vector19 = (legendSelectPortraits[4].localPosition = localPosition10);
		legendSelectPortraitRenderers[0].material.color = new Color(0.25f, 0.25f, 0.25f, 0f);
		legendSelectPortraitRenderers[0].enabled = false;
		legendSelectPortraitRenderers[1].material.color = new Color(0.25f, 0.25f, 0.25f, 1f);
		legendSelectPortraitRenderers[1].enabled = true;
		legendSelectPortraitRenderers[2].material.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		legendSelectPortraitRenderers[2].enabled = true;
		legendSelectPortraitRenderers[3].material.color = new Color(0.25f, 0.25f, 0.25f, 1f);
		legendSelectPortraitRenderers[3].enabled = true;
		legendSelectPortraitRenderers[4].material.color = new Color(0.25f, 0.25f, 0.25f, 0f);
		legendSelectPortraitRenderers[4].enabled = false;
		descriptionTextPrint.printText(DB.legends[(int)validLegendList[selectedLegendSlot]].description);
	}

	public virtual void buildStoryModeMap(int whichLegend)
	{
		selectedMapNode = null;
		for (int i = 0; i < Extensions.get_length((Array)miniHeroes); i++)
		{
			miniHeroes[i].myTransform.parent = miniHeroGroup;
			miniHeroes[i].myTransform.localPosition = new Vector3(0f, 0f, 0f);
		}
		if ((bool)missionMapRoot.Find("group"))
		{
			UnityEngine.Object.Destroy(missionMapRoot.Find("group").gameObject);
		}
		tempGO = UnityEngine.Object.Instantiate(emptyGroupPrefab);
		Transform transform = tempGO.transform;
		transform.parent = missionMapRoot;
		transform.localPosition = new Vector3(0f, 0f, 0f);
		transform.localScale = new Vector3(1f, 1f, 1f);
		transform.name = "group";
		if (storyMode)
		{
			totalMapNodes = Extensions.get_length((Array)DB.legends[whichLegend].storyMissions);
			for (int i = 0; i < totalMapNodes; i++)
			{
				tempGO = UnityEngine.Object.Instantiate(mapNodePrefab);
				Transform transform2 = tempGO.transform;
				MapNode mapNode = (MapNode)tempGO.GetComponent(typeof(MapNode));
				transform2.parent = transform;
				transform2.localScale = new Vector3(1f, 1f, 1f);
				mapNode.chapterNumber = i + 1;
				if (i == 0 || DB.legends[whichLegend].storyMissions[i - 1].score != 0)
				{
					mapNode.myNumber.text = (i + 1).ToString();
					mapNode.locked = false;
					mapNode.myScore = DB.legends[whichLegend].storyMissions[i].score;
					mapNode.myMap = DB.legends[whichLegend].storyMissions[i].map;
				}
				else
				{
					mapNode.myNumber.text = string.Empty;
					mapNode.locked = true;
					mapNode.mySprite.sprite = lockedMapSprite;
				}
				transform2.localPosition = new Vector3((float)i * 3f, 0f, 0f);
				if (i < Extensions.get_length((Array)DB.legends[whichLegend].storyMissions) - 1)
				{
					tempGO = UnityEngine.Object.Instantiate(mapLinePrefab);
					tempGO.transform.parent = transform;
					tempGO.transform.localScale = new Vector3(1f, 1f, 1f);
					tempGO.transform.localPosition = transform2.localPosition;
				}
				if (i == DB.legends[whichLegend].lastPlayedStoryMission)
				{
					selectMapNode(mapNode, false);
					miniHeroes[(int)validLegendList[selectedLegendSlot]].myTransform.parent = transform;
					miniHeroes[(int)validLegendList[selectedLegendSlot]].myTransform.position = transform2.position;
					float x = mapTargetPosition.x;
					Vector3 localPosition = missionMapRoot.localPosition;
					float num = (localPosition.x = x);
					Vector3 vector = (missionMapRoot.localPosition = localPosition);
				}
			}
		}
		else if (challengeMode)
		{
			totalMapNodes = Extensions.get_length((Array)DB.legends[whichLegend].challengeMissions);
			for (int i = 0; i < totalMapNodes; i++)
			{
				tempGO = UnityEngine.Object.Instantiate(mapNodePrefab);
				Transform transform2 = tempGO.transform;
				MapNode mapNode = (MapNode)tempGO.GetComponent(typeof(MapNode));
				transform2.parent = transform;
				transform2.localScale = new Vector3(1f, 1f, 1f);
				mapNode.chapterNumber = i + 1;
				if (i == 0 || DB.legends[whichLegend].challengeMissions[i - 1].score != 0)
				{
					mapNode.myNumber.text = (i + 1).ToString();
					mapNode.locked = false;
					mapNode.myScore = DB.legends[whichLegend].challengeMissions[i].score;
					mapNode.myMap = DB.legends[whichLegend].challengeMissions[i].map;
				}
				else
				{
					mapNode.myNumber.text = string.Empty;
					mapNode.locked = true;
					mapNode.mySprite.sprite = lockedMapSprite;
				}
				transform2.localPosition = new Vector3((float)i * 3f, 0f, 0f);
				if (i < Extensions.get_length((Array)DB.legends[whichLegend].challengeMissions) - 1)
				{
					tempGO = UnityEngine.Object.Instantiate(mapLinePrefab);
					tempGO.transform.parent = transform;
					tempGO.transform.localScale = new Vector3(1f, 1f, 1f);
					tempGO.transform.localPosition = transform2.localPosition;
				}
				if (i == DB.legends[whichLegend].lastPlayedChallengeMission)
				{
					selectMapNode(mapNode, false);
					miniHeroes[(int)validLegendList[selectedLegendSlot]].myTransform.parent = transform;
					miniHeroes[(int)validLegendList[selectedLegendSlot]].myTransform.position = transform2.position;
					float x2 = mapTargetPosition.x;
					Vector3 localPosition2 = missionMapRoot.localPosition;
					float num2 = (localPosition2.x = x2);
					Vector3 vector3 = (missionMapRoot.localPosition = localPosition2);
				}
			}
		}
		else
		{
			if (!legendMode)
			{
				return;
			}
			for (int i = 0; i < DB.maxLevel; i++)
			{
				tempGO = UnityEngine.Object.Instantiate(mapNodePrefab2);
				Transform transform2 = tempGO.transform;
				MapNode mapNode = (MapNode)tempGO.GetComponent(typeof(MapNode));
				transform2.parent = transform;
				transform2.localScale = new Vector3(1f, 1f, 1f);
				mapNode.chapterNumber = i + 1;
				if (DB.legends[whichLegend].level > i)
				{
					mapNode.myNumber.text = (i + 1).ToString();
					mapNode.locked = false;
					mapNode.myScore = DB.legends[whichLegend].perkOrder[i];
				}
				else
				{
					mapNode.myNumber.text = string.Empty;
					mapNode.locked = true;
					mapNode.myScore = DB.legends[whichLegend].perkOrder[i];
					mapNode.mySprite.sprite = lockedMapSprite;
				}
				transform2.localPosition = new Vector3(i * 2, 0f, 0f);
				if (i < DB.maxLevel - 1)
				{
					tempGO = UnityEngine.Object.Instantiate(mapLinePrefab2);
					tempGO.transform.parent = transform;
					tempGO.transform.localScale = new Vector3(1f, 1f, 1f);
					tempGO.transform.localPosition = transform2.localPosition;
				}
				if (i == DB.legends[whichLegend].level - 1)
				{
					selectMapNode(mapNode, false);
					float x3 = mapTargetPosition.x;
					Vector3 localPosition3 = missionMapRoot.localPosition;
					float num3 = (localPosition3.x = x3);
					Vector3 vector5 = (missionMapRoot.localPosition = localPosition3);
				}
			}
		}
	}

	public virtual IEnumerator startMission()
	{
		return new _0024startMission_00241446(this).GetEnumerator();
	}

	public virtual void loadMap(int whichMap)
	{
		string[] array = DB.maps[whichMap].terrain.Split("*"[0]);
		string[] array2 = array[1].Split("|"[0]);
		float x = UnityBuiltins.parseFloat(array2[0]);
		Vector3 localPosition = worldBorderSW.localPosition;
		float num = (localPosition.x = x);
		Vector3 vector = (worldBorderSW.localPosition = localPosition);
		float z = UnityBuiltins.parseFloat(array2[1]);
		Vector3 localPosition2 = worldBorderSW.localPosition;
		float num2 = (localPosition2.z = z);
		Vector3 vector3 = (worldBorderSW.localPosition = localPosition2);
		float x2 = UnityBuiltins.parseFloat(array2[2]);
		Vector3 localPosition3 = worldBorderNE.localPosition;
		float num3 = (localPosition3.x = x2);
		Vector3 vector5 = (worldBorderNE.localPosition = localPosition3);
		float z2 = UnityBuiltins.parseFloat(array2[3]);
		Vector3 localPosition4 = worldBorderNE.localPosition;
		float num4 = (localPosition4.z = z2);
		Vector3 vector7 = (worldBorderNE.localPosition = localPosition4);
		string text = array[0];
		string empty = string.Empty;
		int num5 = 0;
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					tempTile = grid.row[i].column[j];
					if ((bool)tempTile.building)
					{
						UnityEngine.Object.Destroy(tempTile.building.gameObject);
					}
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
		if (array[3] != string.Empty)
		{
			array2 = array[3].Split("|"[0]);
			for (int k = 0; k < Extensions.get_length((Array)array2); k += 5)
			{
				tempGO = UnityEngine.Object.Instantiate(buildingPrefabs[UnityBuiltins.parseInt(array2[k + 2])]);
				Building building = (Building)tempGO.GetComponent(typeof(Building));
				building.faction = UnityBuiltins.parseInt(array2[k + 3]);
				tempTile = grid.row[UnityBuiltins.parseInt(array2[k])].column[UnityBuiltins.parseInt(array2[k + 1])];
				tempTile.building = building;
				building.myTile = tempTile;
				building.myTransform.parent = tempTile.myTransform;
				building.myTransform.localScale = new Vector3(1f, 1f, 1f);
				tempGO.transform.position = tempTile.myTransform.position;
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
					tempTile.myAnimator = null;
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
	}

	public virtual void updateCloudDB()
	{
		for (int i = 0; i < Extensions.get_length((Array)DB.legends); i++)
		{
			if (DB_Cloud.legends[i].level < DB.legends[i].level)
			{
				DB_Cloud.legends[i].level = DB.legends[i].level;
				DB_Cloud.legends[i].xp = DB.legends[i].xp;
			}
			else if (DB_Cloud.legends[i].level == DB.legends[i].level && DB_Cloud.legends[i].xp < DB.legends[i].xp)
			{
				DB_Cloud.legends[i].xp = DB.legends[i].xp;
			}
			for (int j = 0; j < Extensions.get_length((Array)DB_Cloud.legends[i].storyMissions); j++)
			{
				if (DB_Cloud.legends[i].storyMissions[j].score < DB.legends[i].storyMissions[j].score)
				{
					DB_Cloud.legends[i].storyMissions[j].score = DB.legends[i].storyMissions[j].score;
				}
			}
			for (int j = 0; j < Extensions.get_length((Array)DB_Cloud.legends[i].challengeMissions); j++)
			{
				if (DB_Cloud.legends[i].challengeMissions[j].score < DB.legends[i].challengeMissions[j].score)
				{
					DB_Cloud.legends[i].challengeMissions[j].score = DB.legends[i].challengeMissions[j].score;
				}
			}
		}
		DB_Cloud.save(true);
	}

	public virtual void cloudDownloadComplete(System.Collections.Generic.List<object> keyList)
	{
	}

	public virtual void attemptToGetLatestCloudSave()
	{
	}

	public virtual void grabCloudData()
	{
		for (int i = 0; i < Extensions.get_length((Array)DB.legends); i++)
		{
			if (DB_Cloud.legends[i].level > DB.legends[i].level)
			{
				DB.legends[i].level = DB_Cloud.legends[i].level;
				DB.legends[i].xp = DB_Cloud.legends[i].xp;
			}
			else if (DB_Cloud.legends[i].level == DB.legends[i].level && DB_Cloud.legends[i].xp > DB.legends[i].xp)
			{
				DB.legends[i].xp = DB_Cloud.legends[i].xp;
			}
			for (int j = 0; j < Extensions.get_length((Array)DB_Cloud.legends[i].storyMissions); j++)
			{
				if (DB_Cloud.legends[i].storyMissions[j].score > DB.legends[i].storyMissions[j].score)
				{
					DB.legends[i].storyMissions[j].score = DB_Cloud.legends[i].storyMissions[j].score;
				}
			}
			for (int j = 0; j < Extensions.get_length((Array)DB_Cloud.legends[i].challengeMissions); j++)
			{
				if (DB_Cloud.legends[i].challengeMissions[j].score > DB.legends[i].challengeMissions[j].score)
				{
					DB.legends[i].challengeMissions[j].score = DB_Cloud.legends[i].challengeMissions[j].score;
				}
			}
		}
		DB.unlockPerks();
	}

	public virtual void generateGrid()
	{
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				tempGO = (GameObject)UnityEngine.Object.Instantiate(tilePrefab, new Vector3((float)j * customMapParent.localScale.x, 0f, (float)i * customMapParent.localScale.x), Quaternion.identity);
				Tile tile = (Tile)tempGO.GetComponent(typeof(Tile));
				tile.menuBrain = this;
				grid.row[i].column[j] = tile;
				tile.r = i;
				tile.c = j;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)grid.row); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)grid.row[i].column); j++)
			{
				if ((bool)grid.row[i].column[j])
				{
					grid.row[i].column[j].myTransform.parent = customMapParent;
					grid.row[i].column[j].myTransform.localScale = new Vector3(1f, 1f, 1f);
					grid.row[i].column[j].findNeighbors_menu();
				}
			}
		}
	}

	public virtual void setTileArt(string whichArt)
	{
		if (!(tempTile.myTransform.position.x <= worldBorderSW.position.x) && !(tempTile.myTransform.position.x >= worldBorderNE.position.x) && !(tempTile.myTransform.position.z <= worldBorderSW.position.z) && !(tempTile.myTransform.position.z >= worldBorderNE.position.z))
		{
			tempGO = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("TileArt/" + whichArt));
			tempGO.transform.position = tempTile.myTransform.position;
			tempTile.myArt = tempGO;
			Vector3 localScale = tempGO.transform.localScale;
			tempGO.transform.parent = tempTile.myTransform;
			tempGO.transform.localScale = localScale;
		}
	}

	public virtual bool validRoadConnection(Tile whichTile)
	{
		return (whichTile.terrain == TerrainType.road || (whichTile.terrain == TerrainType.water && whichTile.variant == 2)) ? true : false;
	}

	public virtual void updateCustomDetails()
	{
		for (int i = 0; i < 4; i++)
		{
			customGameLegends[i].updateInfo();
			float y = -0.59f;
			Vector3 localPosition = customGameLegends[i].myTransform.localPosition;
			float num = (localPosition.y = y);
			Vector3 vector = (customGameLegends[i].myTransform.localPosition = localPosition);
		}
		if (customPlayerCount == 4)
		{
			int num2 = 0;
			Vector3 localPosition2 = legendSlotGroup.localPosition;
			float num3 = (localPosition2.x = num2);
			Vector3 vector3 = (legendSlotGroup.localPosition = localPosition2);
		}
		else if (customPlayerCount == 3)
		{
			float x = 1.5f;
			Vector3 localPosition3 = legendSlotGroup.localPosition;
			float num4 = (localPosition3.x = x);
			Vector3 vector5 = (legendSlotGroup.localPosition = localPosition3);
			int num5 = -50;
			Vector3 localPosition4 = customGameLegends[3].myTransform.localPosition;
			float num6 = (localPosition4.y = num5);
			Vector3 vector7 = (customGameLegends[3].myTransform.localPosition = localPosition4);
		}
		else if (customPlayerCount == 2)
		{
			int num7 = 3;
			Vector3 localPosition5 = legendSlotGroup.localPosition;
			float num8 = (localPosition5.x = num7);
			Vector3 vector9 = (legendSlotGroup.localPosition = localPosition5);
			int num9 = -50;
			Vector3 localPosition6 = customGameLegends[3].myTransform.localPosition;
			float num10 = (localPosition6.y = num9);
			Vector3 vector11 = (customGameLegends[3].myTransform.localPosition = localPosition6);
			int num11 = -50;
			Vector3 localPosition7 = customGameLegends[2].myTransform.localPosition;
			float num12 = (localPosition7.y = num11);
			Vector3 vector13 = (customGameLegends[2].myTransform.localPosition = localPosition7);
		}
	}

	public virtual void Main()
	{
	}
}
