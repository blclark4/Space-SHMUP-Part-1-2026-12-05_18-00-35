using System;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    [Header("Inscribed")]

    [Header("SheildObjects")]
    [SerializeField] private GameObject[] shields = new GameObject[6];



    public Vector3 rotationVelocity = new Vector3(0, 0, 90);

    private Vector3 rotationalPosition = new Vector3(0, 0, 0);

    float rotationalDrag = -1;

    int levelShown = 0;
    
    GameObject currentSheild = null;

    Hero hero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hero = Hero.S;
        currentSheild = shields[levelShown].gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (hero.shieldLevel != levelShown)
        {

            levelShown = Mathf.FloorToInt(hero.shieldLevel);
            for (int i = 1;  i < shields.Length; i++)
            {
                if (i == levelShown)
                {
                    shields[i].SetActive(true);
                }
                else
                {
                    shields[i].SetActive(false);
                }
            }
            currentSheild = shields[levelShown];

        }
        // apply rotation to local position
        rotationalPosition.x += rotationVelocity.x * Time.deltaTime;
        rotationalPosition.y += rotationVelocity.y * Time.deltaTime;
        rotationalPosition.z += rotationVelocity.z * Time.deltaTime;

        // apply drag
        if (Math.Abs(rotationVelocity.x) < (rotationalDrag * -1)) rotationVelocity.x = 0;
        else rotationVelocity.x += rotationalDrag * (rotationVelocity.x < 0 ? -1: 1);
        if (Math.Abs(rotationVelocity.y) < (rotationalDrag * -1)) rotationVelocity.y = 0;
        else rotationVelocity.y += rotationalDrag * (rotationVelocity.y < 0 ? -1 : 1);
        if (Math.Abs(rotationVelocity.z) < (rotationalDrag * -1)) rotationVelocity.z = 0;
        else rotationVelocity.z += rotationalDrag * (rotationVelocity.z < 0 ? -1 : 1);


        if (currentSheild != null)
        {
            currentSheild.transform.Rotate(rotationVelocity);
        }

    }
}
