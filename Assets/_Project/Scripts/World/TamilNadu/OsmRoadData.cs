using System;
using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World.TamilNadu
{
    [Serializable]
    public class OsmRoadSegment
    {
        public string highwayRef;   // e.g. "NH48", "NH44", "ECR"
        public string roadName;
        public float widthMeters = 11f;
        public int lanes = 2;
        public List<Vector3> points = new List<Vector3>();
    }

    [Serializable]
    public class OsmCityNode
    {
        public string name;
        public string tamilName;
        public float lat;
        public float lon;
        public string[] highways;
    }

    [Serializable]
    public class OsmStateRoadDataset
    {
        public string state;
        public string scale;
        public float originLat;
        public float originLon;
        public List<OsmCityNode> cities = new List<OsmCityNode>();
        public List<OsmRoadSegment> roads = new List<OsmRoadSegment>();
    }
}
