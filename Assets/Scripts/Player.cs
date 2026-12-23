using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Класс управления поведением игрока: движение, прыжки, атаки, здоровье и состояния.
/// </summary>
public class Player : Entity
{
    #region Fields

    /// <summary>
    /// Скорость передвижения игрока по горизонтали.
    /// </summary>
    [SerializeField] private float speed;

    /// <summary>
    /// Текущее количество жизней игрока.
    /// </summary>
    [SerializeField] private int health;
    public int Health => health;

    /// <summary>
    /// Сила прыжка игрока.
    /// </summary>
    [SerializeField] private float jumpForce;

    /// <summary>
    /// Флаг, обозначающий, находится ли игрок на земле.
    /// </summary>
    private bool isGrounded = false;

    /// <summary>
    /// Массив изображений сердечек для отображения здоровья.
    /// </summary>
    [SerializeField] private Image[] hearts;

    /// <summary>
    /// Спрайт живого сердца.
    /// </summary>
    [SerializeField] private Sprite aliveHeart;

    /// <summary>
    /// Спрайт мёртвого сердца.
    /// </summary>
    [SerializeField] private Sprite deadHeart;

    /// <summary>
    /// Панель проигрыша.
    /// </summary>
    [SerializeField] private GameObject losePanel;

    /// <summary>
    /// Панель победы.
    /// </summary>
    [SerializeField] private GameObject winPanel;

    /// <summary>
    /// Флаг, обозначающий, что игрок в процессе атаки.
    /// </summary>
    public bool isAttacking = false;

    /// <summary>
    /// Флаг, обозначающий, что атака игрока перезаряжена.
    /// </summary>
    public bool isRecharged = true;

    /// <summary>
    /// Точка, из которой происходит атака.
    /// </summary>
    public Transform attackPos;

    /// <summary>
    /// Радиус области атаки.
    /// </summary>
    public float attackRange;

    /// <summary>
    /// Слой, на котором находятся враги.
    /// </summary>
    public LayerMask enemy;

    #endregion

    #region AudioSources and Climbing

    /// <summary>
    /// Звук прыжка.
    /// </summary>
    [SerializeField] private AudioSource jumpSound;

    /// <summary>
    /// Звук получения урона.
    /// </summary>
    [SerializeField] private AudioSource damageSound;

    /// <summary>
    /// Звук промаха при атаке.
    /// </summary>
    [SerializeField] private AudioSource missAttack;

    /// <summary>
    /// Звук удара по врагу.
    /// </summary>
    [SerializeField] private AudioSource attackMob;

    /// <summary>
    /// Скорость подъёма по лестнице.
    /// </summary>
    [SerializeField] private float climbSpeed = 3f;

    /// <summary>
    /// Слой лестницы.
    /// </summary>
    [SerializeField] private LayerMask ladderLayer;

    /// <summary>
    /// Флаг, обозначающий, что игрок находится на лестнице.
    /// </summary>
    private bool isClimbing = false;

    #endregion

    #region Components and State

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;

    //private bool onLadder = false;
    private float normalGravityScale;
    private float originalGravityScale;
    private float originalJumpForce;

    /// <summary>
    /// Синглтон-экземпляр игрока.
    /// </summary>
    public static Player Instance { get; set; }

    /// <summary>
    /// Текущее состояние анимации игрока.
    /// </summary>
    private States State
    {
        get => (States)anim.GetInteger("state");
        set => anim.SetInteger("state", (int)value);
    }

    #endregion

    #region Unity Callbacks

    /// <summary>
    /// Инициализация компонентов и начальных параметров игрока.
    /// </summary>
    private void Awake()
    {
        lives = 5;
        health = lives;
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        // Скрываем панели UI
        losePanel.SetActive(false);
        winPanel.SetActive(false);

        isRecharged = true;
        normalGravityScale = rb.gravityScale;
        originalGravityScale = rb.gravityScale;
        originalJumpForce = jumpForce;
    }

    /// <summary>
    /// Отдельный фиксированный шаг для проверки, находится ли игрок на земле.
    /// </summary>
    private void FixedUpdate()
    {
        CheckGrounded();
    }

