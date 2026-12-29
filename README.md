# Lost Frontier — reconstructed Unity project

Reconstruction of **LostFrontier_1.0.5-patched.apk** (Unity 5.4.0b24, Android, ARMv7)
into an editable Unity project, with the startup black-screen causes fixed.

- Unity version: **5.4.0b24** (see `ProjectSettings/ProjectVersion.txt`)
- Scenes: `Assets/Levels/` — `splashscreen`, `DBload`, `mainMenu`, `main`, `thanks`, `goToMain`
- Scripts: `Assets/Scripts/Assembly-CSharp` (C#), `Assets/Scripts/Assembly-UnityScript` (UnityScript)
- `Assets/Scripts/UnityScriptCompat.cs` — runtime shim for the Boo.Lang / UnityScript.Lang
  types the decompiled UnityScript code needs (`Extensions.get_length`, `op_Equality`,
  `UnityBuiltins.parseInt/parseFloat`, `GenericGenerator<T>`, `GenericGeneratorEnumerator<T>`,
  `RuntimeServices.UnboxInt32`). Keep it in the project or the UnityScript assembly will not compile.

## Why the original APK showed a black screen

### 1. Native libraries were stored compressed and unaligned

All 8 `lib/*/*.so` entries (`libunity`, `libmono`, `libmain`, `libgpg` for `armeabi-v7a`
and `x86`) were stored with `compress_type = 8` (deflate) and no page alignment.
Unity `dlopen`s these straight out of the APK. On Android 6+ they must be **stored
uncompressed and 4 KB-aligned**, or the app must set `extractNativeLibs=true`.
Otherwise the process dies before the first frame — the "black screen forever" signature.

**When you build the APK, make sure:**

- `android:extractNativeLibs="true"` in `<application>` of `AndroidManifest.xml`, **or**
- the `.so` entries are `STORED` (no compression) and 4 KB-aligned in the zip
  (e.g. `zipalign -p 4 in.apk out.apk`, and `zip -0` / `aapt` with no compression for `lib/`).

### 2. Unity data files were split into `.splitN` chunks

14 data files — `level3`, `sharedassets2.assets`, `sharedassets3.assets`,
`sharedassets3.resource` and 10 `*.resource` files — existed **only** as
`name.split0`, `name.split1`, … with no base file present. Unity looks for `level3`,
not `level3.split0`, so the scene data could not be loaded at all.

The chunks are valid: concatenating them yields a parseable Unity file
(`level3` → 8800 objects). If you repack the original APK instead of building from
this project, reassemble them first:

```sh
cd assets/bin/Data
for f in *.split0; do
  base="${f%.split0}"
  cat "$base".split* > "$base"
  rm "$base".split*
done
```

### 3. Startup scripts crashed on a re-signed APK

`GPGSignIn.Awake()` and `GooglePlaySavedGameSetup.Awake()` called the Play Games SDK
unguarded, and `Purchaser.Start()` called `UnityPurchasing.Initialize` unguarded.
On a sideloaded / re-signed build those throw and abort the scene load.
They are now wrapped in `try/catch` (log and continue) in:

- `Assets/Scripts/Assembly-CSharp/GPGSignIn.cs`
- `Assets/Scripts/Assembly-CSharp/GooglePlaySavedGameSetup.cs`
- `Assets/Scripts/Assembly-CSharp/Purchaser.cs`

## Fixes in this revision

### 1. Main menu soundtrack was silent

`MenuBrain.Awake()` starts the menu track with

```csharp
music.volume = 0.35f * DB.musicVolume * DB.masterVolume;
music.Play();
```

`music` is the `AudioSource` on the `Music` object in `mainMenu.unity`, and that
source is serialized with a **direct scene reference** to `Resources/Music/menu.mp3`.
A direct reference to a `Resources` asset does not always survive the AssetRipper
reconstruction / player build, so `music.clip` can be null and the menu plays
nothing — while the in-game legend tracks still work, because those go through
`Resources.Load("Music/<legend>")` at runtime.

`MenuBrain.Awake()` now:

- falls back to `GetComponent<AudioSource>()` if the `music` field is unassigned,
- loads the clip with `Resources.Load("Music/menu")` when `music.clip` is null,
- clamps `DB.musicVolume` / `DB.masterVolume` to a non-zero value so a stale
  `"Music"` PlayerPref saved by the options screen cannot mute the menu,
- sets `music.loop = true` and plays.

### 2. The AI never ended its turn

Two independent causes, both fixed:

- **`currentAIPass` was never reset between turns.** `AISelectUnit()` walks
  `currentAIPass` from 0 upward looking for a unit with a matching `AIPriority`,
  and clamps it to 0 only when it reaches 20. Nothing reset it when a new turn
  began, so after enough turns the counter was already past every unit's priority
  and `AISelectUnit()` could never select anything again — the AI sat with no
  `selectedUnit` and never called `endTurn`. `endTurn()` now resets
  `currentAIPass`, `AIpurchaseMode` and `purchaseDelay` at the start of every turn.

- **`AggroDefenders()` left `selectedUnit` set without a state reset.** It assigns
  `selectedUnit = masterUnitArray[i]` and then calls `AIFindBestTarget`; if there
  was no target it `continue`d, leaving `selectedUnit` pointing at a unit that the
  per-type AI (`standardAI`, `doctorAI`, …) would never act on, because those only
  run when `selectedUnit.state == AIState.waiting` and the unit still held its
  previous turn's state. `AggroDefenders()` now sets `state = AIState.waiting`
  before evaluating, and clears `selectedUnit`/`selectedTile` when it skips a unit.

Two safety nets were added on top:

- a watchdog in `AI()` — if nothing is selected, purchased or acting for 3 seconds
  the turn is force-ended, so no single stuck unit can freeze a match;
- a `try/catch` around `AggroDefenders(); AI(); FastForwardCommand();` in `Update()`
  — an exception in the AI now logs and ends the turn instead of aborting the frame
  and leaving the turn half-finished.

## Building

1. Open the folder in Unity **5.4.0b24** (or a newer 5.x that can upgrade the project).
2. `File → Build Settings → Android`, add the scenes in this order:
   `splashscreen`, `DBload`, `mainMenu`, `main`, `thanks`, `goToMain`.
3. Player settings already set: bundle version code 6, min SDK 16, ARMv7, `AndroidIsGame: 1`.
4. Build, then align and sign yourself:

```sh
zipalign -p 4 unsigned.apk aligned.apk
apksigner sign --ks your.keystore --out LostFrontier.apk aligned.apk
```

## Notes / limitations

- The project is a decompiled reconstruction (AssetRipper export of the APK's
  `assets/bin/Data`), not the original source. Scripts are decompiled C#/UnityScript.
- `Assets/Plugins/` contains the original managed DLLs (`Apple.dll`, `Common.dll`,
  `P31RestKit.dll`, `Stores.dll`, …) needed by the scripts.
- Play Games sign-in, cloud save and in-app purchases are best-effort only and will
  no-op on a sideloaded build.
- The original `.splitN` chunks are not part of this project; the scenes/assets are
  already in Unity project form.

## Online multiplayer (player-hosted, Photon Fusion 2)

One player hosts the match from their device; the others join with a room code.
There is no dedicated game server. **Photon Fusion 2** carries the gameplay
traffic through the Photon cloud and the host is authoritative over gameplay.

### Photon Fusion 2 setup

- `Packages/manifest.json` includes `com.exitgames.photonfusion` 2.0.12.
  The Fusion SDK is distributed through the Photon package registry / the
  Fusion 2 `.unitypackage`; if the package entry does not resolve in your
  Unity version, import the Fusion 2 SDK from the Photon dashboard
  (`https://dashboard.photonengine.com`) via `Assets → Import Package → Custom
  Package`. The project targets Unity 6000.7.1f1, which Fusion 2 supports.
- The Fusion App ID is stored in
  `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset`
  (`AppSettings.AppIdFusion`). It is the App ID from the Photon dashboard for
  this game. No other credentials are needed in the client.
- Fusion 2 requires a `NetworkProjectConfig` asset; the Fusion Hub creates one
  on first import (`Tools → Fusion → Fusion Hub`). No prefabs need to be
  registered because the network objects are created at runtime.

### How it works

- `Assets/Scripts/Multiplayer/NetSession.cs` — creates the Fusion
  `NetworkRunner` and starts a session: `GameMode.Host` for the host (session
  name = room code, `PlayerCount` = 2..4) or `GameMode.Client` to join by room
  code. Exposes `Active / IsHost / RoomCode / Status / PlayerCount / Config`.
- `Assets/Scripts/Multiplayer/MatchConfig.cs` — a snapshot of the **existing**
  Custom Game configuration (`MenuBrain.customPlayerCount`, `selectedMap`,
  `customGameLegends[]`, `Database.active*`). It is not a second settings system:
  the host configures the match on the existing Custom Game screen and the
  snapshot is broadcast to every client, which applies it to its own `Database`
  before `main` loads. Validation mirrors `startCustomGame` (2–4 players, a map
  that exists for that count, at least two teams).
- `Assets/Scripts/Multiplayer/NetLobby.cs` — IMGUI online menu, host/join
  screens and lobby (room code, connected players, map, player count, settings,
  Start enabled only when the slots are filled and the config is valid).
- `Assets/Scripts/Multiplayer/NetBootstrap.cs` — creates the Fusion
  `NetworkRunner` and `NetworkSceneManagerDefault` at runtime, so the existing
  scenes are untouched and single-player/hotseat never see a runner.
- `Assets/Scripts/Multiplayer/NetGameSync.cs` — host-authoritative sync, a
  Fusion `NetworkBehaviour`. Clients send a
  `[Rpc(RpcSources.All, RpcTargets.StateAuthority)]` command (purchase, move,
  attack, heal, buff, capture, cliff attack, end turn, surrender); the host
  checks the sender owns the faction and that it is that faction's turn, rejects
  duplicate/outdated commands, runs the existing `MotherBrain` method, and
  broadcasts a `[Rpc(RpcSources.StateAuthority, RpcTargets.All)]` that replays
  the same call on every client with the same RNG seed.

### Hooks in the existing code

All hooks are guarded by `NetSession.Active`, so single-player and hotseat are
unchanged:

- `MenuBrain.OnGUI` — "Online Multiplayer" button on the main menu.
- `MenuBrain.OpenCustomGameForOnline` — opens the existing Custom Game screen.
- `MenuBrain.startCustomGame` — when online, publishes the config to the lobby
  instead of loading the scene locally.
- `MenuBrain` player-count arrows — locked while online (the host fixed the
  count when creating the room).
- `MotherBrain.PlayerInput` — only the player whose turn it is may act.
- `MotherBrain.moveCommand / combat / heal / buff / capture / destroyCliff /
  confirmPurchase / endTurn` — route through `NetGameSync.Request` when online.
- `MotherBrain.NetPerformAction` — replays a host-validated command.

### Known limitations

- The code was not compiled or run in Unity in this environment (no Unity
  editor available); it is a source-level implementation.
- Reconnection currently holds the disconnected player's slot and notifies the
  table; automatic re-claim of the same faction on reconnect is not implemented.
- Hidden-unit visibility rules are unchanged: the host sends the same state to
  all clients, so a client can see the same board the host sees.

## Camera zoom (all game modes)

`Assets/Scripts/CameraZoom.cs` is added to the `MotherBrain` object in
`MotherBrain.Awake()`, so it is active in every in-game mode (campaign,
challenge, custom and online). It zooms the orthographic camera pair
(`cameraLens` / `cameraLensNight`) between 0.6x and 1.8x of the size the game
computed for the current aspect ratio.

Controls:

- Mouse wheel (desktop)
- Two-finger pinch (touch)
- `+` / `-` keys
- On-screen `+` / `-` buttons (bottom-right, for touch players)
