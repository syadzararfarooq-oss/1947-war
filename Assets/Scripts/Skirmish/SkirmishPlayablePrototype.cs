using System.Collections.Generic;
using UnityEngine;
using War1947.Core;
using War1947.SaveSystem;

namespace War1947.Skirmish
{
    /// <summary>
    /// Self-contained, procedural first-playable Skirmish prototype.
    /// It creates a small test arena at runtime so no art assets or prefab wiring are required.
    /// Replace this bootstrap with the production scene once the prototype has been validated.
    /// </summary>
    public sealed class SkirmishPlayablePrototype : MonoBehaviour, IGameSaveParticipant
    {
        [System.Serializable]
        private sealed class ActorSaveData
        {
            public string id;
            public Vector3 position;
            public Vector3 destination;
            public float health;
            public float nextShot;
            public bool active;
            public string targetId;
        }

        [System.Serializable]
        private sealed class MatchSaveData
        {
            public bool finished;
            public string result;
            public float nextAiThink;
            public string selectedId;
            public List<ActorSaveData> actors = new List<ActorSaveData>();
        }

        private sealed class Actor
        {
            public GameObject gameObject;
            public TeamId team;
            public float health;
            public float maxHealth;
            public float speed;
            public float range;
            public float damage;
            public float cooldown;
            public float nextShot;
            public Vector3 destination;
            public bool isBase;
            public Material originalMaterial;
            public GameObject selectionRing;
            public Actor attackTarget;
        }

        private readonly List<Actor> actors = new List<Actor>();
        private Actor selected;
        private Actor playerBase;
        private Actor enemyBase;
        private float nextAiThink;
        private bool finished;
        private string result = "";
        private Camera gameCamera;
        private Material playerMaterial;
        private Material enemyMaterial;
        private Material groundMaterial;
        private Material baseMaterial;
        private Material selectedMaterial;
        private const float ArenaHalfSize = 28f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (FindObjectOfType<SkirmishPlayablePrototype>() != null) return;
            new GameObject("1947 WAR - Skirmish Prototype").AddComponent<SkirmishPlayablePrototype>();
        }

        private void Start()
        {
            Application.targetFrameRate = 30;
            QualitySettings.vSyncCount = 0;
            CreateMaterials();
            CreateArena();
            CreateCamera();
            CreateMatch();
        }

        private void CreateMaterials()
        {
            playerMaterial = MakeMaterial(new Color(0.08f, 0.55f, 0.22f));
            enemyMaterial = MakeMaterial(new Color(0.78f, 0.16f, 0.12f));
            groundMaterial = MakeMaterial(new Color(0.35f, 0.39f, 0.29f));
            baseMaterial = MakeMaterial(new Color(0.72f, 0.66f, 0.48f));
            selectedMaterial = MakeMaterial(new Color(0.15f, 0.75f, 1f));
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                Debug.LogError("1947 WAR: No supported shader was found. Assign a render pipeline shader.");
                return new Material(Shader.Find("Hidden/InternalErrorShader"));
            }
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private void CreateArena()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Skirmish Test Ground";
            ground.transform.localScale = new Vector3(6f, 1f, 6f);
            ground.GetComponent<Renderer>().material = groundMaterial;
            ground.layer = 0;

