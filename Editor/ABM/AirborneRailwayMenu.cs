using SDK.Railways;
using UnityEditor;
using UnityEngine;

public class AirborneRailwayWindow: EditorWindow
{
    
    private Railway _railway; // the railway that is currently being edited
    
    [MenuItem("Airborne Modding/Railways/Editor")]
    public static void ShowWindow()
    {
        GetWindow<AirborneRailwayWindow>("Railway Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Railway Editor", EditorStyles.boldLabel);

        if (GUILayout.Button("New Railway"))
        {
            // create a new game object that will hold the railway
            GameObject railway = new GameObject("Railway");
            
            // add a Railway component to the railway game object
            railway.AddComponent<Railway>();
            
            _railway = railway.GetComponent<Railway>();
            
            _railway.gameObject = railway;
        }
        
        if (GUILayout.Button("generate mesh"))
        {
            // generate the mesh for the railway
            _railway.contructMeshFromSpline();
        }


        if (GUILayout.Button("Save Railway As Prefab"))
        {
            _railway.saveAsPrefab();
        }

        GUILayout.Space(10);

        GUILayout.Label("Edit", EditorStyles.boldLabel);

        if (GUILayout.Button("Undo"))
        {
            // Implement Undo Logic
        }

        if (GUILayout.Button("Redo"))
        {
            // Implement Redo Logic
        }

        if (GUILayout.Button("Cut"))
        {
            // Implement Cut Logic
        }

        if (GUILayout.Button("Copy"))
        {
            // Implement Copy Logic
        }

        if (GUILayout.Button("Paste"))
        {
            // Implement Paste Logic
        }

        if (GUILayout.Button("Delete"))
        {
            // Implement Delete Logic
        }

        GUILayout.Space(10);

        GUILayout.Label("View", EditorStyles.boldLabel);

        if (GUILayout.Button("Zoom In"))
        {
            // Implement Zoom In Logic
        }

        if (GUILayout.Button("Zoom Out"))
        {
            // Implement Zoom Out Logic
        }

        if (GUILayout.Button("Reset View"))
        {
            // Implement Reset View Logic
        }

        if (GUILayout.Button("Toggle Grid"))
        {
            // Implement Toggle Grid Logic
        }

        if (GUILayout.Button("Toggle Snap to Grid"))
        {
            // Implement Toggle Snap to Grid Logic
        }

        GUILayout.Space(10);

        GUILayout.Label("Railway Tools", EditorStyles.boldLabel);

        GUILayout.Label("Spline Tools", EditorStyles.miniBoldLabel);

        if (GUILayout.Button("Add Control Point"))
        {
            // Implement Add Control Point Logic
        }

        if (GUILayout.Button("Remove Control Point"))
        {
            // Implement Remove Control Point Logic
        }

        if (GUILayout.Button("Edit Control Point"))
        {
            // Implement Edit Control Point Logic
        }

        if (GUILayout.Button("Smooth Spline"))
        {
            // Implement Smooth Spline Logic
        }

        GUILayout.Label("Track Tools", EditorStyles.miniBoldLabel);

        if (GUILayout.Button("Add Track Section"))
        {
            // Implement Add Track Section Logic
        }

        if (GUILayout.Button("Remove Track Section"))
        {
            // Implement Remove Track Section Logic
        }

        if (GUILayout.Button("Split Track"))
        {
            // Implement Split Track Logic
        }

        if (GUILayout.Button("Merge Track"))
        {
            // Implement Merge Track Logic
        }

        GUILayout.Label("Switches & Junctions", EditorStyles.miniBoldLabel);

        if (GUILayout.Button("Add Switch"))
        {
            // Implement Add Switch Logic
        }

        if (GUILayout.Button("Remove Switch"))
        {
            // Implement Remove Switch Logic
        }

        if (GUILayout.Button("Edit Switch"))
        {
            // Implement Edit Switch Logic
        }

        GUILayout.Label("Signals", EditorStyles.miniBoldLabel);

        if (GUILayout.Button("Add Signal"))
        {
            // Implement Add Signal Logic
        }

        if (GUILayout.Button("Remove Signal"))
        {
            // Implement Remove Signal Logic
        }

        if (GUILayout.Button("Edit Signal"))
        {
            // Implement Edit Signal Logic
        }
    }
}