# TetrisMobile — Contexto do Projeto

## Leitura Prévia Obrigatória

Antes de executar qualquer tarefa neste projeto, ler primeiro:

1. O `CLAUDE.md` global (`~/.claude/CLAUDE.md` — cópia de `~/workspace/claude-md/CLAUDE.md`, sincronizada via `install.py`).
2. As memórias relevantes para a tarefa em questão.
3. As regras universais já estabelecidas globalmente (skill `unity-android` cobre TDD, URP, IL2CPP ARM64 e padrões sem singletons).

Este CLAUDE.md complementa/especializa o global — não o substitui.

---

## Visão Geral

Jogo Tetris para Android desenvolvido com Unity 6 LTS em C#.
Plataforma alvo: Android (API 21+, arq. ARM64).

## Stack

- Unity 6 (6000.x LTS)
- C# (sem assets externos pagos)
- Android target: API 21 mínimo, API 34 target

## Arquitetura de Scripts

Assets/
Scripts/
Core/ ← Lógica de jogo (sem dependência de Unity UI)
Grid.cs - Matriz do tabuleiro
Piece.cs - Representação de peça (forma + rotação)
GameManager.cs - Máquina de estados do jogo
Pieces/ ← ScriptableObjects para cada tetromino
UI/ ← Controllers de tela (HUD, GameOver, Pause)
Input/ ← Abstração de input (touch + teclado para debug)
Audio/ ← Gerenciador de som

## Convenções de Código

- Namespaces: `TetrisMobile.Core`, `TetrisMobile.UI`, etc.
- Sem singletons estáticos — usar referências diretas ou eventos Unity
- Eventos: usar UnityEvent ou C# Action, não delegates custom
- Comentários em português
- Criar testes utilizando TDD

## Estado Atual

[Atualize aqui a cada sessão]

- [ ] Grid base
- [ ] Sistema de peças (7 tetrominós)
- [ ] Colisão e travamento
- [ ] Limpeza de linhas
- [ ] Pontuação
- [ ] UI (HUD, Game Over, Pause)
- [ ] Input touch
- [ ] Sons
- [ ] Build Android

## Comandos Úteis

- Build Android: File → Build Settings → Android → Build
- Testar no editor: Play no Editor com simulação de tela mobile
