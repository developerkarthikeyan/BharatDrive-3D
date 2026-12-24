using System;
using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.Core
{
    [Serializable]
    public class StateRegionInfo
    {
        public string stateCode;       // e.g. "TN"
        public string stateName;       // e.g. "Tamil Nadu"
        public string sceneName;       // e.g. "Phase1_TamilNadu_Prototype"
        public string roadDataFile;    // e.g. "TamilNadu_Roads.json"
        public bool isUnlocked = true;
        public string description;
    }

    /// <summary>
    /// Manages India's state-by-state map expansion.
    /// Phase 1 ships with Tamil Nadu ("TN"); future phases add Kerala ("KL"), Karnataka ("KA"), etc.
    /// </summary>
    public class StateExpansionManager : MonoBehaviour
    {
        public static StateExpansionManager Instance { get; private set; }

        [Header("Active State")]
        public string currentStateCode = "TN";

        [Header("Registered Indian States")]
        public List<StateRegionInfo> states = new List<StateRegionInfo>
        {
            new StateRegionInfo
            {
                stateCode = "TN",
                stateName = "Tamil Nadu",
                sceneName = "Phase1_TamilNadu_Prototype",
                roadDataFile = "TamilNadu_Cities.json",
                isUnlocked = true,
                description = "Full Tamil Nadu highway network: Chennai, Vellore, Salem, Coimbatore, Ooty, Trichy, Madurai, Kanyakumari."
            },
            new StateRegionInfo
            {
                stateCode = "KL",
                stateName = "Kerala",
                sceneName = "State_Kerala",
                roadDataFile = "Kerala_Cities.json",
                isUnlocked = false,
                description = "Coming in future expansion: Kochi, Munnar, Thiruvananthapuram."
            },
            new StateRegionInfo
            {
                stateCode = "KA",
                stateName = "Karnataka",
                sceneName = "State_Karnataka",
                roadDataFile = "Karnataka_Cities.json",
                isUnlocked = false,
                description = "Coming in future expansion: Bengaluru, Mysuru, Mangaluru."
            }
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public StateRegionInfo GetActiveState()
        {
            return states.Find(s => s.stateCode == currentStateCode) ?? states[0];
        }
    }
}
