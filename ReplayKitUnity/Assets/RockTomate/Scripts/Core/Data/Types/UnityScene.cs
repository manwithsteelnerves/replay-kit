using System;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using HardCodeLab.RockTomate.Core.Converters;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store and resolve a Unity Scene.
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(UnitySceneConverter))]
    public struct UnityScene
    {
        [SerializeField]
        private SceneAsset _sceneAsset;

        [SerializeField]
        private string _scenePath;

        /// <summary>   
        /// Asset representation of the scene, used to store reference of the Scene asset.
        /// </summary>
        public SceneAsset Asset
        {
            get { return _sceneAsset; }
            set
            {
                _sceneAsset = value;
                ScenePath = AssetDatabase.GetAssetPath(_sceneAsset);
            }
        }

        /// <summary>
        /// Path where Scene is located.
        /// </summary>
        public string ScenePath
        {
            get
            {
                if (string.IsNullOrEmpty(_scenePath))
                    _scenePath = AssetDatabase.GetAssetPath(_sceneAsset);

                return _scenePath;
            }
            set { _scenePath = value; }
        }

        /// <summary>
        /// Gets a runtime Scene. Note it will be invalid unless scene has been loaded first.
        /// </summary>
        public Scene Value
        {
            get { return SceneManager.GetSceneByPath(ScenePath); }
        }

        public UnityScene(string scenePath)
        {
            _scenePath = scenePath;
            _sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(_scenePath);
        }

        public UnityScene(int unityAssetInstanceId) 
            : this(AssetDatabase.GetAssetPath(unityAssetInstanceId))
        {
        }

        public UnityScene(Scene scene) 
            : this(scene.path)
        {

        }

        public UnityScene(SceneAsset asset) 
            : this(asset.GetInstanceID())
        {

        }

        public bool Equals(UnityScene other)
        {
            return Equals(_sceneAsset, other._sceneAsset)
                   && string.Equals(_scenePath, other._scenePath);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            return obj is UnityScene && Equals((UnityScene)obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                return ((_sceneAsset != null ? _sceneAsset.GetHashCode() : 0) * 397) ^ (_scenePath != null ? _scenePath.GetHashCode() : 0);
            }
        }
    }
}