using System;
using System.Collections.Generic;

namespace PurrNet.Lobby
{
    public interface IMetadata
    {
        void SetData(string key, string value);

        void SetData(IReadOnlyDictionary<string, string> values);

        string GetData(string key);

        bool TryGetData(string key, out string value);

        void RemoveData(string key);

        bool ContainsData(string key);

        event Action<string, string> onDataChanged;
    }
}
