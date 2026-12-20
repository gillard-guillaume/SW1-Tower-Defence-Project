using System;
using System.Diagnostics;
using Avalonia.Threading;
using TowerDefence.ViewModels.Game;

namespace TowerDefence;

// Updates the game about 60 times per second, on the UI thread so the view can change
public class GameTimer
{
    private const int TicksPerSecond = 60;
    private readonly GameViewModel _game;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch = new();

    public GameTimer(GameViewModel game)
    {
        _game = game;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.0 / TicksPerSecond) };
        _timer.Tick += OnTick;
    }

    public void Start()
    {
        _stopwatch.Start();
        _timer.Start();
    }

    // A timer is never exactly on time: measure the real time since the last tick
    private void OnTick(object? sender, EventArgs e)
    {
        double deltaTime = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();
        _game.Update(deltaTime);
    }
}
