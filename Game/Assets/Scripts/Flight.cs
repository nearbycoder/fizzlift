using UnityEngine;
using System;

namespace Fizzlift
{
public partial class Flight : MonoBehaviour
{
    enum Page
    {
        Title,
        Guide,
        Play,
        Pause,
        Help,
        Board,
        Shop,
        Atlas,
        Finale,
        Settings,
        Confirm
    }
    Page page = Page.Title, previous, back;
    Journal journal;
    Run r => journal.run;
    Run display;
    float yaw, pitch = 9, sensitivity = 2.3f, fov = 65, acc, noticeTime, saveIn;
    string notice = "", saveMessage = "";
    bool motion = true, simple, eco, showGuide = true, dirty, heldPulse;
    int perk, selected, launchFrame;
    bool Mobile => touchProof || Application.isMobilePlatform || Input.touchSupported && Input.touchCount > 0;
    const string Key = "flight1";
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        new GameObject("Fizzlift").AddComponent<Flight>();
    }
    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 4;
        Application.targetFrameRate = 60;
        LoadArt();
        LoadType();
        journal = Journal.Read(PlayerPrefs.GetString(Key));
        if (journal == null)
        {
            journal = Journal.Read(PlayerPrefs.GetString(Key + "b"));
            if (PlayerPrefs.HasKey(Key))
                saveMessage = journal == null ? "Save unreadable. Starting fresh." : "Recovered the last backup.";
        }
        if (journal == null)
            journal = new Journal();
        yaw = r.heading;
        pitch = r.tilt;
        sensitivity = PlayerPrefs.GetFloat("turn", 2.3f);
        fov = PlayerPrefs.GetFloat("fov", 65);
        motion = PlayerPrefs.GetInt("motion", 1) == 1;
        simple = PlayerPrefs.GetInt("simple", Application.isMobilePlatform ? 1 : 0) == 1;
        showGuide = PlayerPrefs.GetInt("guide", 1) == 1;
        gore = Mathf.Clamp(PlayerPrefs.GetInt("gore", 2), 0, 2);
        SetEco(PlayerPrefs.GetInt("eco", 0) == 1);
        display = new Run();
        display.Begin(1);
        PoseCrew(-1);
        r.onEvent = Respond;
        StartSurvey();
    }
    // The shared title view is a separate cast. Cycling a preview never advances a save.
    int crew = -1;
    void PoseCrew(int stop)
    {
        crew = stop;
        int k = display.stage = Mathf.Max(0, stop);
        for (int j = 0; j < Run.Max; j++)
        {
            display.mobs[j] = new Run.Mob { wait = -1 };
            sizes[j] = 0;
        }
        display.mobs[0] = new Run.Mob { x = -428, z = 1570, boss = true, kind = k, hp = 1, turn = 9 };
        if (stop < 0)
        {
            display.mobs[1] = new Run.Mob { x = -250, z = 1220, kind = 4, ace = true, hp = 1 };
            display.mobs[2] = new Run.Mob { x = -602, z = 1228, kind = 3, hp = 1 };
            display.mobs[3] = new Run.Mob { x = -570, z = 1238, kind = 2, hp = 1 };
            return;
        }
        int first = Run.FirstWild[k];
        display.mobs[1] = new Run.Mob { x = -206, z = 1241, kind = k, wild = first, hp = 1, turn = 12 };
        display.mobs[2] =
            new Run.Mob { x = -590, z = 1228, kind = k, wild = first + Run.WildCount(k) - 1, hp = 1, turn = 12 };
    }
    void CycleCrew(int delta) => PoseCrew((crew + 1 + delta + Run.Count + 1) % (Run.Count + 1) - 1);
    void SetEco(bool value)
    {
        eco = value;
        Application.targetFrameRate = eco ? 30 : 60;
        QualitySettings.antiAliasing = eco ? 0 : 4;
    }
    void Save()
    {
        if (!dirty || survey)
            return;
        try
        {
            string value = journal.Encode();
            if (PlayerPrefs.HasKey(Key) && PlayerPrefs.GetString(Key).Length + value.Length < 920000)
                PlayerPrefs.SetString(Key + "b", PlayerPrefs.GetString(Key));
            else
                PlayerPrefs.DeleteKey(Key + "b");
            PlayerPrefs.SetString(Key, value);
            PlayerPrefs.Save();
            saveIn = 12;
            dirty = false;
        }
        catch (Exception)
        {
            saveMessage = "Storage full. This run could not be saved.";
        }
    }
    void SetPage(Page p)
    {
        if (p == Page.Help)
            lesson = 0;
        page = p;
        showOrder = false;
        acc = 0;
        Cursor.lockState = p == Page.Play && !Mobile ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = p != Page.Play || Mobile;
        touchMove = Vector2.zero;
        leftId = -1;
        rightId = -1;
        heldPulse = heldJump = heldToss = heldHit = heldGrab = false;
        if (p == Page.Play)
        {
            launchFrame = Time.frameCount;
            transform.position = V(r.x * .01f, 1.72f + r.y * .01f, r.z * .01f);
        }
        else
            Save();
    }
    void Continue()
    {
        if (r.Playing)
        {
            yaw = r.heading;
            pitch = r.tilt;
            SetPage(Page.Play);
        }
        else if (r.won)
            SetPage(Page.Finale);
        else if (r.day == 0)
            Begin();
        else
            SetPage(Page.Board);
    }
    void Begin()
    {
        if (!journal.Start(perk))
            return;
        dirty = true;
        Save();
        effects.Clear();
        ClearPulp();
        Array.Clear(sizes, 0, sizes.Length);
        yaw = r.heading;
        pitch = r.tilt;
        transform.position = V(r.x * .01f, 1.72f + r.y * .01f, r.z * .01f);
        noticeTime = 0;
        SetPage(Page.Play);
    }
    void Banner(string s)
    {
        notice = s;
        noticeTime = 2.15f;
    }
    void OnApplicationPause(bool paused)
    {
        if (paused && journal != null)
            Suspend();
    }
    void OnApplicationFocus(bool focused)
    {
        if (!focused && journal != null)
            Suspend();
    }
    void Suspend()
    {
        if (survey)
            return;
        if (page == Page.Play)
            SetPage(Page.Pause);
        else
            Save();
    }
    void OnApplicationQuit()
    {
        if (journal != null)
            Save();
    }
    static int Degree(float degrees) => (Mathf.RoundToInt(degrees) % 360 + 360) % 360;
    Vector2 touchMove, origin, look;
    int leftId = -1, rightId = -1;
    bool touchAttack, touchSuck, heldJump, heldToss, heldHit, heldGrab;
    void TouchControls()
    {
        touchAttack = touchSuck = false;
        look = Vector2.zero;
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            Vector2 p = (t.position - new Vector2(safe.x, Screen.height - safe.yMax)) / scale;
            p.y = H - p.y;
            if (t.phase == TouchPhase.Canceled || t.phase == TouchPhase.Ended)
            {
                if (leftId == t.fingerId)
                {
                    touchMove = Vector2.zero;
                    leftId = -1;
                }
                if (rightId == t.fingerId)
                    rightId = -1;
                continue;
            }
            if (t.phase == TouchPhase.Began)
            {
                if (p.x > W - 100 && p.y < 105)
                {
                    SetPage(Page.Pause);
                    return;
                }
                if (p.x < 292 && p.y < 105)
                {
                    showOrder = !showOrder;
                    continue;
                }
                if (p.x < W * .41f && leftId < 0)
                {
                    origin = p;
                    leftId = t.fingerId;
                }
                else if (p.x > W - 326 && p.y > H - 171)
                {
                }
                else if (p.x > W - 335 && p.y > H - 297)
                {
                    if (p.x > W - 135)
                        heldPulse = true;
                    else if (p.x > W - 232)
                        heldJump = true;
                    else
                        heldToss = true;
                }
                else if (rightId < 0)
                    rightId = t.fingerId;
            }
            if (t.fingerId == leftId)
                touchMove = Vector2.ClampMagnitude((p - origin) / 64, 1);
            else if (t.fingerId == rightId)
                look = t.deltaPosition / scale * .103f * sensitivity;
            else if (p.y > H - 171 && p.x > W - 326)
            {
                if (p.x > W - 168)
                    touchAttack = true;
                else
                    touchSuck = true;
            }
        }
    }
    void Update()
    {
        Layout();
        if (survey)
        {
            Survey();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (page == Page.Play)
                SetPage(Page.Pause);
            else if (page == Page.Pause)
                SetPage(Page.Play);
            else if (page == Page.Help || page == Page.Settings)
                CloseSheet();
            else if (page == Page.Atlas || page == Page.Shop)
                SetPage(back);
            else if (page == Page.Guide)
                SetPage(guideReturn);
            else if (page == Page.Confirm)
                SetPage(Page.Finale);
            else
                SetPage(Page.Title);
            return;
        }
        if (page == Page.Title || page == Page.Help)
        {
            int step = Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : Input.GetKeyDown(KeyCode.RightArrow) ? 1 : 0;
            if (step != 0)
            {
                if (page == Page.Title)
                    CycleCrew(step);
                else
                    lesson = (lesson + step + 5) % 5;
            }
        }
        if (page == Page.Guide)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
                TurnPage(1);
            if (Input.GetKeyDown(KeyCode.LeftArrow))
                TurnPage(-1);
            if (Input.GetKeyDown(KeyCode.Tab))
                SelectForm((form + 1) % (4 + Run.WildCount(species)));
            if (Input.GetKeyDown(KeyCode.N))
                NextUnlogged();
            if (Input.GetKeyDown(KeyCode.Z))
                magnified = !magnified;
            return;
        }
        if (page == Page.Atlas)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
                selected = (selected + 5) % 6;
            if (Input.GetKeyDown(KeyCode.DownArrow))
                selected = (selected + 1) % 6;
        }
        if (page != Page.Play)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                if (page == Page.Title)
                    Continue();
                else if (page == Page.Board)
                    BoardAction();
                else if (page == Page.Pause)
                    SetPage(Page.Play);
            }
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (page == Page.Board)
                {
                    back = page;
                    SetPage(Page.Shop);
                }
                else if (page == Page.Shop)
                    SetPage(back);
            }
            return;
        }
        if (Time.frameCount <= launchFrame + 1)
            return;
        if (Mobile)
            TouchControls();
        else
            look = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * sensitivity;
        if (page != Page.Play)
            return;
        float dt = Mathf.Min(Time.deltaTime, .125f);
        if (Input.GetKey(KeyCode.RightArrow))
            look.x += 155 * dt;
        if (Input.GetKey(KeyCode.LeftArrow))
            look.x -= 155 * dt;
        if (Input.GetKey(KeyCode.UpArrow))
            look.y += 85 * dt;
        if (Input.GetKey(KeyCode.DownArrow))
            look.y -= 85 * dt;
        yaw = Mathf.Repeat(yaw + look.x, 360);
        pitch = Mathf.Clamp(pitch - look.y, -60, 84);
        float xAxis = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float zAxis = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        if (Mobile)
        {
            xAxis = touchMove.x;
            zAxis = -touchMove.y;
        }
        int move =
            xAxis * xAxis + zAxis * zAxis > .08f ? Degree(yaw + Mathf.Atan2(xAxis, zAxis) * Mathf.Rad2Deg) : 360;
        if (move < 360)
            bob += dt * 10;
        bool hit = Input.GetKey(KeyCode.F) || (Mobile ? touchAttack : Input.GetMouseButton(0));
        bool suck = Input.GetKey(KeyCode.E) || (Mobile ? touchSuck : Input.GetMouseButton(1)) || simple && hit;
        heldPulse |= Input.GetKeyDown(KeyCode.R);
        heldJump |= Input.GetKeyDown(KeyCode.Space);
        heldToss |= Input.GetKeyDown(KeyCode.Q);
        bool sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ||
                      (Mobile && touchMove.magnitude > .89f);
        heldHit |= hit;
        heldGrab |= suck;
        if (hit && !r.HasPopper && swingTime <= 0)
            Swing();
        acc += dt * Run.Hz;
        while (acc >= 1 && r.Playing)
        {
            acc--;
            journal.Input(Degree(yaw), move,
                          (hit || heldHit ? Run.Attack : 0) | (suck || heldGrab ? Run.Vacuum : 0) |
                              (heldPulse ? Run.Pulse : 0) | (sprint ? Run.RunFast : 0) |
                              (heldJump ? Run.Jump : 0) | (heldToss ? Run.Toss : 0),
                          Mathf.RoundToInt(pitch));
            heldPulse = heldJump = heldToss = heldHit = heldGrab = false;
            dirty = true;
        }
        saveIn -= dt;
        noticeTime -= dt;
        if (saveIn <= 0)
            Save();
        if (!r.Playing)
        {
            back = Page.Board;
            SetPage(Page.Board);
        }
    }
    void LateUpdate()
    {
        View(page == Page.Play || page == Page.Title || page == Page.Finale || page == Page.Guide ? Time.deltaTime
                                                                                                  : 0);
    }
    void CloseSheet()
    {
        if (page == Page.Settings)
        {
            PlayerPrefs.SetFloat("turn", sensitivity);
            PlayerPrefs.SetFloat("fov", fov);
            PlayerPrefs.SetInt("motion", motion ? 1 : 0);
            PlayerPrefs.SetInt("simple", simple ? 1 : 0);
            PlayerPrefs.SetInt("guide", showGuide ? 1 : 0);
            PlayerPrefs.SetInt("gore", gore);
            PlayerPrefs.SetInt("eco", eco ? 1 : 0);
            PlayerPrefs.Save();
        }
        SetPage(previous);
    }
    void BoardAction()
    {
        if (r.Complete)
        {
            if (!journal.Advance())
                return;
            dirty = true;
            Save();
            selected = r.stage;
            effects.Clear();
            ClearPulp();
            if (r.won)
                SetPage(Page.Finale);
            else
            {
                back = Page.Board;
                SetPage(Page.Atlas);
            }
        }
        else
            Begin();
    }
}
}
