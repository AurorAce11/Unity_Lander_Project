using UnityEngine;
using System;

public class LanderVisuals : MonoBehaviour
{
    [SerializeField] private Lander lander; // íãßäß ÓÍÈå íÏæíÇğ Ãæ ÓíŞæã ÇáßæÏ ÈÇáÈÍË Úäå
    [SerializeField] private ParticleSystem leftThrusterParticleSystem;
    [SerializeField] private ParticleSystem middleThrusterParticleSystem;
    [SerializeField] private ParticleSystem rightThrusterParticleSystem;

    private void Awake()
    {
        // ÅĞÇ ßÇäÊ ÇáÎÇäÉ İÇÑÛÉ İí ÇáÜ Inspector¡ ÇÈÍË Úä ÇáÓßÑíÈÊ ÊáŞÇÆíÇğ
        if (lander == null)
        {
            lander = GetComponentInParent<Lander>();
        }
    }

    private void Start()
    {
        // ÇáÊÍŞŞ ãä Ãä lander áíÓ Null ŞÈá ÇáÇÔÊÑÇß áÊÌäÈ ÇáÜ NullReferenceException
        if (lander != null)
        {
            lander.OnUpForce += Lander_OnUpForce;
            lander.OnLeftForce += Lander_OnLeftForce;
            lander.OnRightForce += Lander_OnRightForce;
        }
        else
        {
            // ÑÓÇáÉ ÊÍĞíÑíÉ İí ÍÇá áã íÌÏ ÇáÓßÑíÈÊ äåÇÆíÇğ
            Debug.LogError($"Lander component not found on {gameObject.name} or its parents!");
        }
    }

    private void LateUpdate()
    {
        // ÅíŞÇİ ÇáÇäÈÚÇË áßá ÇáãÍÑßÇÊ İí äåÇíÉ ßá İÑíã
        SetEnabledThruster(leftThrusterParticleSystem, false);
        SetEnabledThruster(middleThrusterParticleSystem, false);
        SetEnabledThruster(rightThrusterParticleSystem, false);
    }

    private void Lander_OnUpForce(object sender, EventArgs e) => SetEnabledThruster(middleThrusterParticleSystem, true);
    private void Lander_OnLeftForce(object sender, EventArgs e) => SetEnabledThruster(rightThrusterParticleSystem, true);
    private void Lander_OnRightForce(object sender, EventArgs e) => SetEnabledThruster(leftThrusterParticleSystem, true);

    private void SetEnabledThruster(ParticleSystem ps, bool enabled)
    {
        if (ps == null) return;
        var em = ps.emission;
        em.enabled = enabled;

        // ÊÔÛíá ÇáäÙÇã ÅĞÇ Êã ÊİÚíáå æáã íßä íÚãá ÈÇáİÚá
        if (enabled && !ps.isPlaying) ps.Play();
    }

    private void OnDestroy()
    {
        // İß ÇáÇÔÊÑÇß ãåã ÌÏÇğ áÊÌäÈ ãÔÇßá ÇáĞÇßÑÉ
        if (lander != null)
        {
            lander.OnUpForce -= Lander_OnUpForce;
            lander.OnLeftForce -= Lander_OnLeftForce;
            lander.OnRightForce -= Lander_OnRightForce;
        }
    }
}