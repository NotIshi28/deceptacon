using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using Photon.Realtime;
using UnityEngine.UI;
using Unity.VisualScripting;

public class Health : MonoBehaviour
{
    public float health;
    public float maxHealth = 100f;
    public float spinHealFactor = 0.02f;
    public GameObject normalHeart;
    public GameObject brokenHeart;

    public bool isLocalPlayer;
    public TextMeshProUGUI healthText;

    public RectTransform healthbar;
    private float originalHealthbarSize;

    public GameObject[] model;

    public Image healthbarImage;

    public GameObject weapon;
    public GameObject death;
    public GameObject deathKevin;
    public Animator animator;
    public Animator kevinAnimator;

    public GameObject normal;
    public GameObject kevin;

    public GameObject normalKaTopa;
    public GameObject kevinKaTopa;
    public Collider playerCollider;
    public AudioSource deathSound;

    private Quaternion lastRotation;

    void Start()
    {
        originalHealthbarSize = healthbar.sizeDelta.x;
        Image healthbarImage = healthbar.GetComponent<Image>();
        healthbarImage.color = Color.green;
        lastRotation = transform.rotation;
        UpdateHealthUI();
        brokenHeart.SetActive(false);
    }

    [PunRPC]
    public void TakeDamage(float _damage)
    {
        health -= _damage;
        UpdateHealthUI();

        if (health <30)
        {
            
            var renderers = new List<Renderer>();
            if (model != null)
            {
                foreach (var m in model)
                {
                    if (m == null) continue;
                    renderers.AddRange(m.GetComponentsInChildren<Renderer>(true));
                }
            }

            if (renderers.Count > 0)
            {
                Debug.Log("Found renderers: " + renderers.Count);

                foreach (var r in renderers)
                {
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    r.receiveShadows = false;

                    var mats = r.materials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        var mat = mats[i];
                        if (mat == null) continue;

                        if (mat.HasProperty("_Mode"))
                        {
                            mat.SetFloat("_Mode", 3f);
                            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                            mat.SetInt("_ZWrite", 0);
                            mat.DisableKeyword("_ALPHATEST_ON");
                            mat.DisableKeyword("_ALPHABLEND_ON");
                            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                        }

                        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
                        if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
                        if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", 0f);

                        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0f);
                        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
                        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
                        if (mat.IsKeywordEnabled("_EMISSION")) mat.DisableKeyword("_EMISSION");
                        if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);

                        float alpha = 0.1f;
                        if (mat.HasProperty("_Color"))
                        {
                            var c = mat.color;
                            c.a = alpha;
                            mat.color = c;
                        }
                        if (mat.HasProperty("_BaseColor"))
                        {
                            var bc = mat.GetColor("_BaseColor");
                            bc.a = alpha;
                            mat.SetColor("_BaseColor", bc);
                        }
                    }
                }
            }
        }

        if (health <= 0)
        {
            if (isLocalPlayer)
            {
                RoomManager.instance.RespawnPlayer();
                RoomManager.instance.deaths++;
                RoomManager.instance.SetHashes();
            }

            deathSound.Play();

            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        float angleDelta = Quaternion.Angle(lastRotation, transform.rotation);
        float spinSpeed = angleDelta / Time.fixedDeltaTime; // degrees per second

        if (spinSpeed > 0f && health > 0f && health < maxHealth)
        {
            float healAmount = spinSpeed * spinHealFactor * Time.fixedDeltaTime;
            if (healAmount > 0f)
            {
                health = Mathf.Min(maxHealth, health + healAmount);
                UpdateHealthUI();
            }
        }

        lastRotation = transform.rotation;

        if (transform.position.y < -2)
        {
            if (isLocalPlayer)
                RoomManager.instance.RespawnPlayer();

            Destroy(gameObject);
        }

        if(health < 30)
        {
            brokenHeart.SetActive(true);
        }

        if (health > 30)
        {
            brokenHeart.SetActive(false);
            TakeDamage(0f);
            var renderers = new List<Renderer>();
            if (model != null)
            {
                foreach (var m in model)
                {
                    if (m == null) continue;
                    renderers.AddRange(m.GetComponentsInChildren<Renderer>(true));
                }
            }

            if (renderers.Count > 0)
            {
                Debug.Log("Found renderers: " + renderers.Count);

                foreach (var r in renderers)
                {
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    r.receiveShadows = true;

                    var mats = r.materials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        var mat = mats[i];
                        if (mat == null) continue;

                        if (mat.HasProperty("_Mode"))
                        {
                            mat.SetFloat("_Mode", 0f);
                            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                            mat.SetInt("_ZWrite", 1);
                            mat.DisableKeyword("_ALPHATEST_ON");
                            mat.DisableKeyword("_ALPHABLEND_ON");
                            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                            mat.renderQueue = -1;
                        }

                        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 1f);
                        if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 1f);
                        if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", 1f);

                        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 1f);
                        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 1f);
                        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 1f);
                        if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);

                        float alpha = 1f;
                        if (mat.HasProperty("_Color"))
                        {
                            var c = mat.color;
                            c.a = alpha;
                            mat.color = c;
                        }
                        if (mat.HasProperty("_BaseColor"))
                        {
                            var bc = mat.GetColor("_BaseColor");
                            bc.a = alpha;
                            mat.SetColor("_BaseColor", bc);
                        }
                    }
                }
            }
        }
    }

    private void UpdateHealthUI()
    {
        health = Mathf.Clamp(health, 0f, maxHealth);

        if (healthText != null)
            healthText.text = Mathf.Round(health).ToString();

        Image healthbarImage = healthbar.GetComponent<Image>();
        if (healthbarImage != null)
        {
            if (health <= 25)
            {
                healthbarImage.color = Color.red;
            }
            else if (health <= 50)
            {
                healthbarImage.color = Color.yellow;
            }
            else
            {
                healthbarImage.color = Color.green;
            }
        }

        if (healthbar != null)
            healthbar.sizeDelta = new Vector2(originalHealthbarSize * health / maxHealth, healthbar.sizeDelta.y);
    }

}
