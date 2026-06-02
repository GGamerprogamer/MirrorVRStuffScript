using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.VR;
using Photon.VR.Player;

public class PlayerPc : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────
    [Header("Keybinds")]
    public GameObject[] NumberKeybinds;
    public GameObject[] OptionKeybinds;
    public GameObject[] LetterKeybinds;
    public GameObject[] ArrowKeybinds;     // [0] = Up (prev tab), [1] = Down (next tab)
    public GameObject   Enter;
    public GameObject   Backspace;

    [Header("Key Labels")]
    public string[] LetterKeyLabels = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
    public string[] NumberKeyLabels;       // Must match NumberKeybinds order in Inspector
    public string[] OptionKeyLabels;       // Must match OptionKeybinds order in Inspector

    [Header("Player Finger Collisions")]
    public BoxCollider[] PlayerFingerCollisions;

    [Header("UI")]
    public Text ScreenText;
    public Text Tabs;
    private Text RoomCodeOverlay;

    [Header("Tabs")]
    public string[] TabNames = { "Room", "Name", "Color", "Settings", "Games", "Credits" };

    // ── Private State ─────────────────────────────────────────────────
    private int    currentTab        = 0;
    private int    lastTab           = -1;
    private string typedInput        = "";         // Shared input buffer (room code or name)
    private string activeRoomCode    = "";         // Persists the last joined/attempted room code
    private string joinTriggerCode   = "";         // Room code from JoinTrigger
    private Color  currentColor      = Color.black; // Current player color (default RGB 0,0,0)
    private int    selectedColorChannel = 0;       // 0=Red, 1=Green, 2=Blue

    private float  lastArrowKeyTime   = 0f;
    private float  lastEnterKeyTime   = 0f;
    private float  lastLetterKeyTime  = 0f;
    private float  lastBackspaceTime  = 0f;
    private float  lastOptionKeyTime  = 0f;

    private const float ARROW_DELAY  = 0.4f;
    private const float ENTER_DELAY  = 0.5f;
    private const float KEY_DELAY    = 0.15f;

    // Realtime polling: how often (seconds) to force-refresh the screen for live Photon data
    private const float POLL_INTERVAL = 1f;
    private float       lastPollTime  = 0f;

    // ── Unity Lifecycle ───────────────────────────────────────────────
    private void Awake()
    {
        InitialiseFingerColliders();
    }

    private void OnEnable()
    {
        // Refresh everything when returning to this scene
        RefreshAll();
    }

    private void Start()
    {
        RefreshTabBar();
        RefreshScreen();
        
        // Leave any auto-joined room to allow manual private room joining
        if (PhotonNetwork.InRoom && PhotonNetwork.IsConnected)
        {
            Debug.Log("[PlayerPc] Leaving auto-joined room to allow manual private room joining");
            PhotonNetwork.LeaveRoom();
        }
    }

    private void Update()
    {
#if UNITY_EDITOR
        HandleEditorInput();
#endif

        // Physical VR key collisions
        CheckAllKeys();

        // Tab bar only rebuilds on tab change
        if (currentTab != lastTab)
        {
            typedInput = "";           // Clear input buffer when switching tabs
            RefreshTabBar();
            RefreshScreen();
            lastTab = currentTab;
        }

        // Periodic realtime poll for Photon state (player count, room name, etc.)
        if (Time.time - lastPollTime >= POLL_INTERVAL)
        {
            lastPollTime = Time.time;
            RefreshScreen();
            UpdateRoomCodeOverlay();
        }
    }

    // ── Editor Input ──────────────────────────────────────────────────
#if UNITY_EDITOR
    private void HandleEditorInput()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            ChangeTab(currentTab + 1);

        if (Input.GetKeyDown(KeyCode.Return))
            OnEnterPressed();

        if (Input.GetKeyDown(KeyCode.Backspace) && typedInput.Length > 0)
        {
            typedInput = typedInput.Substring(0, typedInput.Length - 1);
            RefreshScreen();
        }

        foreach (KeyCode kc in System.Enum.GetValues(typeof(KeyCode)))
        {
            string s = kc.ToString();
            if (Input.GetKeyDown(kc) && s.Length == 1)
            {
                typedInput += s.ToUpper();
                RefreshScreen();
                break;
            }
        }
    }
