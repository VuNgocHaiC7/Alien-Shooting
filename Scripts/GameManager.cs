using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public Gamestate state;
    public Camera cam;
    public bool isOnMobile;
    public Enemy[] enemyPbs; // Danh sách các prefab của Enemy
    public int wavePerLevel; // Số wave của mỗi level
    public int enemyPerLevel; // Số lượng enemy của mỗi wave
    public int enemyUpPerLevel; // Số lượng enemy tăng lên mỗi level
    public int bulletExtra; // Số lượng đạn tăng lên mỗi level
    public float timeDownPerLevel; // Thời gian giảm mỗi level

    private List<Enemy> _enemySpawneds; // Danh sách các enemy đã được spawn
    private int _killed;
    private int _level = 1;
    private int _waveCounting = 1;
    private int _score;

    private bool _isSlowed; // Biến kiểm tra xem có đang bị chậm hay không
    private bool _isBeginSlow; // Biến kiểm tra xem đã bắt đầu chậm hay chưa

    public int Killed { get => _killed; set => _killed = value; }
    public bool IsSlowed { get => _isSlowed; set => _isSlowed = value; }
    public int Score { get => _score; }

    public override void Awake()
    {
        MakeSingleton(false); // Không cho nó tồn tại khi chuyển cảnh
        _enemySpawneds = new List<Enemy>();
    }

    public override void Start()
    {
        state = Gamestate.Starting;

        if (AudioController.Ins)
        {
            AudioController.Ins.PlayBackgroundMusic();
        }
    }

    private void Update()
    {
        if (state != Gamestate.Playing)
            return;

        if (CanSlow() && !_isBeginSlow)
        {
            _isBeginSlow = true;
            float delay = Random.Range(0.01f, 0.05f);
            Timer.Schedule(this, delay, () =>
            {
                SlowController.Ins.DoSlowmotion();
            }, true);

        }

        if (Time.timeScale < 1 && _killed >= _enemySpawneds.Count && state != Gamestate.WaveComplete)
        {
            if (_waveCounting % wavePerLevel == 0)
            {
                state = Gamestate.WaveComplete;
                enemyPerLevel += enemyUpPerLevel;
                _level++;
                if (GUIManager.Ins)
                {
                    GUIManager.Ins.UpdateLevelText(_level);
                    if (GUIManager.Ins.waveCompletedDialog)
                    {
                        GUIManager.Ins.waveCompletedDialog.Show(true);
                    }
                }
                Debug.Log("You Won!");
            }
            else
            {
                ResetData();
                Spawn();
                _waveCounting++;
                state = Gamestate.Playing;
            }
        }
        if (Time.timeScale >= 0.9f && !CanSlow() && _killed < _enemySpawneds.Count &&
            state != Gamestate.Gameover && _isSlowed)
        {
            state = Gamestate.Gameover;
            if (GUIManager.Ins && GUIManager.Ins.gameoverDialog)
            {
                GUIManager.Ins.gameoverDialog.Show(true);
            }
            _score = 0;
            Debug.Log("Game Over!");
        }
    }

    public void Spawn()
    {
        if(!SlowController.Ins || !Player.Ins)
            return;

        SlowController.Ins.slowdownLength = (enemyPerLevel / 2 + 1.5f) - timeDownPerLevel * _waveCounting;

        Player.Ins.Bullet = enemyPerLevel + bulletExtra;

        if (enemyPbs == null || enemyPbs.Length <= 0)
            return;

        for (int i = 0; i < enemyPerLevel; i++)
        {
            int randIdx = Random.Range(0, enemyPbs.Length);

            var enemyPb = enemyPbs[randIdx];

            float spawnPosX = Random.Range(-8, 8);
            float spawnPosY = Random.Range(7f, 8.5f);
            Vector3 spawnPos = new Vector3(spawnPosX, spawnPosY, 0f);

            if (enemyPb)
            {
                var enemyClone = Instantiate(enemyPb, spawnPos, Quaternion.identity);
                _enemySpawneds.Add(enemyClone);
            }
        }

        if (GUIManager.Ins)
        {
            GUIManager.Ins.UpdateBulletsText(Player.Ins.Bullet);
        }
    }

    public void ResetData()
    {
        _isSlowed = false;
        _isBeginSlow = false;
        _killed = 0;

        if (state == Gamestate.Gameover)
        {
            _waveCounting = 1;
            _level = 1;
        }

        state = Gamestate.Starting;

        if (_enemySpawneds == null || _enemySpawneds.Count <= 0)
            return;

        for (int i = 0; i < _enemySpawneds.Count; i++)
        {
            var enemy = _enemySpawneds[i];
            if (enemy)
            {
                Destroy(enemy.gameObject);
            }
        }
        _enemySpawneds.Clear();
    }

    public void NextLevel()
    {
        if (state == Gamestate.WaveComplete)
        {
            Timer.Schedule(this, 1f, () =>
            {
                _waveCounting = 1;
                ResetData();
                Spawn();
                state = Gamestate.Playing;
            });
        }
    }

    public void StartGame()
    {
        ResetData();
        Timer.Schedule(this, 1f, () =>
        {
            Spawn();
            state = Gamestate.Playing;
        });

        if (GUIManager.Ins)
        {
            GUIManager.Ins.UpdateLevelText(_level);
            GUIManager.Ins.UpdateBulletsText(Player.Ins.Bullet);
            GUIManager.Ins.ShowGamePlay(true);
        }
    }

    public void AddScore()
    {
        _score++;
        Pref.BestScore = _score;
    }

    private bool CanSlow()
    {
        if (_enemySpawneds == null || _enemySpawneds.Count <= 0)
            return false;

        int check = 0;

        for (int i = 0; i < _enemySpawneds.Count; i++)
        {
            var enemy = _enemySpawneds[i];
            if (enemy && enemy.CanSlow)
            {
                check++;
            }
        }

        if (check == _enemySpawneds.Count)
        {
            return true;
        }
        return false;
    }
}
