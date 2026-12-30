using System;
using UnityEngine;

/// <summary>
/// Version history shown from the Options menu.
///
/// The menu is a 3D raycast UI with no EventSystem, so this draws with IMGUI
/// (com.unity.modules.imgui is in the manifest) instead of adding scene objects.
/// MenuBrain calls PatchNotes.Draw() from OnGUI while the options menu is open.
/// </summary>
public static class PatchNotes
{
        public const string CurrentVersion = "1.2";

        private static bool open;
        private static Vector2 scroll;

        private static readonly string[] Lines = new string[]
        {
                "LOST FRONTIER 1.2",
                "",
                "THE FRONTIER GROWS",
                "  - The map now answers to a pinch and a pull. Zoom in to read the",
                "    dust on a man's boots, or pull back and take in the whole",
                "    territory at once. The frontier is a big place; look at it",
                "    however you like.",
                "",
                "  - The telegraph lines are live. Ride out with a friend and settle",
                "    the score together - or against each other. Two guns, one",
                "    frontier, and no sheriff to call.",
                "",
                "NEW UNIT - MEGA TANK",
                "  - Rolled out of the Steamworks at $5,000, the Mega Tank is the",
                "    heaviest thing on four treads. It grinds four tiles a turn on",
                "    good ground and bogs down in the rough, and its plating turns",
                "    aside nearly everything that isn't an explosive.",
                "",
                "  - It hits ground targets like a falling anvil and can still",
                "    swat aircraft out of the sky - though a dedicated anti-air",
                "    gun will always do that job better.",
                "",
                "  - Engineers can patch it up in the field, ten to fifteen points",
                "    a repair. Crazy Jake's Legend now counts the Mega Tank among",
                "    his beloved machines: its guns, its plating, its price and",
                "    its treads all improve with his perks.",
                "",
                "LOST FRONTIER 1.1",
                "",
                "AI",
                "  - The AI now recruits whenever it can afford a unit and has a free",
                "    tile to place it. It used to let its money pile up: a count-based",
                "    priority adjustment was applied once per unit on the board instead",
                "    of once, and a full ring of its own units around a building left it",
                "    with no legal tile, so it bought nothing. It also no longer banks",
                "    for a Steam Tank or Zeppelin while it can already afford something.",
                "",
                "BALANCE",
                "",
                "  Gunslinger  (down)   Price 300 -> 350",
                "      Too spammable. A cheap body that shoots every turn was the",
                "      default answer to everything.",
                "",
                "  Rifleman  (up)   Price 700 -> 600, damage +5% vs all unit types",
                "      Hard to justify before. Now it trades up into the things it",
                "      is supposed to counter.",
                "",
                "  Cavalry  (up)   Health +5% (damage taken -4.8%)",
                "      Balanced, and only needed a small adjustment. Health stays at",
                "      100; the +5% is applied as damage reduction.",
                "",
                "  Posse  (~)   Unchanged - balanced.",
                "",
                "  Doctor  (up)   Healing +15%",
                "      Needed help to be relevant. A healer that heals too little is",
                "      just a wasted slot.",
                "",
                "  Snake Oil Man  (up)   Buffs last 3 turns (was 2), ATK/DEF buff up to",
                "      20% (was 10%)",
                "      Helps justify the cost. The buff is now worth the tempo.",
                "",
                "  Chuck Wagon  (~)   Unchanged - balanced.",
                "",
                "  Bounty Hunter  (up)   Price 600 -> 550",
                "      Lowers the cost so players might consider it more.",
                "",
                "  Slayer  (up)   Daytime movement +1, price 700 -> 750",
                "      Increases mobility to better hunt undead. The price follows",
                "      the extra reach.",
                "",
                "  Cannon  (up)   Price 1200 -> 1150",
                "      Fairly balanced, but needs a little price justification.",
                "",
                "  Gatling Gun  (up)   Range +1 (3 -> 4)",
                "      Allows it to better zone out enemy units where it previously",
                "      couldn't.",
                "",
                "  Engineer  (up)   Price 1000 -> 900, machine healing +15%",
                "      To help justify the cost and make it a better support.",
                "",
                "  Gyrocopter  (~)   Unchanged - already a balanced air assault unit.",
                "",
                "  Biplane  (~)   Unchanged - already a balanced air-to-air fighter.",
                "",
                "  Steam Tank  (up)   Price 1800 -> 1700",
                "      Should help make it a more reliable choice in the late game.",
                "",
                "  Zeppelin  (up)   Price 2100 -> 1800",
                "      Very big buff. It was not being used at all before because of",
                "      its ridiculous price.",
                "",
                "  Ghoul Horde  (~)   Unchanged - balanced.",
                "",
                "  Necromancer  (up)   Health +10% (damage taken -9.1%)",
                "      Was too squishy to justify. Health stays at 100; the +10% is",
                "      applied as damage reduction.",
                "",
                "  Vampire  (~)   Unchanged - balanced.",
                "",
                "  Werewolf  (up)   Price 1800 -> 1450",
                "      Was too expensive to justify the use of before.",
                "",
                "  Health changes are converted to damage reduction so every unit",
                "  stays at a clean 100 health: DR = 1 - 1 / (1 + H).",
                "",
                "LOST FRONTIER 1.0",
                "  - Initial release.",
        };

        public static void Toggle()
        {
                open = !open;
                scroll = Vector2.zero;
        }

        public static bool IsOpen
        {
                get { return open; }
        }

        public static void Close()
        {
                open = false;
        }

        /// <summary>Draws the button (when the options menu is up) and the panel.</summary>
        public static void Draw()
        {
                if (!open)
                {
                        return;
                }

                float w = Mathf.Min(Screen.width - 40f, 720f);
                float h = Mathf.Min(Screen.height - 80f, 620f);
                Rect panel = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

                GUI.depth = -100;
                GUI.Box(panel, string.Empty);

                GUILayout.BeginArea(new Rect(panel.x + 12f, panel.y + 10f, panel.width - 24f, panel.height - 20f));

                GUILayout.BeginHorizontal();
                GUILayout.Label("Patch Notes - v" + CurrentVersion);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Close", GUILayout.Width(90f), GUILayout.Height(40f)))
                {
                        open = false;
                }
                GUILayout.EndHorizontal();

                scroll = GUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(true));
                for (int i = 0; i < Lines.Length; i++)
                {
                        GUILayout.Label(Lines[i]);
                }
                GUILayout.EndScrollView();

                GUILayout.EndArea();
        }
}
