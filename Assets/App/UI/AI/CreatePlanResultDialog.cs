using System;
using System.Collections.Generic;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

namespace App.UI.AI
{
    public class CreatePlanResultDialog : FadeLayerContent
    {
        [SerializeField] private TextMeshProUGUI _ageText;
        [SerializeField] private TextMeshProUGUI _strokesText;
        [SerializeField] private TextMeshProUGUI _periodText;
        [SerializeField] private TextMeshProUGUI _issuesText;
        [SerializeField] private TextMeshProUGUI _objectivesText;
        [SerializeField] private Transform _resultNode;

        private List<PlanData> _firstDayPlanList = new()
        {
            new PlanData(){ Focus = "Serve Accuracy,Forehand Consistency", Tasks = "Drill serves for placement, practice forehand rallies,improve movement drills"},
            new PlanData(){ Focus = "Serve placement,Forehand depth", Tasks = "Target serving drills,deep forehand baseline practice"},
            new PlanData(){ Focus = "Serve-and-volley,Shot pressure", Tasks = "Serve + rush net for volley winners"},
            new PlanData(){ Focus = "Lateral movement,Stop-hit control", Tasks = "Side-to-side sprints with forehand/backhand shots"},
            new PlanData(){ Focus = "Crucial point pressure", Tasks = "Serve practice at 30-40 deficit scenarios"},
        };
        
        private List<PlanData> _secondDayPlanList = new()
        {
            new PlanData(){ Focus = "Net Play,Backhand Control,Agility", Tasks = "Work on volleys and backhand shots,incorporate quick movement exercises"},
            new PlanData(){ Focus = "Backhand stability,Net volleys", Tasks = "Backhand rally consistency, reactive net volleys"},
            new PlanData(){ Focus = "Baseline endurance", Tasks = "Crosscourt rallies shifting to down-the-line attacks"},
            new PlanData(){ Focus = "Forward sprints,Net coverage", Tasks = "Baseline sprint to drop shot + volley combos"},
            new PlanData(){ Focus = "Break point strategy", Tasks = "Attacking returns on opponent’s game points"},
        };
        
        private List<PlanData> _thirdDayPlanList = new()
        {
            new PlanData(){ Focus = "Match Strategy,Endurance", Tasks = "Play practice points to simulate matches,focus on tactical decisions"},
            new PlanData(){ Focus = "Attack-defense transition", Tasks = "Midcourt transition drills,overhead success rate practice"},
            new PlanData(){ Focus = "Counterattack defense", Tasks = "Offensive recovery drills, lobs to break pressure"},
            new PlanData(){ Focus = "Stamina rallies,Shot linkage", Tasks = "15+ shot continuous rally consistency"},
            new PlanData(){ Focus = "Tempo control,Emotion regulation", Tasks = "Deep breaths + tactical shifts in comeback games"},
        };
        public void Initialize()
        {

            SetResultItem(0, _firstDayPlanList[Random.Range(0, _firstDayPlanList.Count)]);
            
            SetResultItem(1, _secondDayPlanList[Random.Range(0, _secondDayPlanList.Count)]);
    
            SetResultItem(2, _thirdDayPlanList[Random.Range(0, _thirdDayPlanList.Count)]);
        }

        private void SetResultItem(int index, PlanData planData)
        {
            var tr = _resultNode.GetChild(index);
            TextMeshProUGUI focusText = tr.Find("Title/Content").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI taskText = tr.Find("TaskTitle/Task").GetComponent<TextMeshProUGUI>();
            focusText.text = planData.Focus;
            taskText.text = planData.Tasks;
        }

    }

    public class PlanData
    {
        public string Focus;
        public string Tasks;
    }
}
