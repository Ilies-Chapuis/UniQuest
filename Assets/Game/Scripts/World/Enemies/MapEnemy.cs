using System.Collections.Generic;
using UnityEngine;
using UniQuest.Data;

namespace UniQuest.Game
{
    // Un ennemi visible sur la carte
    public class MapEnemy : MapEntity
    {
        [Tooltip("Identifiant unique (sauvegardé)")]
        [SerializeField] protected string mapEnemyId = "boss";
        [SerializeField] private EnemyData enemy;
        [SerializeField] private string speaker = "";
        [TextArea(2, 4)] [SerializeField] private string[] introLines = new string[0];
        [Tooltip("Affiché en revenant sur la carte après la victoire")]
        [TextArea(2, 4)] [SerializeField] private string[] victoryLines = new string[0];
        [Tooltip("Coché : le battre termine le jeu (écran de fin)")]
        [SerializeField] private bool finalBoss;
        [Tooltip("Id de secours si la fiche est perdue")]
        [SerializeField] private string enemyId = "";
        [Tooltip("Ennemis qui combattent avec lui (ids des fiches)")]
        [SerializeField] private string[] escortIds = new string[0];
        [Tooltip("Il n'apparaît qu'une fois cet ennemi de la carte battu (vide = toujours là)")]
        [SerializeField] private string appearsAfter = "";
        [Header("Animation")]
        [SerializeField] private float bobAmplitude = 0.06f;
        [SerializeField] private float bobSpeed = 2.5f;

        private Vector3 basePosition;
        protected bool triggered;

        // Encore jouable (pas déjà en combat, rien d'ouvert)
        public bool CanEngage
        {
            get
            {
                if (triggered || UniQuest.UI.UIState.BlocksGameplay)
                {
                    return false;
                }
                return Session == null || !Session.IsTransitioning;
            }
        }

        protected override void Start()
        {
            base.Start();
            basePosition = transform.position;
        }

        public override void Refresh()
        {
            if (Session.State.IsMapEnemyDefeated(mapEnemyId))
            {
                Hide();
            }

            // Pas encore là : l'ennemi dont il dépend n'est pas battu
            if (appearsAfter != "" && !Session.State.IsMapEnemyDefeated(appearsAfter))
            {
                Hide();
            }
        }

        protected virtual void Update()
        {
            if (Time.timeScale > 0f)
                transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobAmplitude);
        }

        // Collider solide + zone de contact
        protected override void Awake()
        {
            if (GetComponent<Collider2D>() != null) return;
            var body = gameObject.AddComponent<BoxCollider2D>();
            body.size = new Vector2(0.8f, 0.8f);
            var contact = gameObject.AddComponent<BoxCollider2D>();
            contact.size = new Vector2(1.3f, 1.3f);
            contact.isTrigger = true;
        }

        // Parler à l'ennemi lance aussi le combat
        public override void Interact(UniQuest.Gameplay.PlayerController player)
        {
            var carnet = UniQuest.Gameplay.CombatData.instance;
            if (carnet != null) carnet.Remember(player.transform.position, transform.position);
            Engage();
        }

        // Sa réplique, puis le combat contre lui
        public virtual void Engage()
        {
            if (enemy == null && Session != null && Session.Database != null) enemy = Session.Database.FindEnemy(enemyId);
            if (triggered || enemy == null) return;
            triggered = true;
            Say(speaker, introLines, StartTheFight);
        }

        // Lui seul, ou lui et son escorte
        private void StartTheFight()
        {
            List<EnemyData> group = new List<EnemyData>();
            group.Add(enemy);
            foreach (string id in escortIds)
            {
                EnemyData escort = Session.Database.FindEnemy(id);
                if (escort != null)
                {
                    group.Add(escort);
                }
            }
            Session.StartFight(group, mapEnemyId, speaker, victoryLines, finalBoss);
        }

        // Utilisé par le générateur
        public void Configure(string id, EnemyData data, string speakerName, string[] intro, string[] victory,
                              bool isFinal = false, string dataId = null, string[] escort = null, string after = "")
        {
            if (escort == null)
            {
                escort = new string[0];
            }
            escortIds = escort;
            if (after == null)
            {
                after = "";
            }
            appearsAfter = after;
            finalBoss = isFinal;
            enemyId = dataId;
            if (enemyId == null && data != null)
            {
                enemyId = data.id;
            }
            if (enemyId == null)
            {
                enemyId = "";
            }
            mapEnemyId = id;
            enemy = data;
            speaker = speakerName;
            introLines = intro;
            victoryLines = victory;
        }
    }
}
