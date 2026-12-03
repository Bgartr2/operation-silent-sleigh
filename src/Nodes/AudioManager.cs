using System.Collections.Generic;
using Godot;

namespace JammerInc.Game;

public partial class AudioManager : Node
{
    private readonly Dictionary<string, AudioStream> _streams = [];

    private AudioStreamPlayer _musicPlayer = null!;
    private AudioStreamPlayer _sfxPlayer = null!;
    private string _currentLoopKey = "";

    public bool IsMuted { get; private set; }

    public override void _Ready()
    {
        _musicPlayer = new AudioStreamPlayer
        {
            Bus = "Master",
            VolumeDb = -10f
        };
        AddChild(_musicPlayer);

        _sfxPlayer = new AudioStreamPlayer
        {
            Bus = "Master",
            VolumeDb = -4f
        };
        AddChild(_sfxPlayer);

        CacheStream("lab", "res://assets/Audio/lab_ambience_loop.ogg");
        CacheStream("sortie", "res://assets/Audio/sortie_pulse_loop.ogg");
        CacheStream("upload", "res://assets/Audio/mdf_upload.wav");
        CacheStream("jam_ok", "res://assets/Audio/jam_success.wav");
        CacheStream("hit", "res://assets/Audio/sleigh_hit.wav");
        CacheStream("debrief", "res://assets/Audio/sortie_complete.wav");
        CacheStream("easter_egg", "res://assets/Audio/The_Midnight_Sleigh_Offensive.mp3");
    }

    public void PlayLoop(string key)
    {
        if (_currentLoopKey == key && _musicPlayer.Playing)
            return;

        _currentLoopKey = key;

        if (!_streams.TryGetValue(key, out var stream))
        {
            _musicPlayer.Stop();
            return;
        }

        _musicPlayer.Stream = stream;
        _musicPlayer.Play();
    }

    public void StopLoop()
    {
        _currentLoopKey = "";
        _musicPlayer.Stop();
    }

    public void PlaySfx(string key)
    {
        if (IsMuted)
            return;

        if (_streams.TryGetValue(key, out var stream))
        {
            _sfxPlayer.Stream = stream;
            _sfxPlayer.Play();
        }
    }

    public void ToggleMute()
    {
        SetMuted(!IsMuted);
    }

    public void SetMuted(bool muted)
    {
        IsMuted = muted;
        AudioServer.SetBusMute(AudioServer.GetBusIndex("Master"), IsMuted);
    }

    private void CacheStream(string key, string path)
    {
        if (ResourceLoader.Exists(path))
        {
            var stream = GD.Load<AudioStream>(path);
            if (stream is not null)
                _streams[key] = stream;
        }
    }
}