using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Banners List", menuName = "SimpleArt/BannersList", order = 0)]
[Serializable]
public class BannersData: ScriptableObject{

    public GameObject[] banners;

}