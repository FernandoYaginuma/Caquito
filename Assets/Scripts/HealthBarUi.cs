using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUi : MonoBehaviour
{
    [Header("Referências da UI")]
    public Image barraVida;
    public Image barraDano;

    [Header("Configurações da Animação")]
    [Tooltip("A velocidade com que a barra de dano se move para alcançar a barra de vida.")]
    public float velocidadeAnimacaoDano = 2f;
    [Tooltip("O atraso em segundos antes da barra de dano começar a se mover.")]
    public float atrasoAnimacaoDano = 0.5f;

    private Coroutine animacaoDanoCoroutine;

    public void AtualizarBarraDeVida(float vidaAtual, float vidaMaxima)
    {
        // Calcula a porcentagem de vida (um valor entre 0 e 1).
        float porcentagemVida = vidaAtual / vidaMaxima;

        // A barra de vida principal (verde) atualiza instantaneamente para dar feedback imediato.
        barraVida.fillAmount = porcentagemVida;

        // Se já houver uma animação de dano rodando para.
        if (animacaoDanoCoroutine != null)
        {
            StopCoroutine(animacaoDanoCoroutine);
        }

        // Começamos a nova animação da barra de dano.
        animacaoDanoCoroutine = StartCoroutine(AnimarBarraDano(porcentagemVida));
    }

    private IEnumerator AnimarBarraDano(float porcentagemVidaAlvo)
    {
        // Espera um pouco antes de a barra de dano começar a se mover.
        yield return new WaitForSeconds(atrasoAnimacaoDano);

        float fillAtual = barraDano.fillAmount;
        float tempoDecorrido = 0f;

        // Anima a barra de dano até ela alcançar a barra de vida.
        while (tempoDecorrido < 1f)
        {
            tempoDecorrido += Time.deltaTime * velocidadeAnimacaoDano;
            barraDano.fillAmount = Mathf.Lerp(fillAtual, porcentagemVidaAlvo, tempoDecorrido);
            yield return null; // Espera até o próximo frame.
        }

        // Garante que no final a barra de dano esteja exatamente na mesma posição da barra de vida.
        barraDano.fillAmount = porcentagemVidaAlvo;
    }
}