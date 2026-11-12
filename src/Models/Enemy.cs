
using System;

enum EnemyType {Ground, Aerial}

class Enemy
{
    private string _name;
    private Guid _guid;
    private string _icon;
    private EnemyType _type;
    private int _max_health;
    private int _health;
    private int _damage;
    private int _speed;
    private int _bounty;

    public Enemy()
    {
        
    }
}