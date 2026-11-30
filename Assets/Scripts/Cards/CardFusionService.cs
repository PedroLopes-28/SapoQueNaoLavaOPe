using System.Collections.Generic;
using UnityEngine;

public static class CardFusionService
{
    public static CardData Fundir(
        CardData cartaBase,
        CardData cartaSacrificada)
    {
        if (cartaBase == null || cartaSacrificada == null)
        {
            Debug.LogError("Cartas inválidas para fusão!");
            return null;
        }

      
        CardData cartaFusionada =
            Object.Instantiate(cartaBase);

      
        cartaFusionada.hideFlags = HideFlags.DontSave;

    
        cartaFusionada.name = cartaBase.name + " Fusionada";
        
        cartaFusionada.effects = new List<CardEffect>();
        
        if (cartaBase.effects != null)
        {
            cartaFusionada.effects.AddRange(
                cartaBase.effects
            );
        }
        
        if (cartaSacrificada.effects != null)
        {
            cartaFusionada.effects.AddRange(
                cartaSacrificada.effects
            );
        }
        
        cartaFusionada.custo = cartaBase.custo;
        
        cartaFusionada.sprite = cartaBase.sprite;
        
        string descricaoBase = cartaBase.desc ?? "";
        string descricaoSacrificada = cartaSacrificada.desc ?? "";

        cartaFusionada.desc =
            descricaoBase + "\n" + descricaoSacrificada;

        return cartaFusionada;
    }
}