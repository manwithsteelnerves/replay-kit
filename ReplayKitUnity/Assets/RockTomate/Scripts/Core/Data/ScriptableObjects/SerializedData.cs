using System;
using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.RockTomate.Libraries.OdinSerializer;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Utilizes Odin Serializer to Serialize ScriptableObject and handles serialization callbacks.
    /// </summary>
    /// <seealso cref="SerializedScriptableObject" />
    [Serializable]
    public abstract class SerializedData : ScriptableObject, ISerializationCallbackReceiver
    {
        private static readonly Dictionary<ScriptableObject, Guid> DataToId = new Dictionary<ScriptableObject, Guid>();
        private static readonly Dictionary<Guid, ScriptableObject> IdToData = new Dictionary<Guid, ScriptableObject>();

        [HideInInspector]
        [SerializeField]
        private SerializationData serializationData;

        [SerializeField]
        private Guid _uniqueId = Guid.Empty;
        private Guid _mIdBackup = Guid.Empty;

        /// <summary>
        /// Unique Id of this Serialized Data.
        /// </summary>
        public Guid Id
        {
            get { return _uniqueId; }
            protected set { _uniqueId = value; }
        }

        private void RegisterSerializedData()
        {
            Guid id;
            if (DataToId.TryGetValue(this, out id))
            {
                // found object instance, update ID
                Id = id; 
                _mIdBackup = Id;
                if (!IdToData.ContainsKey(id))
                    IdToData.Add(id, this);

                return;
            }

            if (Id == Guid.Empty)
            {
                // No ID yet, generate a new one.
                Id = Guid.NewGuid();
                _mIdBackup = Id;
                IdToData.Add(Id, this);
                DataToId.Add(this, Id);
                return;
            }

            ScriptableObject tmp;
            if (!IdToData.TryGetValue(Id, out tmp))
            {
                // ID not known to the DB, so just register it
                IdToData.Add(Id, this);
                DataToId.Add(this, Id);
                return;
            }

            if (tmp == null)
            {
                // object in DB got destroyed, replace with new
                IdToData[Id] = this;
                DataToId.Add(this, Id);
                return;
            }

            if (tmp == this)
            {
                // DB inconsistency
                DataToId.Add(this, Id);
                return;
            }

            // we got a duplicate, generate new ID
            Id = Guid.NewGuid();
            _mIdBackup = Id;
            IdToData.Add(Id, this);
            DataToId.Add(this, Id);
        }

        private void UnregisterSerializedData()
        {
            IdToData.Remove(Id);
            DataToId.Remove(this);
        }

        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            UnitySerializationUtility.DeserializeUnityObject(this, ref serializationData);
            TryRegisterSerializedData();
        }

        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            TryRegisterSerializedData();
            UnitySerializationUtility.SerializeUnityObject(this, ref serializationData);
        }

        protected void TryRegisterSerializedData()
        {
            if (Id == Guid.Empty || Id != _mIdBackup)
                RegisterSerializedData();
        }

        private void OnDestroy()
        {
            UnregisterSerializedData();
            Id = Guid.Empty;
        }
    }
}