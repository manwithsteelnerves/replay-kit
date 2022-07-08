using System;
using System.ComponentModel;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Converters;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store reference to a GameObject
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(UnityGameObjectConverter))]
    public class UnityGameObject
    {
        [SerializeField]
        private GameObject _value;

        /// <summary>
        /// Method which will be used to find GameObject with
        /// </summary>
        public GameObjectFindType FindType = GameObjectFindType.Default;

        [SerializeField]
        public enum GameObjectFindType
        {
            Default,
            Tag,
            Name,
        }

        /// <summary>
        /// GameObject tag by which it will be found
        /// </summary>
        public string Tag;

        /// <summary>
        /// GameObject name by which it will be found
        /// </summary>
        public string Name;

        /// <summary>
        /// GameObject value
        /// </summary>
        public GameObject Value
        {
            get
            {
                if (_value == null)
                {
                    switch (FindType)
                    {
                        case GameObjectFindType.Default:
                            return _value;

                        case GameObjectFindType.Tag:

                            _value = GameObject.FindWithTag(Tag);

                            break;
                        case GameObjectFindType.Name:

                            _value = GameObject.Find(Name);

                            break;
                        default:
                            return null;
                    }
                }

                return _value;
            }
            set
            {
                _value = value;
            }
        }

        /// <summary>
        /// Creates a new instance of UnityGameObject struct.
        /// </summary>
        /// <param name="gameObject">Unity GameObject value.</param>
        /// <returns>Instantiated value.</returns>
        public static UnityGameObject Create(GameObject gameObject)
        {
            var newGameObject = new UnityGameObject
            {
                Value = gameObject
            };
            return newGameObject;
        }

        /// <summary>
        /// Creates a new instance of UnityGameObject struct from a tag.
        /// </summary>
        /// <param name="tag">Unity GameObject tag.</param>
        /// <returns>Instantiated value.</returns>
        public static UnityGameObject CreateFromTag(string tag)
        {
            var newGameObject = new UnityGameObject
            {
                Tag = tag
            };
            return newGameObject;
        }

        /// <summary>
        /// Creates a new instance of UnityGameObject struct.
        /// </summary>
        /// <param name="name">Unity GameObject name.</param>
        /// <returns>Instantiated value.</returns>
        public static UnityGameObject CreateFromName(string name)
        {
            var newGameObject = new UnityGameObject
            {
                Name = name
            };
            return newGameObject;
        }

        public bool Equals(UnityGameObject other)
        {
            return Equals(_value, other._value) && string.Equals(Tag, other.Tag) && string.Equals(Name, other.Name);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            return obj is UnityGameObject && Equals((UnityGameObject)obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (_value != null ? _value.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Tag != null ? Tag.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Name != null ? Name.GetHashCode() : 0);
                return hashCode;
            }
        }
    }
}