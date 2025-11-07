using MelonLoader;
using RHCreate.Core.JsonObject;
using UnityEngine;

namespace RHCreate.Core;

[RegisterTypeInIl2Cpp]
public class PlantActuator : MonoBehaviour
{
    public Dictionary<string, List<Script.Component>> Scripts = new();

    private void Start()
    {
        // 检查Scripts字典是否包含"Start"键，避免KeyNotFoundException
        if (Scripts.TryGetValue("Start", out var script))
        {
            ComponentActuator.Execute(script, this);
        }
    }
}