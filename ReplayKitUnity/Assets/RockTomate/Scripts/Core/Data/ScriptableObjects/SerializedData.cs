using System;
using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.Libraries.OdinSerializer;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Utilizes Odin Serializer to Serialize ScriptableObject and handles serialization callbacks.
    /// </summary>
    /// <seealso cref="SerializedScriptableObject" />
    public abstract class SerializedData : SerializedScriptableObject
    {
        private static readonly Dictionary<SerializedData, Guid> DataToId = new Dictionary<SerializedData, Guid>();
        private static readonly Dictionary<Guid, SerializedData> IdToData = new Dictionary<Guid, SerializedData>();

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

        private static void RegisterSerializedData(SerializedData data)
        {
            Guid id;
            if (DataToId.TryGetValue(data, out id))
            {
                // found object instance, update ID
                data.Id = id;
                data._mIdBackup = data.Id;
                if (!IdToData.ContainsKey(id))
                    IdToData.Add(id, data);

                return;
            }

            if (data.Id == Guid.Empty)
            {
                // No ID yet, generate a new one.
                data.Id = Guid.NewGuid();
                data._mIdBackup = data.Id;
                IdToData.Add(data.Id, data);
                DataToId.Add(data, data.Id);
                return;
            }

            SerializedData tmp;
            if (!IdToData.TryGetValue(data.Id, out tmp))
            {
                // ID not known to the DB, so just register it
                IdToData.Add(data.Id, data);
                DataToId.Add(data, data.Id);
                return;
            }

            if (tmp == data)
            {
                // DB inconsistency
                DataToId.Add(data, data.Id);
                return;
            }

            if (tmp == null)
            {
                // object in DB got destroyed, replace with new
                IdToData[data.Id] = data;
                DataToId.Add(data, data.Id);
                return;
            }

            // we got a duplicate, generate new ID
            data.Id = Guid.NewGuid();
            data._mIdBackup = data.Id;
            IdToData.Add(data.Id, data);
            DataToId.Add(data, data.Id);
        }

        private static void UnregisterSerializedData(SerializedData serializedData)
        {
            IdToData.Remove(serializedData.Id);
            DataToId.Remove(serializedData);
        }

        protected override void OnAfterDeserialize()
        {
            if (Id == Guid.Empty || Id != _mIdBackup)
                RegisterSerializedData(this);
        }

        protected override void OnBeforeSerialize()
        {
            if (Id == Guid.Empty || Id != _mIdBackup)
                RegisterSerializedData(this);
        }

        private void OnDestroy()
        {
            UnregisterSerializedData(this);
            Id = Guid.Empty;
        }

        protected bool Equals(SerializedData other)
        {
            return base.Equals(other) && _uniqueId.Equals(other._uniqueId) && _mIdBackup.Equals(other._mIdBackup);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            if (obj.GetType() != GetType())
                return false;

            return Equals((SerializedData) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                int hashCode = base.GetHashCode();
                hashCode = (hashCode * 397) ^ Id.GetHashCode();
                hashCode = (hashCode * 397) ^ _mIdBackup.GetHashCode();
                return hashCode;
            }
        }
    }
}