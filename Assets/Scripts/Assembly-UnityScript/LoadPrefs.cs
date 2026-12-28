using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class LoadPrefs : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Start_00241379 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal LoadPrefs _0024self__00241380;

			public _0024(LoadPrefs self_)
			{
				_0024self__00241380 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__00241380.DB.load(string.Empty);
					_0024self__00241380.DB.unlockPerks();
					result = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					SceneManager.LoadScene("mainMenu");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal LoadPrefs _0024self__00241381;

		public _0024Start_00241379(LoadPrefs self_)
		{
			_0024self__00241381 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241381);
		}
	}

	public Database DB;

	public virtual IEnumerator Start()
	{
		return new _0024Start_00241379(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
