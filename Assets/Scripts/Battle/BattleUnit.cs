using System;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine.Rendering;

public

    class BattleUnit
{
    public int vidaAtual;
    public int vidaMaxima;
    public int bloqueio;
    public List<DebuffEffect> debuffs = new List<DebuffEffect>();
    
    public event Action<int> OnDanoRecebido;
    public event Action OnBloqueioRecebido;
    public event Action OnDebuffRecebido;

    public BattleUnit(int vidaMaxima, int vidaAtual)
    {
        this.vidaMaxima = vidaMaxima;
        this.vidaAtual = vidaAtual;
        this.bloqueio = 0;
    }

    public void ReceberDano(int dano)
    {

        int danoRestante = UnityEngine.Mathf.Max(0, dano - bloqueio);
        Console.Write(danoRestante);
        bloqueio = UnityEngine.Mathf.Max(0, bloqueio - dano);
        vidaAtual = UnityEngine.Mathf.Max(0, vidaAtual - danoRestante);
        OnDanoRecebido?.Invoke(danoRestante);

    }

    public void GanharBloqueio(int quantidade)
    {

        bloqueio += quantidade;
        
        OnBloqueioRecebido.Invoke();
    }
    
    public void CuraVida(int quantidade)
    {
        if (quantidade <= 0)
            return;

        vidaAtual = UnityEngine.Mathf.Min(
            vidaAtual + quantidade,
            vidaMaxima
        );
    }
    
    public void AdicionarDebuff(DebuffEffect debuff)
    {
        if (debuff == null)
            return;

        DebuffEffect novoDebuff =
            UnityEngine.Object.Instantiate(debuff);

        debuffs.Add(novoDebuff);

        OnDebuffRecebido?.Invoke();
    }

    
    public void ProcessarInicioTurno()
    {
        
        RemoverDebuffsExpirados();

        foreach (var v in debuffs.ToArray())
        {
            if (v == null || v.duracao <= 0)
                continue;

            if (!v.after)
            {
                v.Aplicar(this);
            }
        }

        
        RemoverDebuffsExpirados();
    }




    public void ProcessarFimTurno()
    {
        RemoverDebuffsExpirados();
        foreach (var v in debuffs)
        {
            if (v.after)
            {
                v.Aplicar(this);
            }
        }

        RemoverDebuffsExpirados();

    }


    public void RemoverDebuffsExpirados()
    {
        debuffs.RemoveAll(v => v == null || v.duracao <= 0);
    }

}