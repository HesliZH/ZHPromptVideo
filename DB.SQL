-- 1. Tabela de Usuários (Login)
-- Usamos VARCHAR(255) para garantir espaço para hashes de senha (como Bcrypt)
CREATE TABLE IF NOT EXISTS usuarios (
    id SERIAL PRIMARY KEY,
    usuario VARCHAR(50) NOT NULL,
    senha VARCHAR(255) NOT NULL,
    email varchar(255) not null,
    data_criacao TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- 2. Tabela de Fitas VHS
CREATE TABLE IF NOT EXISTS fitas_vhs (
    id SERIAL PRIMARY KEY,
    -- Identificação Local
    codigo_local VARCHAR(20) NOT NULL UNIQUE, -- Ex: "LOC-8821"   
    -- Dados da Mídia
    conteudo TEXT NOT NULL,
    marca VARCHAR(50),                       -- Ex: Maxell, GoldStar
    duracao_minutos INTEGER,                 -- Ex: 120
    modo_gravacao VARCHAR(10),               -- SP, LP, EP, SLP
    -- Digitalização e Web
    razao_digitalizacao TEXT,                -- Resumo da digitalização
    url_youtube VARCHAR(255),                -- Link do vídeo
    url_capa VARCHAR(255),                   -- Caminho do arquivo/URL da imagem   
    -- Controle de Sistema
    data_cadastro TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX idx_vhs_codigo ON fitas_vhs(codigo_local);
CREATE INDEX idx_vhs_conteudo ON fitas_vhs USING gin(to_tsvector('portuguese', conteudo));