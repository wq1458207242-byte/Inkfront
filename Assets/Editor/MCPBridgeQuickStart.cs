using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class MCPBridgeQuickStart
{
    private const string BridgeTypeName = "UnityMCP.Editor.MCPBridgeServer";

    static MCPBridgeQuickStart()
    {
        EditorApplication.delayCall += StartBridge;
    }

    [MenuItem("Window/AB Unity MCP/Start Bridge")]
    [MenuItem("Tools/Start AB Unity MCP Bridge")]
    public static void StartBridge()
    {
        InvokeBridgeMethod("Start");
    }

    [MenuItem("Window/AB Unity MCP/Stop Bridge")]
    [MenuItem("Tools/Stop AB Unity MCP Bridge")]
    public static void StopBridge()
    {
        InvokeBridgeMethod("Stop");
    }

    [MenuItem("Window/AB Unity MCP/Restart Bridge")]
    [MenuItem("Tools/Restart AB Unity MCP Bridge")]
    public static void RestartBridge()
    {
        StopBridge();
        EditorApplication.delayCall += StartBridge;
    }

    private static void InvokeBridgeMethod(string methodName)
    {
        Type bridgeType = FindBridgeType();
        if (bridgeType == null)
        {
            Debug.LogError("[MCP Quick Start] Could not find UnityMCP.Editor.MCPBridgeServer.");
            return;
        }

        MethodInfo method = bridgeType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
        if (method == null)
        {
            Debug.LogError($"[MCP Quick Start] Could not find MCPBridgeServer.{methodName}().");
            return;
        }

        method.Invoke(null, null);
        Debug.Log($"[MCP Quick Start] MCPBridgeServer.{methodName}() invoked.");
    }

    private static Type FindBridgeType()
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType(BridgeTypeName);
            if (type != null)
            {
                return type;
            }
        }

        return null;
    }
}
