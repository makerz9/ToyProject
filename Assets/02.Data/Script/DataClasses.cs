using UnityEngine;
using System.Globalization;

public interface ICsvData //왜 static이 아닌것이지
{
    int Id { get; }
    void Parse(string[] v); //!@#
}

//공용스탯 
[System.Serializable] //이 붙은 클래스만 에셋 파일에 저장
public class UnitStat: ICsvData
{
    public int id;
    public string name;
    public float maxHp;
    public float moveSpeed;

    //프로퍼티
    public int Id => id;


    public virtual void Parse(string[] v) //!@# virtual 부모 Parse(공통 4칸) + 자기 칸 2개를 읽음
    {
        id = int.Parse(v[0]);
        name = v[1]; //string이라 피싱필요 X
        maxHp = int.Parse(v[2]);
        moveSpeed = float.Parse(v[3], CultureInfo.InvariantCulture);
    }
}

//플레이어스탯
[System.Serializable]
public class PlayerStat: UnitStat { }

//적
[System.Serializable]
public class EnemyStat : UnitStat
{
    public float damage;
    public float attackInterval;

    public override void Parse(string[] v) //!@# 
    {
        base.Parse(v);
        damage = int.Parse(v[4]);
        attackInterval = float.Parse(v[5], CultureInfo.InvariantCulture);
    }

}

//무기관련
public enum WeaponType { Melee, Range }

[System.Serializable]
public class WeaponData : ICsvData
{
    public int id;
    public string name;
    public WeaponType type; //!@# 구체적인 타입 이름
    public float damage;
    public float attackInterval;

    public int Id => id;


    public void Parse(string[] v)
    {
        id = int.Parse(v[0]);
        name = v[1]; //string이라 피싱필요 X
        type = System.Enum.Parse<WeaponType>(v[2]);
        damage = float.Parse(v[3]);
        attackInterval = float.Parse(v[4], CultureInfo.InvariantCulture);
    }


}

