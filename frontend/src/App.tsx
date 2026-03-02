import { useState, useEffect, useCallback } from 'react';
import axios from 'axios';
import { CheckCircle, XCircle, Loader2, Sparkles, RefreshCw, Zap, Instagram, Twitter, Brain, MessageSquare } from 'lucide-react';

const API = 'http://localhost:5169/api';

interface Post {
    id: string;
    content: string;
    targetPlatform: string;
    status: number; // 0=Pending, 1=Approved, 2=Published, 3=Rejected
    postType?: string;
    agentReasoning?: string;
    agentSessionId?: string;
    createdAt: string;
    publishedAt?: string;
    imageUrl?: string;
}

const STATUS_LABELS: Record<number, { label: string; color: string }> = {
    0: { label: 'Aguardando', color: 'bg-yellow-500/20 text-yellow-300 border-yellow-500/30' },
    1: { label: 'Aprovado',   color: 'bg-blue-500/20 text-blue-300 border-blue-500/30' },
    2: { label: 'Publicado',  color: 'bg-emerald-500/20 text-emerald-300 border-emerald-500/30' },
    3: { label: 'Rejeitado',  color: 'bg-red-500/20 text-red-400 border-red-500/30' },
};

const POST_TYPE_LABELS: Record<string, { label: string; color: string }> = {
    urgency:           { label: 'â° UrgÃªncia',       color: 'bg-orange-500/20 text-orange-300' },
    feature_spotlight: { label: 'âœ¨ Funcionalidade', color: 'bg-violet-500/20 text-violet-300' },
    social_proof:      { label: 'â­ Prova Social',   color: 'bg-yellow-500/20 text-yellow-300' },
    educational_hook:  { label: 'ðŸ“š Hook Educativo', color: 'bg-blue-500/20 text-blue-300' },
    comparison:        { label: 'âš–ï¸ ComparaÃ§Ã£o',     color: 'bg-cyan-500/20 text-cyan-300' },
    inspirational:     { label: 'ðŸ”¥ Inspiracional',  color: 'bg-pink-500/20 text-pink-300' },
    promotional:       { label: 'ðŸŽ¯ Promocional',    color: 'bg-emerald-500/20 text-emerald-300' },
};

const PLATFORM_ICON: Record<string, JSX.Element> = {
    Instagram: <Instagram className="w-4 h-4" />,
    X:         <Twitter className="w-4 h-4" />,
    Twitter:   <Twitter className="w-4 h-4" />,
};

const FILTER_TABS = [
    { label: 'Todos',       value: '' },
    { label: 'Aguardando',  value: 'PendingApproval' },
    { label: 'Aprovados',   value: 'Approved' },
    { label: 'Publicados',  value: 'Published' },
    { label: 'Rejeitados',  value: 'Rejected' },
];

