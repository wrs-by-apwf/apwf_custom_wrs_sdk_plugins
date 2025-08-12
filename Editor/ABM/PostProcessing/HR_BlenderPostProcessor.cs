using System;
using System.IO;
using UnityEditor;
using UnityEngine;
/*
namespace HR.SDK
{
  public class HR_BlenderPostProcessor : AssetPostprocessor
  {
    private Mesh[] usedMeshes = new Mesh[0];

    public void OnPostprocessModel(GameObject gameObject)
    {
      ModelImporter assetImporter = this.assetImporter as ModelImporter;
      if (!(Path.GetExtension(assetImporter.assetPath) == ".blend"))
        return;
      this.BakeTransform(gameObject.transform, ((AssetImporter) assetImporter).assetPath);
      Debug.Log((object) ("Blender Postprocessor Note: File " + ((AssetImporter) assetImporter).assetPath + " has been processed"));
    }

    public void BakeTransform(Transform selectedTransform, string debugFileInfo)
    {
      if ((UnityEngine.Object) selectedTransform.gameObject.GetComponent<MeshFilter>() == (UnityEngine.Object) null)
      {
        foreach (Transform parent in selectedTransform)
        {
          this.BakeTransformRecursive(parent, true, debugFileInfo);
          parent.Rotate(new Vector3(90f, 0.0f, 0.0f));
        }
      }
      else
      {
        this.BakeTransformRecursive(selectedTransform, true, debugFileInfo);
        selectedTransform.Rotate(new Vector3(90f, 0.0f, 0.0f));
      }
    }

    private void BakeTransformRecursive(Transform parent, bool isRootElement, string debugFileInfo)
    {
      if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
        return;
      if ((UnityEngine.Object) parent.GetComponent<SkinnedMeshRenderer>() != (UnityEngine.Object) null)
      {
        parent.gameObject.AddComponent<MeshFilter>();
        MeshFilter component1 = parent.gameObject.GetComponent<MeshFilter>();
        SkinnedMeshRenderer component2 = parent.GetComponent<SkinnedMeshRenderer>();
        Mesh sharedMesh = component2.sharedMesh;
        component1.mesh = sharedMesh;
        component2.updateWhenOffscreen = true;
      }
      string name = parent.gameObject.name;
      if ((UnityEngine.Object) parent.GetComponent<MeshFilter>() != (UnityEngine.Object) null && (UnityEngine.Object) parent.GetComponent<SkinnedMeshRenderer>() == (UnityEngine.Object) null)
      {
        if (name.EndsWith("_col") || name.EndsWith("_colv") || name.EndsWith("_colvis") || name.EndsWith("_colconvis") || name.EndsWith("_colcon") || name.EndsWith("_trig"))
        {
          MeshCollider meshCollider = parent.gameObject.GetComponent<MeshCollider>();
          if ((UnityEngine.Object) meshCollider == (UnityEngine.Object) null)
            meshCollider = parent.gameObject.AddComponent<MeshCollider>();
          if (name.EndsWith("_col") || name.EndsWith("_colcon") || name.EndsWith("_trig"))
          {
            MeshRenderer component = parent.GetComponent<MeshRenderer>();
            if ((UnityEngine.Object) component != (UnityEngine.Object) null)
              UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component);
          }
          if (name.EndsWith("_colcon") || name.EndsWith("_colconvis"))
            meshCollider.convex = true;
          if (name.EndsWith("_trig"))
          {
            meshCollider.convex = true;
            meshCollider.isTrigger = true;
          }
        }
        else if (name.EndsWith("_nocol"))
        {
          Collider component = parent.GetComponent<Collider>();
          if ((UnityEngine.Object) component != (UnityEngine.Object) null)
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component);
        }
      }
      if (!isRootElement)
      {
        parent.localPosition = new Vector3(parent.localPosition.x, parent.localPosition.z, -parent.localPosition.y);
        parent.localRotation = new Quaternion(parent.localRotation.x, parent.localRotation.z, -parent.localRotation.y, parent.localRotation.w);
        parent.localScale = new Vector3(parent.localScale.x, parent.localScale.z, parent.localScale.y);
      }
      if ((UnityEngine.Object) parent.gameObject.GetComponent<MeshFilter>() != (UnityEngine.Object) null)
        this.FixMeshRotation(parent.gameObject, debugFileInfo);
      foreach (Transform parent1 in parent)
        this.BakeTransformRecursive(parent1, false, debugFileInfo);
    }

    private void FixMeshRotation(GameObject go, string debugFileInfo)
    {
      MeshFilter component1 = go.GetComponent<MeshFilter>();
      Mesh sharedMesh = component1.sharedMesh;
      if ((UnityEngine.Object) go.GetComponent<Renderer>() != (UnityEngine.Object) null)
      {
        Renderer component2 = go.GetComponent<Renderer>();
        for (int index = 0; index < component2.sharedMaterials.Length; ++index)
        {
          if ((UnityEngine.Object) component2.sharedMaterials[index] == (UnityEngine.Object) null)
          {
            Debug.LogWarning((object) ("Warning while postprocessing asset " + debugFileInfo + ", object '" + go.name + "': renderer material equals null"));
            component2.materials[index] = new Material(Shader.Find("Diffuse"))
            {
              color = Color.white
            };
          }
          else
          {
            string name = component2.sharedMaterials[index].name;
            if (name.Contains("&&&"))
            {
              int num = name.IndexOf("&&&");
              if (num > 0)
                name.Substring(num + 3);
            }
          }
        }
      }
      if ((UnityEngine.Object) sharedMesh == (UnityEngine.Object) null)
      {
        Debug.Log((object) ("ERROR while post-processing game object " + go.name + " of .blend asset " + debugFileInfo + ": No mesh attached"));
      }
      else
      {
        string str = sharedMesh.name;
        if (str.Contains("&&&"))
        {
          int length = str.IndexOf("&&&");
          if (length > 0)
          {
            str = str.Substring(0, length);
            if (length + 3 < go.name.Length)
              go.name = go.name.Substring(length + 3);
          }
          for (int index = 0; index < this.usedMeshes.Length; ++index)
          {
            if (str + ",b" == this.usedMeshes[index].name)
            {
              component1.sharedMesh = this.usedMeshes[index];
              str += "_notUsed";
              MeshCollider component3 = go.GetComponent<MeshCollider>();
              if ((UnityEngine.Object) component3 != (UnityEngine.Object) null)
              {
                component3.sharedMesh = component1.sharedMesh;
                break;
              }
              break;
            }
          }
        }
        sharedMesh.name = str;
        if (sharedMesh.name.Contains(",b") || sharedMesh.name.EndsWith("_notUsed"))
          return;
        Vector3[] vertices = sharedMesh.vertices;
        Vector3[] normals = sharedMesh.normals;
        Vector4[] tangents = sharedMesh.tangents;
        int length1 = vertices.Length;
        int length2 = normals.Length;
        int length3 = tangents.Length;
        for (int index = 0; index < length1; ++index)
          vertices[index] = new Vector3(vertices[index].x, vertices[index].z, -vertices[index].y);
        for (int index = 0; index < length2; ++index)
          normals[index] = new Vector3(normals[index].x, normals[index].z, -normals[index].y);
        for (int index = 0; index < length3; ++index)
          tangents[index] = new Vector4(tangents[index].x, tangents[index].z, -tangents[index].y, tangents[index].w);
        sharedMesh.vertices = vertices;
        sharedMesh.normals = normals;
        sharedMesh.tangents = tangents;
        sharedMesh.RecalculateBounds();
        if (sharedMesh.normals.Length == 0)
          Debug.Log((object) ("ERROR while post-processing mesh " + sharedMesh.name + " of .blend asset " + debugFileInfo + ": Normals missing"));
        sharedMesh.name += ",b";
        Array.Resize<Mesh>(ref this.usedMeshes, this.usedMeshes.Length + 1);
        this.usedMeshes[this.usedMeshes.Length - 1] = sharedMesh;
      }
    }
  }
}
*/