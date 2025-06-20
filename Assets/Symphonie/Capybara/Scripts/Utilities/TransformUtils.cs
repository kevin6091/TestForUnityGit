using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

namespace Symphonie.Capybara
{
    public static class TransformUtils
    {
        public static bool IsOffspring(Transform root, Transform offspring)
        {
            for (; offspring != null; offspring = offspring.parent)
            {
                if (offspring == root)
                    return true;
            }
            return false;
        }

        public static void SortByHierarchy(Transform[] transforms)
        {
            System.Array.Sort(transforms, (x, y) =>
            {
                if (TransformUtils.IsOffspring(x, y))
                    return -1;
                else if (TransformUtils.IsOffspring(y, x))
                    return 1;
                return x.GetSiblingIndex().CompareTo(y.GetSiblingIndex());
            });
        }

        public static void SortByHierarchy<T>(T[] objects, Func<T, Transform> getTransform)
        {
            System.Array.Sort(objects, (xobj, yobj) =>
            {
                var x = getTransform(xobj);
                var y = getTransform(yobj);
                if (TransformUtils.IsOffspring(x, y))
                    return -1;
                else if (TransformUtils.IsOffspring(y, x))
                    return 1;
                return x.GetSiblingIndex().CompareTo(y.GetSiblingIndex());
            });
        }

        public static void SortByHierarchy(GameObject[] objs)
        {
            System.Array.Sort(objs, (x, y) =>
            {
                if (TransformUtils.IsOffspring(x.transform, y.transform))
                    return -1;
                else if (TransformUtils.IsOffspring(y.transform, x.transform))
                    return 1;
                return x.transform.GetSiblingIndex().CompareTo(y.transform.GetSiblingIndex());
            });
        }

        public static Transform[] GetPathTransforms(Transform leaf, Transform root = null, bool includeRoot = true, bool includeLeaf = true)
        {
            List<Transform> path = new();
            if (!includeLeaf)
                leaf = leaf?.parent;
            for (; leaf != null && leaf != root; leaf = leaf.parent)
                path.Add(leaf.transform);
            if (leaf == null && root != null)
                throw new System.Exception("Leaf is not a child of root");
            if (includeRoot && root != null)
                path.Add(root.transform);
            path.Reverse();
            return path.ToArray();
        }

        /// <summary>
        /// Get shared path segments from two transform paths.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="comparePath"></param>
        /// <param name="compareByName">Compare path segment by name instead of reference.</param>
        /// <returns>Returns path consist of shared Transforms. If <c><paramref name="compareByName"/></c> is <c>true</c>, segments from <c><paramref name="path"/></c> will be returnd.</returns>
        /// <exception cref="System.ArgumentNullException"></exception>
        public static Transform[] GetSharedPathTransforms(Transform[] path, Transform[] comparePath, bool compareByName = false)
        {
            if (path == null)
                throw new System.ArgumentNullException(nameof(path));
            if (comparePath == null)
                throw new System.ArgumentNullException(nameof(comparePath));

            int sharedCount = 0;
            for (int i = 0; i < path.Length && i < comparePath.Length; i++)
            {
                bool eq = compareByName ? (path[i].name == comparePath[i].name) : path[i] == comparePath[i];
                if (eq)
                    sharedCount++;
                else
                    break;
            }
            return path.Take(sharedCount).ToArray();
        }

        /// <summary>
        /// Find transform based on path segments
        /// </summary>
        /// <param name="root">Root node to search from</param>
        /// <param name="pathSegments">Array of path segments</param>
        /// <param name="findNearest">If true, returns the nearest matching node when the full path cannot be found</param>
        /// <returns>Found transform, returns null if not found</returns>
        public static Transform FindTransform(Transform root, IEnumerable<string> pathSegments, bool findNearest = false)
        {
            foreach (var seg in pathSegments)
            {
                var child = root.Find(seg);
                if (child == null)
                {
                    if (findNearest)
                        return root;
                    else
                        return null;
                }
                root = child;
            }
            return root;
        }

        /// <summary>
        /// Find the branching point of the path segments
        /// </summary>
        /// <param name="root">Root node to search from</param>
        /// <param name="pathSegments">Array of path segments</param>
        /// <returns>Returns the branching transform and the index of the branching point</returns>
        public static (Transform branchingTransform, int branchingIndex) FindBranching(Transform root, IEnumerable<string> pathSegments)
        {
            int index = 0;
            foreach (var seg in pathSegments)
            {
                var child = root.Find(seg);
                if (child == null)
                    break;
                index++;
                root = child;
            }
            return (root, index);
        }

        public static (Transform[] path, int branchingIndex) FindBranchingPath(Transform root, IEnumerable<string> pathSegments, bool includeRoot = true)
        {
            List<Transform> path = new();
            if (includeRoot)
                path.Add(root);

            int index = 0;
            foreach (var seg in pathSegments)
            {
                var child = root.Find(seg);
                if (child == null)
                    break;
                index++;
                root = child;
                path.Add(root);
            }
            return (path.ToArray(), index);
        }


        public static IEnumerable<Transform> EnumerateAllOffsprings(Transform root, bool includeSelf = true)
        {
            if (includeSelf)
                yield return root;
            foreach (Transform child in root)
            {
                foreach (var off in EnumerateAllOffsprings(child, includeSelf: true))
                    yield return off;
            }
        }


    }


    public static class TransformExtentions
    {
        public static bool IsOffspringOf(this Transform offspring, Transform ancestor)
        {
            for (; offspring != null; offspring = offspring.parent)
            {
                if (offspring == ancestor)
                    return true;
            }
            return false;
        }
        public static bool IsAncestorOf(this Transform ancestor, Transform offspring) => TransformUtils.IsOffspring(offspring, ancestor);

        public static Transform FindTransform(this Transform root, IEnumerable<string> pathSegments, bool findNearest = false)
            => TransformUtils.FindTransform(root, pathSegments, findNearest);

        public static (Transform branchingTransform, int branchingIndex) FindBranching(this Transform root, IEnumerable<string> pathSegments)
            => TransformUtils.FindBranching(root, pathSegments);

        public static (Transform[] path, int branchingIndex) FindBranchingPath(this Transform root, IEnumerable<string> pathSegments, bool includeRoot = true)
            => TransformUtils.FindBranchingPath(root, pathSegments, includeRoot);

        public static string GetPathString(this Transform transform, Transform root = null)
        {
            List<string> path = new();
            for (var p = transform; p != null && p != root; p = p.parent)
                path.Add(p.name);
            path.Reverse();
            return string.Join("/", path);
        }
    }
}