#endif

    // ── Network Event Handlers ────────────────────────────────────────
    private void OnNetworkStateChanged()
    {
        RefreshScreen();
        UpdateRoomCodeOverlay();
    }

    private void OnRoomJoinedHandler(string roomName)
    {
        activeRoomCode = roomName;
        typedInput     = "";
        RefreshScreen();
        UpdateRoomCodeOverlay();
    }

    // ── Tab Helpers ───────────────────────────────────────────────────
    private void ChangeTab(int newIndex)
    {
        currentTab = (newIndex + TabNames.Length) % TabNames.Length;
    }

    private void RefreshTabBar()
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < TabNames.Length; i++)
        {
            sb.Append(i == currentTab ? "->" : "   ");
            sb.AppendLine(TabNames[i]);
        }
        if (Tabs != null) Tabs.text = sb.ToString();
    }

    // ── Persistent Room Code Overlay ──────────────────────────────────
    private void UpdateRoomCodeOverlay()
    {
        if (RoomCodeOverlay == null) return;

        string code = PhotonNetwork.InRoom
            ? PhotonNetwork.CurrentRoom.Name
            : (activeRoomCode.Length > 0 ? activeRoomCode + " (not connected)" : "No Room");

        RoomCodeOverlay.text = "Room: " + code;
    }

    // ── Screen Refresh ────────────────────────────────────────────────
    private void RefreshAll()
    {
        // Clear input buffer when returning to scene
        typedInput = "";
        
        // Refresh all UI elements
        RefreshTabBar();
        RefreshScreen();
        UpdateRoomCodeOverlay();
        
        Debug.Log("[PlayerPc] Refreshed all UI elements");
    }

    private void RefreshScreen()
    {
        if (ScreenText == null) return;

        switch (currentTab)
        {
            case 0: ShowRoomTab();     break;
            case 1: ShowNameTab();     break;
            case 2: ShowColorTab();    break;
            case 3: ShowSettingsTab(); break;
            case 4: ShowGamesTab();    break;
            case 5: ShowCreditsTab();  break;
            default: ScreenText.text = ""; break;
        }
    }

    // ── Shared Footer Helper ──────────────────────────────────────────
    private string RoomFooter()
    {
        string roomDisplay = PhotonNetwork.InRoom
            ? PhotonNetwork.CurrentRoom.Name
            : (activeRoomCode.Length > 0 ? activeRoomCode + " (disconnected)" : "None");

        return "── Active Room ───────────────\n" +
               "Room: " + roomDisplay;
    }

    // ── Tab Content ───────────────────────────────────────────────────
    private void ShowRoomTab()
    {
        string stateName    = PhotonNetwork.NetworkClientState.ToString();
        bool isInLobby      = !PhotonNetwork.InRoom && PhotonNetwork.IsConnected;
        string roomName     = PhotonNetwork.InRoom ? PhotonNetwork.CurrentRoom.Name : (isInLobby ? "Lobby" : "None");
        bool   roomOpen     = PhotonNetwork.InRoom && PhotonNetwork.CurrentRoom.IsOpen;
        int    playerCount  = PhotonNetwork.InRoom ? PhotonNetwork.PlayerList.Length : 0;
        int    maxPlayers   = PhotonNetwork.InRoom ? (int)PhotonNetwork.CurrentRoom.MaxPlayers : 0;

        string inputDisplay  = typedInput.Length > 0 ? typedInput : "_";
        string activeDisplay = activeRoomCode.Length > 0 ? activeRoomCode : "None";
        string triggerDisplay = joinTriggerCode.Length > 0 ? joinTriggerCode : "None";

        string statusText = isInLobby ? "Ready for private room" : stateName;

        ScreenText.text =
            "── ROOM ──────────────────────\n\n" +
            "Status:        " + statusText  + "\n" +
            "Current Room:  " + roomName    + "\n" +
            "Players:       " + (PhotonNetwork.InRoom ? playerCount + " / " + maxPlayers : "-") + "\n" +
            "Room Open:     " + (PhotonNetwork.InRoom ? (roomOpen ? "Yes" : "No") : "-") + "\n\n" +
            "Last Code:     " + activeDisplay + "\n\n" +
            "Enter Code:    " + inputDisplay + "\n\n" +
            "[ENTER] Join Private Room   [OPT 1] Disconnect\n" +
            "[↑/↓] Navigate Tabs  [BKSP] Delete";
    }

    private void ShowNameTab()
    {
        string currentName  = PhotonNetwork.LocalPlayer != null
            ? PhotonNetwork.LocalPlayer.NickName
            : "Player";
        string inputDisplay = typedInput.Length > 0 ? typedInput : "_";

        ScreenText.text =
            "── NAME ──────────────────────\n\n" +
            "Current Name:  " + currentName  + "\n\n" +
            "New Name:      " + inputDisplay + "\n\n" +
            "[ENTER] Set Name\n" +
            "[↑/↓] Navigate Tabs  [BKSP] Delete\n\n";
    }

    private void ShowColorTab()
    {
        int r = Mathf.RoundToInt(currentColor.r * 255);
        int g = Mathf.RoundToInt(currentColor.g * 255);
        int b = Mathf.RoundToInt(currentColor.b * 255);
        
        string channelName = selectedColorChannel == 0 ? "Red" : 
                            selectedColorChannel == 1 ? "Green" : "Blue";
        string channelSymbol = selectedColorChannel == 0 ? "R" : 
                              selectedColorChannel == 1 ? "G" : "B";
        
        ScreenText.text =
            "── COLOR ─────────────────────\n\n" +
            $"Current Color: R: {r}, G: {g}, B: {b}\n\n" +
            $"Selected Channel: {channelName} ({channelSymbol})\n\n" +
            "Access: Navigate to the Color tab\n" +
            "Method: Use option buttons to select channel\n" +
            "Values: Press buttons 0-9 to set value\n\n" +
            "[OPT 1] Red Channel  [OPT 2] Green Channel  [OPT 3] Blue Channel\n" +
            "[0-9] Set Channel Value (0-255 range)\n" +
            "[ENTER] Apply Color\n";
    }

    private void ShowSettingsTab()
    {
        ScreenText.text =
            "── SETTINGS ──────────────────\n\n" +
            "[Not yet implemented]\n\n";
    }

    private void ShowGamesTab()
    {
        ScreenText.text =
            "── GAMES ─────────────────────\n\n" +
            "[1] -> Dodgeball\n\n" + "[2] -> Infection\n\n" +
            "[Other Games are not yet implemented]\n\n" +
            "Press number keys 1-5 to select games";

        //SceneManager.LoadScene("Scene1/Dodgeball");

    }

    private void ShowCreditsTab()
    {
        ScreenText.text =
            "── CREDITS ───────────────────\n\n" +
            "[Not yet implemented]\n\n";
    }

    // ── Scene Loading with Lobby ───────────────────────────────────────
    void LoadSceneWithLobby(string sceneName, string lobby)
    {
        Debug.Log($"[PlayerPc] Loading scene {sceneName} and joining lobby {lobby}");

        int maxPlayers = 8;
        SceneManager.LoadScene(sceneName);
        PhotonVRManager.JoinRandomRoom(lobby, maxPlayers);
    }

    // ── Finger Collider Setup ─────────────────────────────────────────
    private void InitialiseFingerColliders()
    {
        foreach (BoxCollider col in PlayerFingerCollisions)
        {
            if (col != null && col.CompareTag("HandTag"))
                col.isTrigger = true;
        }
    }

    // ── VR Key Input ──────────────────────────────────────────────────
    private void CheckAllKeys()
    {
        // Track which key was pressed this frame so multiple fingers don't double-fire
        bool keyConsumedThisFrame = false;

        foreach (BoxCollider finger in PlayerFingerCollisions)
        {
            if (finger == null || !finger.isTrigger) continue;
            if (keyConsumedThisFrame) break;

            // Arrow keys (tab navigation)
            if (CheckArrowKeys(finger))
            {
                keyConsumedThisFrame = true;
                continue;
            }

            // Enter
            if (CheckSingleKey(Enter, finger, ENTER_DELAY, ref lastEnterKeyTime))
            {
                OnEnterPressed();
                keyConsumedThisFrame = true;
                continue;
            }

            // Backspace — uses its own timer so it doesn't block letter input
            if (CheckSingleKey(Backspace, finger, KEY_DELAY, ref lastBackspaceTime))
            {
                if (typedInput.Length > 0)
                {
                    typedInput = typedInput.Substring(0, typedInput.Length - 1);
                    RefreshScreen();
                }
                keyConsumedThisFrame = true;
                continue;
            }

            // Handle option keys differently based on current tab
            if (OptionKeybinds != null)
            {
                for (int i = 0; i < OptionKeybinds.Length; i++)
                {
                    if (OptionKeybinds[i] == null) continue;
                    Collider c = OptionKeybinds[i].GetComponent<Collider>();
                    if (c != null && c.bounds.Intersects(finger.bounds))
                    {
                        if (Time.time - lastOptionKeyTime >= KEY_DELAY)
                        {
                            lastOptionKeyTime = Time.time;
                            
                            if (currentTab == 2) // Color tab
                            {
                                // Option 1 = Red, Option 2 = Green, Option 3 = Blue
                                if (i == 0) selectedColorChannel = 0; // Red
                                else if (i == 1) selectedColorChannel = 1; // Green
                                else if (i == 2) selectedColorChannel = 2; // Blue
                                
                                RefreshScreen();
                            }
                            else if (i == 0) // Option 0 = Disconnect in other tabs
                            {
                                // Only leave room if we're actually connected and in a room
                                if (PhotonNetwork.IsConnected && PhotonNetwork.InRoom)
                                {
                                    PhotonNetwork.LeaveRoom();
                                }
                                activeRoomCode = "";
                                RefreshScreen();
                                UpdateRoomCodeOverlay();
                            }
                        }
                        keyConsumedThisFrame = true;
                        break;
                    }
                }
                if (keyConsumedThisFrame) continue;
            }

            // Letter keys
            if (CheckKeyArray(LetterKeybinds, LetterKeyLabels, finger))
            {
                keyConsumedThisFrame = true;
                continue;
            }

            // Number keys - handle differently for color tab
            if (NumberKeybinds != null && NumberKeyLabels != null)
            {
                for (int i = 0; i < NumberKeybinds.Length; i++)
                {
                    if (NumberKeybinds[i] == null) continue;
                    Collider c = NumberKeybinds[i].GetComponent<Collider>();
                    if (c != null && c.bounds.Intersects(finger.bounds))
                    {
                        if (Time.time - lastLetterKeyTime >= KEY_DELAY)
                        {
                            lastLetterKeyTime = Time.time;
                            
                            if (currentTab == 2) // Color tab
                            {
                                // Set RGB channel value (0-9 maps to 0-255 range)
                                int value = i * 28; // 0-9 maps roughly to 0-252 (28 per step)
                                if (i == 9) value = 255; // 9 = maximum (255)
                                
                                if (selectedColorChannel == 0) // Red
                                    currentColor.r = value / 255f;
                                else if (selectedColorChannel == 1) // Green
                                    currentColor.g = value / 255f;
                                else if (selectedColorChannel == 2) // Blue
                                    currentColor.b = value / 255f;
                                
                                RefreshScreen();
                            }
                            else if (currentTab == 4) // Games tab
                            {
                                // Handle game selection with number keys
                                if (i == 0) // Number 1 = Dodgeball
                                {
                                    Debug.Log("[PlayerPc] Loading Dodgeball scene and joining lobby");
                                    LoadSceneWithLobby("Games/DodgeballArena", "DodgeballLobby");
                                
                                }

                                if (i == 1) // Number 2 = Infection
                                {
                                    Debug.Log("[PlayerPc] Loading Infection scene and joining lobby");
                                    LoadSceneWithLobby("Games/infection", "infectionLobby");
                                
                                }
                                // Add more games here for keys 2-5 if needed
                            }
                            else
                            {
                                // Normal number key input for other tabs
                                if (i < NumberKeyLabels.Length)
                                {
                                    typedInput += NumberKeyLabels[i];
                                    RefreshScreen();
                                }
                            }
                        }
                        keyConsumedThisFrame = true;
                        break;
                    }
                }
                if (keyConsumedThisFrame) continue;
            }

            // Option keys index 1+ type their labels as normal characters
            if (OptionKeybinds != null && OptionKeyLabels != null)
            {
                for (int i = 1; i < OptionKeybinds.Length; i++)
                {
                    if (OptionKeybinds[i] == null) continue;
                    Collider c = OptionKeybinds[i].GetComponent<Collider>();
                    if (c != null && c.bounds.Intersects(finger.bounds))
                    {
                        if (Time.time - lastOptionKeyTime >= KEY_DELAY)
                        {
                            lastOptionKeyTime = Time.time;
                            if (i < OptionKeyLabels.Length)
                            {
                                typedInput += OptionKeyLabels[i];
                                RefreshScreen();
                            }
                        }
                        keyConsumedThisFrame = true;
                        break;
                    }
                }
            }
        }
    }

    /// <summary>Checks a single key GameObject for finger collision with debounce.</summary>
    private bool CheckSingleKey(GameObject key, BoxCollider finger, float delay, ref float lastTime)
    {
        if (key == null) return false;
        Collider c = key.GetComponent<Collider>();
        if (c == null || !c.bounds.Intersects(finger.bounds)) return false;
        if (Time.time - lastTime < delay) return false;
        lastTime = Time.time;
        return true;
    }

    /// <summary>Checks a key array for collision, appends the matching label to typedInput.</summary>
    private bool CheckKeyArray(GameObject[] keys, string[] labels, BoxCollider finger)
    {
        if (keys == null || labels == null) return false;
        if (Time.time - lastLetterKeyTime < KEY_DELAY) return false;

        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == null) continue;
            Collider c = keys[i].GetComponent<Collider>();
            if (c != null && c.bounds.Intersects(finger.bounds))
            {
                lastLetterKeyTime = Time.time;
                if (i < labels.Length)
                {
                    typedInput += labels[i];
                    RefreshScreen();
                }
                return true;
            }
        }
        return false;
    }

    /// <summary>Checks arrow keys for tab navigation. Returns true if a key was hit.</summary>
    private bool CheckArrowKeys(BoxCollider finger)
    {
        if (ArrowKeybinds == null) return false;
        if (Time.time - lastArrowKeyTime < ARROW_DELAY) return false;

        for (int i = 0; i < ArrowKeybinds.Length; i++)
        {
            if (ArrowKeybinds[i] == null) continue;
            Collider c = ArrowKeybinds[i].GetComponent<Collider>();
            if (c != null && c.bounds.Intersects(finger.bounds))
            {
                lastArrowKeyTime = Time.time;
                // [0] = Up = previous tab, [1] = Down = next tab
                ChangeTab(currentTab + (i == 0 ? -1 : 1));
                return true;
            }
        }
        return false;
    }

    // ── Action Handlers ───────────────────────────────────────────────
    private void OnEnterPressed()
    {
        switch (currentTab)
        {
            case 0: HandleRoomEnter(); break;
            case 1: HandleNameEnter(); break;
            case 2: HandleColorEnter(); break;
        }
    }

    private void HandleRoomEnter()
    {
        if (typedInput.Length == 0) return;

        string code = typedInput.Trim().ToUpper();
        activeRoomCode = code;
        typedInput     = "";

        Debug.Log($"[PlayerPc] Joining room with code: {code}");

        if (PhotonNetwork.InRoom)
            StartCoroutine(LeaveAndJoinPrivate(code));
        else
            PhotonVRManager.JoinPrivateRoom(code);

        RefreshScreen();
        UpdateRoomCodeOverlay();
    }

    /// <summary>
    /// Leaves the current room and waits for proper state transition before joining the new one.
    /// Ensures proper connection state and avoids Photon state conflicts.
    /// </summary>
    private IEnumerator LeaveAndJoinPrivate(string code)
    {
        // Only proceed if we're connected to a game server
        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogWarning("[PlayerPc] Not connected to server, cannot leave room");
            yield break;
        }

        // Only leave if we're actually in a room
        if (!PhotonNetwork.InRoom)
        {
            Debug.Log("[PlayerPc] Not in a room, joining private room directly");
            PhotonVRManager.JoinPrivateRoom(code);
            yield break;
        }

        // Store the original JoinRoomOnConnect setting to restore later
        bool originalJoinOnConnect = PhotonVRManager.Manager.JoinRoomOnConnect;
        PhotonVRManager.Manager.JoinRoomOnConnect = false; // Disable auto-joining during private room operation

        bool leftRoom = false;
        PhotonNetwork.LeaveRoom();

        // Wait for the room to be left AND state to be ready, with longer timeout
        float timeout = 10f;
        while (!leftRoom && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            
            // Check if we've successfully left the room AND state is ready
            if (!PhotonNetwork.InRoom && PhotonNetwork.NetworkClientState != Photon.Realtime.ClientState.Leaving)
            {
                leftRoom = true;
                Debug.Log($"[PlayerPc] Successfully left room, state: {PhotonNetwork.NetworkClientState}");
                break;
            }
            
            yield return null;
        }

        // Additional wait to ensure state is fully settled
        yield return new WaitForSeconds(1.0f);

        // Join the new private room if we successfully left and state is ready
        if (!PhotonNetwork.InRoom && PhotonNetwork.IsConnected && PhotonNetwork.NetworkClientState == Photon.Realtime.ClientState.JoinedLobby)
        {
            Debug.Log($"[PlayerPc] Joining private room: {code}");
            PhotonVRManager.JoinPrivateRoom(code);
        }
        else if (!PhotonNetwork.InRoom && PhotonNetwork.IsConnected && PhotonNetwork.NetworkClientState == Photon.Realtime.ClientState.ConnectedToMaster)
        {
            Debug.Log($"[PlayerPc] Connected to master, joining private room: {code}");
            PhotonVRManager.JoinPrivateRoom(code);
        }
        else
        {
            Debug.LogWarning($"[PlayerPc] Cannot join room - State: {PhotonNetwork.NetworkClientState}, Connected: {PhotonNetwork.IsConnected}, InRoom: {PhotonNetwork.InRoom}");
        }

        // Wait a bit more to ensure private room join attempt completes
        yield return new WaitForSeconds(0.5f);

        // Restore the original JoinRoomOnConnect setting
        PhotonVRManager.Manager.JoinRoomOnConnect = originalJoinOnConnect;
        Debug.Log($"[PlayerPc] Restored JoinRoomOnConnect to: {originalJoinOnConnect}");
    }

    // Public method to show JoinTrigger room code
    public void ShowJoinTriggerRoomCode(string code)
    {
        joinTriggerCode = code;
        RefreshScreen();
        Debug.Log($"[PlayerPc] JoinTrigger room code: {code}");
    }

    private void HandleNameEnter()
    {
        if (typedInput.Length == 0) return;

        PhotonVRManager.SetUsername(typedInput.Trim());
        typedInput = "";
        RefreshScreen();
    }

    private void HandleColorEnter()
    {
        // Apply the current RGB color
        PhotonVRManager.SetColour(currentColor);
        
        int r = Mathf.RoundToInt(currentColor.r * 255);
        int g = Mathf.RoundToInt(currentColor.g * 255);
        int b = Mathf.RoundToInt(currentColor.b * 255);
        
        Debug.Log($"[PlayerPc] Applied color RGB ({r}, {g}, {b})");
        RefreshScreen();
    }
}
