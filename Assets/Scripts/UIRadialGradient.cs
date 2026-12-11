
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class UIRadialGradient : MaskableGraphic
{
    [Header("Gradiente")]
    [SerializeField, Range(0f, 1f)]
    private float opacidadeCentro = 0.85f;

    [SerializeField, Range(0f, 1f)]
    private float opacidadeBorda = 0f;

    [SerializeField, Range(0.1f, 1f)]
    private float inicioFade = 0.3f;

    [Header("Qualidade")]
    [SerializeField, Range(4, 64)]
    private int segmentos = 32;

    [SerializeField, Range(2, 20)]
    private int aneis = 10;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = rectTransform.rect;

        Vector2 centro = rect.center;

        float raioX = rect.width * 0.5f;
        float raioY = rect.height * 0.5f;

        // Vértice central
        AdicionarVertice(
            vh,
            centro,
            opacidadeCentro
        );

        // Cria os anéis do gradiente
        for (int anel = 1; anel <= aneis; anel++)
        {
            float t = (float)anel / aneis;

            float fade = Mathf.InverseLerp(
                inicioFade,
                1f,
                t
            );

            fade = Mathf.SmoothStep(0f, 1f, fade);

            float alpha = Mathf.Lerp(
                opacidadeCentro,
                opacidadeBorda,
                fade
            );

            for (int i = 0; i < segmentos; i++)
            {
                float angulo =
                    (float)i / segmentos *
                    Mathf.PI * 2f;

                Vector2 posicao = centro + new Vector2(
                    Mathf.Cos(angulo) * raioX * t,
                    Mathf.Sin(angulo) * raioY * t
                );

                AdicionarVertice(
                    vh,
                    posicao,
                    alpha
                );
            }
        }

        // Triângulos do centro até o primeiro anel
        for (int i = 0; i < segmentos; i++)
        {
            int atual = 1 + i;
            int proximo = 1 + (i + 1) % segmentos;

            vh.AddTriangle(0, atual, proximo);
        }

        // Conecta os anéis
        for (int anel = 0; anel < aneis - 1; anel++)
        {
            int inicioAtual = 1 + anel * segmentos;
            int inicioProximo = inicioAtual + segmentos;

            for (int i = 0; i < segmentos; i++)
            {
                int seguinte = (i + 1) % segmentos;

                int a = inicioAtual + i;
                int b = inicioAtual + seguinte;
                int c = inicioProximo + i;
                int d = inicioProximo + seguinte;

                vh.AddTriangle(a, c, b);
                vh.AddTriangle(b, c, d);
            }
        }
    }

    private void AdicionarVertice(
        VertexHelper vh,
        Vector2 posicao,
        float alpha)
    {
        UIVertex vertice = UIVertex.simpleVert;

        Color corFinal = color;
        corFinal.a *= alpha;

        vertice.color = corFinal;
        vertice.position = posicao;

        vh.AddVert(vertice);
    }

    protected override void OnValidate()
    {
        base.OnValidate();

        if (isActiveAndEnabled)
            SetVerticesDirty();
    }
}