function App() {
    const [posts, setPosts] = useState<Post[]>([]);
    const [loading, setLoading] = useState(true);
    const [runningAutonomous, setRunningAutonomous] = useState(false);
    const [filter, setFilter] = useState('');
    const [actioningId, setActioningId] = useState<string | null>(null);
    const [expandedReasoning, setExpandedReasoning] = useState<string | null>(null);

    const fetchPosts = useCallback(async () => {
        setLoading(true);
        try {
            const url = filter ? `${API}/posts?status=${filter}` : `${API}/posts`;
            const response = await axios.get<Post[]>(url);
            setPosts(response.data);
        } catch (e) {
            console.error('Erro ao buscar posts:', e);
        } finally {
            setLoading(false);
        }
    }, [filter]);

    useEffect(() => { fetchPosts(); }, [fetchPosts]);

    const runAutonomousCycle = async () => {
        setRunningAutonomous(true);
        try {
            await axios.post(`${API}/posts/generate/autonomous`);
            await fetchPosts();
        } catch (e) {
            console.error('Erro no ciclo autÃ´nomo:', e);
        } finally {
            setRunningAutonomous(false);
        }
    };

    const approvePost = async (id: string) => {
        setActioningId(id);
        try {
            await axios.post(`${API}/posts/${id}/approve`);
            await fetchPosts();
        } catch (e) {
            console.error('Erro ao aprovar:', e);
        } finally {
            setActioningId(null);
        }
    };

    const rejectPost = async (id: string) => {
        setActioningId(id);
        try {
            await axios.post(`${API}/posts/${id}/reject`);
            await fetchPosts();
        } catch (e) {
            console.error('Erro ao rejeitar:', e);
        } finally {
            setActioningId(null);
        }
    };

    const pending = posts.filter(p => p.status === 0).length;

    return (
        <div className="min-h-screen bg-slate-950 text-slate-100 font-sans">
            {/* Header */}
            <header className="border-b border-slate-800 bg-slate-900/80 backdrop-blur sticky top-0 z-10">
                <div className="max-w-7xl mx-auto px-6 py-4 flex items-center justify-between">
                    <div>
                        <div className="flex items-center gap-2">
                            <Brain className="w-6 h-6 text-violet-400" />
                            <h1 className="text-2xl font-bold bg-gradient-to-r from-violet-400 via-blue-400 to-emerald-400 bg-clip-text text-transparent">
                                Guialeto AI Marketing Agent
                            </h1>
                        </div>
                        <p className="text-slate-400 text-sm mt-0.5 ml-8">
                            Agente autÃ´nomo â€” decide e cria conteÃºdo de vendas sem intervenÃ§Ã£o humana
                        </p>
                    </div>
                    <div className="flex items-center gap-3">
                        {pending > 0 && (
                            <span className="px-3 py-1 rounded-full bg-yellow-500/20 text-yellow-300 text-sm font-medium border border-yellow-500/30">
                                {pending} aguardando aprovaÃ§Ã£o
                            </span>
                        )}
                        <button
                            onClick={fetchPosts}
                            className="p-2 rounded-lg hover:bg-slate-800 text-slate-400 hover:text-slate-200 transition-colors"
                            title="Atualizar"
                        >
                            <RefreshCw className="w-5 h-5" />
                        </button>
                    </div>
                </div>
            </header>

            <div className="max-w-7xl mx-auto px-6 py-8 space-y-8">

                {/* Autonomous Agent Panel */}
                <section className="bg-slate-900 border border-violet-500/20 rounded-2xl p-6 relative overflow-hidden">
                    {/* Glow effect */}
                    <div className="absolute top-0 left-0 w-full h-px bg-gradient-to-r from-transparent via-violet-500/50 to-transparent" />

                    <div className="flex items-start justify-between gap-6">
                        <div className="flex-1">
                            <h2 className="text-lg font-semibold flex items-center gap-2 mb-2">
                                <Brain className="w-5 h-5 text-violet-400" />
                                Ciclo AutÃ´nomo do Agente
                            </h2>
                            <p className="text-slate-400 text-sm leading-relaxed max-w-2xl">
                                O agente analisa o <strong className="text-slate-300">momento atual</strong>, os{' '}
                                <strong className="text-slate-300">dias restantes para o ENEM</strong> e o{' '}
                                <strong className="text-slate-300">horÃ¡rio do dia</strong> para decidir autonomamente quais posts
                                criarÃ£o mais impacto â€” sem que vocÃª precise escolher tema ou plataforma.
                                Gera 3 posts por ciclo com raciocÃ­nio estratÃ©gico completo.
                            </p>
                            <div className="flex flex-wrap gap-2 mt-3">
                                {Object.values(POST_TYPE_LABELS).map(t => (
                                    <span key={t.label} className={`px-2 py-0.5 rounded text-xs ${t.color}`}>{t.label}</span>
                                ))}
                            </div>
                        </div>

                        <button
                            onClick={runAutonomousCycle}
                            disabled={runningAutonomous}
                            className="flex-shrink-0 flex flex-col items-center gap-2 px-8 py-5 bg-violet-600 hover:bg-violet-500 disabled:opacity-60 rounded-xl font-semibold transition-all shadow-lg shadow-violet-900/40 disabled:cursor-not-allowed"
                        >
                            {runningAutonomous
                                ? <><Loader2 className="w-6 h-6 animate-spin" /><span className="text-sm">Agente pensando...</span></>
                                : <><Zap className="w-6 h-6" /><span className="text-sm">Rodar Agente</span></>
                            }
                        </button>
                    </div>

                    {runningAutonomous && (
                        <div className="mt-4 flex items-center gap-3 text-violet-300 text-sm animate-pulse">
                            <Sparkles className="w-4 h-4" />
                            O agente estÃ¡ analisando contexto e decidindo estratÃ©gia de conteÃºdo...
                        </div>
                    )}
                </section>

                {/* Filter Tabs */}
                <div className="flex gap-2 flex-wrap">
                    {FILTER_TABS.map(tab => (
                        <button
                            key={tab.value}
                            onClick={() => setFilter(tab.value)}
                            className={`px-4 py-1.5 rounded-full text-sm font-medium transition-colors border ${
                                filter === tab.value
                                    ? 'bg-blue-600 border-blue-500 text-white'
                                    : 'border-slate-700 text-slate-400 hover:border-slate-500 hover:text-slate-200'
                            }`}
                        >
                            {tab.label}
                        </button>
                    ))}
                    <span className="ml-auto text-slate-500 text-sm self-center">{posts.length} posts</span>
                </div>

                {/* Posts Grid */}
                {loading ? (
                    <div className="flex items-center gap-2 text-slate-400 py-16 justify-center">
                        <Loader2 className="w-5 h-5 animate-spin" /> Carregando posts...
                    </div>
                ) : posts.length === 0 ? (
                    <div className="text-center py-20 text-slate-500">
                        <Brain className="w-12 h-12 mx-auto mb-3 opacity-20" />
                        <p className="text-lg">Nenhum post ainda.</p>
                        <p className="text-sm mt-1">Clique em <strong className="text-slate-400">Rodar Agente</strong> para o agente criar posts de marketing autonomamente.</p>
                    </div>
                ) : (
                    <div className="grid gap-6 md:grid-cols-2 xl:grid-cols-3">
                        {posts.map(post => {
                            const s = STATUS_LABELS[post.status] ?? STATUS_LABELS[0];
                            const pt = post.postType ? POST_TYPE_LABELS[post.postType] : null;
                            const isActioning = actioningId === post.id;
                            const showReasoning = expandedReasoning === post.id;

                            return (
                                <div
                                    key={post.id}
                                    className={`bg-slate-900 rounded-2xl border shadow-xl flex flex-col transition-opacity ${
                                        post.status === 3 ? 'opacity-40 border-slate-800' : 'border-slate-800 hover:border-slate-600'
                                    }`}
                                >
                                    {/* Card Header */}
                                    <div className="px-5 pt-4 pb-3 space-y-2">
                                        <div className="flex items-center justify-between">
                                            <div className="flex items-center gap-2 text-slate-300 text-sm font-medium">
                                                {PLATFORM_ICON[post.targetPlatform] ?? null}
                                                {post.targetPlatform}
                                            </div>
                                            <span className={`px-2.5 py-0.5 rounded-full text-xs font-semibold border ${s.color}`}>
                                                {s.label}
                                            </span>
                                        </div>
                                        {pt && (
                                            <span className={`inline-block px-2.5 py-0.5 rounded text-xs font-medium ${pt.color}`}>
                                                {pt.label}
                                            </span>
                                        )}
                                    </div>

                                    {/* Agent Reasoning (collapsible) */}
                                    {post.agentReasoning && (
                                        <div className="mx-5 mb-3">
                                            <button
                                                onClick={() => setExpandedReasoning(showReasoning ? null : post.id)}
                                                className="flex items-center gap-1.5 text-xs text-violet-400 hover:text-violet-300 transition-colors"
                                            >
                                                <Brain className="w-3.5 h-3.5" />
                                                {showReasoning ? 'Ocultar raciocÃ­nio do agente' : 'Ver raciocÃ­nio do agente'}
                                            </button>
                                            {showReasoning && (
                                                <div className="mt-2 p-3 bg-violet-950/40 border border-violet-500/20 rounded-lg">
                                                    <p className="text-violet-200 text-xs leading-relaxed italic">
                                                        "{post.agentReasoning}"
                                                    </p>
                                                    {post.agentSessionId && (
                                                        <p className="text-violet-500 text-xs mt-1">SessÃ£o: #{post.agentSessionId}</p>
                                                    )}
                                                </div>
                                            )}
                                        </div>
                                    )}

                                    {/* Image */}
                                    {post.imageUrl && (
                                        <div className="mx-5 rounded-xl overflow-hidden border border-slate-700 bg-slate-800">
                                            <img src={post.imageUrl} alt="Post visual" className="w-full object-cover max-h-52" />
                                        </div>
                                    )}

                                    {/* Content */}
                                    <p className="px-5 py-4 text-slate-300 text-sm whitespace-pre-wrap leading-relaxed flex-1 line-clamp-6">
                                        {post.content}
                                    </p>

                                    {/* Footer */}
                                    <div className="px-5 pb-5 space-y-3">
                                        <p className="text-slate-600 text-xs">
                                            {new Date(post.createdAt).toLocaleString('pt-BR')}
                                            {post.publishedAt && ` Â· Publicado ${new Date(post.publishedAt).toLocaleString('pt-BR')}`}
                                        </p>

                                        {post.status === 0 && (
                                            <div className="flex gap-2">
                                                <button
                                                    onClick={() => approvePost(post.id)}
                                                    disabled={isActioning}
                                                    className="flex-1 flex items-center justify-center gap-1.5 py-2 bg-emerald-500/10 text-emerald-400 hover:bg-emerald-500/20 border border-emerald-500/20 rounded-lg text-sm transition-colors disabled:opacity-50"
                                                >
                                                    {isActioning ? <Loader2 className="w-4 h-4 animate-spin" /> : <CheckCircle className="w-4 h-4" />}
                                                    Aprovar
                                                </button>
                                                <button
                                                    onClick={() => rejectPost(post.id)}
                                                    disabled={isActioning}
                                                    className="flex-1 flex items-center justify-center gap-1.5 py-2 bg-red-500/10 text-red-400 hover:bg-red-500/20 border border-red-500/20 rounded-lg text-sm transition-colors disabled:opacity-50"
                                                >
                                                    {isActioning ? <Loader2 className="w-4 h-4 animate-spin" /> : <XCircle className="w-4 h-4" />}
                                                    Rejeitar
                                                </button>
                                            </div>
                                        )}
                                    </div>
                                </div>
                            );
                        })}
                    </div>
                )}
            </div>
        </div>
    );
}

export default App;
