using System;

namespace TowerDefence.Models;

public public interface IGameEntityModel
{
    public Guid Id {get;}
    public string Name {get;}
    public int Level {get;}
}