            for (int i = 0; i < 4; i++)
            {
                Vector3 p = i < 2 ? new Vector3(-ArenaHalfSize, 1f, (i == 0 ? -ArenaHalfSize : ArenaHalfSize))
                                  : new Vector3(ArenaHalfSize, 1f, (i == 2 ? -ArenaHalfSize : ArenaHalfSize));
                GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rock.name = "Arena Boundary";
                rock.transform.position = p;
                rock.transform.localScale = new Vector3(2f, 2f, 2f);
                rock.GetComponent<Renderer>().material = baseMaterial;
            }
        }

        private void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Skirmish Camera");
            gameCamera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 42f, -36f);
            cameraObject.transform.rotation = Quaternion.Euler(48f, 0f, 0f);
            gameCamera.fieldOfView = 55f;
            gameCamera.backgroundColor = new Color(0.12f, 0.16f, 0.19f);
            gameCamera.farClipPlane = 250f;
            cameraObject.AddComponent<War1947.Input.RTSCameraController>();
            cameraObject.AddComponent<AudioListener>();
            RenderSettings.ambientLight = new Color(0.72f, 0.72f, 0.72f);
            GameObject lightObject = new GameObject("Skirmish Sun");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private void CreateMatch()
        {
            playerBase = CreateActor("PAKISTAN HQ", TeamId.Pakistan, new Vector3(0f, 1.5f, -19f), true);
            enemyBase = CreateActor("INDIA HQ", TeamId.India, new Vector3(0f, 1.5f, 19f), true);
            CreateActor("Pakistan Infantry 1", TeamId.Pakistan, new Vector3(-4f, 0.7f, -13f), false);
            CreateActor("Pakistan Infantry 2", TeamId.Pakistan, new Vector3(0f, 0.7f, -13f), false);
            CreateActor("Pakistan Infantry 3", TeamId.Pakistan, new Vector3(4f, 0.7f, -13f), false);
            CreateActor("India Infantry 1", TeamId.India, new Vector3(-4f, 0.7f, 13f), false);
            CreateActor("India Infantry 2", TeamId.India, new Vector3(0f, 0.7f, 13f), false);
            CreateActor("India Infantry 3", TeamId.India, new Vector3(4f, 0.7f, 13f), false);
        }

        private Actor CreateActor(string actorName, TeamId team, Vector3 position, bool isBase)
        {
            GameObject go = GameObject.CreatePrimitive(isBase ? PrimitiveType.Cube : PrimitiveType.Capsule);
            go.name = actorName;
            go.transform.position = position;
            go.transform.localScale = isBase ? new Vector3(6f, 3f, 6f) : new Vector3(1.5f, 1.4f, 1.5f);
            Material factionMaterial = isBase ? baseMaterial : (team == TeamId.Pakistan ? playerMaterial : enemyMaterial);
            go.GetComponent<Renderer>().material = factionMaterial;
            Actor actor = new Actor
            {
                gameObject = go, team = team, isBase = isBase,
                maxHealth = isBase ? 800f : 120f, health = isBase ? 800f : 120f,
                speed = isBase ? 0f : 4.2f, range = isBase ? 0f : 7f,
                damage = isBase ? 0f : 18f, cooldown = 1.1f,
                destination = position, originalMaterial = factionMaterial
            };
            if (!isBase)
            {
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.name = actorName + " - Selection Ring";
                ring.transform.localScale = new Vector3(1.9f, 0.035f, 1.9f);
                ring.transform.position = new Vector3(position.x, 0.08f, position.z);
                ring.GetComponent<Renderer>().material = selectedMaterial;
                Collider ringCollider = ring.GetComponent<Collider>();
                if (ringCollider != null) ringCollider.enabled = false;
                ring.SetActive(false);
                actor.selectionRing = ring;
            }
            actors.Add(actor);
            return actor;
        }

        private void Update()
        {
            if (finished) return;
            if (selected != null && selected.gameObject != null && selected.selectionRing != null)
            {
                Vector3 p = selected.gameObject.transform.position;
                selected.selectionRing.transform.position = new Vector3(p.x, 0.08f, p.z);
            }
            HandlePlayerInput();
            UpdateActors();
            UpdateAi();
            CheckVictory();
        }

        private void HandlePlayerInput()
        {
            if (gameCamera == null) return;
            Vector2 pointer;
            bool pressed = false;
            // Two-finger input is reserved for camera pan/zoom; do not issue accidental unit orders.
            if (UnityEngine.Input.touchCount > 1) return;
            if (UnityEngine.Input.touchCount == 1)
            {
                Touch touch = UnityEngine.Input.GetTouch(0);
                pressed = touch.phase == TouchPhase.Began;
                pointer = touch.position;
            }
            else
            {
                pressed = UnityEngine.Input.GetMouseButtonDown(0);
                pointer = UnityEngine.Input.mousePosition;
            }
            if (!pressed) return;
            Ray ray = gameCamera.ScreenPointToRay(pointer);
            if (!Physics.Raycast(ray, out RaycastHit hit, 250f)) return;
            Actor clicked = FindActor(hit.collider.gameObject);
            if (clicked != null && clicked.team == TeamId.Pakistan && !clicked.isBase)
            {
                SetSelectedActor(clicked);
                return;
            }
            if (selected != null && clicked != null && clicked.team == TeamId.India)
            {
                selected.attackTarget = clicked;
                selected.destination = clicked.gameObject.transform.position;
                return;
            }
            if (selected != null && hit.point.y < 2f)
            {
                selected.attackTarget = null;
                selected.destination = new Vector3(hit.point.x, selected.gameObject.transform.position.y, hit.point.z);
            }
        }

        private void SetSelectedActor(Actor actor)
        {
            if (selected != null)
            {
                if (selected.gameObject != null)
                    selected.gameObject.GetComponent<Renderer>().material = selected.originalMaterial;
                if (selected.selectionRing != null)
                    selected.selectionRing.SetActive(false);
            }

            selected = actor;
            if (selected != null && selected.gameObject != null)
            {
                selected.gameObject.GetComponent<Renderer>().material = selectedMaterial;
                if (selected.selectionRing != null)
                    selected.selectionRing.SetActive(true);
            }
        }

        private Actor FindActor(GameObject go)
        {
            foreach (Actor actor in actors)
                if (actor.gameObject == go) return actor;
            return null;
        }

        private void UpdateActors()
        {
            foreach (Actor actor in actors)
            {
                if (actor.gameObject == null || !actor.gameObject.activeSelf || actor.isBase) continue;
                Actor target = actor.attackTarget;
                if (target == null || target.gameObject == null || !target.gameObject.activeSelf || target.team == actor.team)
                {
                    actor.attackTarget = null;
                    target = FindNearestEnemy(actor);
                }
                if (target == null) continue;
                float distance = Vector3.Distance(actor.gameObject.transform.position, target.gameObject.transform.position);
                if (distance <= actor.range)
                {
                    if (Time.time >= actor.nextShot)
                    {
                        target.health = Mathf.Max(0f, target.health - actor.damage);
                        actor.nextShot = Time.time + actor.cooldown;
                        if (target.health <= 0f) target.gameObject.SetActive(false);
                    }
                }
                else
                {
                    Vector3 goal = actor.destination;
                    if (actor.attackTarget != null || actor.team == TeamId.India || Vector3.Distance(goal, actor.gameObject.transform.position) < 1f)
                        goal = target.gameObject.transform.position;
                    Vector3 next = Vector3.MoveTowards(actor.gameObject.transform.position, goal, actor.speed * Time.deltaTime);
                    actor.gameObject.transform.position = new Vector3(next.x, actor.gameObject.transform.position.y, next.z);
                }
            }
        }

        private Actor FindNearestEnemy(Actor actor)
        {
            Actor nearest = null;
            float best = float.MaxValue;
            foreach (Actor candidate in actors)
            {
                if (candidate.team == actor.team || candidate.gameObject == null || !candidate.gameObject.activeSelf) continue;
                float d = (candidate.gameObject.transform.position - actor.gameObject.transform.position).sqrMagnitude;
                if (d < best) { best = d; nearest = candidate; }
            }
            return nearest;
        }

        private void UpdateAi()
        {
            if (Time.time < nextAiThink) return;
            nextAiThink = Time.time + 1.5f;
            foreach (Actor actor in actors)
                if (actor.team == TeamId.India && !actor.isBase && actor.gameObject.activeSelf)
                    actor.destination = playerBase.gameObject.transform.position;
        }

        private void CheckVictory()
        {
            if (playerBase.health <= 0f || enemyBase.health <= 0f)
            {
                finished = true;
                if (selected != null && selected.selectionRing != null)
                    selected.selectionRing.SetActive(false);
                result = playerBase.health <= 0f && enemyBase.health <= 0f ? "DRAW" :
                         (enemyBase.health <= 0f ? "PAKISTAN WINS!" : "INDIA WINS!");
            }
        }

        private void OnGUI()
        {
            GUI.skin.label.fontSize = Mathf.Max(16, Screen.height / 38);
            GUI.skin.button.fontSize = Mathf.Max(16, Screen.height / 42);
            GUI.Box(new Rect(10, 10, Screen.width - 20, 140), "");
            GUI.Label(new Rect(22, 16, Screen.width - 44, 32), "1947 WAR  |  SKIRMISH TEST");
            GUI.Label(new Rect(22, 48, Screen.width - 44, 28),
                "PAKISTAN HQ: " + Mathf.CeilToInt(playerBase.health) + "     INDIA HQ: " + Mathf.CeilToInt(enemyBase.health));
            GUI.Label(new Rect(22, 78, Screen.width - 44, 26), "Tap green infantry, tap ground to move, tap red enemy to attack. Two fingers: pan / pinch: zoom.");
            if (selected != null && selected.gameObject != null)
                GUI.Label(new Rect(22, 108, Screen.width - 44, 26), selected.gameObject.name + "  HP: " + Mathf.CeilToInt(selected.health) + "/" + Mathf.CeilToInt(selected.maxHealth));
            if (finished)
            {
                GUI.Box(new Rect(Screen.width * 0.18f, Screen.height * 0.38f, Screen.width * 0.64f, 120), result);
                if (GUI.Button(new Rect(Screen.width * 0.35f, Screen.height * 0.38f + 65, Screen.width * 0.3f, 42), "RESTART"))
                    UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
            else if (GUI.Button(new Rect(Screen.width - 150, Screen.height - 68, 138, 54), "RESET MATCH"))
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }


        public string SaveId => "skirmish.prototype.match.v1";

        public string CaptureSaveState()
        {
            MatchSaveData data = new MatchSaveData
            {
                finished = finished,
                result = result,
                nextAiThink = nextAiThink,
                selectedId = selected != null && selected.gameObject != null ? selected.gameObject.name : ""
            };
            foreach (Actor actor in actors)
            {
                if (actor.gameObject == null) continue;
                data.actors.Add(new ActorSaveData
                {
                    id = actor.gameObject.name,
                    position = actor.gameObject.transform.position,
                    destination = actor.destination,
                    health = actor.health,
                    nextShot = actor.nextShot,
                    active = actor.gameObject.activeSelf,
                    targetId = actor.attackTarget != null && actor.attackTarget.gameObject != null
                        ? actor.attackTarget.gameObject.name : ""
                });
            }
            return JsonUtility.ToJson(data);
        }

        public void RestoreSaveState(string state)
        {
            if (string.IsNullOrWhiteSpace(state)) return;
            MatchSaveData data;
            try { data = JsonUtility.FromJson<MatchSaveData>(state); }
            catch (System.Exception exception)
            {
                Debug.LogError("Skirmish save data is invalid: " + exception.Message);
                return;
            }
            if (data == null || data.actors == null) return;

            Dictionary<string, Actor> byId = new Dictionary<string, Actor>();
            foreach (Actor actor in actors)
                if (actor.gameObject != null) byId[actor.gameObject.name] = actor;

            foreach (ActorSaveData saved in data.actors)
            {
                if (saved == null || !byId.TryGetValue(saved.id, out Actor actor)) continue;
                actor.gameObject.transform.position = saved.position;
                actor.destination = saved.destination;
                actor.health = Mathf.Clamp(saved.health, 0f, actor.maxHealth);
                actor.nextShot = saved.nextShot;
                actor.gameObject.SetActive(saved.active);
                actor.attackTarget = null;
            }

            foreach (ActorSaveData saved in data.actors)
            {
                if (saved == null || string.IsNullOrEmpty(saved.targetId) ||
                    !byId.TryGetValue(saved.id, out Actor actor) ||
                    !byId.TryGetValue(saved.targetId, out Actor target)) continue;
                actor.attackTarget = target;
            }

            finished = data.finished;
            result = data.result ?? "";
            nextAiThink = data.nextAiThink;
            SetSelectedActor(null);
            if (!string.IsNullOrEmpty(data.selectedId) && byId.TryGetValue(data.selectedId, out Actor restoredSelection))
                SetSelectedActor(restoredSelection);
        }

        private void OnDestroy()
        {
            if (playerMaterial != null) Destroy(playerMaterial);
            if (enemyMaterial != null) Destroy(enemyMaterial);
            if (groundMaterial != null) Destroy(groundMaterial);
            if (baseMaterial != null) Destroy(baseMaterial);
            if (selectedMaterial != null) Destroy(selectedMaterial);
        }
    }
}