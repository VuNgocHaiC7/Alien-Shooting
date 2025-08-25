using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Singleton<Player>
{
    public GameObject viewFinderPrefab;

    private int _bullet;
    private Camera _cam;
    private GameObject _viewFinderClone;

    public int Bullet { get => _bullet; set => _bullet = value; }

    public override void Awake()
    {
        MakeSingleton(false); // Không cho nó tồn tại khi chuyển cảnh
    }

    public override void Start()
    {
        if (!GameManager.Ins)
            return;

        _cam = GameManager.Ins.cam;

        if (GameManager.Ins.isOnMobile || !viewFinderPrefab)
        {
            return;
        }

        _viewFinderClone = Instantiate(viewFinderPrefab, new Vector3(10000, 10000, 0f), Quaternion.identity);
    }

    private void Update()
    {
        if (!_cam)
            return;

        Vector3 mousePos = _cam.ScreenToWorldPoint(Input.mousePosition); // Chuyển tọa độ chuột sang tọa độ thế giới game

        _viewFinderClone.transform.position = new Vector3(mousePos.x
            ,mousePos.y, 0f);

        if (Input.GetMouseButtonDown(0)) // Bắt đầu bắn khi nhấn chuột trái
        {
            Shoot(mousePos);
        }


    }

    private void Shoot(Vector3 mousePos)
    {
        if(_bullet <=0 || !GameManager.Ins || GameManager.Ins.state != Gamestate.Playing)
            return;

        _bullet--;

        Vector3 shootingDir = _cam.transform.position - mousePos;
        shootingDir.Normalize();
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, shootingDir, 0.1f); // Trả về tất cả các va chạm trên đường bắn

        if (hits == null || hits.Length <= 0)
            return;

        for (int i = 0; i < hits.Length; i++)
        {
            var hitted = hits[i];

            if (!hitted.collider)
                continue;
            
            var enemy = hitted.collider.GetComponent<Enemy>();
            if (enemy) // Nếu có component Enemy thì gọi Dead
            {
                enemy.Dead();
            }
        }

        if (GUIManager.Ins)
        {
            GUIManager.Ins.UpdateBulletsText(_bullet); // Cập nhật số lượng đạn còn lại
        }

        if (AudioController.Ins)
        {
            AudioController.Ins.PlaySound(AudioController.Ins.shootingSound);
        }

        if (CinemachineController.Ins)
        {
            CinemachineController.Ins.ShakeTrigger(); // Kích hoạt hiệu ứng rung camera khi bắn
        }
    }
}
