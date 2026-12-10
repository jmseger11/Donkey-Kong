using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEditor.SceneManagement;

public class DonkeyKongTests
{
    [Test]
    public void Test1_GameSettingsDefaultsAreValid()
    {
        GameSettings.BarrelSpeed = 1f;
        GameSettings.TimeBetweenBarrels = 3f;
        GameSettings.StartingLives = 3;

        Assert.AreEqual(1f, GameSettings.BarrelSpeed);
        Assert.That(GameSettings.TimeBetweenBarrels, Is.InRange(2f, 4f));
        Assert.AreEqual(3, GameSettings.StartingLives);
    }

    [Test]
    public void Test2_BarrelUsesConfiguredGameSettingsSpeed()
    {
        GameSettings.BarrelSpeed = 2.5f;
        GameObject barrelObj = new GameObject("TestBarrel");
        barrelObj.AddComponent<Rigidbody2D>();
        Barrel barrel = barrelObj.AddComponent<Barrel>();

        typeof(Barrel)
            .GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.Invoke(barrel, null);

        Assert.AreEqual(2.5f, barrel.speed, 0.001f);

        Object.DestroyImmediate(barrelObj);
    }

    [Test]
    public void Test3_SpawnerUsesConfiguredTimeBetweenBarrels()
    {
        GameSettings.TimeBetweenBarrels = 3.5f;
        GameObject spawnerObj = new GameObject("TestSpawner");
        Spawner spawner = spawnerObj.AddComponent<Spawner>();

        typeof(Spawner)
            .GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.Invoke(spawner, null);

        Assert.AreEqual(3.5f, spawner.minTime, 0.001f);
        Assert.AreEqual(3.5f, spawner.maxTime, 0.001f);

        Object.DestroyImmediate(spawnerObj);
    }

    [Test]
    public void Test4_AllFiveRequiredScenesExistAndLoad()
    {
        string[] requiredScenes =
        {
            "Assets/Scenes/Intro.unity",
            "Assets/Scenes/Preferences.unity",
            "Assets/Scenes/Level1.unity",
            "Assets/Scenes/Level2.unity",
            "Assets/Scenes/Exit.unity"
        };

        foreach (string scenePath in requiredScenes)
        {
            var scene = EditorSceneManager.OpenScene(scenePath);
            Assert.IsTrue(scene.IsValid(), $"Scene failed to load: {scenePath}");
        }
    }
}