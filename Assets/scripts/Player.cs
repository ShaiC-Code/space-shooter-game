using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed = 5f;
    private float _speedMultiplyer = 2;
    [SerializeField]
    private GameObject _laserPrefab;
    [SerializeField]
    private GameObject _tripleShotlaserPrefab;
    [SerializeField]
    private GameObject _explosionPrefab;
    [SerializeField]
    private float _fireRate = 0.1f;
    private float _nextFire;
    // [SerializeField]
    private int _lives = 3;
    private SpawnManager _spawnManager;
    // variable for isTripleShotActive
    [SerializeField]
    private bool _isTripleShotActive = false;
    [SerializeField]
    private bool _isSpeedBoostActive = false;
    [SerializeField]
    private bool _isShieldActive = false;
    [SerializeField]
    private GameObject _shieldVisulizer;
    [SerializeField]
    private GameObject _thrustersVisulizer;
    [SerializeField]
    private GameObject _hurtVisulizer;
    [SerializeField]
    private int _score;
    [SerializeField]
    private GameObject _livesDisplay;
    private GameObject _threeLives;
    private GameObject _twoLives;
    private GameObject _oneLives;
    private GameObject _zeroLives;

    private UIManager _uiManager;

    private Animator _animator;
    private int horizontalHash;

    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
        _speed = 10f;
        _fireRate = 0.1f;
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        _animator = GetComponent<Animator>();
        horizontalHash = Animator.StringToHash("HorizontalInput");

        _threeLives = _livesDisplay.transform.Find("Three").gameObject;
        _twoLives = _livesDisplay.transform.Find("Two").gameObject;
        _oneLives = _livesDisplay.transform.Find("One").gameObject;
        _zeroLives = _livesDisplay.transform.Find("Zero").gameObject;
        SyncLivesDisplay();

        if (_spawnManager == null)
        {
            Debug.LogError("The SpawnManager is null!");
        }

        if (_uiManager == null)
        {
            Debug.LogError("The UIManager is null!");
        }
    }

    void Update()
    {
        CalculateMovement();

        // if i hit the space key
        // spawn gameObject

        if (Input.GetKey(KeyCode.Space) && (Time.time > _nextFire))
        {
            _nextFire = Time.time + _fireRate;
            // Vector3 laserPosition = transform.position;
            // laserPosition.y += 0.8f;
            if (_isTripleShotActive)
            {
                Instantiate(_tripleShotlaserPrefab, transform.position + new Vector3(0, 1.032f, 0), Quaternion.identity);
            }
            else
            {
                Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.032f, 0), Quaternion.identity);
            }
            // instantiate 3 lasers (triple shot prefab)

        }
    }

    void CalculateMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 _direction = new Vector3(horizontalInput, verticalInput, 0);

        _animator.SetFloat(horizontalHash, horizontalInput);

        if (_isSpeedBoostActive)
        {
            transform.Translate(_direction * _speed * _speedMultiplyer * Time.deltaTime);
        }
        else
        {
            transform.Translate(_direction * _speed * Time.deltaTime);
        }

        if (transform.position.x < -11.4f)
        {
            transform.position = new Vector3(11.4f, transform.position.y, 0);
        }
        else if (transform.position.x > 11.4f)
        {
            transform.position = new Vector3(-11.4f, transform.position.y, 0);
        }
        transform.position = new Vector3(transform.position.x,
             Mathf.Clamp(transform.position.y, -3.8f, 0), 0);
    }

    public void Damage()
    {
        if (_isShieldActive)
        {
            _isShieldActive = false;
            _shieldVisulizer.SetActive(false);
            return;
        }

        _lives--;
        SyncLivesDisplay();
        if (_lives == 1)
        {
            _hurtVisulizer.SetActive(true);
        }
        else if (_lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }

    public void TripleShotActive()
    {
        // tripleshotactive becomes true
        // start the power down coroutine for triple shot

        _isTripleShotActive = true;
        StartCoroutine(TripleShotPowerDownRoutine());
    }

    public void SpeedBoostActive()
    {
        _isSpeedBoostActive = true;
        StartCoroutine(SpeedBoostPowerDownRoutine());
    }

    public void ShieldsActive()
    {
        _isShieldActive = true;
        _shieldVisulizer.SetActive(true);
        StartCoroutine(ShieldsDeactiveRoutine());
    }

    public void AddScore(int points)
    {
        _score += points;
        _uiManager.UpdateScore(_score);
    }

    private void SyncLivesDisplay()
    {
        _threeLives.SetActive(false);
        _twoLives.SetActive(false);
        _oneLives.SetActive(false);
        _zeroLives.SetActive(false);

        switch (_lives)
        {
            case 3:
                _threeLives.SetActive(true);
                break;
            case 2:
                _twoLives.SetActive(true);
                break;
            case 1:
                _oneLives.SetActive(true);
                break;
            case 0:
                _zeroLives.SetActive(true);
                break;
        }
    }

    IEnumerator ShieldsDeactiveRoutine()
    {
        while (_isShieldActive)
        {
            yield return new WaitForSeconds(5.0f);
            _isShieldActive = false;
            _shieldVisulizer.SetActive(false);
        }
    }


    IEnumerator TripleShotPowerDownRoutine()
    {
        while (_isTripleShotActive)
        {
            yield return new WaitForSeconds(5.0f);
            _isTripleShotActive = false;
        }

    }

    IEnumerator SpeedBoostPowerDownRoutine()
    {
        while (_isSpeedBoostActive)
        {
            yield return new WaitForSeconds(5.0f);
            _isSpeedBoostActive = false;
        }
    }
}
