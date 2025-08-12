using UnityEngine;

namespace SDK.Prefabs
{
    public static class HierarchyUtility
    {
        public static string GetFullHierarchyPath(Transform currentTransform)
        {
            if (currentTransform.parent == null)
            {
                // If there's no parent, this is the root. Skip returning the root's name.
                return string.Empty;
            }
            else if (currentTransform.parent.parent == null)
            {
                // If the parent has no parent, this is the child of the root. Return its name.
                return currentTransform.name;
            }
            else
            {
                // Recursively get the parent's hierarchy path and append the current name
                string parentPath = GetFullHierarchyPath(currentTransform.parent);
                return string.IsNullOrEmpty(parentPath) ? currentTransform.name : parentPath + "/" + currentTransform.name;
            }
        }

        
        public static string GetParentHierarchyPath(Transform currentTransform)
        {
            if (currentTransform.parent == null)
            {
                // If there's no parent, this is the root
                return string.Empty;
            }
            else
            {
                // Recursively get the parent's hierarchy path
                return GetFullHierarchyPath(currentTransform.parent);
            }
        }
    }
}