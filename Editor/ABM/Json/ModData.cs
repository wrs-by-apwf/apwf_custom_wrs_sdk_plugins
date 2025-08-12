using System.Collections.Generic;

namespace SDK.Json
{
    [System.Serializable]
    public struct ModData
    {
        public string VersionX;
        public string VersionY;
        public string VersionZ;
        public string VersionW;
        
        public int BuildCount;
        public List<string> BuildsDates;
    }
}