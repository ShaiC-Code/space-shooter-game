using UnityEngine;
using System.Collections;
using MikrosClient;
using MikrosClient.Analytics;

public class MikrosTestEvents : MonoBehaviour
{
    private int inc = 0;

    void Start()
    {
        MikrosManager.Instance
            .AnalyticsController
            .LogEvent("game_started", (Hashtable customEventData) =>
            {
                Debug.Log("MIKROS event logged successfully: game_started");
            },
            onFailure =>
            {
                Debug.LogError("MIKROS event failed: " + onFailure);
            });
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            TestLog();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            FlushEvents();
        }
    }

    void TestLog()
    {
        Hashtable data = new Hashtable();
        data.Add("score", 200);
        data.Add("test_param_a", 123 + inc);
        data.Add("test_param_b", 456 + inc);
        data.Add("test_param_c", 789 + inc);
        inc++;

        MikrosManager.Instance
            .AnalyticsController
            .LogEvent("test_log", data, (Hashtable customEventData) =>
            {
                Debug.Log("Logged test_log");
            },
            onFailure =>
            {
                Debug.LogError("Failed: " + onFailure);
            });
    }

    void FlushEvents()
    {
        MikrosManager.Instance.AnalyticsController.FlushEvents();
        Debug.Log("Flushing Events");
    }
}
