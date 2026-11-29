using Unity.VisualScripting;
using UnityEngine;

public class BossController_Existence : MonoBehaviour
{
    private static readonly int _phaseHash = Animator.StringToHash("Phase");
    private Animator _animator;
    private Health _bossHealth;

    [Header("Node References")]
    public GameObject[] Phase1Nodes;
    public GameObject[] Phase2Nodes;
    public GameObject[] Phase3Nodes;
    private GameObject[] _currentNodes;

    [Header("Node Settings")]
    private bool _allNodesInactive = false;

    [Header("Shell Reference")]
    public GameObject Shell;

    [Header("Shell Attack Settings")]
    public float ShellAttackInterval = 7.0f;
    public float ShellAttackIntervalMax = 15.0f;
    public float ShellAttackIntervalMin = 5.0f;

    [Header("Vulnerable Settings")]
    public float VulnerableDuration = 5.0f;
    [SerializeField] private float VulnerableTimer = 0.0f;
    private bool _isVulnerable = false;
    public enum BossPhase
    {
        Phase1,
        Phase2,
        Phase3
    }

    private BossPhase CurrentPhase = BossPhase.Phase1;
    private int _lastHealth = -1;


    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _bossHealth = TryGetComponent<Health>(out Health health) ? health : null;
        if (_bossHealth == null)
        {
            Debug.LogError("Health component not found on Boss_Existence.");
        }
    }

    private void Update()
    {
        TimeVulnerability();

        if (_bossHealth != null)
        {
            DecideBossPhase();
        }

        ShellAttack();
    }

    private void TimeVulnerability()
    {
        if (_isVulnerable)
        {
            VulnerableTimer += Time.deltaTime;
            if (VulnerableTimer >= VulnerableDuration)
            {
                SetVulnerable(false);
                VulnerableTimer = 0.0f;
                UpdateBossPhase(CurrentPhase);
            }
        }
    }


    public void DecideBossPhase()
    {
        int currentHealth = _bossHealth.GetHealth();

        if (currentHealth == _lastHealth)
        {
            return;
        }

        _lastHealth = currentHealth;

        Debug.Log($"Existence current Health: {currentHealth} | Last Health: {_lastHealth}");

        switch (currentHealth)
        {
            case 3:
                UpdateBossPhase(BossPhase.Phase1);
                break;

            case 2:
                UpdateBossPhase(BossPhase.Phase2);
                break;

            case 1:
                UpdateBossPhase(BossPhase.Phase3);
                break;
        }
    }

    private void UpdateBossPhase(BossPhase phase)
    {
        CurrentPhase = phase;
        switch (phase)
        {
            case BossPhase.Phase1:
                // Phase 1 nodes should be set active and all others inactive
                _currentNodes = Phase1Nodes;
                SetPhase1Nodes();
                SetVulnerable(false);
                _animator.SetInteger(_phaseHash, 1);
                //_animator.SetBool("Phase2", false);
                //_animator.SetBool("Phase3", false);
                break;
            case BossPhase.Phase2:
                _animator.SetTrigger("TookDamage");
                SetVulnerable(false);
                _animator.SetInteger(_phaseHash, 2);
                //_animator.SetBool("Phase2", true);
                //_animator.SetBool("Phase3", false);

                // Phase 2 nodes should be set active and all others inactive
                _currentNodes = Phase2Nodes;
                SetPhase2Nodes();
                SetVulnerable(false);
                break;
            case BossPhase.Phase3:
                _animator.SetTrigger("TookDamage");
                SetVulnerable(false);
                _animator.SetInteger(_phaseHash, 3);
                //_animator.SetBool("Phase2", false);
                //_animator.SetBool("Phase3", true);

                // Phase 3 nodes should be set active and all others inactive
                _currentNodes = Phase3Nodes;
                SetPhase3Nodes();
                SetVulnerable(false);
                break;
            default:
                Debug.LogWarning("Invalid node phase");
                break;
        }
        Debug.Log($"Current Boss Phase: {CurrentPhase}");
    }

    private void SetPhase1Nodes()
    {
        Debug.Log("Setting Phase 1 Nodes");
        Phase1Nodes[0].transform.parent.gameObject.SetActive(true);
        foreach (GameObject node in Phase1Nodes)
        {
            node.SetActive(true);
            node.TryGetComponent<Health>(out Health health);
            {
                health.ResetHealth();
            }
        }
        Phase2Nodes[0].transform.parent.gameObject.SetActive(false);
        Phase3Nodes[0].transform.parent.gameObject.SetActive(false);
    }
    private void SetPhase2Nodes()
    {
        Debug.Log("Setting Phase 2 Nodes");
        Phase1Nodes[0].transform.parent.gameObject.SetActive(false);
        Phase2Nodes[0].transform.parent.gameObject.SetActive(true);
        foreach (GameObject node in Phase2Nodes)
        {
            node.SetActive(true);
            node.TryGetComponent<Health>(out Health health);
            {
                health.ResetHealth();
            }
        }
        Phase3Nodes[0].transform.parent.gameObject.SetActive(false);
    }
    private void SetPhase3Nodes()
    {
        Debug.Log("Setting Phase 3 Nodes");
        Phase1Nodes[0].transform.parent.gameObject.SetActive(false);
        Phase2Nodes[0].transform.parent.gameObject.SetActive(false);
        Phase3Nodes[0].transform.parent.gameObject.SetActive(true);
        foreach (GameObject node in Phase3Nodes)
        {
            node.SetActive(true);
            node.TryGetComponent<Health>(out Health health);
            {
                health.ResetHealth();
            }
        }
    }

    public void CheckActiveNodes()
    {
        Debug.Log("Checking active nodes");
        // Assume all nodes are inactive
        _allNodesInactive = true;

        foreach (GameObject node in _currentNodes)
        {
            if (node.activeSelf)
            {
                //Debug.Log($"Node is active: {node.name}");
                // Found an active node, so not all are inactive
                _allNodesInactive = false;
                break;
            }
        }

        if (_allNodesInactive)
        {
            Debug.Log("All nodes are inactive. Deactivating shell.");
            SetVulnerable(true);
            //_currentNodes[0].transform.parent.gameObject.SetActive(false);
        }
    }

    private void ShellAttack()
    {
        if (_isVulnerable) return; // Skip shell attack if boss is vulnerable

        ShellAttackInterval -= Time.deltaTime;
        if (ShellAttackInterval <= 0)
        {
            // trigger shell attack logic here
            _animator.SetTrigger("ShellAttack");
            ShellAttackInterval = Random.Range(ShellAttackIntervalMin, ShellAttackIntervalMax);
        }
    }

    private void SetShellActive()
    {
        if (Shell != null)
        {
            Shell.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Shell GameObject is not assigned.");
        }
    }

    private void SetShellInactive()
    {
        if (Shell != null)
        {
            Shell.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Shell GameObject is not assigned.");
        }
    }

    private void SetVulnerable(bool value)
    {
        _isVulnerable = value;
        _animator.SetBool("Vulnerable", value);
        Debug.Log($"Boss Vulnerable State: {_isVulnerable}");
    }

}
