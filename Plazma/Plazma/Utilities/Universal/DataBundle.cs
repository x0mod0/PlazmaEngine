using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{

    /// <summary>
    /// Generic container to store and pass data in the runtime in the key-value format
    /// </summary>
    public class DataBundle
    {

        #region Fields

        Hashtable data;

        #endregion

        public DataBundle()
        {
            data = new Hashtable();
        }

        #region Functions

        /// <summary>
        /// Try to get a value with the given key. If no value with such key found, a default value will be returned.
        /// </summary>
        public T Get<T>(object key)
        {
            if (data.ContainsKey(key))
                return (T)data[key];

            return default(T);
        }

        /// <summary>
        /// Try to get a value with the given key. If no value with such key found, a passed default value will be returned.
        /// </summary>
        public T Get<T>(object key, T defaultValue)
        {
            if (data.ContainsKey(key))
                return (T)data[key];

            return defaultValue;
        }
        
        /// <summary>
        /// Adds a new record with the given key.
        /// </summary>>
        public void Add(object key, object value)
        {
            data.Add(key, value);
        }

        /// <summary>
        /// Checks if the data bundle contains a record with the provided key.
        /// </summary>
        public bool Has(object key)
        {
            return data.Contains(key);
        }

        /// <summary>
        /// Checks if the data bundle contains all provided keys.
        /// </summary>
        public bool HasMultiple(params object[] keys)
        {
            foreach (object obj in keys)
            {
                if (!Has(obj))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Checks if the data bundle contains records with all provided keys.
        /// If a key wasn't found, an exception is thrown.
        /// </summary>
        public void Verify(params object[] keys)
        {
            foreach (object obj in keys)
            {
                if (!Has(obj))
                {
                    string ekey = (obj is string) ? (obj as string) : obj.ToString();
                    throw new Exception("The data bundle does not contain any record with the provided key '" + ekey + "'.");
                }
            }
        }

        /// <summary>
        /// Removes a record with the given key.
        /// </summary>
        public void Remove(object key)
        {
            if (data.ContainsKey(key))
                data.Remove(key);
        }

        #endregion

    }
}
