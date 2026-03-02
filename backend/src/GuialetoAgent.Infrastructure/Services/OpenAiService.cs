using System.Net.Http.Json;
using System.Text.Json;
using GuialetoAgent.Application.Interfaces;
using GuialetoAgent.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GuialetoAgent.Infrastructure.Services;

public class OpenAiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly ILogger<OpenAiService> _logger;

    // ENEM 2026 estimated date
    private static readonly DateTime EnemDate = new(2026, 11, 8);

    public OpenAiService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = configuration["OpenAI:ApiKey"] ?? throw new ArgumentNullException("OpenAI API Key is missing");
        _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
    }

    // ─── AGENT BRAIN ──────────────────────────────────────────────────────────

    /// <summary>
    /// The autonomous decision-making layer. GPT-4o analyses the current date,
    /// ENEM calendar and marketing best practices to decide WHAT to post — on its own.
    /// </summary>
    public async Task<List<PostDecision>> DecideMarketingStrategyAsync(int postsCount = 3, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow.AddHours(-3); // Brazil BRT
        var daysUntilEnem = (int)(EnemDate - now).TotalDays;
        var hour = now.Hour;
        var period = hour < 12 ? "manhã" : hour < 18 ? "tarde" : "noite";
        var month = now.ToString("MMMM", new System.Globalization.CultureInfo("pt-BR"));

        var strategyPrompt = $@"Você é o cérebro estratégico de um agente autônomo de marketing da plataforma Guialeto (www.guialeto.com.br).
Guialeto é uma plataforma brasileira de preparação para o ENEM com conteúdos escritos, exercícios, redação com correção profissional, preço acessível e sem videoaulas.

CONTEXTO ATUAL:
- Data e hora atual (horário de Brasília): {now:dd/MM/yyyy HH:mm} ({period})
- Mês: {month}
- Dias restantes até o ENEM 2026: {daysUntilEnem} dias
- Plataformas disponíveis: Instagram, X (Twitter)

TIPOS DE POST disponíveis:
- urgency: cria senso de urgência com base no tempo restante para o ENEM
- feature_spotlight: destaca uma funcionalidade específica do Guialeto (redação, exercícios, conteúdo, preço)
- social_proof: simula depoimento ou resultado de aluno que passou com o Guialeto
- educational_hook: dá uma dica real de estudo e conecta com o Guialeto como solução
- comparison: compara Guialeto com cursinho presencial, apps concorrentes ou estudo sem método
- inspirational: post motivacional ligado à aprovação e à transformação de vida via ENEM
- promotional: chamada direta e irresistível para assinar o Guialeto agora

SUA TAREFA:
Decida {postsCount} posts para publicar AGORA, considerando:
1. O momento do dia e o estado emocional típico dos estudantes nessa hora
2. Quantos dias faltam para o ENEM — ajuste urgência e tom adequadamente
3. Variedade estratégica — não repita tipos consecutivamente
4. Qual plataforma faz mais sentido para cada tipo
5. Pense como um diretor de marketing sênior: o que causaria mais impacto AGORA?

Responda SOMENTE com um array JSON válido (sem markdown, sem texto fora do JSON):
[
  {{
    ""topic"": ""<assunto central do post>"",
    ""platform"": ""<Instagram ou X>"",
    ""postType"": ""<um dos tipos listados>"",
    ""reasoning"": ""<sua justificativa estratégica em 1-2 frases em português>"",
    ""angle"": ""<gancho ou ângulo específico para o copywriter usar>""
  }}
]";

        _logger.LogInformation("Agent Brain: Deciding strategy — {Period}, {Days} days until ENEM", period, daysUntilEnem);

        var raw = await GetChatCompletionAsync(strategyPrompt, cancellationToken, temperature: 0.9);

        // Strip markdown code block if GPT wrapped the JSON
        var json = raw.Trim();
        if (json.StartsWith("```"))
            json = string.Join('\n', json.Split('\n').Skip(1).TakeWhile(l => !l.TrimStart().StartsWith("```")));

        try
        {
            var decisions = JsonSerializer.Deserialize<List<PostDecisionDto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException("Empty decision from AI brain");

            _logger.LogInformation("Agent Brain: Strategy decided — {Types}",
                string.Join(", ", decisions.Select(d => $"{d.PostType}@{d.Platform}")));

            return decisions.Select(d => new PostDecision(d.Topic, d.Platform, d.PostType, d.Reasoning, d.Angle)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Agent Brain: Failed to parse strategy JSON. Raw: {Raw}", raw);
            return [new PostDecision(
                "Por que o Guialeto é a melhor escolha para o ENEM",
                "Instagram", "feature_spotlight",
                "Fallback automático — erro no parser da estratégia.",
                "Destaque o custo-benefício: Guialeto vs alternativas caras")];
        }
    }

    // ─── CONTENT GENERATION ──────────────────────────────────────────────────

    public async Task<(string Content, string? ImageUrl)> GenerateSocialPostAsync(
        string topic, string platform, string postType = "general", string angle = "",
        CancellationToken cancellationToken = default)
    {
        var platformRules = platform.ToLower() is "x" or "twitter"
            ? "MÁXIMO 280 caracteres. Use 2-3 hashtags relevantes. Seja direto, provocador, impactante."
            : "2 a 4 parágrafos curtos. Sem hashtags. Quebras de linha para respiração. Emojis estratégicos.";

        var typeGuidance = postType switch
        {
            "urgency"           => "Crie urgência real. Use dados concretos sobre o ENEM. Frases como 'cada dia que passa é um dia a menos'. Que o estudante sinta que precisa agir HOJE.",
            "feature_spotlight" => "Destaque UMA funcionalidade específica do Guialeto. Mostre como ela resolve um problema real e doloroso do aluno. Seja concreto e específico.",
            "social_proof"      => "Escreva como depoimento de um aluno real (fictício mas crível) que passou no ENEM usando o Guialeto. Tom autêntico, com detalhes emocionantes.",
            "educational_hook"  => "Comece com uma dica surpreendente ou dado chocante sobre o ENEM. Depois conecte naturalmente com o Guialeto como solução completa.",
            "comparison"        => "Compare Guialeto diretamente com o cursinho presencial ou estudo sem método. Números, custo, praticidade. Vantagem clara e inegável.",
            "inspirational"     => "Fale da transformação de vida que a aprovação no ENEM representa. Sonho, família, futuro. O Guialeto é o caminho acessível para esse sonho.",
            "promotional"       => "CTA direto e irresistível para assinar o Guialeto agora. Destaque acesso imediato, preço justo, sem compromisso. Crie o senso de 'perco se não fizer agora'.",
            _                   => "Crie conteúdo envolvente que posicione o Guialeto como melhor solução de preparação para o ENEM."
        };

        var angleHint = !string.IsNullOrWhiteSpace(angle) ? $"\n\nÂNGULO ESTRATÉGICO: {angle}" : "";

        var prompt = $@"Você é um copywriter sênior especialista em marketing para ed-techs brasileiras.

MISSÃO: Escrever um post para {platform} que gere engajamento e conversões para o Guialeto.

TEMA: {topic}
TIPO: {postType}
DIRETRIZ DE TIPO: {typeGuidance}{angleHint}

REGRAS DA PLATAFORMA: {platformRules}

SOBRE O GUIALETO:
• Plataforma online de preparação para o ENEM
• Conteúdos escritos de alta qualidade, exercícios e correção de redação por professores
• Preço acessível — muito mais barato que cursinhos físicos
• Sem videoaulas — perfeito para quem aprende lendo e quer ritmo próprio
• Acesso 24h, em qualquer dispositivo
• www.guialeto.com.br

PÚBLICO: Estudantes brasileiros do ensino médio (15-20 anos) com sonho de entrar na universidade.

Escreva APENAS o texto do post, pronto para copiar e publicar. Nenhuma explicação adicional.";

        string content = await GetChatCompletionAsync(prompt, cancellationToken, temperature: 0.8);

        var imagePrompt = $"Vibrant professional marketing image for Brazilian ed-tech Guialeto. Theme: {topic} ({postType} mood). Colors: deep blue, emerald green, white. Modern flat design. Happy confident Brazilian student. No text or logos. High quality, Instagram-ready.";
        string? imageUrl = await GetImageGenerationAsync(imagePrompt, cancellationToken);

        return (content, imageUrl);
    }

    public async Task<string> GenerateReplyAsync(string leadMessage, string context, CancellationToken cancellationToken = default)
    {
        var prompt = $"Você é o assistente do Guialeto (www.guialeto.com.br). Um lead enviou: '{leadMessage}'. Contexto: {context}. Responda de forma amigável em português e convide sutilmente a conhecer o Guialeto.";
        return await GetChatCompletionAsync(prompt, cancellationToken);
    }

    // ─── INTERNAL HELPERS ─────────────────────────────────────────────────────

    private async Task<string> GetChatCompletionAsync(string prompt, CancellationToken cancellationToken, double temperature = 0.7)
    {
        var requestBody = new
        {
            model = "gpt-4o",
            messages = new[]
            {
                new { role = "system", content = "Você é um agente autônomo de marketing da plataforma Guialeto (www.guialeto.com.br). Sempre responda em português do Brasil." },
                new { role = "user", content = prompt }
            },
            temperature
        };

        var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? string.Empty;
    }

    private async Task<string?> GetImageGenerationAsync(string prompt, CancellationToken cancellationToken)
    {
        try
        {
            var requestBody = new { model = "dall-e-3", prompt, n = 1, size = "1024x1024" };
            var response = await _httpClient.PostAsJsonAsync("images/generations", requestBody, cancellationToken);
            if (!response.IsSuccessStatusCode) { _logger.LogWarning("DALL-E returned {Code}", response.StatusCode); return null; }
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.GetProperty("data")[0].GetProperty("url").GetString();
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Image generation failed, skipping"); return null; }
    }

    // DTO for deserializing the AI brain's JSON response
    private sealed class PostDecisionDto
    {
        public string Topic { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string PostType { get; set; } = string.Empty;
        public string Reasoning { get; set; } = string.Empty;
        public string Angle { get; set; } = string.Empty;
    }
}