    /// <summary>
    /// Основной игровой цикл: обработка ввода, состояний и обновление UI здоровья.
    /// </summary>
    private void Update()
    {
        HandleClimbing();

        if (isGrounded && !isAttacking && health > 0)
            State = States.idle;

        if (!isAttacking && health > 0 && Input.GetButton("Horizontal"))
            Run();

        if (!isAttacking && isGrounded && Input.GetButton("Jump") && health > 0)
            Jump();

        if (Input.GetMouseButtonDown(0))
            Attack();

        // Ограничение здоровья текущим максимальным числом жизней
        if (health > lives)
            health = lives;

        // Обновление отображения сердец здоровья
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = (i < health) ? aliveHeart : deadHeart;
            hearts[i].enabled = (i < health);
        }
    }

    #endregion

    #region Ladder Handling

    /// <summary>
    /// Обработка входа в зону лестницы.
    /// </summary>
    /// <param name="col">Коллайдер, с которым произошло пересечение.</param>
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (((1 << col.gameObject.layer) & ladderLayer) != 0)
            EnterLadder();
    }

    /// <summary>
    /// Обработка выхода из зоны лестницы.
    /// </summary>
    /// <param name="col">Коллайдер, с которым произошло пересечение.</param>
    private void OnTriggerExit2D(Collider2D col)
    {
        if (((1 << col.gameObject.layer) & ladderLayer) != 0)
            ExitLadder();
    }

    /// <summary>
    /// Вход на лестницу: отключение гравитации и переход в состояние подъёма.
    /// </summary>
    private void EnterLadder()
    {
        isClimbing = true;
        rb.gravityScale = 0f;
        jumpForce = 0f;
        anim.SetBool("isClimbing", true);
    }

    /// <summary>
    /// Выход с лестницы: восстановление гравитации и силы прыжка.
    /// </summary>
    private void ExitLadder()
    {
        isClimbing = false;
        rb.gravityScale = originalGravityScale;
        jumpForce = originalJumpForce;
        anim.SetBool("isClimbing", false);
    }

    /// <summary>
    /// Обработка передвижения по лестнице.
    /// </summary>
    private void HandleClimbing()
    {
        if (!isClimbing) return;

        float v = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector2(0, v * climbSpeed);

        if (Input.GetButtonDown("Jump"))
        {
            ExitLadder();
            Jump();
        }
    }

    #endregion

    #region Movement and Actions

    /// <summary>
    /// Перемещает игрока по горизонтали и устанавливает соответствующую анимацию.
    /// </summary>
    private void Run()
    {
        if (isGrounded)
            State = States.run;

        Vector3 dir = transform.right * Input.GetAxis("Horizontal");
        transform.position = Vector3.MoveTowards(transform.position, transform.position + dir, speed * Time.deltaTime);
        sprite.flipX = dir.x < 0f;
    }

    /// <summary>
    /// Исполняет прыжок игрока и проигрывает звук прыжка.
    /// </summary>
    private void Jump()
    {
        rb.linearVelocity = Vector2.up * jumpForce;
        anim.SetTrigger("jump");
        jumpSound.Play();
    }

    /// <summary>
    /// Инициирует атаку, если она не на перезарядке и игрок жив.
    /// </summary>
    private void Attack()
    {
        if (!isAttacking && isRecharged && health > 0)
        {
            State = States.attack;
            isAttacking = true;
            isRecharged = false;
            StartCoroutine(AttackAnimation());
            StartCoroutine(AttackCoolDown());
        }
    }

    #endregion

    #region Coin Collection
    /// <summary>
    /// Количество собранных монет на текущем уровне.
    /// </summary>
    public int CoinsCollected { get; private set; } = 0;

    /// <summary>
    /// Общее количество монет на уровне (задаётся в инспекторе или через LevelController).
    /// </summary>
    public int TotalCoinsOnLevel { get; set; } = 0;

    /// <summary>
    /// Вызывается при сборе монеты.
    /// </summary>
    public void OnCoinCollected()
    {
        CoinsCollected++;
        // Здесь можно обновить UI-счётчик монет, если он есть
        // UIManager.Instance?.UpdateCoinCounter(CoinsCollected, TotalCoinsOnLevel);
    }

    /// <summary>
    /// Сбрасывает счётчик монет при загрузке уровня.
    /// </summary>
    public void ResetCoinCounter()
    {
        CoinsCollected = 0;
    }
    #endregion

    #region Combat

    /// <summary>
    /// Вызывается из анимации атаки: наносит урон всем врагам в радиусе.
    /// </summary>
    private void OnAttack()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackPos.position, attackRange, enemy);

        if (colliders.Length == 0)
            missAttack.Play();
        else
            attackMob.Play();

        foreach (var col in colliders)
        {
            col.GetComponent<Entity>().GetDamage();
            StartCoroutine(EnemyOnAttack(col));
        }
    }

    /// <summary>
    /// Рисует в редакторе Gizmo область атаки игрока.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos.position, attackRange);
    }

    /// <summary>
    /// Проверяет, находится ли игрок на земле, по количеству пересекающихся коллайдеров.
    /// </summary>
    private void CheckGrounded()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.3f);
        isGrounded = colliders.Length > 1;

        if (!isGrounded && health > 0)
            State = States.jump;
    }

    /// <summary>
    /// Наносит урон игроку; при достижении нуля здоровья запускает смерть.
    /// </summary>
    public new void GetDamage()
    {
        health--;
        damageSound.Play();

        // Фиксируем получение урона для системы звёзд
        LevelController.Instance?.PlayerTookDamage();

        if (health == 0)
        {
            foreach (var h in hearts)
                h.sprite = deadHeart;
            Die();
        }
    }

    #endregion

    #region Death and UI Panels

    /// <summary>
    /// Вызывается при смерти игрока: запускает анимацию и отображает панель проигрыша.
    /// </summary>
    public override void Die()
    {
        State = States.death;
        Invoke(nameof(SetLosePanel), 1.1f);
    }

    /// <summary>
    /// Отображает панель проигрыша и останавливает время.
    /// </summary>
    private void SetLosePanel()
    {
        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Отображает панель победы и останавливает время.
    /// </summary>
    public void SetWinPanel() 
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    #endregion

    #region Coroutines

    /// <summary>
    /// Завершает фазу анимации атаки через заданное время.
    /// </summary>
    private IEnumerator AttackAnimation()
    {
        yield return new WaitForSeconds(0.4f);
        isAttacking = false;
    }

    /// <summary>
    /// Перезаряжается способность атаки через заданное время.
    /// </summary>
    private IEnumerator AttackCoolDown()
    {
        yield return new WaitForSeconds(0.5f);
        isRecharged = true;
    }

    /// <summary>
    /// Подсвечивает врага при попадании и возвращает его цвет спустя время.
    /// </summary>
    /// <param name="enemy">Collider врага, который был атакован.</param>
    private IEnumerator EnemyOnAttack(Collider2D enemy)
    {
        var enemyColor = enemy.GetComponentInChildren<SpriteRenderer>();
        enemyColor.color = new Color(1, 0, 0);
        yield return new WaitForSeconds(0.2f);
        enemyColor.color = new Color(1, 1, 1);
    }

    #endregion
}

/// <summary>
/// Перечисление состояний анимации игрока.
/// </summary>
public enum States
{
    idle,
    run,
    jump,
    attack,
    death,
    climb
}
